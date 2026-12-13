using System;
using RainMeadow;

namespace BeyondTheWest.MeadowCompat.Data;
public class BTWArenaLobbyRessourceData : OnlineResource.ResourceData
{
    public BTWArenaLobbyRessourceData() { }

    public override ResourceDataState MakeState(OnlineResource resource)
    {
        return new BTWArenaState(BTWMeadowArenaSettings.GetSettings(), resource);
    }

    internal class BTWArenaState : ResourceDataState
    {
        // Trailseeker
        [OnlineField(group = "BTWArena")]
        public bool TS_EveryoneCanPoleTech;

        // Core
        [OnlineField(group = "BTWArena")]
        public bool CO_Shockwave;
        [OnlineField(group = "BTWArena")]
        public bool CO_CellCollsion;

        // Spark
        [OnlineField(group = "BTWArena")]
        public bool SP_DoDischargeDamage;
        [OnlineField(group = "BTWArena")]
        public bool SP_RiskyOvercharge;
        [OnlineField(group = "BTWArena")]
        public bool SP_DeadlyOvercharge;

        // ArenaItems
        [OnlineField(group = "BTWArena")]
        public bool AT_NewItemSpawningSystem;
        [OnlineField(group = "BTWArena")]
        public int AT_ItemSpawnMultiplierCent;
        [OnlineField(group = "BTWArena")]
        public int AT_ItemSpawnMultiplierPerPlayersCent;
        [OnlineField(group = "BTWArena")]
        public bool AT_ItemSpawnDiversity;
        [OnlineField(group = "BTWArena")]
        public bool AT_ItemSpawnRandom;
        [OnlineField(group = "BTWArena")]
        public bool AT_ItemRespawn;
        [OnlineField(group = "BTWArena")]
        public int AT_ItemRespawnTimer;
        [OnlineField(group = "BTWArena")]
        public bool AT_ItemCheckSpearCount;
        [OnlineField(group = "BTWArena")]
        public bool AT_ItemCheckThrowableCount;
        [OnlineField(group = "BTWArena")]
        public bool AT_ItemCheckMiscellaneousCount;
        [OnlineField(group = "BTWArena")]
        public bool AT_ItemNoSpear;
        
        // ArenaBonus
        [OnlineField(group = "BTWArena")]
        public bool AB_InstantDeath;
        [OnlineField(group = "BTWArena")]
        public bool AB_ExtraItemUses;
        
        

        public BTWArenaState() { }
        public BTWArenaState(BTWMeadowArenaSettings? arenaSettings, OnlineResource onlineResource)
        {
            if (arenaSettings == null) { return; }
            this.TS_EveryoneCanPoleTech = arenaSettings.Trailseeker_EveryoneCanPoleTech;

            this.CO_Shockwave = arenaSettings.Core_Shockwave;
            this.CO_CellCollsion = arenaSettings.Core_CellCollsion;

            this.SP_DoDischargeDamage = arenaSettings.Spark_DoDischargeDamage;
            this.SP_RiskyOvercharge = arenaSettings.Spark_RiskyOvercharge;
            this.SP_DeadlyOvercharge = arenaSettings.Spark_DeadlyOvercharge;

            this.AT_ItemSpawnDiversity = arenaSettings.ArenaItems_ItemSpawnDiversity;
            this.AT_ItemSpawnMultiplierCent = arenaSettings.ArenaItems_ItemSpawnMultiplierCent;
            this.AT_ItemSpawnMultiplierPerPlayersCent = arenaSettings.ArenaItems_ItemSpawnMultiplierPerPlayersCent;
            this.AT_ItemSpawnRandom = arenaSettings.ArenaItems_ItemSpawnRandom;
            this.AT_NewItemSpawningSystem = arenaSettings.ArenaItems_NewItemSpawningSystem;
            this.AT_ItemRespawn = arenaSettings.ArenaItems_ItemRespawn;
            this.AT_ItemRespawnTimer = arenaSettings.ArenaItems_ItemRespawnTimer;
            this.AT_ItemCheckSpearCount = arenaSettings.ArenaItems_CheckSpearCount;
            this.AT_ItemCheckThrowableCount = arenaSettings.ArenaItems_CheckThrowableCount;
            this.AT_ItemCheckMiscellaneousCount = arenaSettings.ArenaItems_CheckMiscellaneousCount;
            this.AT_ItemNoSpear = arenaSettings.ArenaItems_NoSpear;

            this.AB_InstantDeath = arenaSettings.ArenaBonus_InstantDeath;
            this.AB_ExtraItemUses = arenaSettings.ArenaBonus_ExtraItemUses;
        }

        public override void ReadTo(OnlineResource.ResourceData data, OnlineResource resource)
        {
            if (BTWMeadowArenaSettings.TryGetSettings(out var arenaSettings))
            {
                arenaSettings.Trailseeker_EveryoneCanPoleTech = this.TS_EveryoneCanPoleTech;

                arenaSettings.Core_Shockwave = this.CO_Shockwave;
                arenaSettings.Core_CellCollsion = this.CO_CellCollsion;

                arenaSettings.Spark_DoDischargeDamage = this.SP_DoDischargeDamage;
                arenaSettings.Spark_RiskyOvercharge = this.SP_RiskyOvercharge;
                arenaSettings.Spark_DeadlyOvercharge = this.SP_DeadlyOvercharge;

                arenaSettings.ArenaItems_ItemSpawnDiversity = this.AT_ItemSpawnDiversity;
                arenaSettings.ArenaItems_ItemSpawnMultiplierCent = this.AT_ItemSpawnMultiplierCent;
                arenaSettings.ArenaItems_ItemSpawnMultiplierPerPlayersCent = this.AT_ItemSpawnMultiplierPerPlayersCent;
                arenaSettings.ArenaItems_ItemSpawnRandom = this.AT_ItemSpawnRandom;
                arenaSettings.ArenaItems_NewItemSpawningSystem = this.AT_NewItemSpawningSystem;
                arenaSettings.ArenaItems_ItemRespawn = this.AT_ItemRespawn;
                arenaSettings.ArenaItems_ItemRespawnTimer = this.AT_ItemRespawnTimer;
                arenaSettings.ArenaItems_CheckSpearCount = this.AT_ItemCheckSpearCount;
                arenaSettings.ArenaItems_CheckThrowableCount = this.AT_ItemCheckThrowableCount;
                arenaSettings.ArenaItems_CheckMiscellaneousCount = this.AT_ItemCheckMiscellaneousCount;
                arenaSettings.ArenaItems_NoSpear = this.AT_ItemNoSpear;

                arenaSettings.ArenaBonus_InstantDeath = this.AB_InstantDeath;
                arenaSettings.ArenaBonus_ExtraItemUses = this.AB_ExtraItemUses;
            }
        }

        public override Type GetDataType() => typeof(BTWArenaLobbyRessourceData);
    }
}