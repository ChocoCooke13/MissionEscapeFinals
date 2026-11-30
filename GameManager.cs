using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public TMP_Text textButtons;
    public TMP_Text textLives;
    public TMP_Text textTimer;
    public float timer;
    public Animator gateAnimation;
    public Scene winScreen;


    public CharacterController playerShape;
    public Rigidbody playerBody;

    public static GameManager instance;

    public bool gateOpen;

    public int lives;
    public int buttonsActivated;

    public bool timerRanOut;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        lives = 3;
        buttonsActivated = 0;
        gateOpen = false;
        timer = 35f;
        textButtons.text = "Buttons Activated "+ buttonsActivated + "/3";
        textLives.text = "Lives: " + lives;
        textTimer.text = "Timer: " + timer.ToString("F2");

    }

    void Update()
    {
        timer -= Time.deltaTime;
        textTimer.text = "Timer: " + timer.ToString("F2");

        if (timer <= 0)
        {
            timerRanOut = true;
            timer = 0;
            SceneManager.LoadScene("Feedback");


        }

    }
    public void LoseLife()
    {
        {
        lives--;
        textLives.text = "Lives: " + lives;
        if (lives <= 0)
        {
            SceneManager.LoadScene("Feedback");
        }
            
        }

    }

    public void AddButton()
    {
        buttonsActivated++;
        textButtons.text = "Buttons Activated "+ buttonsActivated + "/3";
        if (buttonsActivated == 3)
        {
            gateOpen = true;
            gateAnimation.SetTrigger("Open");

        }
    }


    public void WinGame()
    {
        if (buttonsActivated == 3 && lives > 0)
        {
            SceneManager.LoadScene("Feedback");
        }

    }




}
