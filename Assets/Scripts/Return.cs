using NUnit.Framework.Constraints;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Return : MonoBehaviour
{
    public TextMeshProUGUI prompt;
    private bool canReturn = false;
    // Update is called once per frame
    void Start()
    {
        prompt.enabled = false;
    }
    void Update()
    {
        if(canReturn && Input.GetKeyDown(KeyCode.E))
        {
            SceneManager.LoadScene("Hallway");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Door"))
        {
            prompt.enabled = true;
            canReturn = true;
        }   
    }

    void OnTriggerExit(Collider other)
    {
        if(other.CompareTag("Door"))
        {
            prompt.enabled = false;
            canReturn = false;
        }   
    }
}
