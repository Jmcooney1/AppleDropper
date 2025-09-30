using UnityEngine;
using System.Collections;

public class Apple_Spawner : MonoBehaviour
{

    private Vector2 startPosition;
    public GameObject[] applePrefab;

    public float spawnAppleNum = 0f;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        IEnumerator method = SpawnerApple();
        StartCoroutine(method);
    }

    // Update is called once per frame
    IEnumerator SpawnerApple()
    {
        while (spawnAppleNum < 20f)
        {
            GameObject apple = applePrefab[Random.Range(0, applePrefab.Length)];
            Instantiate(apple, transform.position, Quaternion.identity);
            spawnAppleNum += 1f;
            yield return new WaitForSeconds(2f);
        }
    }
}
