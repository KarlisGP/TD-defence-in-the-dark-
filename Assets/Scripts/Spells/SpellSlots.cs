using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SpellSlot : MonoBehaviour, IPointerDownHandler
{
    [Header("Settings")]
    public GameObject spellPrefab;
    private bool canCast = true;

    [Header("UI Components")]
    public Image iconImage;
    public GameObject usedOverlay; // Optional: an 'X' or 'Check' image

    public void OnPointerDown(PointerEventData eventData)
    {
        if (canCast)
        {
            BuildingManager.instance.StartDraggingSpell(spellPrefab, this);
        }
    }

    // Called by BuildingManager when spell is cast
    public void UseSpell()
    {
        canCast = false;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (!canCast)
        {
            iconImage.color = new Color(0.2f, 0.2f, 0.2f, 0.5f); // Make very dark/faded
            if (usedOverlay != null) usedOverlay.SetActive(true);
        }
    }
}