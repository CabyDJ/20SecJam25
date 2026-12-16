using System.Collections;
using UnityEngine;

public class GreenController : MonoBehaviour
{
    [SerializeField]
    private Animator anim;
    [SerializeField]
    private Animator headAnim;
    [SerializeField]
    private Animator FXAnim;
    [SerializeField]
    private GameObject FXObj;
    [SerializeField]
    private Animator haloAnim;

    [SerializeField]
    MoscaController moscaCont;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(DelayStart(10));
    }

    private IEnumerator DelayStart(float t)
    {
        //yield return new WaitForSeconds(t);
        yield return new WaitForSeconds(1f);//t
        //yield return new WaitForSeconds(10f);
        StartCycle();
    }

    private void StartCycle()
    {
        StartCoroutine(IdleStance());
    }

    private IEnumerator IdleStance()
    {
        anim.Play("GreenIdle");
        //yield return new WaitForSeconds(Random.Range(2f, 5f));
        yield return new WaitForSeconds(Random.Range(1f, 3f));
        CreatePiti();
    }

    private void CreatePiti()
    {
        haloAnim.Play("HaloMiracle");
        anim.Play("GreenCreate");
    }

    private void StartCreateFX()
    {
        //FXObj.SetActive(true);
        FXAnim.Play("CreateFX");
    }

    private void StartGive()
    {
        if(moscaCont.GetPitis() > 5)
        {
            anim.Play("GreenGiveHigh");
        }
        else
        {
            anim.Play("GreenGiveLow");
        }
    }

    private IEnumerator StartClap()
    {
        anim.Play("GreenIdle");
        yield return new WaitForSeconds(4f);
        anim.Play("Clap");
        yield return new WaitForSeconds(9f);
        StartCoroutine(DelayStart(6));
    }

    private void GivePiti()
    {
        moscaCont.AddPiti();
    }

    private void ReturnIdle()
    {
        if (moscaCont.GetPitis() < 24)
        {
            StartCycle();
        }
        else
        {
            StartCoroutine(StartClap());
        }
    }

    private void BlinkCheck()
    {
        headAnim.Play("HeadBlink");
    }
}
