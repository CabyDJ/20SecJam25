using System.Collections;
using UnityEngine;

public class MoscaMMController : MonoBehaviour
{
    [SerializeField]
    private Animator bodyAnim;
    [SerializeField]
    private Animator headAnim;
    [SerializeField]
    private Animator eyesAnim;
    [SerializeField]
    private Animator pitiAnim;
    [SerializeField]
    private Animator handAnim;

    private bool isIdle;
    private bool isPlotting;

    private Coroutine handCor;

    private void Start()
    {
        isIdle = true;
        StartCoroutine(StartPlotting());
        handCor = StartCoroutine(HandCount());
        StartCoroutine(BlinkCount());
    }

    private IEnumerator StartPlotting()
    {
        yield return new WaitForSeconds(Random.Range(7.33f, 12.66f));
        Plotting();
    }

    private void Plotting()
    {
        bodyAnim.Play("PlotPrep");
        headAnim.Play("PlotPrep");
        pitiAnim.Play("PitiPlotProp");
    }

    private void StartIdle()
    {
        bodyAnim.Play("IdlePrep");
        headAnim.Play("IdlePrep");
        pitiAnim.Play("PitiIdlePrep");

        StartCoroutine(StartPlotting());

        ExitPlotting();
    }
    private IEnumerator HandCount()
    {
        yield return new WaitForSeconds(Random.Range(1.5f, 6));
        HandAnimation();
    }

    private void HandAnimation()
    {
        Debug.Log("HAND");

        if(isIdle)
            handAnim.Play("MoveHand");

        handCor = StartCoroutine(HandCount());
    }

    private void ExitIdle()
    {
        isIdle = false;
        handAnim.Play("IdleHand");
        eyesAnim.Play("NoBlink");
    }
    private void EnterIdle()
    {
        isIdle = true;
    }
    private void ExitPlotting()
    {
        isPlotting = false;
        eyesAnim.Play("NoBlink");
    }
    private void EnterPlotting()
    {
        isPlotting = true;
    }

    private IEnumerator BlinkCount()
    {
        yield return new WaitForSeconds(Random.Range(1f, 7f));
        BlinkCheck();
    }

    private void BlinkCheck()
    {
        if (isIdle)
        {
            eyesAnim.Play("IdleBlink");
        }
        else if (isPlotting)
        {
            eyesAnim.Play("PlotBlink");
        }

        StartCoroutine(BlinkCount());
    }
}
