using UnityEngine;

[CreateAssetMenu(fileName = "NoteCollector", menuName = "Scriptable Objects/NoteCollector")]
public class NoteCollector : ScriptableObject
{
    public const int NOTES_TO_COLLECT_LVL1 = 3;

    public const int NOTES_TO_COLLECT_LVL2 = 3;

    public const int NOTES_TO_COLLECT_LVL3 = 4;

    public const int NOTES_TO_COLLECT_GAME = 10;
    public bool levelOneComplete = false;
    public bool levelTwoComplete = false;
    public bool levelThreeComplete = false;
    public bool gameWon => levelOneComplete && levelTwoComplete && levelThreeComplete;

    public void Reset()
    {
        levelOneComplete = false;
        levelTwoComplete = false;
        levelThreeComplete = false;
    }
}
