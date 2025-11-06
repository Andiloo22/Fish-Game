using UnityEngine;

public class Strin : MonoBehaviour
{
    public Rigidbody2D otherBody;
    public Vector2 localAnc1 = Vector2.zero;
    public Vector2 localAnc2 = Vector2.zero;

    public float slack = 0f;
    public bool canRetract;
    public float retractSpeed = 5f;

    public LineRenderer line;
    public Material mat;
    public float lineWidth = .1f;

    private Rigidbody2D rb;
    private DistanceJoint2D joint;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        joint = gameObject.AddComponent<DistanceJoint2D>();
        joint.autoConfigureConnectedAnchor = false;
        joint.connectedBody = otherBody;
        joint.anchor = localAnc1;
        joint.connectedAnchor = localAnc2;
        joint.maxDistanceOnly = true;
        joint.enableCollision = false;
        joint.distance = slack;

        if (!line)
        {
            line = gameObject.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.positionCount = 2;
            line.startWidth = lineWidth;
            line.endWidth = lineWidth;
            line.material = mat;
            line.sortingLayerName = "Foreground";
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!otherBody) return;

        Vector3 aWorld = transform.TransformPoint((Vector3)localAnc1);
        Vector3 bWorld = otherBody.transform.TransformPoint((Vector3)localAnc2);

        if (Fishing.canFish == false || !Fishing.isFishing)
        {
            line.enabled = false;
        }

        if (Fishing.isFishing == true)
        {
            line.enabled = true;
        }

        if (line)
        {
            line.SetPosition(0, aWorld);
            line.SetPosition(1, bWorld);
        }

        float current = Vector2.Distance(aWorld, bWorld);

        if (current > joint.distance)
        {
            joint.distance = current;
        }
        else if (canRetract)
        {
            float target = Mathf.Max(current + slack, 0f);
            joint.distance = Mathf.MoveTowards(joint.distance, target, retractSpeed * Time.deltaTime);
        }
    }
}
