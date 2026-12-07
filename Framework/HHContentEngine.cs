using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Xna.Framework.Graphics;
using Newtonsoft.Json;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.GameData.Shops;

namespace HeartAndHome.Framework;

/// <summary>El motor de contenido del corredor. Hace el trabajo de un cargador
/// de parches: lee el JSON de cada mod y lo aplica al juego.</summary>
public sealed class HHContentEngine
{
    private readonly IModHelper Helper;
    private readonly IMonitor Monitor;
    private readonly Func<HHData> GetData;

    private readonly List<HHContentPatch> Patches = new();
    private readonly List<HHShopItem> ShopItems = new();
    private readonly List<HHFestival> Festivals = new();
    private readonly Dictionary<string, Func<string>> Tokens = new();
    private readonly List<HHCatalog> CatalogList = new();

    public HHContentEngine(IModHelper helper, IMonitor monitor, Func<HHData> getData)
    {
        this.Helper = helper;
        this.Monitor = monitor;
        this.GetData = getData;
    }

    /// <summary>Las secciones declaradas por los mods.</summary>
    public IReadOnlyList<HHCatalog> Catalogs => this.CatalogList;

    /// <summary>Si hay algo a la venta ahora mismo en esa tienda.</summary>
    public bool HasItems(string shop) => this.ShopItems.Any(i => i.Shop == shop && this.Matches(i.When));

    /// <summary>Un módulo publica un dato de la partida para usarlo como {{HH:nombre}}.</summary>
    public void RegisterToken(string name, Func<string> value) => this.Tokens[name] = value;

    /// <summary>Hace que el juego vuelva a pedir un asset, para aplicar un cambio nuevo.</summary>
    public void Invalidate(string target) => this.Helper.GameContent.InvalidateCache(target);

    /// <summary>Lee el content.json del corredor y el de cada mod que dependa de él.</summary>
    public void LoadAll()
    {
        this.ReadFile(Path.Combine(this.Helper.DirectoryPath, "content.json"), "HeartAndHome.Core");

        foreach (var mod in this.Helper.ModRegistry.GetAll())
        {
            var id = mod.Manifest.UniqueID;
            if (id == "HeartAndHome.Core") continue;
            if (!mod.Manifest.Dependencies.Any(d => d.UniqueID == "HeartAndHome.Core")) continue;

            // La API pública de SMAPI no da la carpeta de otro mod, así que se lee por reflexión.
            if (mod.GetType().GetProperty("DirectoryPath")?.GetValue(mod) is not string folder)
            {
                this.Monitor.Log($"{id}: no se pudo localizar su carpeta, se ignora su content.json.", LogLevel.Warn);
                continue;
            }

            this.ReadFile(Path.Combine(folder, "content.json"), id);
        }

        // Si el juego ya había cargado alguno de estos assets, debe pedirlo de nuevo.
        foreach (var patch in this.Patches)
            if (patch.Target.Length > 0) this.Invalidate(patch.Target);
        if (this.ShopItems.Count > 0 || this.CatalogList.Count > 0) this.Invalidate("Data/Shops");
        if (this.Festivals.Count > 0) this.Invalidate("Data/PassiveFestivals");

        this.Monitor.Log($"Contenido: {this.Patches.Count} cambios, {this.ShopItems.Count} muebles, {this.Festivals.Count} festivales.", LogLevel.Info);
    }

    private void ReadFile(string path, string owner)
    {
        if (!File.Exists(path)) return;

        HHContentFile? file;
        try
        {
            file = JsonConvert.DeserializeObject<HHContentFile>(File.ReadAllText(path));
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"{owner}: content.json mal escrito, se ignora. {ex.Message}", LogLevel.Error);
            return;
        }

        if (file is null) return;
        var dir = Path.GetDirectoryName(path) ?? "";

        foreach (var patch in file.Changes ?? new()) this.Add(patch, owner, dir, this.Patches);
        foreach (var item in file.ShopItems ?? new()) this.Add(item, owner, dir, this.ShopItems);
        foreach (var festival in file.Festivals ?? new()) this.Add(festival, owner, dir, this.Festivals);
        foreach (var catalog in file.Catalogs ?? new()) this.Add(catalog, owner, dir, this.CatalogList);

        // Paquetes de diseños: una carpeta con varios content.json dentro.
        if (file.Include is not null)
        {
            var folder = Path.Combine(dir, file.Include);
            if (!Directory.Exists(folder)) return;

            foreach (var sub in Directory.GetFiles(folder, "content.json", SearchOption.AllDirectories))
                this.ReadFile(sub, owner);
        }
    }

    private void Add<T>(T entry, string owner, string dir, List<T> list) where T : HHOwned
    {
        entry.Owner = owner;
        entry.OwnerDir = dir;
        list.Add(entry);
    }

    /// <summary>El juego pide un asset y el motor aplica lo que le toca.</summary>
    public void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        foreach (var patch in this.Patches)
        {
            if (patch.Target.Length == 0) continue;
            if (!e.NameWithoutLocale.IsEquivalentTo(patch.Target)) continue;
            if (!this.Matches(patch.When)) continue;

            switch (patch.Action)
            {
                case "Edit":
                    e.Edit(asset =>
                    {
                        var data = asset.AsDictionary<string, string>().Data;
                        foreach (var entry in this.ReadEntries(patch))
                            data[entry.Key] = this.Resolve(entry.Value, patch);
                    });
                    break;

                case "Load":
                    e.LoadFrom(() => this.ReadAsset(patch), AssetLoadPriority.Exclusive);
                    break;

                case "EditImage":
                    e.Edit(asset =>
                    {
                        var image = asset.AsImage();
                        image.PatchImage(
                            this.ReadTexture(Path.Combine(patch.OwnerDir, patch.FromFile!)),
                            targetArea: patch.ToArea?.ToRectangle());
                    });
                    break;

                default:
                    this.Monitor.Log($"{patch.Owner}: acción desconocida «{patch.Action}».", LogLevel.Warn);
                    break;
            }
        }

        if ((this.ShopItems.Count > 0 || this.CatalogList.Count > 0) && e.NameWithoutLocale.IsEquivalentTo("Data/Shops"))
        {
            e.Edit(asset =>
            {
                var shops = asset.AsDictionary<string, ShopData>().Data;

                // Cada categoría de una sección es una tienda nueva.
                foreach (var category in this.CatalogList.SelectMany(c => c.Categories))
                {
                    shops[category.Id] = new ShopData
                    {
                        Owners = new() { new ShopOwnerData { Name = "AnyOrNone" } },
                        Items = new(),
                    };
                }
                foreach (var item in this.ShopItems)
                {
                    if (!this.Matches(item.When)) continue;
                    if (!shops.TryGetValue(item.Shop, out var shop)) continue;

                    shop.Items.Add(new ShopItemData
                    {
                        Id = item.Item + ".HH",
                        ItemId = item.Item,
                        Price = item.Price,
                    });
                }
            });
        }

        if (this.Festivals.Count > 0 && e.NameWithoutLocale.IsEquivalentTo("Data/PassiveFestivals"))
        {
            e.Edit(asset =>
            {
                var data = asset.AsDictionary<string, string>().Data;
                foreach (var festival in this.Festivals)
                {
                    if (!this.Matches(festival.When)) continue;

                    var day = this.Resolve(festival.Day, festival);
                    if (day == "0") continue; // todavía no hay fecha que celebrar

                    data[festival.Id] = string.Join("/",
                        this.Resolve(festival.DisplayName, festival),
                        this.Resolve(festival.Season, festival),
                        day,
                        festival.StartTime,
                        festival.EndTime);
                }
            });
        }
    }

    private object ReadAsset(HHContentPatch patch)
    {
        var path = Path.Combine(patch.OwnerDir, patch.FromFile!);
        if (path.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
            return this.ReadTexture(path);

        return JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(path)) ?? new();
    }

    private Texture2D ReadTexture(string path)
    {
        using var stream = File.OpenRead(path);
        var texture = Texture2D.FromStream(Game1.graphics.GraphicsDevice, stream);

        // El juego espera la transparencia "premultiplicada"; un PNG normal no la trae así.
        var pixels = new Microsoft.Xna.Framework.Color[texture.Width * texture.Height];
        texture.GetData(pixels);
        for (var i = 0; i < pixels.Length; i++)
        {
            var p = pixels[i];
            pixels[i] = Microsoft.Xna.Framework.Color.FromNonPremultiplied(p.R, p.G, p.B, p.A);
        }
        texture.SetData(pixels);

        return texture;
    }

    private Dictionary<string, string> ReadEntries(HHContentPatch patch)
    {
        if (patch.FromFile is null) return patch.Entries ?? new();

        var path = Path.Combine(patch.OwnerDir, patch.FromFile);
        if (!File.Exists(path)) return new();

        return JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(path)) ?? new();
    }

    private bool Matches(HHConditions? when)
    {
        if (when is null) return true;
        if (when.Flag is not null && !this.GetData().Flags.Contains(when.Flag)) return false;
        if (when.Mod is not null && this.Helper.ModRegistry.Get(when.Mod) is null) return false;
        if (when.Season is not null && (!Context.IsWorldReady || Game1.currentSeason != when.Season)) return false;
        if (when.Day is int day && (!Context.IsWorldReady || Game1.dayOfMonth != day)) return false;
        return true;
    }

    /// <summary>Cambia {{ModID}}, {{HH:nombre}} y {{i18n:clave}} por su valor real.</summary>
    private string Resolve(string text, HHOwned owner)
    {
        text = text.Replace("{{ModId}}", owner.Owner);

        foreach (var token in this.Tokens)
            text = text.Replace($"{{{{HH:{token.Key}}}}}", token.Value());

        return Regex.Replace(text, @"\{\{i18n:([\w.\-]+)\}\}",
            match => this.Helper.Translation.Get(match.Groups[1].Value).ToString());
    }
}
