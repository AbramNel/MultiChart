using System.Collections.Generic;
using MultiChart.Grid;
using UnityEngine;

namespace MultiChart.GameModes
{
    public class FillMissingCellsMode : GameModeBase
    {
        [SerializeField] [Range(1, 20)] private int missingCellCount = 6;

        protected override void ConfigureMode()
        {
            GridManager.ResetBoard();

            int boardSize = GridManager.BoardSize;
            int maxCells = (boardSize - 1) * (boardSize - 1);
            int targetMissing = Mathf.Min(missingCellCount, maxCells);
            var candidates = new List<Vector2Int>(maxCells);

            for (int row = 1; row < boardSize; row++)
            {
                for (int column = 1; column < boardSize; column++)
                {
                    candidates.Add(new Vector2Int(row, column));
                }
            }

            for (int i = 0; i < targetMissing && candidates.Count > 0; i++)
            {
                int index = Random.Range(0, candidates.Count);
                Vector2Int position = candidates[index];

                int lastIndex = candidates.Count - 1;
                candidates[index] = candidates[lastIndex];
                candidates.RemoveAt(lastIndex);

                GridManager.SetCellDisplayValue(position.x, position.y, 0);
                GridManager.SetCellState(position.x, position.y, GridCellState.Active);
            }
        }

        protected override void HandleCellPressed(GridCell cell)
        {
            if (!IsActive || cell.RowIndex == 0 || cell.ColumnIndex == 0)
            {
                return;
            }

            if (cell.DisplayValue == 0)
            {
                int rowValue = GridManager.MinValue + cell.RowIndex - 1;
                int colValue = GridManager.MinValue + cell.ColumnIndex - 1;
                GridManager.SetCellDisplayValue(cell.RowIndex, cell.ColumnIndex, rowValue * colValue);
                GridManager.SetCellState(cell.RowIndex, cell.ColumnIndex, GridCellState.CorrectAnswer);
            }
        }
    }
}
