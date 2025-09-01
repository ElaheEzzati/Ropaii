using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SpawnItem
{
    public GameObject prefab;
    public float weight = 1f;
}

public class SimpleItemSpawner : MonoBehaviour
{
    public List<SpawnItem> itemList;
    public Vector2 spawnAreaSize = new Vector2(3f, 6f);
    public Vector2 offset = Vector2.zero;
    public float minDelay = 1f;
    public float maxDelay = 3f;

    private void Start()
    {
        float screenHeight = Camera.main.orthographicSize * 2f;
        float screenWidth = screenHeight * Camera.main.aspect;

        spawnAreaSize = new Vector2(screenWidth * 0.9f, screenHeight * 0.85f);
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            SpawnItem();
            float delay = Random.Range(minDelay, maxDelay);
            yield return new WaitForSeconds(delay);
        }
    }

    void SpawnItem()
    {
        GameObject prefab = GetRandomItem();
        if (prefab == null) return;

        Vector3 spawnPos = transform.position + new Vector3(
            Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2) + offset.x,
            Random.Range(-spawnAreaSize.y / 2, spawnAreaSize.y / 2) + offset.y,
            0);

       GameObject item =  Instantiate(prefab, spawnPos, Quaternion.identity);
        Destroy(item, 25f);
    }

    GameObject GetRandomItem()
    {
        float total = 0f;
        foreach (var item in itemList)
            total += item.weight;

        float rand = Random.Range(0f, total);
        float current = 0f;

        foreach (var item in itemList)
        {
            current += item.weight;
            if (rand <= current)
                return item.prefab;
        }

        return null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 center = transform.position + (Vector3)offset;
        Gizmos.DrawWireCube(center, new Vector3(spawnAreaSize.x, spawnAreaSize.y, 0.1f));
    }
}
