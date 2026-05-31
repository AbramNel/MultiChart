using MultiChart.Grid;
using UnityEngine;

namespace MultiChart.GameModes
{
    public abstract class GameModeBase : MonoBehaviour
    {
        protected GridManager GridManager;

        public bool IsActive { get; private set; }

        public virtual void Initialize(GridManager gridManager)
        {
            GridManager = gridManager;
        }

        public virtual void Activate()
        {
            if (GridManager == null || IsActive)
            {
                return;
            }

            IsActive = true;
            GridManager.CellPressed += HandleCellPressed;
            ConfigureMode();
        }

        public virtual void Deactivate()
        {
            if (GridManager == null || !IsActive)
            {
                return;
            }

            IsActive = false;
            GridManager.CellPressed -= HandleCellPressed;
            GridManager.ResetBoard();
        }

        protected abstract void ConfigureMode();

        protected virtual void HandleCellPressed(GridCell cell)
        {
        }

        protected int ToBoardIndexForValue(int value)
        {
            return Mathf.Clamp(value - GridManager.MinValue + 1, 1, GridManager.BoardSize - 1);
        }
    }
}
