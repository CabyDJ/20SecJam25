using UnityEngine;

public class GoodCloudController : MonoBehaviour
{
    private bool isMoving;

    [SerializeField]
    private float speed;
    [SerializeField]
    private GoodCloudsController csCont;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isMoving)
        {
            transform.Translate(Vector2.left * speed * Time.deltaTime);

            if (transform.position.x < -12f)
            {
                isMoving = false;
                csCont.StopMoving(this);
            }
        }
    }

    public void SpawnCloud(Vector2 pos)
    {
        transform.localPosition = pos;
        isMoving = true;
    }

    public void SetMoving(bool move)
    {
        isMoving = move;
    }
}
