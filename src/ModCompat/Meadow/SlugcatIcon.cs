using UnityEngine;
using System;
using RainMeadow;
using MonoMod.RuntimeDetour;
using Menu;
using RainMeadow.UI.Components;

namespace BeyondTheWest.MeadowCompat;

internal static class BTWMeadowSlugcatIcons
{
    internal static void Init()
    {
        Futile.atlasManager.ActuallyLoadAtlasOrImage("trailseeker_head", "icons/trailseeker_head", "");
        Futile.atlasManager.ActuallyLoadAtlasOrImage("spark_head", "icons/spark_head", "");
        Futile.atlasManager.ActuallyLoadAtlasOrImage("core_cell", "icons/core_cell", "");
        Futile.atlasManager.ActuallyLoadAtlasOrImage("core_dead_cell", "icons/core_dead_cell", "");

        SlugIcon.SlugcatNameToSpriteNames[TrailseekerFunc.TrailseekerID] = ["trailseeker_head", "basic_face"];
        SlugIcon.SlugcatNameToDefaultColors[TrailseekerFunc.TrailseekerID] = ["CC7B52", "101010"];

        SlugIcon.SlugcatNameToSpriteNames[CoreFunc.CoreID] = ["gourmand_head", "basic_face", "core_cell"];
        SlugIcon.SlugcatNameToDeathSpriteNames[CoreFunc.CoreID] = ["dead_face", "core_dead_cell"];
        SlugIcon.SlugcatNameToDefaultColors[CoreFunc.CoreID] = ["999999", "FFFFFF"];

        SlugIcon.SlugcatNameToSpriteNames[SparkFunc.SparkID] = ["spark_head", "basic_face"];
        SlugIcon.SlugcatNameToDefaultColors[SparkFunc.SparkID] = ["A6C4FF", "FFFFFF"];
    }
}