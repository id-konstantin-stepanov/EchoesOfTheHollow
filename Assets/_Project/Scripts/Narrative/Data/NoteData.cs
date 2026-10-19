using UnityEngine;

[CreateAssetMenu(fileName = "NoteData", menuName = "Game/Note")]
public class NoteData : ScriptableObject
{
    [Header("Meta")]
    public string id;
    public string title;
    [TextArea(5, 20)] public string content;

    [Header("Visual")]
    public Sprite preview;

    [Header("Audio")]
    [SerializeField] private SoundData _notePickupSound;
    [SerializeField] private SoundData _noteJournalFlipSound;
    public SoundData NotePickupSound => _notePickupSound;
    public SoundData NoteJournalFlipSound => _noteJournalFlipSound;
}