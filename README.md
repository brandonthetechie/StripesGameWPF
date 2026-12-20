# Stripes Game (WPF Desktop Application)

## About The Project
This is a 2D interactive puzzle and strategy game built in **C#** using the **WPF (Windows Presentation Foundation)** framework. The concept is based on the classic "Pick-Up-Sticks" logic where colorful overlapping rectangles spawn continuously on a canvas, and the player must strategically remove them one by one.

## Core Game Rules
1. **Spawn Phase:** Random horizontal and vertical colored stripes appear on the screen at regular intervals via a `DispatcherTimer`.
2. **Unlock Condition:** Once the first $N$ ($10$) stripes accumulate, the player is allowed to start clicking and removing them.
3. **The Intersect Rule:** A stripe can **only** be removed if it is completely uncovered (i.e., no other newer stripes are overlapping it on top).
4. **Win / Lose Conditions:** 
   * **Victory:** Successfully clear all active stripes from the board down to 0.
   * **Defeat:** If the screen fills up and reaches $2 \times N$ ($20$) active stripes, the game ends.

## Built With
* C#
* WPF (Windows Presentation Foundation)
* .NET Framework / .NET
* Visual Studio

## Technical Implementation & Highlights
* **Object-Oriented Design:** Uses a custom `Stripe` helper class to bundle math boundaries (`Rect`) with visual UI elements (`Rectangle`).
* **Reverse Z-Index Layer Checking:** The mouse-click event loop runs backwards (`stripes.Count - 1`) to accurately target top-most visual layers first.
* **Collision Math:** Employs built-in WPF geometry methods (`Rect.IntersectsWith` and `Rect.Contains`) to calculate stacking and click detection dynamically without pixel-hunting.

## App Walkthrough
*(Feel free to drag and drop 2 or 3 screenshots of your game running right here!)*
