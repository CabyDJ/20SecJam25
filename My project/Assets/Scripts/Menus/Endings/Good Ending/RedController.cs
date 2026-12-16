using System.Collections;
using UnityEngine;

public class RedController : MonoBehaviour
{
    [SerializeField]
    private Animator anim;
    [SerializeField]
    private Animator FXAnimL;
    [SerializeField]
    private Animator FXAnimR;
    [SerializeField]
    private Animator FXAnimBarrage;
    [SerializeField]
    private Animator FXAnimFinisher;
    [SerializeField]
    private Animator haloAnim;
    [SerializeField]
    private Animator fatHaloAnim;

    private bool idle2;
    private bool idle3;

    private void Start()
    {
        StarCycle();
    }

    private void StarCycle()
    {
        StartCoroutine(Idle1());
    }

    private void CheckIdleTrans()
    {
        if (idle2)
        {
            idle2 = false;
            anim.Play("RedIdle2");//idle2
            StartCoroutine(Idle3());
        }
        else if (idle3)
        {
            idle3 = false;
            anim.Play("RedIdle3");//idle3
            StartCoroutine(Punch1());
        }
    }
    private IEnumerator Idle1()
    {
        yield return new WaitForSeconds(5f);
        StartCoroutine(Idle2());
    }

    private IEnumerator Idle2()
    {
        yield return new WaitForSeconds(1.5f);
        idle2 = true;
    }
    private IEnumerator Idle3()
    {
        yield return new WaitForSeconds(4f);
        idle3 = true;
    }

    private IEnumerator Punch1()
    {
        yield return new WaitForSeconds(7f);
        anim.Play("RedPunch1");
        StartCoroutine(Punch12());
    }
    private IEnumerator Punch12()
    {
        yield return new WaitForSeconds(4f);
        anim.Play("RedPunch12");
        StartCoroutine(Punch121());
    }
    private IEnumerator Punch121()
    {
        yield return new WaitForSeconds(4f);
        anim.Play("RedPunch121");
        StartCoroutine(Barrage());
    }
    private IEnumerator Barrage()
    {
        yield return new WaitForSeconds(4f);
        anim.Play("RedPrep");
        StartCoroutine(Finish());
    }
    private IEnumerator Finish()
    {
        yield return new WaitForSeconds(7f);
        anim.Play("RedFinisher");
    }

    private void StartWeakFXL()
    {
        FXAnimL.Play("FatWeakFX");
    }
    private void StartWeakFXR()
    {
        FXAnimR.Play("FatWeakFX");
    }
    private void StartBarrageFX()
    {
        FXAnimBarrage.Play("FatBarrageFX");
    }
    private void StopBarrageFX()
    {
        FXAnimBarrage.Play("FatNoFX");
        FXAnimFinisher.Play("FatFinisherFX");
        fatHaloAnim.Play("FatSpriteHit");
    }

    private void RecoverHalo()
    {
        haloAnim.Play("SmallRedRecover");
    }
}
