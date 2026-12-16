using System.Collections;
using UnityEngine;

public class GodEndController : BaseEndingController
{
    [SerializeField]
    Animator cameraAnimator;
    [SerializeField]
    Animator heavenAnimator;
    [SerializeField]
    Animator cloudsAnimator;

    public override void StartEnding()
    {
        MoveCamera();
    }
    private void MoveCamera()
    {
        cameraAnimator.Play("GoUp");
        heavenAnimator.Play("HeavenGround");
        cloudsAnimator.Play("TransitionClouds");
    }
}
