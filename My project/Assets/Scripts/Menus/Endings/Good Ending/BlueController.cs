using UnityEngine;
using System.Collections;

public class BlueController : MonoBehaviour
{
    [SerializeField]
    private Animator bodyAnim;
    [SerializeField]
    private Animator headAnim;
    [SerializeField]
    private Animator blinkAnim;
    [SerializeField]
    private Animator cakeAnim;

    private bool eat;
    private bool looking;
    private bool blink = true;
    public int cakeNum = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(StartIdle());
        StartCoroutine(BlinkCount());
    }
    private IEnumerator StartIdle()
    {
        bodyAnim.Play("BodyIdle");
        headAnim.Play("HeadIdle");

        yield return new WaitForSeconds(Random.Range(4f, 8f));

        if (eat)
        {
            StartEat();
            eat = false;
        }
        else
        {
            StartLook();
            eat = true;
        }
    }
    private void StartEat()
    {
        blink = false;
        blinkAnim.Play("NoBlink");
        bodyAnim.Play("BodyEat");
        headAnim.Play("HeadEat");
        StartCoroutine(EatCount());
    }

    private IEnumerator EatCount()
    {
        yield return new WaitForSeconds(3.1f);
        cakeNum++;

        if (cakeNum == 2)
        {
            cakeAnim.Play("CakeEaten");
        }

        yield return new WaitForSeconds(3.4f);
        StopEat();
    }

    private void StopEat()
    {
        StartCoroutine(StartIdle());
        blink = true;
    }

    private void StartLook()
    {
        blink = false;
        looking = true;
        blinkAnim.Play("NoBlink");
        headAnim.Play("HeadLook");
        StartCoroutine(LookCount());
        StartCoroutine(LookBlinkCooldown());
    }

    private IEnumerator LookCount()
    {
        yield return new WaitForSeconds(Random.Range(2f, 9f));
        StartLookBack();
    }

    private IEnumerator LookBlinkCooldown()
    {
        yield return new WaitForSeconds(0.5f);
        blink = true;
    }

    private void StartLookBack()
    {
        blink = false;
        blinkAnim.Play("NoBlink");
        headAnim.Play("HeadLookBack");
        StartCoroutine(LookCooldown());
    }

    private IEnumerator LookCooldown()
    {
        yield return new WaitForSeconds(0.5f);
        looking = false;
        blink = true;

        StartCoroutine(StartIdle());
    }

    private IEnumerator BlinkCount()
    {
        yield return new WaitForSeconds(Random.Range(2f, 7f));

        if (blink)
        {
            if (!looking)
            {
                blinkAnim.Play("Blink");
            }
            else
            {
                blinkAnim.Play("BlinkRight");
            }
        }

        StartCoroutine(BlinkCount());
    }
}
