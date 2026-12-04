using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using HarmonyLib;
using UnityEngine;

namespace StartingEitrBonus;

internal static class CustomFoodRecipes
{
    private const string DandelionJam = "StartingEitrBonus_DandelionJam";
    private const string ThistleTea = "StartingEitrBonus_ThistleTea";
    private const string UnbakedSweetThistlePie = "StartingEitrBonus_UnbakedSweetThistlePie";
    private const string SweetThistlePie = "StartingEitrBonus_SweetThistlePie";
    private static readonly HashSet<ObjectDB> RegisteringDatabases = new();

    internal static void ObjectDbPopulationPostfix(ObjectDB __instance)
    {
        if (!StartingEitrBonusPlugin.CustomRecipesEnabled.Value)
        {
            return;
        }

        StartRegistration(__instance);
    }

    internal static void ZNetScenePopulationPostfix()
    {
        if (StartingEitrBonusPlugin.CustomRecipesEnabled.Value && ObjectDB.instance != null)
        {
            StartRegistration(ObjectDB.instance);
        }
    }

    private static void StartRegistration(ObjectDB database)
    {
        if (RegisteringDatabases.Add(database))
        {
            database.StartCoroutine(RegisterWhenReady(database));
        }
    }

    private static IEnumerator RegisterWhenReady(ObjectDB database)
    {
        try
        {

            while (true)
            {
                if (HasRequiredVanillaPrefabs(database))
                {
                    try
                    {
                        Register(database);
                    }
                    catch (Exception exception)
                    {
                        StartingEitrBonusPlugin.PluginLogger.LogError($"Could not register custom food recipes: {exception}");
                    }

                    yield break;
                }

                // Poll periodically instead of logging a timeout for a scene that is still initializing.
                for (int frame = 0; frame < 30; frame++)
                {
                    yield return null;
                }
            }        }
        finally
        {
            RegisteringDatabases.Remove(database);
        }
    }

    private static List<string> GetMissingDependencies(ObjectDB database)
    {
        string[] ingredients = { "Dandelion", "Honey", "Thistle", "Turnip" };
        var missing = new List<string>();

        if (FindFallbackPrefab(database, preferFood: true) == null)
        {
            missing.Add("a vanilla food item template");
        }

        if (FindFallbackPrefab(database, preferFood: false) == null)
        {
            missing.Add("a vanilla non-food item template");
        }

        foreach (string ingredient in ingredients)
        {
            if (database.GetItemPrefab(ingredient) == null)
            {
                missing.Add($"ingredient '{ingredient}'");
            }
        }

        ZNetScene? scene = ZNetScene.instance;
        if (scene == null)
        {
            missing.Add("ZNetScene");
        }
        else
        {
            if (scene.GetPrefab("piece_cauldron") == null)
            {
                missing.Add("piece_cauldron");
            }

            if (scene.GetPrefab("piece_oven") == null)
            {
                missing.Add("piece_oven");
            }
        }

        return missing;
    }

    private static bool HasRequiredVanillaPrefabs(ObjectDB database)
    {
        ZNetScene? scene = ZNetScene.instance;
        return scene != null &&
            database.GetItemPrefab("Dandelion") != null &&
            database.GetItemPrefab("Honey") != null &&
            database.GetItemPrefab("Thistle") != null &&
            database.GetItemPrefab("Turnip") != null &&
            scene.GetPrefab("piece_cauldron") != null &&
            scene.GetPrefab("piece_oven") != null &&
            FindFallbackPrefab(database, preferFood: true) != null &&
            FindFallbackPrefab(database, preferFood: false) != null;
    }

    private static void Register(ObjectDB database)
    {
        bool hasLocalization = AddLocalization();

        GameObject jam = CreateFood(
            database, "QueensJam", DandelionJam,
            Localized(hasLocalization, "item_startingeitrbonus_dandelion_jam", "Dandelion Jam"),
            Localized(hasLocalization, "item_startingeitrbonus_food_description", "A nourishing food with a little extra Eitr regeneration."),
            Localized(hasLocalization, "se_startingeitrbonus_dandelion_jam", "Dandelion Jam"),
            Localized(hasLocalization, "se_startingeitrbonus_dandelion_jam_tooltip", "Eitr regeneration increased by 1.5%."),
            20f, 20f, 25f, 1.5f, 20);
        GameObject tea = CreateFood(
            database, "MeadTasty", ThistleTea,
            Localized(hasLocalization, "item_startingeitrbonus_thistle_tea", "Thistle Tea"),
            Localized(hasLocalization, "item_startingeitrbonus_food_description", "A nourishing food with a little extra Eitr regeneration."),
            Localized(hasLocalization, "se_startingeitrbonus_thistle_tea", "Thistle Tea"),
            Localized(hasLocalization, "se_startingeitrbonus_thistle_tea_tooltip", "Eitr regeneration increased by 2%."),
            25f, 25f, 35f, 2f, 25);
        GameObject rawPie = CreateItem(
            database, "UnbakedLoxPie", UnbakedSweetThistlePie,
            Localized(hasLocalization, "item_startingeitrbonus_unbaked_sweet_thistle_pie", "Unbaked Sweet Thistle Pie"),
            Localized(hasLocalization, "item_startingeitrbonus_unbaked_pie_description", "A sweet thistle pie that must be baked in an oven."),
            preferFood: false);
        GameObject pie = CreateFood(
            database, "LoxPie", SweetThistlePie,
            Localized(hasLocalization, "item_startingeitrbonus_sweet_thistle_pie", "Sweet Thistle Pie"),
            Localized(hasLocalization, "item_startingeitrbonus_food_description", "A nourishing food with a little extra Eitr regeneration."),
            Localized(hasLocalization, "se_startingeitrbonus_sweet_thistle_pie", "Sweet Thistle Pie"),
            Localized(hasLocalization, "se_startingeitrbonus_sweet_thistle_pie_tooltip", "Eitr regeneration increased by 2.5%."),
            30f, 30f, 50f, 2.5f, 30);

        CraftingStation cauldron = GetPrefab("piece_cauldron").GetComponent<CraftingStation>();
        AddRecipe(database, "Recipe_StartingEitrBonus_DandelionJam", jam, cauldron,
            ("Dandelion", 5), ("Honey", 5));
        AddRecipe(database, "Recipe_StartingEitrBonus_ThistleTea", tea, cauldron,
            ("Dandelion", 5), ("Thistle", 5));
        AddRecipe(database, "Recipe_StartingEitrBonus_UnbakedSweetThistlePie", rawPie, cauldron,
            ("Thistle", 3), ("Turnip", 2), ("Honey", 5));

        AddOvenConversion(rawPie, pie);
    }


    private static GameObject CreateFood(
        ObjectDB database,
        string sourcePrefab,
        string prefabName,
        string itemName,
        string itemDescription,
        string effectName,
        string effectTooltip,
        float health,
        float stamina,
        float eitr,
        float eitrRegenPercent,
        int durationMinutes)
    {
        GameObject prefab = CreateItem(database, sourcePrefab, prefabName, itemName, itemDescription, preferFood: true);
        ItemDrop.ItemData.SharedData shared = prefab.GetComponent<ItemDrop>().m_itemData.m_shared;
        shared.m_itemType = ItemDrop.ItemData.ItemType.Consumable;
        shared.m_food = health;
        shared.m_foodStamina = stamina;
        shared.m_foodEitr = eitr;
        shared.m_foodRegen = 2f;
        shared.m_foodBurnTime = durationMinutes * 60f;

        SE_Stats statusEffect = GetOrCreateStatusEffect(database, prefabName, effectName, effectTooltip, shared.m_icons[0]);
        statusEffect.m_ttl = durationMinutes * 60f;
        statusEffect.m_eitrRegenMultiplier = 1f + eitrRegenPercent / 100f;
        shared.m_consumeStatusEffect = statusEffect;
        return prefab;
    }

    private static GameObject CreateItem(
        ObjectDB database,
        string sourcePrefab,
        string prefabName,
        string itemName,
        string itemDescription,
        bool preferFood)
    {
        GameObject existing = database.GetItemPrefab(prefabName);
        if (existing != null)
        {
            ItemDrop existingDrop = existing.GetComponent<ItemDrop>();
            existingDrop.m_itemData.m_shared.m_name = itemName;
            existingDrop.m_itemData.m_shared.m_description = itemDescription;
            AddNetworkPrefab(existing);
            return existing;
        }

        GameObject? source = FindSourcePrefab(database, sourcePrefab);
        if (source == null)
        {
            source = FindFallbackPrefab(database, preferFood);
            if (source == null)
            {
                throw new InvalidOperationException("No vanilla ItemDrop prefab was available to clone.");
            }

            StartingEitrBonusPlugin.PluginLogger.LogWarning(
                $"Vanilla item '{sourcePrefab}' was not found; using '{source.name}' as the item template.");
        }

        GameObject prefab = UnityEngine.Object.Instantiate(source);
        prefab.name = prefabName;
        ItemDrop itemDrop = prefab.GetComponent<ItemDrop>();
        ItemDrop.ItemData.SharedData shared = itemDrop.m_itemData.m_shared;
        shared.m_name = itemName;
        shared.m_description = itemDescription;
        shared.m_itemType = preferFood ? ItemDrop.ItemData.ItemType.Consumable : ItemDrop.ItemData.ItemType.Material;
        if (!preferFood)
        {
            shared.m_food = 0f;
            shared.m_foodStamina = 0f;
            shared.m_foodEitr = 0f;
            shared.m_foodBurnTime = 0f;
            shared.m_foodRegen = 0f;
            shared.m_consumeStatusEffect = null;
        }

        Sprite? icon = FindIcon(sourcePrefab);
        if (icon != null)
        {
            shared.m_icons = new[] { icon };
        }
        else
        {
            StartingEitrBonusPlugin.PluginLogger.LogWarning(
                $"The '{sourcePrefab}' icon was not found; using the template item's icon.");
        }

        if (shared.m_icons == null || shared.m_icons.Length == 0)
        {
            throw new InvalidOperationException($"The item template for '{sourcePrefab}' has no usable icon.");
        }

        database.m_items.Add(prefab);
        AddToHashMap(database, prefab);
        AddToSharedDataMap(database, itemDrop.m_itemData.m_shared, prefab);
        AddNetworkPrefab(prefab);
        return prefab;
    }

    private static GameObject? FindFallbackPrefab(ObjectDB database, bool preferFood)
    {
        GameObject? firstAvailableItem = null;
        foreach (GameObject candidate in database.m_items)
        {
            if (IsPreferredTemplate(candidate, preferFood, ref firstAvailableItem))
            {
                return candidate;
            }
        }

        ZNetScene? scene = ZNetScene.instance;
        if (scene != null)
        {
            foreach (GameObject candidate in scene.m_prefabs)
            {
                if (IsPreferredTemplate(candidate, preferFood, ref firstAvailableItem))
                {
                    return candidate;
                }
            }
        }

        return firstAvailableItem;
    }

    private static bool IsPreferredTemplate(GameObject candidate, bool preferFood, ref GameObject? firstAvailableItem)
    {
        if (candidate.name.StartsWith("StartingEitrBonus_", StringComparison.Ordinal))
        {
            return false;
        }

        ItemDrop? itemDrop = candidate.GetComponent<ItemDrop>();
        if (itemDrop == null)
        {
            return false;
        }

        firstAvailableItem ??= candidate;
        ItemDrop.ItemData.SharedData shared = itemDrop.m_itemData.m_shared;
        bool isFood = shared.m_itemType == ItemDrop.ItemData.ItemType.Consumable &&
            (shared.m_food > 0f || shared.m_foodStamina > 0f || shared.m_foodEitr > 0f);
        return preferFood ? isFood : shared.m_itemType != ItemDrop.ItemData.ItemType.Consumable;
    }

    private static Sprite? FindIcon(string sourceName)
    {
        string normalizedSource = NormalizeName(sourceName);
        foreach (Sprite sprite in Resources.FindObjectsOfTypeAll<Sprite>())
        {
            if (IsNameMatch(NormalizeName(sprite.name), normalizedSource))
            {
                return sprite;
            }
        }

        return null;
    }

    private static GameObject? FindSourcePrefab(ObjectDB database, string sourceName)
    {
        GameObject? prefab = database.GetItemPrefab(sourceName);
        if (prefab != null)
        {
            return prefab;
        }

        ZNetScene? scene = ZNetScene.instance;
        if (scene != null)
        {
            prefab = scene.GetPrefab(sourceName);
            if (prefab != null)
            {
                return prefab;
            }
        }

        string normalizedSource = NormalizeName(sourceName);
        foreach (GameObject candidate in database.m_items)
        {
            if (MatchesSourceName(candidate, normalizedSource))
            {
                return candidate;
            }
        }

        if (scene != null)
        {
            foreach (GameObject candidate in scene.m_prefabs)
            {
                if (MatchesSourceName(candidate, normalizedSource))
                {
                    return candidate;
                }
            }

            foreach (GameObject candidate in scene.m_nonNetViewPrefabs)
            {
                if (MatchesSourceName(candidate, normalizedSource))
                {
                    return candidate;
                }
            }
        }

        return null;
    }

    private static bool MatchesSourceName(GameObject prefab, string normalizedSource)
    {
        if (IsNameMatch(NormalizeName(prefab.name), normalizedSource))
        {
            return true;
        }

        ItemDrop? itemDrop = prefab.GetComponent<ItemDrop>();
        return itemDrop != null &&
            IsNameMatch(NormalizeName(itemDrop.m_itemData.m_shared.m_name), normalizedSource);
    }

    private static bool IsNameMatch(string candidate, string requested)
    {
        if (candidate == requested)
        {
            return true;
        }

        return requested switch
        {
            "queensjam" => candidate == "queenjam",
            "meadtasty" => candidate == "tastymead",
            "unbakedloxpie" => candidate == "loxpieunbaked" || candidate == "loxpieuncooked",
            _ => false
        };
    }

    private static string NormalizeName(string value)
    {
        var normalized = new StringBuilder(value.Length);
        foreach (char character in value)
        {
            if (char.IsLetterOrDigit(character))
            {
                normalized.Append(char.ToLowerInvariant(character));
            }
        }

        string result = normalized.ToString();
        if (result.StartsWith("item", StringComparison.Ordinal))
        {
            result = result.Substring(4);
        }

        return result.EndsWith("clone", StringComparison.Ordinal)
            ? result.Substring(0, result.Length - 5)
            : result;
    }

    private static void AddNetworkPrefab(GameObject prefab)
    {
        ZNetScene scene = ZNetScene.instance;
        if (scene == null)
        {
            throw new InvalidOperationException("The Valheim network scene was not initialized.");
        }

        if (!scene.m_prefabs.Contains(prefab))
        {
            scene.m_prefabs.Add(prefab);
        }

        var field = AccessTools.Field(typeof(ZNetScene), "m_namedPrefabs");
        if (field == null || field.GetValue(scene) is not IDictionary namedPrefabs)
        {
            throw new InvalidOperationException("The Valheim network prefab lookup was not available.");
        }

        namedPrefabs[scene.GetPrefabHash(prefab)] = prefab;
    }

    private static SE_Stats GetOrCreateStatusEffect(
        ObjectDB database,
        string prefabName,
        string effectName,
        string effectTooltip,
        Sprite icon)
    {
        string statusEffectName = $"SE_{prefabName}";
        foreach (StatusEffect registeredEffect in database.m_StatusEffects)
        {
            if (registeredEffect.name == statusEffectName)
            {
                SE_Stats? existing = registeredEffect as SE_Stats;
                if (existing == null)
                {
                    throw new InvalidOperationException($"Status effect '{statusEffectName}' is not an SE_Stats effect.");
                }

                existing.m_name = effectName;
                existing.m_tooltip = effectTooltip;
                existing.m_icon = icon;
                return existing;
            }
        }

        SE_Stats statusEffect = ScriptableObject.CreateInstance<SE_Stats>();
        statusEffect.name = statusEffectName;
        statusEffect.m_name = effectName;
        statusEffect.m_tooltip = effectTooltip;
        statusEffect.m_icon = icon;
        database.m_StatusEffects.Add(statusEffect);
        return statusEffect;
    }

    private static void AddRecipe(
        ObjectDB database,
        string recipeName,
        GameObject itemPrefab,
        CraftingStation craftingStation,
        params (string item, int amount)[] resources)
    {
        database.m_recipes.RemoveAll(recipe => recipe.name == recipeName);

        Recipe recipe = ScriptableObject.CreateInstance<Recipe>();
        recipe.name = recipeName;
        recipe.m_item = itemPrefab.GetComponent<ItemDrop>();
        recipe.m_craftingStation = craftingStation;
        recipe.m_minStationLevel = 1;
        recipe.m_amount = 1;
        recipe.m_enabled = true;

        var requirements = new Piece.Requirement[resources.Length];
        for (int index = 0; index < resources.Length; index++)
        {
            GameObject resourcePrefab = database.GetItemPrefab(resources[index].item);
            if (resourcePrefab == null)
            {
                throw new InvalidOperationException($"Required vanilla ingredient '{resources[index].item}' was not found.");
            }

            requirements[index] = new Piece.Requirement
            {
                m_resItem = resourcePrefab.GetComponent<ItemDrop>(),
                m_amount = resources[index].amount
            };
        }

        recipe.m_resources = requirements;
        database.m_recipes.Add(recipe);
    }

    private static void AddOvenConversion(GameObject rawPiePrefab, GameObject bakedPiePrefab)
    {
        CookingStation oven = GetPrefab("piece_oven").GetComponent<CookingStation>();
        ItemDrop rawPie = rawPiePrefab.GetComponent<ItemDrop>();
        foreach (CookingStation.ItemConversion conversion in oven.m_conversion)
        {
            if (conversion.m_from == rawPie)
            {
                conversion.m_to = bakedPiePrefab.GetComponent<ItemDrop>();
                return;
            }
        }

        float vanillaBakeTime = 0f;
        foreach (CookingStation.ItemConversion conversion in oven.m_conversion)
        {
            if (conversion.m_cookTime > 0f &&
                conversion.m_to != null &&
                MatchesSourceName(conversion.m_to.gameObject, "LoxPie"))
            {
                vanillaBakeTime = conversion.m_cookTime;
                break;
            }
        }

        if (vanillaBakeTime <= 0f)
        {
            foreach (CookingStation.ItemConversion conversion in oven.m_conversion)
            {
                if (conversion.m_cookTime > 0f)
                {
                    vanillaBakeTime = conversion.m_cookTime;
                    break;
                }
            }
        }

        if (vanillaBakeTime <= 0f)
        {
            throw new InvalidOperationException("No valid oven conversion time was available for the custom pie.");
        }

        oven.m_conversion.Add(new CookingStation.ItemConversion
        {
            m_from = rawPie,
            m_to = bakedPiePrefab.GetComponent<ItemDrop>(),
            m_cookTime = vanillaBakeTime
        });
    }

    private static GameObject GetPrefab(string prefabName)
    {
        GameObject prefab = ZNetScene.instance.GetPrefab(prefabName);
        if (prefab == null)
        {
            throw new InvalidOperationException($"Required vanilla prefab '{prefabName}' was not found.");
        }

        return prefab;
    }

    private static void AddToHashMap(ObjectDB database, GameObject prefab)
    {
        var field = AccessTools.Field(typeof(ObjectDB), "m_itemByHash");
        if (field == null || field.GetValue(database) is not IDictionary hashMap)
        {
            throw new InvalidOperationException("ObjectDB item prefab lookup was not available.");
        }

        hashMap[database.GetPrefabHash(prefab)] = prefab;
    }

    private static void AddToSharedDataMap(
        ObjectDB database,
        ItemDrop.ItemData.SharedData sharedData,
        GameObject prefab)
    {
        var field = AccessTools.Field(typeof(ObjectDB), "m_itemByData");
        if (field == null || field.GetValue(database) is not IDictionary hashMap)
        {
            throw new InvalidOperationException("ObjectDB item data lookup was not available.");
        }

        hashMap[sharedData] = prefab;
    }

    private static bool AddLocalization()
    {
        Type? localizationType =
            AccessTools.TypeByName("Localization") ??
            AccessTools.TypeByName("Valheim.Localization") ??
            AccessTools.TypeByName("Valheim.UI.Localization");
        if (localizationType == null)
        {
            StartingEitrBonusPlugin.PluginLogger.LogWarning("Valheim localization was unavailable; using English item names.");
            return false;
        }

        const BindingFlags staticMembers = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
        object? localization =
            localizationType.GetProperty("instance", staticMembers)?.GetValue(null, null) ??
            localizationType.GetField("instance", staticMembers)?.GetValue(null);
        var addWord = AccessTools.Method(localizationType, "AddWord", new[] { typeof(string), typeof(string) });
        if (localization == null || addWord == null)
        {
            StartingEitrBonusPlugin.PluginLogger.LogWarning("Valheim localization could not be initialized; using English item names.");
            return false;
        }

        var translations = new (string key, string value)[]
        {
            ("item_startingeitrbonus_dandelion_jam", "Dandelion Jam"),
            ("item_startingeitrbonus_thistle_tea", "Thistle Tea"),
            ("item_startingeitrbonus_unbaked_sweet_thistle_pie", "Unbaked Sweet Thistle Pie"),
            ("item_startingeitrbonus_sweet_thistle_pie", "Sweet Thistle Pie"),
            ("item_startingeitrbonus_food_description", "A nourishing food with a little extra Eitr regeneration."),
            ("item_startingeitrbonus_unbaked_pie_description", "A sweet thistle pie that must be baked in an oven."),
            ("se_startingeitrbonus_dandelion_jam", "Dandelion Jam"),
            ("se_startingeitrbonus_dandelion_jam_tooltip", "Eitr regeneration increased by 1.5%."),
            ("se_startingeitrbonus_thistle_tea", "Thistle Tea"),
            ("se_startingeitrbonus_thistle_tea_tooltip", "Eitr regeneration increased by 2%."),
            ("se_startingeitrbonus_sweet_thistle_pie", "Sweet Thistle Pie"),
            ("se_startingeitrbonus_sweet_thistle_pie_tooltip", "Eitr regeneration increased by 2.5%.")
        };

        try
        {
            foreach (var translation in translations)
            {
                addWord.Invoke(localization, new object[] { translation.key, translation.value });
            }
        }
        catch (Exception exception)
        {
            StartingEitrBonusPlugin.PluginLogger.LogWarning($"Valheim localization could not be updated; using English item names. {exception}");
            return false;
        }

        return true;
    }

    private static string Localized(bool hasLocalization, string key, string fallback)
    {
        return hasLocalization ? $"${key}" : fallback;
    }
}
