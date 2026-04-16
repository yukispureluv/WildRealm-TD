using UnityEngine;

namespace WildRealm
{
    public class TowerPlacement : MonoBehaviour
    {
        public static TowerPlacement Instance;

        [Header("Placement")]
        public LayerMask placementMask;   // Layer: "PlacementTile"
        public LayerMask blockedMask;     // Layer: "Path", "Tower"
        public Color validColor = Color.green;
        public Color invalidColor = Color.red;

        private GameObject selectedTowerPrefab;
        private GameObject ghostTower;
        private SpriteRenderer ghostRenderer;
        private bool isPlacing = false;
        private int selectedCost = 0;

        void Awake() => Instance = this;

        void Update()
        {
            if (!isPlacing || ghostTower == null) return;

            MoveGhost();
            HandlePlacementInput();
        }

        // Aufgerufen vom Shop-UI
        public void SelectTower(GameObject prefab, int cost)
        {
            if (!CurrencyManager.Instance.CanAfford(cost))
            {
                Debug.Log("[Placement] Nicht genug Gold!");
                return;
            }

            CancelPlacement();
            selectedTowerPrefab = prefab;
            selectedCost = cost;
            isPlacing = true;

            // Ghost erstellen
            ghostTower = Instantiate(prefab);
            ghostRenderer = ghostTower.GetComponentInChildren<SpriteRenderer>();
            SetGhostAlpha(0.6f);
            DisableGhostComponents();
        }

        void MoveGhost()
        {
            Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            // Optional: auf Grid snappen
            Vector2 snapped = SnapToGrid(mouseWorld, 1f);
            ghostTower.transform.position = snapped;

            bool valid = IsValidPlacement(snapped);
            if (ghostRenderer != null)
                ghostRenderer.color = valid ? validColor : invalidColor;
        }

        void HandlePlacementInput()
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector2 pos = ghostTower.transform.position;
                if (IsValidPlacement(pos))
                    PlaceTower(pos);
            }

            if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
                CancelPlacement();
        }

        bool IsValidPlacement(Vector2 pos)
        {
            // Muss auf PlacementTile sein
            Collider2D tile = Physics2D.OverlapPoint(pos, placementMask);
            if (tile == null) return false;

            // Darf nicht auf Pfad oder anderem Turm sein
            Collider2D blocked = Physics2D.OverlapCircle(pos, 0.4f, blockedMask);
            return blocked == null;
        }

        void PlaceTower(Vector2 pos)
        {
            if (!CurrencyManager.Instance.SpendGold(selectedCost)) return;

            GameObject tower = Instantiate(selectedTowerPrefab, pos, Quaternion.identity);
            tower.layer = LayerMask.NameToLayer("Tower");
            Debug.Log($"[Placement] Turm platziert bei {pos}");

            // Nach Platzierung weiteren Turm auswählen (halte Maustaste)
            // oder Placement beenden:
            CancelPlacement();
        }

        public void CancelPlacement()
        {
            isPlacing = false;
            selectedTowerPrefab = null;
            if (ghostTower != null) Destroy(ghostTower);
        }

        void DisableGhostComponents()
        {
            // Deaktiviere Scripts am Ghost damit er nicht schießt
            foreach (var mono in ghostTower.GetComponents<MonoBehaviour>())
            {
                if (mono is TowerPlacement) continue;
                mono.enabled = false;
            }
            foreach (var col in ghostTower.GetComponentsInChildren<Collider2D>())
                col.enabled = false;
        }

        void SetGhostAlpha(float a)
        {
            foreach (var sr in ghostTower.GetComponentsInChildren<SpriteRenderer>())
            {
                Color c = sr.color;
                c.a = a;
                sr.color = c;
            }
        }

        Vector2 SnapToGrid(Vector2 pos, float gridSize)
        {
            return new Vector2(
                Mathf.Round(pos.x / gridSize) * gridSize,
                Mathf.Round(pos.y / gridSize) * gridSize
            );
        }
    }
}
