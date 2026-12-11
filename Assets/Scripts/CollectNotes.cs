using UnityEngine;
using Unity.VisualScripting;
using UnityEngine.UI;
public class CollectNotes : MonoBehaviour
{
    public NoteCollector collector;
    public GameObject winScreen;
    public Image note;

    private Sprite noteSprite = null;
    private int notesCollected = 0;
    public int level;
    private int levelNotes;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        winScreen.SetActive(false);
        note.gameObject.SetActive(false);
        switch(level)
        {
            case 1: levelNotes = NoteCollector.NOTES_TO_COLLECT_LVL1; break;
            case 2: levelNotes = NoteCollector.NOTES_TO_COLLECT_LVL2; break;
            case 3: levelNotes = NoteCollector.NOTES_TO_COLLECT_LVL3; break;
            default: break;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        if(notesCollected == levelNotes)
        {
            Time.timeScale = 0f;
            winScreen.SetActive(true);
            switch(level)
            {
                case 1: collector.levelOneComplete = true; break;
                case 2: collector.levelTwoComplete = true; break;
                case 3: collector.levelThreeComplete = true; break;
                default: break;
            }
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("note"))
        {
            note.gameObject.SetActive(true);
            other.gameObject.SetActive(false);
            notesCollected++;
            noteSprite = Variables.Object(other.gameObject).Get<Sprite>("NoteSprite");
            note.sprite = noteSprite;
        }
    }
}
