using System.Linq;
using BeyondTheWest;
using BeyondTheWest.MeadowCompat;
using Menu;
using static RainMeadow.UI.Components.OnlineSlugcatAbilitiesInterface;

namespace RainMeadow.UI.Components;

public class BTWArenaSettingsPage(Menu.Menu menu, MenuObject owner) : OnlineSlugcatSettings<BTWArenaSettingsPage>(menu, owner, 2f)
{
    public const string ITEMSTAB = "Item Spawning", COUNTTAB = "Item Counting", EXTRATAB = "Extras";
    public override string Name => "BTW Settings";

    static BTWArenaSettingsPage()
    {
        AddSlugcatSettingsTab(new(ITEMSTAB, "Kill_Bat", new(1f, 0.95f, 0.45f)));
        AddSlugcatSettingsTab(new(COUNTTAB, "Symbol_Spear", new(0.45f, 0.1f, 0.45f)));
        AddSlugcatSettingsTab(new(EXTRATAB, "Symbol_PuffBall", new(0.35f, 0.75f, 1f)));

        AddSlugcatSettingsConfigurable(new(
            "New item spawning system",
            ITEMSTAB,
            BTWRemix.MeadowNewItemSpawningSystem,
            typeof(BTWMeadowArenaSettings),
            nameof(BTWMeadowArenaSettings.ArenaItems_NewItemSpawningSystem),
            BTWRemix.MeadowNewItemSpawningSystem.info.description)
        );
        AddSlugcatSettingsConfigurable(new(
            "Item Diversity",
            ITEMSTAB,
            BTWRemix.MeadowItemSpawnDiversity,
            typeof(BTWMeadowArenaSettings),
            nameof(BTWMeadowArenaSettings.ArenaItems_ItemSpawnDiversity),
            BTWRemix.MeadowItemSpawnDiversity.info.description)
        );
        AddSlugcatSettingsConfigurable(new(
            "Random Items",
            ITEMSTAB,
            BTWRemix.MeadowItemSpawnRandom,
            typeof(BTWMeadowArenaSettings),
            nameof(BTWMeadowArenaSettings.ArenaItems_ItemSpawnRandom),
            BTWRemix.MeadowItemSpawnRandom.info.description)
        );
        AddSlugcatSettingsConfigurable(new(
            "Item Spawn multiplicator %",
            ITEMSTAB,
            BTWRemix.MeadowItemSpawnMultiplierCent,
            typeof(BTWMeadowArenaSettings),
            nameof(BTWMeadowArenaSettings.ArenaItems_ItemSpawnMultiplierCent),
            BTWRemix.ItemSpawnMultiplier.info.description)
        );
        AddSlugcatSettingsConfigurable(new(
            "Added multiplicator per player %",
            ITEMSTAB,
            BTWRemix.MeadowItemSpawnMultiplierPerPlayersCent,
            typeof(BTWMeadowArenaSettings),
            nameof(BTWMeadowArenaSettings.ArenaItems_ItemSpawnMultiplierPerPlayersCent),
            BTWRemix.ItemSpawnMultiplierPerPlayers.info.description)
        );

        AddSlugcatSettingsConfigurable(new(
            "Items Respawn",
            COUNTTAB,
            BTWRemix.MeadowItemRespawn,
            typeof(BTWMeadowArenaSettings),
            nameof(BTWMeadowArenaSettings.ArenaItems_ItemRespawn),
            BTWRemix.MeadowItemRespawn.info.description)
        );
        AddSlugcatSettingsConfigurable(new(
            "Respawn Timer",
            COUNTTAB,
            BTWRemix.MeadowItemRespawnTimer,
            typeof(BTWMeadowArenaSettings),
            nameof(BTWMeadowArenaSettings.ArenaItems_ItemRespawnTimer),
            BTWRemix.MeadowItemRespawnTimer.info.description)
        );
        AddSlugcatSettingsConfigurable(new(
            "Check Spear Count",
            COUNTTAB,
            BTWRemix.MeadowItemCheckSpearCount,
            typeof(BTWMeadowArenaSettings),
            nameof(BTWMeadowArenaSettings.ArenaItems_CheckSpearCount),
            BTWRemix.MeadowItemCheckSpearCount.info.description)
        );
        AddSlugcatSettingsConfigurable(new(
            "Check Throwable Count",
            COUNTTAB,
            BTWRemix.MeadowItemCheckThrowableCount,
            typeof(BTWMeadowArenaSettings),
            nameof(BTWMeadowArenaSettings.ArenaItems_CheckThrowableCount),
            BTWRemix.MeadowItemCheckThrowableCount.info.description)
        );
        AddSlugcatSettingsConfigurable(new(
            "Check Miscellaneous Count",
            COUNTTAB,
            BTWRemix.MeadowItemCheckMiscellaneousCount,
            typeof(BTWMeadowArenaSettings),
            nameof(BTWMeadowArenaSettings.ArenaItems_CheckMiscellaneousCount),
            BTWRemix.MeadowItemCheckMiscellaneousCount.info.description)
        );

        AddSlugcatSettingsConfigurable(new(
            "No Spears",
            EXTRATAB,
            BTWRemix.MeadowItemNoSpear,
            typeof(BTWMeadowArenaSettings),
            nameof(BTWMeadowArenaSettings.ArenaItems_NoSpear),
            BTWRemix.ArenaNoSpears.info.description)
        );
        AddSlugcatSettingsConfigurable(new(
            "Instant Death",
            EXTRATAB,
            BTWRemix.MeadowArenaInstantDeath,
            typeof(BTWMeadowArenaSettings),
            nameof(BTWMeadowArenaSettings.ArenaBonus_InstantDeath),
            BTWRemix.MeadowArenaInstantDeath.info.description)
        );
        AddSlugcatSettingsConfigurable(new(
            "Extra Item Uses",
            EXTRATAB,
            BTWRemix.MeadowArenaExtraItemUses,
            typeof(BTWMeadowArenaSettings),
            nameof(BTWMeadowArenaSettings.ArenaBonus_ExtraItemUses),
            BTWRemix.MeadowArenaExtraItemUses.info.description)
        );
        AddSlugcatSettingsConfigurable(new(
            "Dark Flash",
            EXTRATAB,
            BTWRemix.MeadowArenaDarkFlash,
            typeof(BTWMeadowArenaSettings),
            nameof(BTWMeadowArenaSettings.ArenaBonus_DarkFlash),
            BTWRemix.MeadowArenaDarkFlash.info.description,
            true)
        );
    }
    
    public override void SelectAndCreateBackButtons(SettingsPage? previousSettingPage, bool forceSelectedObject)
    {
        AddResetButton();

        BindSettingsButtons(IsActuallyHidden);

        if (forceSelectedObject)
            menu.selectedObject = elements.FirstOrDefault()?.selectable ?? backButton;
    }
}
