using UnityEngine;
using MEC;
using System.Collections.Generic;

public class SpawnEnemySp02 : MonoBehaviour
{
    [SerializeField]
    private Transform _spawnPosition;
    [SerializeField]
    private GameObject _enemyObject;
    [SerializeField]
    private int _minSpawnNumber;
    [SerializeField]
    private int _maxSpawnNumber;
    [SerializeField]
    private float _delayTime;

    private void SpawnEnemy(int spawnNumber)
    {
        for (int i = 0; i < spawnNumber; i++)
        {
            Timing.RunCoroutine(SpawnEachEnemyAfter(_delayTime * i).CancelWith(gameObject), Segment.LateUpdate);
        }
    }

    private IEnumerator<float> SpawnEachEnemyAfter(float delayTime)
    {
        yield return Timing.WaitForSeconds(delayTime);
        GameObject enemy = Instantiate(_enemyObject, _spawnPosition.position, _spawnPosition.rotation);
        enemy.SetActive(true);
    }

    public void SetSpawnNumber()
    {
        Timing.RunCoroutine(SpawnAfter().CancelWith(gameObject));
    }

    private IEnumerator<float> SpawnAfter()
    {
        yield return Timing.WaitForSeconds(1f);
        SpawnEnemy(Random.Range(_minSpawnNumber, _maxSpawnNumber));
    }
}
