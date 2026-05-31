using System.Collections.Generic;
using MultiChart.Grid;
using UnityEngine;

namespace MultiChart.GameModes
{
    public class FactorFinderMode : GameModeBase
    {
        [SerializeField] [Min(1)] private int targetValue = 12;

        protected override void ConfigureMode()
        {
            GridManager.ResetBoard();

            var validCells = new HashSet<Vector2Int>();
            int boardSize = GridManager.BoardSize;

            for (int row = 1; row < boardSize; row++)
            {
                for (int col = 1; col < boardSize; col++)
                {
                    GridCell cell = GridManager.GetCell(row, col);
                    if (cell != null && cell.DisplayValue == targetValue)
                    {
                        validCells.Add(new Vector2Int(row, col));
                    }
                }
            }

            GridManager.SetCellsAsPlaceholderExcept(validCells);
        }

        protected override void HandleCellPressed(GridCell cell)
        {
            if (!IsActive || cell.RowIndex == 0 || cell.ColumnIndex == 0)
            {
                return;
            }

            bool isMatch = cell.DisplayValue == targetValue;
            GridManager.SetCellState(cell.RowIndex, cell.ColumnIndex, isMatch ? GridCellState.CorrectAnswer : GridCellState.IncorrectAnswer);
        }
    }
}
