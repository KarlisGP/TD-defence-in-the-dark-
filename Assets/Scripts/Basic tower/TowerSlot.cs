using UnityEngine;
using UnityEngine.EventSystems;
using TMPro; // Required for Text
using UnityEngine.UI;

public class TowerSlot : MonoBehaviour, IPointerDownHandler
{
    [Header("Settings")]
    public GameObject towerPrefab;
    public int towerCount = 5; // How many you can build this level
    
    [Header("UI Components")]
    public TextMeshProUGUI countText;
    public Image iconImage;
    private CanvasGroup canvasGroup;

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        UpdateUI();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (towerCount > 0)
        {
            BuildingManager.instance.StartDraggingTower(towerPrefab, this);
        }
    }

    // Called by BuildingManager when a tower is successfully placed
    public void SpendTower()
    {
        towerCount--;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (countText != null) countText.text = towerCount.ToString();
        
        if (towerCount <= 0)
        {
            canvasGroup.alpha = 0.5f; // Fade out
            iconImage.color = Color.gray; // Turn gray
        }
    }
}