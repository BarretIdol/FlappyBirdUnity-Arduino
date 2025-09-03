using UnityEngine;

public class Spawner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject prefab;
    public float spawnRate;
    public float minHeight;
    public float maxHeight;
    private float timer;

    void Start()
    {
        Spawn();
        timer = 0;

    }

    // Update is called once per frame
    void Update()
    {
        if (timer>=spawnRate) {
            Spawn();
            timer=0;
        }
        timer += Time.deltaTime;
    }

    private void Spawn() {
            Vector3 spawnPos = transform.position + new Vector3(0,Random.Range(minHeight,maxHeight),0);
            GameObject spawnObject = Instantiate(prefab,spawnPos,Quaternion.identity);

            Destroy(spawnObject,10f);
    }
}
