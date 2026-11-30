using UnityEngine;
using TMPro;

public class FeedbackScript : MonoBehaviour
{
    public TMP_Text WinText;
    public TMP_Text reasonText;
    public TMP_Text TimerText;
    public TMP_Text score;
    public static FeedbackScript instance;
    public GameManager lives;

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
        if (GameManager.instance.timerRanOut)
        {
            reasonText.text = "Timer ran out!";
            WinText.text = "You Lose!";
            TimerText.text = "Time: 0.00 ";
            score.text = "Score: " + GameManager.instance.buttonsActivated + "/3";
        }

        else if (GameManager.instance.lives <= 0)
        {
            reasonText.text = "You ran out of lives!";
            WinText.text = "You Lose!";
            TimerText.text = "Time: " + GameManager.instance.timer.ToString("F2");
            score.text = "Score: " + GameManager.instance.buttonsActivated + "/3";
        }

        else
        {
            reasonText.text = " ";
            WinText.text = "You Win!";
            TimerText.text = "Time: " + GameManager.instance.timer.ToString("F2");
            score.text = "Score: " + GameManager.instance.buttonsActivated + "/3";
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
