using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Collections;
using UnityEngine;

public class CatchSeq : MonoBehaviour
{

    [System.Serializable]
    public class FishEntry
    {
        public GameObject fishObj;
        public float weight;
    }

    public List<FishEntry> fishList = new List<FishEntry>();

    public Transform hookPos;

    public Rigidbody2D player;

    private int rand;

    private Coroutine coroutine;

    void Start()
    {
        rand = UnityEngine.Random.Range(2000, 5000);

        foreach (var entry in fishList)
        {
            if (entry.fishObj != null)
                entry.fishObj.SetActive(false);
        }
    }

    void Update()
    {

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Water"))
        {
            return;
        }

        if (!Fishing.isFishing)
        {
            return;
        }

        if (coroutine != null)
        {
            StopCoroutine(coroutine);
        }

        rand = UnityEngine.Random.Range(2000, 5000);
        Debug.Log($"Timer started for {rand}");
        coroutine = StartCoroutine(CatchTimeCoroutine(rand));
    }

    private IEnumerator CatchTimeCoroutine(int delay)
    {
        float elapsed = 0f;
        float wait = delay / 1000f;

        while (elapsed < wait)
        {
            if (!Fishing.isFishing)
            {
                yield break;
            }
            elapsed += Time.deltaTime;
            yield return null;
        }

        Debug.Log($"Waited {delay}");
        Fishing.isFishing = false;
        coroutine = null;

        FishEntry chosen = PickWeightedFish();
        if (chosen != null && chosen.fishObj != null)
        {
            foreach (var entry in fishList)
                entry.fishObj.SetActive(false);

            chosen.fishObj.SetActive(true);
            chosen.fishObj.transform.position = hookPos.position;

            var rb = chosen.fishObj.GetComponent<Rigidbody2D>();
            if (rb == null)
                rb = chosen.fishObj.AddComponent<Rigidbody2D>();

            SpringJoint2D spring = chosen.fishObj.GetComponent<SpringJoint2D>();
            if (spring == null)
                spring = chosen.fishObj.AddComponent<SpringJoint2D>();

            spring.enableCollision = true;
            spring.connectedBody = player;   // connect to target from inspector
            spring.autoConfigureDistance = false;
            spring.distance = 0f;               // how far the fish hangs from the joint
            spring.dampingRatio = 1f;           // smoothness
            spring.frequency = 1f;
        }
    }

    private FishEntry PickWeightedFish()
    {
        if (fishList.Count == 0) return null;

        float totalWeight = 0f;
        foreach (var entry in fishList)
            totalWeight += entry.weight;

        float r = Random.Range(0f, totalWeight);

        foreach (var entry in fishList)
        {
            if (r < entry.weight)
                return entry;
            r -= entry.weight;
        }

        return fishList[fishList.Count - 1];
    }
}
