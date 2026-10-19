using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Game/Inventory/Item")]
public class ItemData : ScriptableObject
{
    [Header("General")]
    public string id;
    public string itemName;
    public Sprite icon;
    [TextArea] public string description;

    [Header("Stack")]
    public bool isStackable;
    public int maxStack = 1;

    [Header("Prefab")]
    public GameObject worldPrefab;

    [Header("Audio")]
    [SerializeField] private SoundData _pickupSound;
    public SoundData PickupSound => _pickupSound;
}