using System.Collections;
using UnityEngine;

public class CircleEffectSpawner : MonoBehaviour
{
    public GameObject effectPrefab;

    public Transform waitTimeCircle;

    public float waitTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(WaitThenSpawnEffect());
    }


    IEnumerator WaitThenSpawnEffect()
    {
        Vector3 startScale = transform.localScale;
        Vector3 endScale = new Vector3(1.0f, 1.0f, 1.0f);

        for(float t = 0.0f; t < 1.0f; t += Time.deltaTime / waitTime)
        {
            waitTimeCircle.transform.localScale = Vector3.Lerp(startScale, endScale, t);
            yield return null;
        }

        waitTimeCircle.transform.localScale = endScale;

        Instantiate(effectPrefab, transform.position, Quaternion.identity);

        Destroy(gameObject);
    }
}
