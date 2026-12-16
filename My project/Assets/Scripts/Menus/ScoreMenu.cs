using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ScoreMenu : MonoBehaviour
{
    public GameObject finalScoreGO;
    private TMP_Text finalScoreUI;
    [SerializeField]
    private TMP_Text finalDestructionUI;
    [SerializeField]
    private FadeInOut fade;

    [SerializeField]
    private Button retryBtn;
    [SerializeField]
    private Button menuBtn;

    [SerializeField]
    private AudioClip[] audioClips;

    [SerializeField]
    private float[] endingScores;

    [SerializeField]
    private ScoreBarController scoreBarController;
    private FinalScoreDisplayController finalScoreController;
    [SerializeField]
    private EndingsController endingsController;
    private int ending = 0;

    [SerializeField]
    private ScoreInputHandler inputHandler;

    private void Awake()
    {
        finalScoreUI = finalScoreGO.GetComponent<TMP_Text>();
        finalScoreController = gameObject.GetComponent<FinalScoreDisplayController>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.finalScore = -100;//TEST ENDING 0
        //GameManager.finalScore = 0;//TEST ENDING 1
        //GameManager.finalScore = 3250;//TEST ENDING 2
        //GameManager.finalScore = 6500;//TEST ENDING 3
        //GameManager.finalScore = 9750;//TEST ENDING 4
        //GameManager.finalScore = 13000;//TEST 5
        Application.targetFrameRate = 60;
        //Time.timeScale = .1f;
        StartCoroutine(SetScoreValue());
        SelectEnding();

        StartCoroutine(StartBarIncrease());

        MusicManager.instance.PlayIntroAndLoop(audioClips[0], audioClips[1]);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public IEnumerator SetScoreValue()
    {
        finalDestructionUI.text = GameManager.destroyedThings.ToString();
        yield return new WaitForSeconds(0.5f);
        finalScoreController.StartIncreasingDisplay(GameManager.finalScore, finalScoreUI);
        //finalScoreUI.text = GameManager.finalScore.ToString();
        //GameManager.finalScore 
    }

    public void LoadGameScene()
    {
        if (InputDeviceTracker.instance is not null)
            InputDeviceTracker.instance.SetControlScheme(inputHandler.PlayerInpt.currentControlScheme);
        retryBtn.enabled = false;
        menuBtn.enabled = false;
        fade.StartFadeIn(0.5f);
        StartCoroutine(FadeLoadGame());
    }

    private IEnumerator FadeLoadGame()
    {
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene("GameScene");
    }
    public void LoadMainMenuScene()
    {
        retryBtn.enabled = false;
        menuBtn.enabled = false;
        fade.StartFadeIn(2f);
        StartCoroutine(FadeLoadMainMenu());
    }
    private IEnumerator FadeLoadMainMenu()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene("MainMenu");
    }

    private void SelectEnding()
    {
        string end = "";

        for (int i = 0; i < endingScores.Length; i++)
        {
            if (GameManager.finalScore >= endingScores[i])
            {
                end = "Ending num " + i;
                ending = i;
            }
        }
        //Debug.Log(end);
    }

    //private void SetScoreBar()
    //{
    //    float percentaje = GameManager.finalScore / endingScores[endingScores.Length - 1];
    //    scoreBar.value = percentaje;
    //    Debug.Log(Mathf.Lerp(endingScores[1], endingScores[endingScores.Length - 1], percentaje));
    //}
    private IEnumerator StartBarIncrease()
    {
        yield return new WaitForSeconds(1.7f);
        scoreBarController.SetScoreBar(endingScores[endingScores.Length - 1]);
    }

    public void WatchEnding()
    {
        //CALLED FROM BUTTON
        //MAKE CAMERA GO DOWN AND FADE IN
        //HIDE UI
        //FADE OUT AND SHOW SCORE DEPENDING ENDING
        endingsController.StartEnd(ending);
    }

    private void ToggleUI(bool toggle)
    {
        //HIDE UI WHILE WATCHING ENDING AND SHOW IT AGAIN AFTER X TIME OR PLAYER PRESSES BUTTON
    }
}
