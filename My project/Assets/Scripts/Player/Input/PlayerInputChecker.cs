using UnityEngine;

public class PlayerInputChecker : MonoBehaviour
{
    [SerializeField]
    PlayerInputHandler playerInput;

    // Update is called once per frame
    //void Update()
    //{

    //}

    //private void LateUpdate()
    //{
    //    if (GameManager.instance.GetPauseStatus())
    //    {
    //        if (playerInput.MoveInput != Vector2.zero || playerInput.DashInput || playerInput.TauntInput)
    //        {
    //            GameManager.instance.StartGame();
    //        }
    //    }
    //}

    public void Unpause()
    {
        GameManager.instance.StartGame();
    }
}
