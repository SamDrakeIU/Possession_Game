using Unity.XR.Oculus.Input;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;


public class PauseManager : MonoBehaviour

{

    public GameObject pauseMenuUI;

    private GameObject panel;
    private PlayerInput playerInput;
    private bool isPaused = false;
    //public static bool isPaused = false;

    private InputAction pauseAction;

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


    public void RestartGame()

    {

        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    }


    public void ExitGame()

    {

        Time.timeScale = 1f;

        Application.Quit();

        Debug.Log("Exit requested (won’t quit in editor)");

    }

}