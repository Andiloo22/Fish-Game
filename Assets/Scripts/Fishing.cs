using UnityEngine;

public class Fishing : MonoBehaviour
{
    public static bool canFish;
    public static bool isFishing;

    public GameObject hook;

    public Transform player;
    public Transform water;
    public Transform line;

    public float fishDistance = 5f;

    // Start is called before the first frame update
    void Start()
    {
        hook.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector2.Distance(player.position, water.position);

        if (distance < fishDistance && Movement.moving == false)
        {
            canFish = true;
            //Debug.Log("Close enough!");
        }
        else canFish = false;

        if (!Pause.paused)
        {
            if (canFish && Input.GetKey(KeyCode.Space) && !isFishing)
            {
                hook.SetActive(true);
                line.transform.position = (Vector2)player.position + new Vector2(.15f, 0);
                isFishing = true;
            }
        }

        if (!canFish || !isFishing)
        {
            hook.SetActive(false);
            isFishing = false;
        }

    }
}
