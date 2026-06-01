using System.Collections.Generic;
using MultiChart.Grid;
using UnityEngine;

namespace MultiChart.GameModes
{
    public class ColumnPracticeMode : GameModeBase
    {
        [SerializeField] private int targetColumnValue = 1;

        protected override void ConfigureMode()
        {
            GridManager.ResetBoard();

            int columnIndex = ToBoardIndexForValue(targetColumnValue);
            var activeCells = new HashSet<Vector2Int>();
            int boardSize = GridManager.BoardSize;

            for (int row = 1; row < boardSize; row++)
            {
                activeCells.Add(new Vector2Int(row, columnIndex));
            }

            GridManager.SetCellsAsPlaceholderExcept(activeCells);
            GridManager.SetCellState(0, columnIndex, GridCellState.Header | GridCellState.Highlighted);
        }
    }
}
