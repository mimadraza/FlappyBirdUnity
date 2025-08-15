using UnityEngine;

public class SpawnerScript : MonoBehaviour
{
    public GameObject pipePrefab;
    public float spawnRate = 2;
    public float timer = 0;

    public float offset = 4;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            spawnPipe();
            timer = 0;
        }

    }

    void spawnPipe()
    {
        float lowestpoint = transform.position.y - offset;
        float highestpoint = transform.position.y + offset;

        Instantiate(pipePrefab, new Vector3(transform.position.x , Random.Range(lowestpoint,highestpoint), -3), transform.rotation);
    }
}
