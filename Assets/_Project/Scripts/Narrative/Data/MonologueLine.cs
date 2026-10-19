using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MonologueLine", menuName = "Game/Narration/Monologue Line")]
public class MonologueLine : ScriptableObject
{
    [TextArea] public List<string> variants = new();

    public float duration = 3f;

    public string GetText()
    {
        if (variants == null || variants.Count == 0)
        {
            return string.Empty;
        }
            
        if (variants.Count == 1)
        {
            return variants[0];
        }

        int index = Random.Range(0, variants.Count);
        return variants[index];
    }
}