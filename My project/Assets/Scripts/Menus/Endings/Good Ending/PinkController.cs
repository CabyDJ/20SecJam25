using UnityEngine;
using System.Collections;
using static Unity.Collections.AllocatorManager;

public class PinkController : MonoBehaviour
{

    [SerializeField]
    private Animator bodyAnim;
    [SerializeField]
    private Animator headAnim;
    [SerializeField]
    private Animator blinkAnim;
    [SerializeField]
    private Animator cakeAnim;
    [SerializeField]
    private Animator haloAnim;
    [SerializeField]
    private Animator FXAnim;
    [SerializeField]
    private Animator FXBAnim;
    [SerializeField]
    private Animator cakeBAnim;
    [SerializeField]
    private BlueController blueCont;

    private bool talkType;
    private bool eat;
    private bool blink = true;
    private int cakeNum = 0; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(StartIdle());
        StartCoroutine(BlinkCount());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private IEnumerator StartIdle()
    {
        bodyAnim.Play("PinkIdle");
        headAnim.Play("HeadIdle");

        CakeCheck();

        //yield return new WaitForSeconds(Random.Range(2f, 5f));
        yield return new WaitForSeconds(Random.Range(3f, 6f));

        if (eat)
        {
            StartEat();
            eat = false;
        }
        else
        {
            StartTalk();
            eat = true;
        }
    }

    private void StartTalk()
    {
        bodyAnim.Play("BodyTalkPrep");
    }

    private void TalkAnimCheck()
    {
        if (talkType)
        {
            bodyAnim.Play("BodyTalk2");
            talkType = false;
        }
        else
        {
            bodyAnim.Play("BodyTalk");
            talkType = true;
        }

        headAnim.Play("HeadTalk");

        StartCoroutine(TalkCount());
    }

    private IEnumerator TalkCount()
    {
        yield return new WaitForSeconds(Random.Range(5f, 9f));
        StopTalk();
    }

    private void StopTalk()
    {
        bodyAnim.Play("BodyTalkOut");
    }

    private void TalkToIdle()
    {
        headAnim.Play("HeadIdle");
        StartCoroutine(StartIdle());
    }

    private void StartEat()
    {
        bodyAnim.Play("BodyEat");
    }

    private void StartHeadEat()
    {
        blinkAnim.Play("NoBlink");
        blink = false;
        headAnim.Play("HeadEat");
        StartCoroutine(EatCount());
    }
    private IEnumerator EatCount()
    {
        yield return new WaitForSeconds(1f);
        cakeNum++;

        if (cakeNum == 2)
        {
            cakeAnim.Play("CakeEaten");
        }

        yield return new WaitForSeconds(4f);
        StopEat();
    }

    private void StopEat()
    {
        StartCoroutine(StartIdle());
        blink = true;
    }

    private void CakeCheck()
    {
        if(cakeNum == 2)
        {
            StartCoroutine(GenerateCake());//Generate Cake animation
            cakeNum = 0;
        }
        
        if(blueCont.cakeNum == 2)
        {
            StartCoroutine(GenerateCakeB());//Generate Cake animation
            blueCont.cakeNum = 0;
        }
        //if() Blue cake check
    }

    private IEnumerator GenerateCake()
    {
        haloAnim.Play("MediumMagic");
        yield return new WaitForSeconds(1f);
        FXAnim.Play("MFX");
        yield return new WaitForSeconds(1f);
        cakeAnim.Play("CakeFull");
    }
    private IEnumerator GenerateCakeB()
    {
        haloAnim.Play("MediumMagic");
        yield return new WaitForSeconds(1f);
        FXBAnim.Play("MFX");

        yield return new WaitForSeconds(1f);
        cakeBAnim.Play("Cake");
    }

    private IEnumerator BlinkCount()
    {
        yield return new WaitForSeconds(Random.Range(2f, 7f));

        if (blink)
        {
            blinkAnim.Play("Blink");
        }

        StartCoroutine(BlinkCount());
    }
}
