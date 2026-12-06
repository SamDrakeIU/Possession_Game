
using UnityEngine;


using UnityEngine.UIElements;


public class PauseManager : MonoBehaviour

{

    public GameObject pauseMenuUI;

    private bool isPaused = false;
    //public static bool isPaused = false;


    void Start()
    {
        pauseMenuUI.SetActive(false);
    }
    void Update()

    {

        if (Input.GetKeyDown(KeyCode.M))

        {

            if (isPaused == true)

            {
                Resume();
            }
            else
            {

                Pause();

            }
        }
    }


    public void Resume()

    {

        pauseMenuUI.SetActive(false);

        Time.timeScale = 1f;

        isPaused = false;

    }


    public void Pause()

    {

        pauseMenuUI.SetActive(true);

        Time.timeScale = 0f;

        isPaused = true;

    }


    


    public void ExitGame()

    {

        Time.timeScale = 1f;

        Application.Quit();

        Debug.Log("Exit requested (won’t quit in editor)");

    }

}