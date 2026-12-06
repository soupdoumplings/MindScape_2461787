# Calculated-path debug display

Open `Assets/Scenes/Features/PathDebugDisplayTest.unity` and enter Play mode.

- The cyan line is the current A* route.
- Each yellow sphere is a route node returned by A*.
- The top-left panel shows the current route status, the node count and how many times the display refreshed.
- Left-click a grid cell or obstacle to block or unblock it. Hold right mouse to look, and press `R` to calculate again.

Every route change raises a path event. The line, markers and panel refresh from the same returned path, so an empty/no-path result clears the display rather than showing an outdated route.
