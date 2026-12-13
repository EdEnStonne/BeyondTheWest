using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using BepInEx;
using BepInEx.Logging;
using BeyondTheWest.ArenaAddition;
using BeyondTheWest.Items;
using UnityEngine;

namespace BeyondTheWest 
{
    [BepInPlugin(MOD_ID, "Beyond The West", MOD_VERSION)]
    [BepInDependency("slime-cubed.slugbase")]
    [BepInDependency("henpemaz.rainmeadow", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("pushtomeow", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("dressmyslugcat", BepInDependency.DependencyFlags.SoftDependency)]
    [BepInDependency("SimplifiedMoveset", BepInDependency.DependencyFlags.SoftDependency)]
    class BTWPlugin : BaseUnityPlugin
    {
        public const string MOD_ID = "edenstonne.beyondthewest";
        public const string MOD_VERSION = "1.4.12";
        private static bool isInit = false;
        private static bool ressourceInit = false;
        public static bool ressourceFullyEnded = false;
        private static bool compatInit = false;
        public static bool compatFullyEnded = false;
        private static bool hooksInit = false;
        public static bool hooksFullyEnded = false;
        public static bool debug = true;
        public static ManualLogSource logger = null!; // Logger from glebi574
        public static bool meadowEnabled = false;
        public static bool oldInputConfigEnabled = false;
        public static bool inputConfigEnabled = false;
        public static bool pushToMeowEnabled = false;
        public static bool simplifiedMovesetEnabled = false;
        public static bool DMSEnabled = false;

        public static string GetTimeString() => DateTime.Now.Hour.ToString() +":"+ DateTime.Now.Minute.ToString() +":"+ DateTime.Now.Second.ToString() +"."+ DateTime.Now.Millisecond.ToString();
        private static string TrimPath(string callerPath) { return (callerPath = callerPath.Substring(Mathf.Max(callerPath.LastIndexOf(Path.DirectorySeparatorChar), callerPath.LastIndexOf(Path.AltDirectorySeparatorChar)) + 1)).Substring(0, callerPath.LastIndexOf('.')); }

        public static void Log(object data, [CallerMemberName] string callerName = "", [CallerFilePath] string callerPath = "", [CallerLineNumber] int callerLine = 0)
        {
            if (logger != null && debug)
            {
                logger.LogDebug($"[{GetTimeString()}|{TrimPath(callerPath)}.{callerName}.{callerLine}] : "+ data);
            }
        }
        public static void LogError(object data, [CallerMemberName] string callerName = "", [CallerFilePath] string callerPath = "", [CallerLineNumber] int callerLine = 0)
        {
            if (logger != null)
            {
                logger.LogError($"[{GetTimeString()}|{TrimPath(callerPath)}.{callerName}.{callerLine}] : "+ data);;
            }
        }
        public static void LogAllRegisteredImage()
        {
            Log("Logging all registered images :");
            foreach (KeyValuePair<string, FAtlasElement> keyValuePair in Futile.atlasManager._allElementsByName)
            {
                FAtlasElement value = keyValuePair.Value;
                Log($"    >{value.name}");
            }
        }
        public static string[] GetVersionArray()
        {
            return MOD_VERSION.Split(new char[]{'.'}, 3);
        }
        public static int[] GetVersionIntArray()
        {
            int[] version = new int[3];
            string[] strVersion = GetVersionArray();
            for (int i = 0; i < 3; i++)
            {
                version[i] = int.Parse(strVersion[i]);
            }
            return version;
        }
        
        public void OnEnable()
        {
            Logger.LogInfo("BTW Enabled function ran.");
            if (isInit) { return; }
            isInit = true;
            Logger.LogInfo("BTW initializing...");

            logger = Logger;
            On.RainWorld.OnModsInit += LoadResources;
            On.RainWorld.OnModsInit += ApplyHooks;

            On.RainWorld.OnModsInit += RemixMenuInit;
            On.RainWorld.PostModsInit += PostModsLoad;
        }

        // Load the remix menu
        private static void RemixMenuInit(On.RainWorld.orig_OnModsInit orig, RainWorld self)
        {
            orig(self);
            MachineConnector.SetRegisteredOI(MOD_ID, BTWRemix.instance);
        }

        // Load main hooks, when this mod is initialized
        public static void ApplyHooks(On.RainWorld.orig_OnModsInit orig, RainWorld self)
        {
            orig(self);
            logger!.LogInfo("ApplyHooks starts !");
            if (hooksInit) { Log("ApplyHooks already done !"); return;}

            try
            {
                hooksInit = true;

                BTWMenu.ApplyHooks();

                BTWExtensionsHook.ApplyHooks();
                NewObjectsHooks.ApplyHooks();
                BTWSkins.ApplyHooks();

                CoreFunc.ApplyHooks();
                SparkFunc.ApplyHooks();
                TrailseekerFunc.ApplyHooks();

                WIPSlugLock.ApplyHooks();
                BTWCreatureDataHooks.ApplyHooks();
                BTWPlayerDataHooks.ApplyHooks();

                ArenaHookHelper.ApplyHooks();
                
                hooksFullyEnded = true;
            }
            catch (Exception e)
            {
                logger.LogError("Error while starting BTW hooks !\n"+e);
            }

            logger.LogInfo("Hooks initialized !");
        }
        
        // Load any resources, such as sprites or sounds (BEFORE the function)
        private void LoadResources(On.RainWorld.orig_OnModsInit orig, RainWorld self)
        {
            orig(self);
            Log("LoadResources starts !");
            if (ressourceInit) { Log("LoadResources already done !"); return;}

            try
            {
                ressourceInit = true;

                BTWMenu.LoadResources();
                BTWSkins.LoadSkins();
                NewObjectsHooks.LoadIcons();
                // ArenaShieldHooks.LoadResources(self);
                // ArenaLivesHooks.LoadResources(self);

                ressourceFullyEnded = true;
            }
            catch (Exception e)
            {
                Logger.LogError(e);
            } 

            Log("LoadResources initialized !");
        }
        
        
        // Post load for any compat with other mods
        public static void CheckMods()
        {
            Log("Checking Mods starts !");

            foreach (ModManager.Mod mod in ModManager.ActiveMods.FindAll(x => x.enabled))
            {
                if (mod.id == "henpemaz_rainmeadow")
                {
                    Log("Found meadow !");
                    meadowEnabled = true;
                }
                else if (mod.id == "improved-input-config")
                {
                    if (mod.name == "Improved Input Config")
                    {
                        Log("Found old improved input config !");
                        oldInputConfigEnabled = true;
                    }
                    else
                    {
                        Log("Found forked improved input config !");
                        inputConfigEnabled = true;
                    }
                }
                else if (mod.id == "pushtomeow")
                {
                    Log("Found push to meow !");
                    pushToMeowEnabled = true;
                }
                else if (mod.id == "SimplifiedMoveset")
                {
                    Log("Found simplified moveset !");
                    simplifiedMovesetEnabled = true;
                }
                else if (mod.id == "dressmyslugcat")
                {
                    Log("Found DMS !");
                    DMSEnabled = true;
                }
            }

            Log("Checking Mods initialized !");
        }
        public static void ApplySoftDependiesHooks()
        {
            logger!.LogInfo("Soft Hooks start !");
            if (meadowEnabled)
            {
                ApplyMeadowHooks();
            }
            if (ModManager.MSC)
            {
                ApplyMSCHooks();
            }
            if (ModManager.Watcher)
            {
                ApplyWatcherHooks();
            }
            if (pushToMeowEnabled)
            {
                ApplyPushToMeowHooks();
            }
            if (simplifiedMovesetEnabled)
            {
                ApplySimplifiedMovesetHooks();
            }
            if (DMSEnabled)
            {
                ApplyDMSHooks();
            }
            logger.LogInfo("Soft Hooks initialized !");
        }
        public static void ApplyMeadowHooks()
        {
            Log("Meadow Hooks start !");
            MeadowCompat.MeadowHookHelper.ApplyHooks();
            Log("Meadow Hooks initialized !");
        }
        public static void ApplyMSCHooks()
        {
            Log("MSC Hooks start !");
            MSCCompat.CraftHooks.ApplyHooks();
            MSCCompat.SpawnMSCPool.ApplyHooks();
            Log("MSC Hooks initialized !");
        }
        public static void ApplyWatcherHooks()
        {
            Log("Watcher Hooks start !");
            WatcherCompat.SpawnWatcherPool.ApplyHooks();
            Log("Watcher Hooks initialized !");
        }  
        public static void ApplyPushToMeowHooks()
        {
            Log("PushToMeow Hooks start !");
            PushToMeowCompat.BTWMeow.ApplyHooks();
            Log("PushToMeow Hooks initialized !");
        } 
        public static void ApplySimplifiedMovesetHooks()
        {
            Log("SimplifiedMoveset Hooks start !");
            SimplifiedMovesetCompat.BTWSimplifiedMoveset.ApplyHooks();
            Log("SimplifiedMoveset Hooks initialized !");
        }  
        public static void ApplyDMSHooks()
        {
            Log("DMS Hooks start !");
            DressMySlugcatCompat.BTWDMSDressing.ApplyHooks();
            Log("DMS Hooks initialized !");
        }  

        private void PostModsLoad(On.RainWorld.orig_PostModsInit orig, RainWorld self)
        {
            orig(self);
            logger!.LogInfo("Post Mods Load starts");

            if (compatInit) { Log("Post Mods already done !"); return;}

            try
            {
                compatInit = true;

                CheckMods();
                ApplySoftDependiesHooks();
                ArenaAddition.ArenaHookHelper.ApplyPostHooks();

                compatFullyEnded = true;
            }
            catch (Exception e)
            {
                Logger.LogError(e);
            } 
            
            logger.LogInfo("Post Mods Load initialized");
        }
    }
}