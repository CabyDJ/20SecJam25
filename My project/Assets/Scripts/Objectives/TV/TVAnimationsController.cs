using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using Random = UnityEngine.Random;

public class TVAnimationsController : MonoBehaviour
{
    Animator animator;
    Objective objective;

    public GameObject brokenScreenGO;

    private bool isPaused = true;

    [Serializable]
    public class TVAnimation
    {
        //public string name;
        public Motion animation;
        public float time;
    }
    [SerializeField]
    private List<TVAnimation> anims;

    TVAnimation currentAnim;

    private void Awake()
    {
        objective = GetComponentInParent<Objective>();
        animator = GetComponent<Animator>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        objective.PropertyChanged += BoolChangedEvent;
        StartCoroutine(StartPauseFrame());
    }

    private IEnumerator StartPauseFrame()
    {
        int index = Mathf.FloorToInt(Random.Range(2, anims.Count));
        currentAnim = anims[index];

        animator.Play(currentAnim.animation.name.ToString());
        yield return new WaitForEndOfFrame(); 
        animator.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (isPaused && !GameManager.instance.GetPauseStatus())
        {
            Unpause();
        }
    }

    private IEnumerator ChangeAnimation(float time)
    {
        yield return new WaitForSeconds(time);
        StartCoroutine(TransitionAnimation());
    }

    private void StartRandomAnim()
    {
        int index = Mathf.FloorToInt(Random.Range(2, anims.Count));
        currentAnim = anims[index];

        animator.Play(currentAnim.animation.name.ToString());

        StartCoroutine(ChangeAnimation(currentAnim.time));
    }

    private IEnumerator TransitionAnimation()
    {
        animator.Play("TVTransition");
        yield return new WaitForSeconds(2f);
        StartRandomAnim();
    }

    //public void PlayOffAnimation()//call when destroyed
    //{
    //    StopCoroutine(cor);
    //    animator.Play("TVOff");
    //}

    public void StartBrokenScreen()
    {
        brokenScreenGO.SetActive(true);
    }

    private void BoolChangedEvent(object sender, PropertyChangedEventArgs args)
    {
        StartBrokenScreen();
    }

    private void Unpause()
    {
        animator.enabled = true;
        isPaused = false;

        StartCoroutine(ChangeAnimation(currentAnim.time));
    }
}
