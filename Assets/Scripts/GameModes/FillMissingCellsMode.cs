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

            for (int i = 0; i < targetMissing; i++)
            {
                int row = Random.Range(1, boardSize);
                int column = Random.Range(1, boardSize);
                GridManager.SetCellDisplayValue(row, column, 0);
                GridManager.SetCellState(row, column, GridCellState.Active);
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
