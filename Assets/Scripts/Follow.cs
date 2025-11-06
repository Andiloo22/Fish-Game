using UnityEngine;

public class Follow : MonoBehaviour
{
    public Transform player;
    public Transform line;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        line.transform.position = (Vector2)player.position + new Vector2(0, -.4f);
    }
}
