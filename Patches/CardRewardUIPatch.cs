using System;
using System.Collections.Generic;
using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Nodes.Screens.CardSelection;
using MegaCrit.Sts2.Core.Rewards;

namespace CardRefreshMod.Patches;

/// <summary>
/// 在卡牌奖励界面添加"刷新卡牌"按钮（每场战斗3次）
/// </summary>
[HarmonyPatch(typeof(NCardRewardSelectionScreen), "_Ready")]
public static class CardRewardUIPatch
{
    private const int MaxRefreshes = 3;

    private static readonly HashSet<ulong> AddedScreens = new();
    private static readonly Dictionary<ulong, RefreshState> _states = new();
    private static readonly Dictionary<ulong, CardReward> _screenToReward = new();

    [HarmonyPostfix]
    public static void Postfix(NCardRewardSelectionScreen __instance)
    {
        try
        {
            AddRefreshButton(__instance);
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[卡牌刷新] 添加UI失败: {ex.Message}");
        }
    }

    private static void AddRefreshButton(NCardRewardSelectionScreen screen)
    {
        var id = screen.GetInstanceId();
        if (!AddedScreens.Add(id)) return;

        var btn = new Button
        {
            Name = "RefreshButton",
            Text = $"刷新卡牌 ({MaxRefreshes}/{MaxRefreshes})",
            Flat = true
        };

        var empty = new StyleBoxEmpty();
        btn.AddThemeStyleboxOverride("normal", empty);
        btn.AddThemeStyleboxOverride("hover", empty);
        btn.AddThemeStyleboxOverride("pressed", empty);
        btn.AddThemeStyleboxOverride("focus", empty);
        btn.AddThemeStyleboxOverride("disabled", empty);

        var gray = new Color(0.6f, 0.6f, 0.6f);
        var white = new Color(0.9f, 0.9f, 0.9f);
        btn.AddThemeColorOverride("font_color", gray);
        btn.AddThemeColorOverride("font_hover_color", white);
        btn.AddThemeColorOverride("font_pressed_color", white);
        btn.AddThemeColorOverride("font_focus_color", gray);
        btn.AddThemeFontSizeOverride("font_size", 20);

        btn.Pressed += () => OnButtonClick(screen, btn);

        screen.AddChild(btn);

        const float btnW = 220f, btnH = 50f;
        var size = screen.Size;
        btn.SetSize(new Vector2(btnW, btnH));
        btn.SetPosition(new Vector2((size.X - btnW) / 2f, size.Y - 260f));
    }

    private static void OnButtonClick(NCardRewardSelectionScreen screen, Button btn)
    {
        var id = screen.GetInstanceId();
        if (!_states.TryGetValue(id, out var state))
        {
            state = new RefreshState();
            _states[id] = state;
        }

        if (state.Remaining <= 0) return;
        if (!_screenToReward.TryGetValue(id, out var reward) || reward == null)
        {
            GD.PrintErr("[卡牌刷新] 找不到对应的 CardReward");
            return;
        }

        state.Remaining--;

        // 调游戏原生的 Populate 流程：先清空 _cards，再调 Populate
        // Populate 内部会：CreateForReward 生成卡 + extraOptions + _currentlyShownScreen.RefreshOptions
        try
        {
            var cardsField = typeof(CardReward).GetField("_cards",
                BindingFlags.NonPublic | BindingFlags.Instance);
            if (cardsField?.GetValue(reward) is IList<CardCreationResult> cards)
            {
                cards.Clear();
            }
            reward.Populate();
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[卡牌刷新] 刷新失败: {ex.InnerException?.Message ?? ex.Message}");
            return;
        }

        btn.Text = state.Remaining > 0
            ? $"刷新卡牌 ({state.Remaining}/{MaxRefreshes})"
            : "刷新次数已用完";
        if (state.Remaining <= 0) btn.Disabled = true;
    }

    public static void RegisterReward(ulong screenId, CardReward reward)
    {
        _screenToReward[screenId] = reward;
    }

    private class RefreshState
    {
        public int Remaining = MaxRefreshes;
    }
}

/// <summary>
/// Patch CardReward.OnSelect：进入时记录 reward 和 _currentlyShownScreen 的对应关系
/// OnSelect 内部已经同步执行了 _currentlyShownScreen = ShowScreen(...)，所以 postfix 时它已有值
/// </summary>
[HarmonyPatch(typeof(CardReward), "OnSelect")]
public static class CardRewardOnSelectPatch
{
    private static readonly FieldInfo ScreenField = typeof(CardReward).GetField("_currentlyShownScreen",
        BindingFlags.NonPublic | BindingFlags.Instance);

    [HarmonyPostfix]
    public static void Postfix(CardReward __instance)
    {
        if (ScreenField?.GetValue(__instance) is NCardRewardSelectionScreen screen)
        {
            CardRewardUIPatch.RegisterReward(screen.GetInstanceId(), __instance);
        }
    }
}
