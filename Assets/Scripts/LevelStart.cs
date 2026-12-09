using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using TMPro;

public class LevelStart : MonoBehaviour
{
    public TextMeshProUGUI prompt;
    private bool nearDoor = false;
    private string scene;

    void Start()
    {
        prompt.enabled = false;
    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.E) && nearDoor)
            {
                SceneManager.LoadScene(scene);
            }
    }
    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Door"))
        {
            
            scene = Variables.Object(other.gameObject).Get<string>("sceneName");
            prompt.text = "Enter " + scene + "?";
            prompt.enabled = true;
            nearDoor = true;
            
            
        }
    }
    void OnTriggerExit(Collider other)
    {
        prompt.enabled = false;
        nearDoor = false;
    }
}
