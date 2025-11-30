using System.Collections;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class GameplayManager : MonoBehaviour
{
    public static GameplayManager instance;

    [SerializeField]
    private TextMeshProUGUI countdownText;

    public int countdownTimer = 60;

    [SerializeField]
    private TextMeshProUGUI scoreText;

    private int scoreCount;

    [SerializeField]
    private Image scoreFillUi;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        DisplayScore(0);

        countdownText.text = countdownTimer.ToString();

        StartCoroutine("Countdown");
    }

    IEnumerator Countdown()
    {
        yield return new WaitForSeconds(1f);

        countdownTimer -= 1;
        countdownText.text = countdownTimer.ToString();

        if (countdownTimer <= 10)
        {
            SoundManager.instance.TimeRunningOut(true);
        }

        StartCoroutine("Countdown");

        if (countdownTimer <= 0)
        {
            StopCoroutine("Countdown");

            SoundManager.instance.GameEnd();
            SoundManager.instance.TimeRunningOut(false);

            StartCoroutine(RestartGame());
        }
    }

    public void DisplayScore(int scoreValue)
    {
        if (scoreText == null)
            return;

        scoreCount += scoreValue;
        scoreText.text = "$ " + scoreCount;
        scoreFillUi.fillAmount = scoreCount / 100f;

        if (scoreCount >= 100)
        {
            StopCoroutine("Countdown");
            SoundManager.instance.GameEnd();
            StartCoroutine(RestartGame());
        }
    }

    IEnumerator RestartGame()
    {
        yield return new WaitForSeconds(4f);

        UnityEngine.SceneManagement.SceneManager.LoadScene("Gameplay");
    }
}
