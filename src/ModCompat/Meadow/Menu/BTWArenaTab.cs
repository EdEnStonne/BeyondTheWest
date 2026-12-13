using UnityEngine;
using System;
using RainMeadow;
using BeyondTheWest;

using Menu;
using Menu.Remix;
using Menu.Remix.MixedUI;
using RainMeadow.UI.Components;


namespace BeyondTheWest.MeadowCompat.BTWMenu;
public class BTWArenaTab : RectangularMenuObject
{
    public MenuTabWrapper tabWrapper;
    public BTWArenaSettingsPage btwArenaSettings;
    public EventfulScrollButton? prevButton, nextButton;
    public ArenaOnlineGameMode arena => (ArenaOnlineGameMode)OnlineManager.lobby.gameMode;

    public bool AllSettingsDisabled =>
        arena.initiateLobbyCountdown && arena.arenaClientSettings.ready;
    public bool OwnerSettingsDisabled =>
        !(OnlineManager.lobby?.isOwner == true) || AllSettingsDisabled;


    public BTWArenaTab(
        Menu.Menu menu,
        MenuObject owner,
        Vector2 pos,
        Vector2 size
    ) : base(menu, owner, pos, size)
    {
        tabWrapper = new(menu, this);

        btwArenaSettings = new BTWArenaSettingsPage(menu, this);

        this.SafeAddSubobjects(tabWrapper, btwArenaSettings);

        btwArenaSettings.SelectAndCreateBackButtons(null, false);
    }
    public void PopulatePage(int offset)
    {
        ClearInterface();
        tabWrapper._tab.myContainer.MoveToFront();
    }

    public void ClearInterface() { }

    public void UnloadAnyConfig(params UIelement[]? elements)
    {
        if (elements == null)
            return;
        foreach (UIelement element in elements)
        {
            if (tabWrapper.wrappers.ContainsKey(element))
            {
                tabWrapper.ClearMenuObject(tabWrapper.wrappers[element]);
                tabWrapper.wrappers.Remove(element);
            }
            element.Unload();
        }
    }

    public void OnShutdown()
    {
        if (!(OnlineManager.lobby?.isOwner == true))
            return;
        btwArenaSettings.SaveInterfaceOptions();
        BTWRemix.instance.config.Save();
    }

    public void DeletePageButtons()
    {
        this.ClearMenuObject(ref prevButton);
        this.ClearMenuObject(ref nextButton);
    }
}