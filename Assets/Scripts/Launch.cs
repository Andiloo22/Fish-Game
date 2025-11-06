using System.Threading.Tasks;
using UnityEngine;

public class Launch : MonoBehaviour
{
    public float cast = 10f;
    public int time = 100;


    private Rigidbody2D rg;

    public GameObject targetObject;

    // Start is called before the first frame update
    void Start()
    {
        rg = GetComponent<Rigidbody2D>();
        GameObject targetObject = GameObject.FindGameObjectWithTag("Water");
    }

    // Update is called once per frame
    void Update()
    {
        if (Movement.moving == false && Input.GetKeyDown(KeyCode.Space))
        {
            _ = thrw();
        }
    }

    public async Task thrw()
    {
        await Task.Delay(time);
        Vector2 direction = (targetObject.transform.position - transform.position).normalized;
        rg.AddForce(direction * cast, ForceMode2D.Impulse);
    }
}
