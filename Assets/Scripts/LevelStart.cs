using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using TMPro;

public class LevelStart : MonoBehaviour
{
    public TextMeshProUGUI prompt;
    
    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Door")
        {
            
            string scene = Variables.Object(other.gameObject).Get<string>("sceneName");
            prompt.text = "Enter " + scene + "?";
            prompt.enabled = true;
            if(Input.GetKey("e"))
            {
                SceneManager.LoadScene(scene);
            }
            
        }
    }
    void OnTriggerExit(Collider other)
    {
        prompt.enabled = false;
    }
}
