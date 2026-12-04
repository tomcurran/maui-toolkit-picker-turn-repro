# SfPicker turn repro (iOS)

Repro for [syncfusion/maui-toolkit#445](https://github.com/syncfusion/maui-toolkit/issues/445). The fix is in [syncfusion/maui-toolkit#446](https://github.com/syncfusion/maui-toolkit/pull/446).

On iOS, after the device turns from landscape to portrait, `SfPicker` can keep laying its wheel out at the old landscape width. The wheel is then wider than the picker, so the numbers sit right of centre and part of the wheel is off screen. It stays like that until the picker's size changes again.

This is a `dotnet new maui` app (.NET 10, MAUI 10.0.130, Syncfusion.Maui.Toolkit 1.0.13) with three changes:

1. **`MainPage.xaml`:** a full-width `SfPicker` with a red line at its centre and a readout of the picker's width next to its wheel's width. The page hides the navigation bar, and its content ignores the safe area except at the top (`SafeAreaEdges="None,Container,None,None"`).
2. **`App.xaml.cs`:** the window's page is a `NavigationPage` holding the main page.
3. **`Platforms/iOS`:** the app uses the UIScene lifecycle (`UIApplicationSceneManifest` and `SceneDelegate`), which Apple requires from iOS 27.

## Steps

The iPhone Duo simulator boots folded. Start the app **while the Duo is unfolded**: if the app starts on the folded screen and the Duo is unfolded afterwards, the picker recovers.

1. Boot the **iPhone Duo** simulator (iOS 27.2; we used Xcode 27.2). Unfold it with the open posture button in the Simulator toolbar, and leave it in portrait.
2. Start the app on the unfolded screen: `dotnet build -t:Run -f net10.0-ios`, or tap its icon. If it's already running from the folded screen, quit it and start it again. The readout shows 669 / 668.
3. **Device › Rotate Left** (⌘←). The readout shows 951 / 950.
4. **Device › Rotate Right** (⌘→), back to portrait.

**Expected:** the selected number stays centred on the red line, and the wheel is as wide as the picker.

**Actual:** after the turn back to portrait the wheel stays 950 points wide inside the 669-point picker, so the numbers sit off centre.

| 1.0.13: start | 1.0.13: landscape | 1.0.13: back to portrait | With the fix: back to portrait |
|---|---|---|---|
| <img src="screenshots/before-start.png" width="200"> | <img src="screenshots/before-landscape.png" width="280"> | <img src="screenshots/before-after-turn.png" width="200"> | <img src="screenshots/fix-after-turn.png" width="200"> |

## What's needed

On the unfolded iPhone Duo simulator it happened every time with this page (9 of 9 runs, Toolkit 1.0.12 and 1.0.13). Each of these changes made the picker recover:
- starting the app while the Duo was folded, then unfolding it (2 of 2);
- showing the navigation bar (2 of 2);
- leaving the grid's `SafeAreaEdges` at MAUI's default, so its sides keep to the safe area too (2 of 2);
- using an `AppShell` root, or showing the page modally without a `NavigationPage`.

With the grid's `SafeAreaEdges` set to `None` it still happens.

We couldn't reproduce it on an iPhone 17 simulator (iOS 26.5 and 27.2) or by resizing a window on an iPad Pro 11-inch simulator (iOS 26.5).

## Why

1. During the turn back to portrait, MAUI lays the page out once more at the old landscape width. The picker is measured and arranged about 950 points wide, so the wheel (`PickerView`, the content of the picker's internal `ScrollView`) gets a 950-point native frame.
2. The next pass measures the picker at the portrait width. On iOS, `PickerScrollView.MeasureOverride` returns early when its `DesiredSize` already equals the constraints (the FB65959 check), so the wheel isn't measured at the new width.
3. The wheel's own native layout runs `CrossPlatformMeasure` at its 950-point frame. `PickerView.MeasureContent` assigns `DesiredSize` itself, so the wheel's `DesiredSize` is 950 again.
4. `SfPickerView.CrossPlatformArrange` calls `ArrangeContentUnbounded`, which uses the larger of the picker's width and the wheel's `DesiredSize.Width`. The wheel is arranged 950 points wide, which keeps the stale width in place for the next pass.

#446 makes `SfPickerView.CrossPlatformArrange` arrange a vertical picker's wheel at the picker's own width. Built against #446, this repro gives the screenshot on the right above.
