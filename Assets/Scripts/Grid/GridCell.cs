using System;
using UnityEngine;
using UnityEngine.UI;

namespace MultiChart.Grid
{
    [Flags]
    public enum GridCellState
    {
        None = 0,
        Active = 1 << 0,
        Disabled = 1 << 1,
        Placeholder = 1 << 2,
        Selected = 1 << 3,
        Highlighted = 1 << 4,
        CorrectAnswer = 1 << 5,
        IncorrectAnswer = 1 << 6,
        Header = 1 << 7
    }

    [Serializable]
    public class GridCellVisualStyle
    {
        public Color ActiveColor = Color.white;
        public Color DisabledColor = new Color(0.8f, 0.8f, 0.8f, 1f);
        public Color PlaceholderColor = new Color(0.92f, 0.92f, 0.92f, 1f);
        public Color SelectedColor = new Color(0.70f, 0.86f, 1f, 1f);
        public Color HighlightColor = new Color(1f, 0.96f, 0.68f, 1f);
        public Color CorrectColor = new Color(0.74f, 1f, 0.74f, 1f);
        public Color IncorrectColor = new Color(1f, 0.72f, 0.72f, 1f);
        public Color HeaderColor = new Color(0.84f, 0.89f, 1f, 1f);
    }

    public class GridCell : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Text label;
        [SerializeField] private Image background;
        [SerializeField] private GridCellVisualStyle visualStyle = new GridCellVisualStyle();

        public int RowIndex { get; private set; }
        public int ColumnIndex { get; private set; }
        public int DisplayValue { get; private set; }
        public GridCellState State { get; private set; }

        public event Action<GridCell> Pressed;

        private void Awake()
        {
            if (button != null)
            {
                button.onClick.AddListener(OnPressed);
            }
        }

        private void OnDestroy()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(OnPressed);
            }
        }

        public void Configure(int rowIndex, int columnIndex, int displayValue, GridCellState state)
        {
            RowIndex = rowIndex;
            ColumnIndex = columnIndex;
            SetDisplayValue(displayValue);
            SetState(state);
        }

        public void SetDisplayValue(int displayValue)
        {
            DisplayValue = displayValue;
            if (label != null)
            {
                label.text = displayValue <= 0 ? string.Empty : displayValue.ToString();
            }
        }

        public void SetCustomLabel(string value)
        {
            if (label != null)
            {
                label.text = value;
            }
        }

        public void SetState(GridCellState state)
        {
            State = state;

            bool interactable = !state.HasFlag(GridCellState.Disabled)
                                && !state.HasFlag(GridCellState.Placeholder)
                                && !state.HasFlag(GridCellState.Header);
            if (button != null)
            {
                button.interactable = interactable;
            }

            if (background != null)
            {
                background.color = ResolveColor(state);
            }
        }

        private Color ResolveColor(GridCellState state)
        {
            if (state.HasFlag(GridCellState.CorrectAnswer))
            {
                return visualStyle.CorrectColor;
            }

            if (state.HasFlag(GridCellState.IncorrectAnswer))
            {
                return visualStyle.IncorrectColor;
            }

            if (state.HasFlag(GridCellState.Selected))
            {
                return visualStyle.SelectedColor;
            }

            if (state.HasFlag(GridCellState.Highlighted))
            {
                return visualStyle.HighlightColor;
            }

            if (state.HasFlag(GridCellState.Header))
            {
                return visualStyle.HeaderColor;
            }

            if (state.HasFlag(GridCellState.Placeholder))
            {
                return visualStyle.PlaceholderColor;
            }

            if (state.HasFlag(GridCellState.Disabled))
            {
                return visualStyle.DisabledColor;
            }

            return visualStyle.ActiveColor;
        }

        private void OnPressed()
        {
            Pressed?.Invoke(this);
        }
    }
}
