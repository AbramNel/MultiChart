using MultiChart.Grid;
using UnityEngine;

namespace MultiChart.GameModes
{
    public class RandomAnswerMode : GameModeBase
    {
        private Vector2Int target;

        protected override void ConfigureMode()
        {
            GridManager.ResetBoard();

            int boardSize = GridManager.BoardSize;
            target = new Vector2Int(Random.Range(1, boardSize), Random.Range(1, boardSize));

            for (int row = 1; row < boardSize; row++)
            {
                for (int col = 1; col < boardSize; col++)
                {
                    GridCellState state = row == target.x && col == target.y
                        ? GridCellState.Active | GridCellState.Highlighted
                        : GridCellState.Placeholder | GridCellState.Disabled;
                    GridManager.SetCellState(row, col, state);
                }
            }
        }

        protected override void HandleCellPressed(GridCell cell)
        {
            if (!IsActive || cell.RowIndex == 0 || cell.ColumnIndex == 0)
            {
                return;
            }

            bool isCorrect = cell.RowIndex == target.x && cell.ColumnIndex == target.y;
            GridManager.SetCellState(cell.RowIndex, cell.ColumnIndex, isCorrect ? GridCellState.CorrectAnswer : GridCellState.IncorrectAnswer);
        }
    }
}
