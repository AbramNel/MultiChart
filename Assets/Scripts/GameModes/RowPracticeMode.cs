using System.Collections.Generic;
using MultiChart.Grid;
using UnityEngine;

namespace MultiChart.GameModes
{
    public class RowPracticeMode : GameModeBase
    {
        [SerializeField] private int targetRowValue = 1;

        protected override void ConfigureMode()
        {
            GridManager.ResetBoard();

            int rowIndex = ToBoardIndexForValue(targetRowValue);
            var activeCells = new HashSet<Vector2Int>();
            int boardSize = GridManager.BoardSize;

            for (int col = 1; col < boardSize; col++)
            {
                activeCells.Add(new Vector2Int(rowIndex, col));
            }

            GridManager.SetCellsAsPlaceholderExcept(activeCells);
            GridManager.SetCellState(rowIndex, 0, GridCellState.Header | GridCellState.Highlighted);
        }
    }
}
