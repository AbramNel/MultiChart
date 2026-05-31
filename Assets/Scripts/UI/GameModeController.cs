using System.Collections.Generic;
using MultiChart.GameModes;
using MultiChart.Grid;
using UnityEngine;

namespace MultiChart.UI
{
    public class GameModeController : MonoBehaviour
    {
        [SerializeField] private GridManager gridManager;
        [SerializeField] private List<GameModeBase> gameModes = new List<GameModeBase>();
        [SerializeField] [Min(0)] private int defaultModeIndex;

        private GameModeBase activeMode;

        private void Start()
        {
            foreach (GameModeBase mode in gameModes)
            {
                if (mode != null)
                {
                    mode.Initialize(gridManager);
                }
            }

            defaultModeIndex = Mathf.Clamp(defaultModeIndex, 0, Mathf.Max(0, gameModes.Count - 1));
            ActivateMode(defaultModeIndex);
        }

        public void ActivateMode(int index)
        {
            if (index < 0 || index >= gameModes.Count)
            {
                return;
            }

            if (activeMode != null)
            {
                activeMode.Deactivate();
            }

            activeMode = gameModes[index];
            if (activeMode != null)
            {
                activeMode.Activate();
            }
        }

        public void ResetCurrentMode()
        {
            if (activeMode == null)
            {
                return;
            }

            activeMode.Deactivate();
            activeMode.Activate();
        }
    }
}
