using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MultiChart.Grid
{
    public class GridManager : MonoBehaviour
    {
        [SerializeField] private RectTransform gridContainer;
        [SerializeField] private GridLayoutGroup gridLayoutGroup;
        [SerializeField] private GridCell cellPrefab;
        [SerializeField] [Min(1)] private int minValue = 1;
        [SerializeField] [Min(1)] private int maxValue = 10;

        private readonly List<GridCell> allCells = new List<GridCell>();

        public int MinValue => minValue;
        public int MaxValue => maxValue;
        public int BoardSize => (maxValue - minValue + 1) + 1;
        public IReadOnlyList<GridCell> AllCells => allCells;

        public event Action<GridCell> CellPressed;

        private void Start()
        {
            GenerateBoard();
        }

        public void ConfigureRange(int newMin, int newMax)
        {
            minValue = Mathf.Max(1, newMin);
            maxValue = Mathf.Max(minValue, newMax);
            GenerateBoard();
        }

        public void GenerateBoard()
        {
            if (gridContainer == null || cellPrefab == null)
            {
                return;
            }

            ClearBoard();
            int boardSize = BoardSize;

            if (gridLayoutGroup != null)
            {
                gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                gridLayoutGroup.constraintCount = boardSize;
            }

            for (int row = 0; row < boardSize; row++)
            {
                for (int column = 0; column < boardSize; column++)
                {
                    GridCell cell = Instantiate(cellPrefab, gridContainer);
                    cell.Pressed += OnCellPressed;

                    GridCellState state = ResolveDefaultState(row, column);
                    cell.Configure(row, column, ResolveDefaultDisplayValue(row, column), state);
                    allCells.Add(cell);
                }
            }

            ResizeGrid(gridContainer.rect.width, gridContainer.rect.height);
        }

        public GridCell GetCell(int row, int column)
        {
            int boardSize = BoardSize;
            if (row < 0 || column < 0 || row >= boardSize || column >= boardSize)
            {
                return null;
            }

            int index = (row * boardSize) + column;
            return index < allCells.Count ? allCells[index] : null;
        }

        public void SetCellState(int row, int column, GridCellState state)
        {
            GridCell cell = GetCell(row, column);
            if (cell != null)
            {
                cell.SetState(state);
            }
        }

        public void SetCellDisplayValue(int row, int column, int value)
        {
            GridCell cell = GetCell(row, column);
            if (cell != null)
            {
                cell.SetDisplayValue(value);
            }
        }

        public void SetCellCustomLabel(int row, int column, string label)
        {
            GridCell cell = GetCell(row, column);
            if (cell != null)
            {
                cell.SetCustomLabel(label);
            }
        }

        public void ResetBoard()
        {
            int boardSize = BoardSize;
            for (int row = 0; row < boardSize; row++)
            {
                for (int column = 0; column < boardSize; column++)
                {
                    GridCell cell = GetCell(row, column);
                    if (cell == null)
                    {
                        continue;
                    }

                    cell.SetDisplayValue(ResolveDefaultDisplayValue(row, column));
                    cell.SetState(ResolveDefaultState(row, column));
                }
            }
        }

        public void SetCellsAsPlaceholderExcept(HashSet<Vector2Int> activeCells)
        {
            foreach (GridCell cell in allCells)
            {
                bool isHeader = cell.State.HasFlag(GridCellState.Header);
                if (isHeader)
                {
                    continue;
                }

                Vector2Int position = new Vector2Int(cell.RowIndex, cell.ColumnIndex);
                if (activeCells != null && activeCells.Contains(position))
                {
                    cell.SetState(GridCellState.Active);
                    continue;
                }

                cell.SetState(GridCellState.Placeholder | GridCellState.Disabled);
            }
        }

        public void ResizeGrid(float availableWidth, float availableHeight)
        {
            if (gridLayoutGroup == null || BoardSize <= 0)
            {
                return;
            }

            float widthPerCell = availableWidth / BoardSize;
            float heightPerCell = availableHeight / BoardSize;
            float size = Mathf.Max(1f, Mathf.Min(widthPerCell, heightPerCell));
            gridLayoutGroup.cellSize = new Vector2(size, size);
        }

        private GridCellState ResolveDefaultState(int row, int column)
        {
            return row == 0 || column == 0 ? GridCellState.Header : GridCellState.Active;
        }

        private int ResolveDefaultDisplayValue(int row, int column)
        {
            if (row == 0 && column == 0)
            {
                return 0;
            }

            if (row == 0)
            {
                return minValue + column - 1;
            }

            if (column == 0)
            {
                return minValue + row - 1;
            }

            int rowValue = minValue + row - 1;
            int columnValue = minValue + column - 1;
            return rowValue * columnValue;
        }

        private void ClearBoard()
        {
            foreach (GridCell cell in allCells)
            {
                if (cell != null)
                {
                    cell.Pressed -= OnCellPressed;
                }
            }

            allCells.Clear();

            if (gridContainer == null)
            {
                return;
            }

            for (int i = gridContainer.childCount - 1; i >= 0; i--)
            {
                Transform child = gridContainer.GetChild(i);
#if UNITY_EDITOR
                if (!Application.isPlaying)
                {
                    DestroyImmediate(child.gameObject);
                }
                else
#endif
                {
                    Destroy(child.gameObject);
                }
            }
        }

        private void OnCellPressed(GridCell cell)
        {
            CellPressed?.Invoke(cell);
        }
    }
}
