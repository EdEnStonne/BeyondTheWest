using System;
using RainMeadow;
using System.Linq;
using BeyondTheWest.ArenaAddition;
using System.Collections.Generic;
using ObjectType = AbstractPhysicalObject.AbstractObjectType;
using Unity;
using RWCustom;
using BeyondTheWest.Items;
using BeyondTheWest.MeadowCompat.Data;

namespace BeyondTheWest.MeadowCompat;

public static class MeadowFunc
{
    // Meadow Check
    public static bool IsMeadowLobby()
    {
        return OnlineManager.lobby is not null;
    }
    public static bool IsMeadowHost()
    {
        return !IsMeadowLobby() || (IsMeadowArena(out var arenaOnline) ? 
            arenaOnline.currentLobbyOwner == OnlineManager.mePlayer : OnlineManager.lobby.isOwner);
    }
    public static bool IsMeadowArena()
    {
        return IsMeadowArena(out _);
    }
    public static bool IsMeadowArena(out ArenaOnlineGameMode arenaOnlineGameMode)
    {
        arenaOnlineGameMode = null!;
        return IsMeadowLobby() && RainMeadow.RainMeadow.isArenaMode(out arenaOnlineGameMode);
    }

    // Fake Player Check
    public static Player? GetPlayerFromOE(OnlineEntity playerOE)
    {
        var playerOpo = playerOE as OnlinePhysicalObject;
        // Plugin.Log(playerOpo);

        if (playerOpo?.apo?.realizedObject is not Player player)
        {
            // BTWPlugin.logger.LogError(playerOpo.apo.ToString() + " is not a player !!!");
            return null!;
        }
        return player;
    }
    public static StaticChargeManager? GetOnlinePlayerStaticChargeManager(OnlineEntity playerOE)
    {
        Player? player = GetPlayerFromOE(playerOE);
        if (player == null) {  return null; } //BTWPlugin.logger.LogError(playerOE.ToString() + " player is null !!!");

        
        if (!(StaticChargeManager.TryGetManager(player.abstractCreature, out var SCM) && SCM.init))
        {
            BTWPlugin.logger.LogError("No StaticChargeManager detected on " + player.ToString());
            return null;
        }

        return SCM;
    }
    public static AbstractEnergyCore? GetOnlinePlayerAbstractEnergyCore(OnlineEntity playerOE)
    {
        Player? player = GetPlayerFromOE(playerOE);
        if (player == null) { return null; } // BTWPlugin.logger.LogError(playerOE.ToString() + " player is null !!!");

        if (!AbstractEnergyCore.TryGetCore(player.abstractCreature, out var AEC))
        {
            BTWPlugin.logger.LogError("No AbstractEnergyCore detected on " + player.ToString());
            
            return null;
        }

        return AEC;
    }
    public static EnergyCore? GetOnlinePlayerEnergyCore(OnlineEntity playerOE)
    {
        AbstractEnergyCore? AEC = GetOnlinePlayerAbstractEnergyCore(playerOE);
        if (AEC == null) { return null; }

        if (AEC.realizedObject == null || AEC.realizedObject is not EnergyCore core)
        {
            BTWPlugin.logger.LogError("No EnergyCore detected on " + playerOE.ToString());
            return null;
        }
        return core;
    }
    public static bool IsPlayerAlive(AbstractCreature abstractPlayer)
    {
        if (abstractPlayer?.realizedCreature?.State != null)
        {
            return abstractPlayer.realizedCreature.State.alive;
        }
        else if (abstractPlayer?.state != null)
        {
            return abstractPlayer.state.alive;
        }
        return false;
    }
    public static AbstractCreature? GetPlayerFromOwnerInArena(OnlinePlayer onlinePlayer)
    {
        if (IsMeadowArena(out var arenaOnline))
        {
            Room? room = (Custom.rainWorld.processManager.currentMainLoop as RainWorldGame)?.GetArenaGameSession?.room;
            if (room != null)
            {
                List<AbstractCreature> players = room.abstractRoom.creatures.FindAll(
                    x => x.creatureTemplate.TopAncestor().type == CreatureTemplate.Type.Slugcat
                        && !(ModManager.MSC && x.creatureTemplate.TopAncestor().type == MoreSlugcats.MoreSlugcatsEnums.CreatureTemplateType.SlugNPC));
                
                for (int i = 0; i < players.Count; i++)
                {
                    if (players[i].GetOnlineCreature() is OnlineCreature onlineCreature
                        && onlineCreature.owner == onlinePlayer)
                    {
                        return players[i];
                    }
                }
            }
        }
        return null;
    }
    public static bool HasOwner(AbstractCreature abstractCreature)
    {
        return abstractCreature?.GetOnlineCreature()?.owner is not null;
    }
    public static bool IsOwnerInSession(AbstractCreature abstractCreature)
    {
        if (abstractCreature.GetOnlineCreature() is OnlineCreature onlineCreature
            && onlineCreature.owner is OnlinePlayer onlinePlayer)
        {
            return IsOwnerInSession(onlinePlayer);
        }
        return false;
    }
    public static bool IsOwnerInSession(OnlinePlayer onlinePlayer)
    {
        if (onlinePlayer is not null)
        {
            int index = OnlineManager.lobby.playerAvatars.FindIndex(x => x.Key == onlinePlayer);
            if (index >= 0 && OnlineManager.lobby.playerAvatars[index].Value.type != (byte)OnlineEntity.EntityId.IdType.none)
            {
                return true;
            }
        }
        return false;
    }
    
    
    // Creature Check
    public static bool IsMine(AbstractPhysicalObject abstractPhysicalObject) // From PearlCat, works better than mine
    {
        return !IsMeadowLobby() || abstractPhysicalObject.IsLocal();
    }
    public static bool IsMine(VoidSpark voidSpark)
    {
        return !IsMeadowLobby() 
            || voidSpark?.GetOnlineVoidSpark() is not OnlineVoidSpark onlineVoidSpark 
            || onlineVoidSpark.isMine;
    }
    public static bool IsCreatureFriendlies(Creature creature, Creature friend)
    {
        return creature.FriendlyFireSafetyCandidate(friend);
        // return GameplayExtensions.FriendlyFireSafetyCandidate(creature, friend);
    }

    // Arena
    public static bool IsMeadowArenaStillWaitingForPlayers()
    {
        return IsMeadowArena(out var arenaOnline)
            && arenaOnline.arenaPrepTimer is not null
            && arenaOnline.arenaPrepTimer.showMode == ArenaPrepTimer.TimerMode.Waiting;
    }
    public static bool ShouldHoldFireFromOnlineArenaTimer()
    {
        if (IsMeadowArena(out ArenaOnlineGameMode arenaOnlineGameMode))
        {
            return arenaOnlineGameMode.externalArenaGameMode.HoldFireWhileTimerIsActive(arenaOnlineGameMode);
        }
        return false;
    }
    public static int GetPlayersReadyForArena()
    {
        if (IsMeadowArena())
        {
            return ArenaHelpers.GetReadiedPlayerCount(OnlineManager.players);
        }
        return 0;
    }
    public static int GetPlayersInLobby()
    {
        if (IsMeadowLobby())
        {
            return OnlineManager.players.Count;
        }
        return 0;
    }
    public static bool ShouldGiveNewPoleTechToEveryone()
    {
        if (BTWMeadowArenaSettings.TryGetSettings(out var arenaSettings))
        {
            return arenaSettings.Trailseeker_EveryoneCanPoleTech;
        }
        return BTWRemix.EveryoneCanPoleTech.Value;
    }
    public static int ArenaCountdownTimerTotal()
    {
        if (IsMeadowArena(out var arenaOnline))
        {
            return arenaOnline.trackSetupTime * BTWFunc.FrameRate;
        }
        return RainMeadow.RainMeadow.rainMeadowOptions.ArenaCountDownTimer.Value * BTWFunc.FrameRate;
    }
    public static int ArenaCountdownTimerCurrent()
    {
        if (IsMeadowArena(out var arenaOnline))
        {
            return arenaOnline.setupTime * BTWFunc.FrameRate;
        }
        return RainMeadow.RainMeadow.rainMeadowOptions.ArenaCountDownTimer.Value * BTWFunc.FrameRate;
    }
    public static bool TryGetPlayerArenaOnlineNumber(Player player, out int number)
    {
        return TryGetPlayerArenaOnlineNumber(player?.abstractCreature, out number);
    }
    public static bool TryGetPlayerArenaOnlineNumber(AbstractCreature? abstractPlayer, out int number)
    {
        if (IsMeadowArena(out var arenaOnline) 
            && abstractPlayer?.GetOnlineCreature()?.owner is OnlinePlayer onlinePlayer)
        {
            number = ArenaHelpers.FindOnlinePlayerNumber(arenaOnline, onlinePlayer);
            return true;
        }
        number = -1;
        return false;
    }
    public static bool TryGetPlayerFromArenaOnlineNumber(int number, out AbstractCreature abstractPlayer)
    {
        if (IsMeadowArena(out var arenaOnline) 
            && ArenaHelpers.FindOnlinePlayerByFakePlayerNumber(arenaOnline, number) is OnlinePlayer onlinePlayer)
        {
            abstractPlayer = arenaOnline.ArenaSession?.Players.FirstOrDefault(abs => abs.GetOnlineCreature()?.owner == onlinePlayer)!;
            return abstractPlayer is not null;
        }
        abstractPlayer = null!;
        return false;
    }

    // Arena extension
    public static void ResetDeathMessage(AbstractCreature abstractPlayer)
    {
        if (abstractPlayer.world?.game != null 
            && abstractPlayer.GetOnlineObject() is OnlinePhysicalObject onlinePhysicalObject)
        {
            var onlineHuds = abstractPlayer.world.game.cameras[0].hud.parts.OfType<PlayerSpecificOnlineHud>();
            foreach (var onlineHud in onlineHuds)
            {
                onlineHud.killFeed.RemoveAll(x => x == onlinePhysicalObject.id);
            }
        }
    }
    public static void ResetSlugcatIcon(AbstractCreature abstractPlayer)
    {
        // Obsolete
        
        // if (abstractPlayer.world?.game != null)
        // {
        //     var onlineHuds = abstractPlayer.world.game.cameras[0].hud.parts.OfType<PlayerSpecificOnlineHud>();
        //     foreach (var onlineHud in onlineHuds)
        //     {
        //         if (onlineHud.abstractPlayer == abstractPlayer)
        //         {
        //             onlineHud.playerDisplay.playerIcon.SetElementByName(onlineHud.playerDisplay.iconString);
        //             return;
        //         }
        //     }
        // }
    }
    public static bool CheckIfShouldAddItemManagerOnline()
    {
        if (IsMeadowHost() && BTWMeadowArenaSettings.TryGetSettings(out var arenaSettings))
        {
            return arenaSettings.ArenaItems_NewItemSpawningSystem;
        }
        return false;
    }
    public static void SetArenaItemSpawnSettings(ref ArenaItemSpawn.ArenaItemSpawnSetting arenaItemSpawnSetting)
    {
        if (IsMeadowArena() && BTWMeadowArenaSettings.TryGetSettings(out var settings))
        {
            arenaItemSpawnSetting.newSystem = settings.ArenaItems_NewItemSpawningSystem;
            arenaItemSpawnSetting.multiplier = settings.ArenaItems_ItemSpawnMultiplierCent / 100f;
            arenaItemSpawnSetting.multiplierPerPlayer = settings.ArenaItems_ItemSpawnMultiplierPerPlayersCent / 100f;
            arenaItemSpawnSetting.doScalePerPlayer = true;
            arenaItemSpawnSetting.randomItem = settings.ArenaItems_ItemSpawnRandom;
            arenaItemSpawnSetting.diversity = settings.ArenaItems_ItemSpawnDiversity;
            arenaItemSpawnSetting.noSpears = settings.ArenaItems_NoSpear;
        }
    }
    // public static void ReviveOnlinePlayer(ArenaGameSession arenaGame, int exit = 0)
    // {
    //     if (!IsMeadowArena(out var arenaOnlineGameMode)) { BTWPlugin.logger.LogError($"uh the online arena is not here to revive on...?"); return; }
    //     BTWPlugin.Log($"Reviving in room [{arenaGame.room}], pipe <{exit}>, in meadow lobby !");

    //     arenaOnlineGameMode.externalArenaGameMode.Spa(arenaOnlineGameMode, arenaGame, arenaGame.room, [exit]);
    // }
    public static void RemoveRestrictedItemsInArenaFromPool(ref ObjectDataPool itemPool)
    {
        if (IsMeadowArena(out var arenaOnline))
        {
            itemPool.RemoveFromPool(x => ArenaOnlineGameMode.blockList.Contains(x.objectData.objectType));
            if (!arenaOnline.enableBombs)
            {
                itemPool.RemoveFromPool(x => 
                    x.objectData.objectType == ObjectType.FirecrackerPlant
                    || x.objectData.objectType == ObjectType.ScavengerBomb
                    || x.objectData.objectType == ObjectType.PuffBall
                    || x.objectData.objectType == ObjectType.FlareBomb
                    || x.objectData.objectType == AbstractTristor.TristorType
                    || x.objectData.objectType == AbstractVoidCrystal.VoidCrystalType);
                if (ModManager.MSC)
                {
                    itemPool.RemoveFromPool(x => 
                        x.objectData.objectType == DLCSharedEnums.AbstractObjectType.SingularityBomb
                        || x.objectData.objectType == MoreSlugcats.MoreSlugcatsEnums.AbstractObjectType.FireEgg);
                }
            }
            if (!arenaOnline.enableBees)
            {
                itemPool.RemoveFromPool(x => x.objectData.objectType == ObjectType.SporePlant);
            }
        }
    }
    // public static void HandleKarmaFlowerInArena(ArenaLives arenaLives)
    // {
    //     if (IsMeadowArena(out var arenaOnline) && arenaOnline.IsStockArenaMode(out var stockArenaMode))
    //     {
    //         if (stockArenaMode.karmaFlowerGiveLife)
    //         {
    //             arenaLives.lifesleft++;
    //             arenaLives.DisplayLives();
    //         }
    //         if (stockArenaMode.karmaFlowerGiveProtection && !arenaLives.reinforced)
    //         {
    //             arenaLives.reinforced = true;
    //             arenaLives.DisplayLives();
    //         }
    //     }
    //     else if (!arenaLives.reinforced)
    //     {
    //         arenaLives.reinforced = true;
    //         arenaLives.DisplayLives();
    //     }
    // }

    // Slug on back
    public static bool TryGetBottomPlayer(Player player, out Player bottom)
    {
        return RainMeadow.RainMeadow.GetBottomPlayer(player, null, out bottom);
    }
    public static bool HasSlugcatClassNameOnBack(Player player, string ClassName, out Player onback) // From Meadow
    {
        onback = null!;
        int i = 25;

        List<Player> checked_players = new() { null! };

        while (player != null && ((--i) >= 0)) // builtin hard limit to prevent infinite loops.
        {
            if (player.slugOnBack is null) break;
            player = player.slugOnBack.slugcat;
            if (checked_players.Contains(player)) break;
            checked_players.Add(player);

            if (player.SlugCatClass.ToString() == ClassName)
            {
                onback = player;
            }
        }

        return onback != null;
    }
    public static bool HasCoreOnBack(Player player, out Player onback)
    {
        return HasSlugcatClassNameOnBack(player, CoreFunc.CoreID, out onback);
    }
    public static bool HasSparkOnBack(Player player, out Player onback)
    {
        return HasSlugcatClassNameOnBack(player, SparkFunc.SparkID, out onback);
    }
}