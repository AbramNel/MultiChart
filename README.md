# MultiChart

Reusable multiplication-grid architecture for Unity 2D mobile.

## Core design

- A single `GridManager` builds and maintains one permanent multiplication board.
- Every position (headers, value cells, and unused placeholders) always exists as a `GridCell` button instance.
- Game modes inherit from `GameModeBase` and only reconfigure cell state/content on the shared board.
- `MobileBoardLayoutController` keeps a fixed top header area, center grid area, and collapsible slide-up bottom menu while resizing the grid for available space.

## Added scripts

- `Assets/Scripts/Grid/GridCell.cs`
- `Assets/Scripts/Grid/GridManager.cs`
- `Assets/Scripts/GameModes/GameModeBase.cs`
- `Assets/Scripts/GameModes/RandomAnswerMode.cs`
- `Assets/Scripts/GameModes/FillMissingCellsMode.cs`
- `Assets/Scripts/GameModes/RowPracticeMode.cs`
- `Assets/Scripts/GameModes/ColumnPracticeMode.cs`
- `Assets/Scripts/GameModes/FactorFinderMode.cs`
- `Assets/Scripts/GameModes/TimedChallengeMode.cs`
- `Assets/Scripts/UI/GameModeController.cs`
- `Assets/Scripts/UI/MobileBoardLayoutController.cs`
