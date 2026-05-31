using MultiChart.Grid;
using UnityEngine;

namespace MultiChart.UI
{
    public class MobileBoardLayoutController : MonoBehaviour
    {
        [SerializeField] private RectTransform headerBar;
        [SerializeField] private RectTransform gridArea;
        [SerializeField] private RectTransform slideUpMenu;
        [SerializeField] private GridManager gridManager;
        [SerializeField] [Min(0f)] private float collapsedMenuHeight = 88f;
        [SerializeField] [Min(0f)] private float expandedMenuHeight = 280f;

        private bool isExpanded;

        private void Start()
        {
            ApplyMenuState();
        }

        public void SetMenuExpanded(bool expanded)
        {
            isExpanded = expanded;
            ApplyMenuState();
        }

        private void OnRectTransformDimensionsChange()
        {
            ApplyMenuState();
        }

        private void ApplyMenuState()
        {
            if (headerBar == null || gridArea == null || slideUpMenu == null)
            {
                return;
            }

            float menuHeight = isExpanded ? expandedMenuHeight : collapsedMenuHeight;
            float headerHeight = headerBar.rect.height;

            Vector2 menuSize = slideUpMenu.sizeDelta;
            menuSize.y = menuHeight;
            slideUpMenu.sizeDelta = menuSize;

            Rect safeArea = Screen.safeArea;
            float availableHeight = Mathf.Max(1f, safeArea.height - headerHeight - menuHeight);

            Vector2 gridSize = gridArea.sizeDelta;
            gridSize.y = availableHeight;
            gridArea.sizeDelta = gridSize;

            if (gridManager != null)
            {
                gridManager.ResizeGrid(gridArea.rect.width, availableHeight);
            }
        }
    }
}
