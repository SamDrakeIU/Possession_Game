using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AlarmManager : MonoBehaviour
{
    private float alarmLevel;
    public GameObject loseScreen;
    public PossessScript player;
    public Slider awarenessMeter;
    public int possessedAlarmRate;
    public int ghostAlarmRate;
    public FieldOfView enemy;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        loseScreen.SetActive(false);
        alarmLevel = 0;
    }

    // Update is called once per frame
    void Update()
    {
        int alarmRate = 1;
        bool aware = false;
        if(enemy.canSeePlayer)
        {
            aware = true;
        }
        if(player.possessing)
        {
            alarmRate = possessedAlarmRate;
        }
        else
        {
            alarmRate = ghostAlarmRate;
        }
        if(aware)
        {
            alarmLevel += alarmRate * Time.deltaTime;
        }
        else if(alarmLevel > 0)
        {
            alarmLevel -= 3 * Time.deltaTime;
        }
        awarenessMeter.value = Mathf.Clamp(alarmLevel, 0, 50);
        if(alarmLevel > 50)
        {
            Time.timeScale = 0f;
            loseScreen.SetActive(true);
        }
    }
}
