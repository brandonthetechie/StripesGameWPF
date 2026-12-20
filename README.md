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


https://github.com/user-attachments/assets/b412d23c-dbd4-4fff-8368-d7ad86658f5c


<img width="1917" height="1078" alt="Screenshot 2026-12-21 014008" src="https://github.com/user-attachments/assets/1a9723ba-eed3-425b-9fbd-3b0c6baad279" />

<img width="1917" height="1075" alt="Screenshot 2026-12-21 014019" src="https://github.com/user-attachments/assets/961d65ee-90fe-4331-b825-f3ed70d59e8e" />

<img width="1917" height="1072" alt="Screenshot 2026-12-21 014342" src="https://github.com/user-attachments/assets/4adab7e7-1fa5-4560-a0d1-784c976030b5" />



