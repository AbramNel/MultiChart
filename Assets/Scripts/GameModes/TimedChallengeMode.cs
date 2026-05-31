using MultiChart.Grid;
using UnityEngine;

namespace MultiChart.GameModes
{
    public class TimedChallengeMode : GameModeBase
    {
        [SerializeField] [Min(5f)] private float challengeDurationSeconds = 60f;

        public float RemainingSeconds { get; private set; }

        protected override void ConfigureMode()
        {
            GridManager.ResetBoard();
            RemainingSeconds = challengeDurationSeconds;
        }

        private void Update()
        {
            if (!IsActive)
            {
                return;
            }

            RemainingSeconds = Mathf.Max(0f, RemainingSeconds - Time.deltaTime);
            if (RemainingSeconds <= 0f)
            {
                Deactivate();
            }
        }

        protected override void HandleCellPressed(GridCell cell)
        {
            if (!IsActive || cell.RowIndex == 0 || cell.ColumnIndex == 0)
            {
                return;
            }

            GridManager.SetCellState(cell.RowIndex, cell.ColumnIndex, GridCellState.Selected);
        }
    }
}
