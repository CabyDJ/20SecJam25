using NUnit.Framework;
using System.Collections;
using UnityEngine;

public class MoscaController : MonoBehaviour
{
    [SerializeField]
    private Animator bodyAnim;
    [SerializeField]
    private Animator headAnim;
    [SerializeField]
    private Animator pitiAnim;
    [SerializeField]
    private Animator smokeAnim;
    [SerializeField]
    private Animator smokeFXAnim;
    [SerializeField]
    private Animator blinkAnim;

    [SerializeField]
    private ShakeController shake;

    private int pitis = 0;
    private int head = 1;

    private bool exhaling;
    private bool blink;

    private Coroutine blinkCor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RestartPitis();
        blinkCor = StartCoroutine(BlinkCount());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddPiti()
    {
        pitis++;
        PitiCheck();

        //if(blink)
        //    StartCoroutine(BlinkCheck());

        shake.SetShake();
    }

    private void SmokeAll()
    {
        StartCoroutine(StartSmoking());
    }

    private IEnumerator StartSmoking()
    {
        //pitiAnim.Play("Smoking");
        yield return new WaitForSeconds(3f);
        pitiAnim.Play("Pitis");
        smokeFXAnim.Play("SmokingFX");
        StartCoroutine(Exhale());
    }

    private IEnumerator Exhale()
    {
        yield return new WaitForSeconds(3f);

        StopCoroutine(blinkCor);
        blinkCor = StartCoroutine(BlinkCount());

        blinkAnim.Play("NoBlink");
        headAnim.Play("HeadExhale");
        exhaling = true;

        yield return new WaitForSeconds(3);

        smokeAnim.Play("SmokeFX");

        yield return new WaitForSeconds(7);
        RestartPitis();
    }

    private void RestartPitis()
    {
        exhaling = false;
        //return to idle
        headAnim.Play("Head1");

        pitis = 0;
        head = 1;
        //StartCoroutine(Count());
    }

    private void PitiCheck()
    {
        HeadCheck();

        pitiAnim.Play(pitis + "Pitis");
        //Debug.Log("pitis: " + pitis);

        if (pitis == 24)
        {
            SmokeAll();
        }
        else
        {
            TauntCheck();
        }

        //StartCoroutine(Count());//DELETE
    }

    private void HeadCheck()
    {
        if (pitis == 6)
        {
            headAnim.Play("Head2");
            blinkAnim.Play("NoBlink");
            head++;
        }
        else if (pitis == 12)
        {
            headAnim.Play("Head3");
            head++;
        }
        else if (pitis >= 14 && pitis < 19)
        {
            head++;
            headAnim.Play("Head" + head);
        }
    }

    private void TauntCheck()
    {
        if(pitis == 1 || pitis == 6 || pitis == 10 || pitis == 16 || pitis == 21)
        {
            bodyAnim.Play("MoscaTaunt");
            //nextTaunt = Random.Range(10, 24);
        }
    }

    public int GetPitis()
    {
        return pitis;
    }

    private IEnumerator BlinkCount()
    {
        blink = false;
        yield return new WaitForSeconds(Random.Range(2f, 7f));
        blink = true;
        BlinkCheck();
    }

    //private IEnumerator BlinkCheck()
    //{
    //    yield return new WaitForSeconds(1f);

    //    if (pitis < 6)
    //    {
    //        blinkAnim.Play("Blink1");
    //    }
    //    else if (pitis < 19)
    //    {
    //        blinkAnim.Play("Blink2");
    //    }
    //    else if (pitis < 24)
    //    {
    //        blinkAnim.Play("Blink3");
    //    }
    //    else if (exhaling)
    //    {
    //        blinkAnim.Play("Blink4");
    //    }

    //    StartCoroutine(BlinckCount());
    //}
    private void BlinkCheck()
    {
        if (pitis < 6)
        {
            blinkAnim.Play("Blink1");
        }
        else if (pitis < 19)
        {
            blinkAnim.Play("Blink2");
        }
        else if (pitis < 24)
        {
            blinkAnim.Play("Blink3");
        }
        else if (exhaling)
        {
            blinkAnim.Play("Blink4");
        }

        blinkCor = StartCoroutine(BlinkCount());
    }
}
