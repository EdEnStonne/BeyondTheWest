using BeyondTheWest;
using BeyondTheWest.MeadowCompat;
using Menu;

namespace RainMeadow.UI.Components;

public class BTWEssentialSettingsPage(Menu.Menu menu, MenuObject owner) : OnlineSlugcatSettings<BTWEssentialSettingsPage>(menu, owner, 2f)
{
    public override string Name => "BTW Arena Settings";

    static BTWEssentialSettingsPage()
    {
        AddSlugcatSettingsTab(new(TrailseekerFunc.TrailseekerName));
        AddSlugcatSettingsTab(new(CoreFunc.CoreName));
        AddSlugcatSettingsTab(new(SparkFunc.SparkName));

        AddSlugcatSettingsConfigurable(new(
            "New Pole Tech to Everyone",
            TrailseekerFunc.TrailseekerName,
            BTWRemix.MeadowEveryoneCanPoleTech,
            typeof(BTWMeadowArenaSettings),
            nameof(BTWMeadowArenaSettings.Trailseeker_EveryoneCanPoleTech),
            BTWRemix.MeadowEveryoneCanPoleTech.info.description)
        );

        AddSlugcatSettingsConfigurable(new(
            "Disable Shockwave",
            CoreFunc.CoreName,
            BTWRemix.MeadowCoreShockwave,
            typeof(BTWMeadowArenaSettings),
            nameof(BTWMeadowArenaSettings.Core_Shockwave),
            BTWRemix.MeadowCoreShockwave.info.description)
        );
        AddSlugcatSettingsConfigurable(new(
            "Cell Weapon Deflect",
            CoreFunc.CoreName,
            BTWRemix.MeadowCoreCellCollsion,
            typeof(BTWMeadowArenaSettings),
            nameof(BTWMeadowArenaSettings.Core_CellCollsion),
            BTWRemix.MeadowCoreCellCollsion.info.description)
        );

        AddSlugcatSettingsConfigurable(new(
            "Discharge Damage Players",
            SparkFunc.SparkName,
            BTWRemix.MeadowSparkDoDischargeDamage,
            typeof(BTWMeadowArenaSettings),
            nameof(BTWMeadowArenaSettings.Spark_DoDischargeDamage),
            BTWRemix.MeadowSparkDoDischargeDamage.info.description)
        );
        AddSlugcatSettingsConfigurable(new(
            "Risky Overcharge",
            SparkFunc.SparkName,
            BTWRemix.MeadowSparkRiskyOvercharge,
            typeof(BTWMeadowArenaSettings),
            nameof(BTWMeadowArenaSettings.Spark_RiskyOvercharge),
            BTWRemix.MeadowSparkRiskyOvercharge.info.description)
        );
        AddSlugcatSettingsConfigurable(new(
            "Overcharge Death",
            SparkFunc.SparkName,
            BTWRemix.MeadowSparkDeadlyOvercharge,
            typeof(BTWMeadowArenaSettings),
            nameof(BTWMeadowArenaSettings.Spark_DeadlyOvercharge),
            BTWRemix.SparkDeadlyOvercharge.info.description)
        );
    }
}
