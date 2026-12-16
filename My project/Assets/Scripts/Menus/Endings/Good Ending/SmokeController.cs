using System.Collections;
using UnityEngine;

public class SmokeController : MonoBehaviour
{
    [SerializeField]
    private Animator smokeAnim;

    [SerializeField]
    MoscaController moscaCont;

    private bool endLoop;
    private float loopTime = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void SetLoopTime()
    {
        endLoop = false;
        loopTime = Random.Range(1f, 3f);
        StartCoroutine(StartLoopTime());
    }

    private IEnumerator StartLoopTime()
    {
        yield return new WaitForSeconds(loopTime);
        endLoop = true;
    }

    private void CheckLoop()
    {
        if (endLoop)
        {
            smokeAnim.Play("SmokeFXEnd");
        }
    }

}
