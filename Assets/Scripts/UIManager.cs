using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{

    public static UIManager Instance { get; private set; }

    [SerializeField] private Slider feverMeter;
    [SerializeField] private float feverMax;
    [SerializeField] private Image feverFill;

    [SerializeField] private Color normalColor;
    [SerializeField] private Color feverColor;

    [SerializeField] private GameObject[] feverMessages;
    [SerializeField] private GameObject GameOverPanel;
    [SerializeField] private GameObject statue;

    [SerializeField] private TextMeshProUGUI timeText1;
    [SerializeField] private TextMeshProUGUI timeText2;

    public bool feverTime;

    private float time;
    private float lowerMultiplier = 1;

    private void Awake()
    {
        Instance = this;
    }

    public void GameOver()
    {
        Destroy(statue);
        Time.timeScale = 0;
        GameOverPanel.SetActive(true);

    }

    public void TryAgain()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("SampleScene");
    }



    public void AddFever(float amount)
    {
        feverMeter.value += amount;

        if (feverMeter.value > feverMax && !feverTime)
        {
            FeverTime();
        }
    }

        
    private void FeverTime()
    {
        feverTime = true;
        PlayerMovement.Instance.Fever();
        feverFill.color = feverColor;
        
        foreach(GameObject obj in feverMessages)
        {
            obj.SetActive(true);
        }

        AudioManager.Instance.OnFever();

    }

    private void UnFever()
    {
        PlayerMovement.Instance.UnFever();
        feverFill.color = normalColor;

        foreach (GameObject obj in feverMessages)
        {
            obj.SetActive(false);
        }

        AudioManager.Instance.UnFever();
    }

    private void Update()
    {

        time += Time.deltaTime;
        int timeDigit = Mathf.FloorToInt(time);

        timeText1.text = $"Time: {timeDigit}";
        timeText2.text = $"Time: {timeDigit}";

        feverMeter.value -= Time.deltaTime * lowerMultiplier;
        
        if (feverMeter.value == 0)
        {
            lowerMultiplier = 1;
            feverTime = false;
            UnFever();
            
        }

        lowerMultiplier += Time.deltaTime * 8;

        
    }





}
