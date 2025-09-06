using ScriptObjects.Items;
using UnityEngine;
using UnityEngine.UI;

public class CraftingManager : MonoBehaviour
{
    private ItemData currentItemData;
    [SerializeField] private Image customCursor;
    
    public void OnMouseDownItem(ItemData itemData)
    {
        if (currentItemData == null)
        {
            currentItemData = itemData;
            customCursor.gameObject.SetActive(true);
            customCursor.sprite = currentItemData.ItemObject.GetComponent<Image>().sprite;
        }
    }
}
