
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;


public class PauseManager : MonoBehaviour

{
    public GameObject noteScreen;
    public NoteCollector collector;
    public VideoPlayer tutorialVideo;
    public GameObject pauseMenuUI;
    public GameObject tutorialScreen;
    private bool isPaused = false;
    //public static bool isPaused = false;


    void Start()
    {
        pauseMenuUI.SetActive(false);
        tutorialScreen.SetActive(false);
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
        noteScreen.SetActive(false);
        pauseMenuUI.SetActive(false);

        Time.timeScale = 1f;

        isPaused = false;

        if(!tutorialVideo.isPaused)
        {
            tutorialVideo.Pause();
            tutorialScreen.SetActive(false);
        }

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
    public void Tutorial()
    {
        pauseMenuUI.SetActive(false);
        tutorialScreen.SetActive(true);
        tutorialVideo.Play();
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        string sceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(sceneName);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        collector.Reset();
        SceneManager.LoadScene("Hallway");
    }

    public void Next()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Hallway");
    }
}