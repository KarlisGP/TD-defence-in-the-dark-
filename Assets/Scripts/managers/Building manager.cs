using UnityEngine;

public class BuildingManager : MonoBehaviour
{
    public static BuildingManager instance;

    [Header("Setup")]
    public GameObject ghostTower; // The visual sprite that follows the mouse
    public LayerMask tileLayer;   // Ensure this is set to the "Tiles" layer
    public Camera cam;            // Drag your Main Camera here

    [Header("Internal State")]
    private GameObject currentPrefab;
    private BuildTile currentTile;
    private bool isDraggingSpell = false;

    // References to the UI slots to update inventory
    private TowerSlot currentTowerSlot;
    private SpellSlot currentSpellSlot;

    void Awake()
    {
        if (instance == null) instance = this;
    }

    void Start()
    {
        if (ghostTower != null) ghostTower.SetActive(false);
        if (cam == null) cam = Camera.main;
    }

    // --- STARTING THE DRAG (Called by UI Slots) ---

    public void StartDraggingTower(GameObject towerPrefab, TowerSlot slot)
    {
        currentTowerSlot = slot;
        currentSpellSlot = null;
        isDraggingSpell = false;
        PrepareGhost(towerPrefab);
        Debug.Log("Dragging Tower: " + towerPrefab.name);
    }

    public void StartDraggingSpell(GameObject spellPrefab, SpellSlot slot)
    {
        currentSpellSlot = slot;
        currentTowerSlot = null;
        isDraggingSpell = true;
        PrepareGhost(spellPrefab);
        Debug.Log("Dragging Spell: " + spellPrefab.name);
    }

    private void PrepareGhost(GameObject prefab)
    {
        currentPrefab = prefab;
        ghostTower.SetActive(true);

        // Copy the sprite and scale from the prefab to the ghost
        SpriteRenderer prefabSR = prefab.GetComponentInChildren<SpriteRenderer>();
        SpriteRenderer ghostSR = ghostTower.GetComponent<SpriteRenderer>();
        
        if (prefabSR != null && ghostSR != null)
        {
            ghostSR.sprite = prefabSR.sprite;
            ghostTower.transform.localScale = prefab.transform.localScale;
        }

        ghostSR.sortingOrder = 1000; // Ensure it is on top of everything
        ghostSR.color = new Color(1, 1, 1, 0.6f); // Semi-transparent
    }

    // --- MAIN UPDATE LOOP ---

    void Update()
    {
        if (currentPrefab == null || !ghostTower.activeInHierarchy) return;

        // 1. FOOLPROOF MOUSE MATH (Fixes the -31.9 Camera Z offset)
        Vector3 mouseInput = Input.mousePosition;
        mouseInput.z = Mathf.Abs(cam.transform.position.z); 
        Vector3 worldPos = cam.ScreenToWorldPoint(mouseInput);
        worldPos.z = 0; // Lock ghost to the 2D plane
        
        ghostTower.transform.position = worldPos;

        // 2. LOGIC MODES: Snapping for towers, free-aim for spells
        if (!isDraggingSpell)
        {
            HandleTileDetection(worldPos);
        }

        // 3. PLACEMENT ON RELEASE
        if (Input.GetMouseButtonUp(0))
        {
            if (isDraggingSpell)
            {
                PlaceSpell(worldPos);
            }
            else
            {
                PlaceTower();
            }
        }
    }

    // --- TOWER PLACEMENT LOGIC ---

    void HandleTileDetection(Vector3 pos)
    {
        // Check for a collider on the "Tiles" layer under the mouse
        Collider2D hit = Physics2D.OverlapPoint(pos, tileLayer);

        if (hit != null)
        {
            BuildTile tile = hit.GetComponent<BuildTile>();
            if (tile != null)
            {
                // If we moved onto a new tile, reset the previous one
                if (currentTile != tile)
                {
                    if (currentTile != null) currentTile.ResetColor();
                    currentTile = tile;
                }
                // Highlight Green if empty, Red if occupied
                currentTile.Highlight(!currentTile.isOccupied);
            }
        }
        else
        {
            ClearCurrentTile();
        }
    }

    void PlaceTower()
    {
        if (currentTile != null && !currentTile.isOccupied)
        {
            // Instantiate the tower at the tile's center
            Vector3 spawnPos = new Vector3(currentTile.transform.position.x, currentTile.transform.position.y, 0);
            GameObject newTower = Instantiate(currentPrefab, spawnPos, Quaternion.identity);
            
            // Mark the tile as occupied
            currentTile.towerOnTile = newTower; 

            // REDUCE INVENTORY COUNT
            if (currentTowerSlot != null) currentTowerSlot.SpendTower();

            // Refresh A* Pathfinding so enemies walk around the new tower
            UpdateWorldNavigation();
            Debug.Log("SUCCESS: Tower Built");
        }
        else
        {
            Debug.Log("BUILD CANCELLED: Invalid or Full Plot");
        }

        CancelDragging();
    }

    // --- SPELL PLACEMENT LOGIC ---

    void PlaceSpell(Vector3 pos)
    {
        // Spells spawn exactly where the mouse is
        pos.z = 0;
        Instantiate(currentPrefab, pos, Quaternion.identity);
        
        // DISABLE THE SPELL UI
        if (currentSpellSlot != null) currentSpellSlot.UseSpell();

        Debug.Log("SUCCESS: Spell Cast");
        CancelDragging();
    }

    // --- UTILITIES ---

    void ClearCurrentTile()
    {
        if (currentTile != null)
        {
            currentTile.ResetColor();
            currentTile = null;
        }
    }

    void CancelDragging()
    {
        ghostTower.SetActive(false);
        ClearCurrentTile();
        currentPrefab = null;
        currentTowerSlot = null;
        currentSpellSlot = null;
    }

    void UpdateWorldNavigation()
    {
        // Tell the Grid to look for new obstacles (The Tower)
        PathfindingGrid grid = Object.FindAnyObjectByType<PathfindingGrid>();
        if (grid != null) grid.CreateGrid();

        // Tell all enemies to calculate a new path
        EnemyBase[] enemies = Object.FindObjectsByType<EnemyBase>(FindObjectsSortMode.None);
        foreach (EnemyBase e in enemies)
        {
            e.RecalculatePath();
        }
    }
}