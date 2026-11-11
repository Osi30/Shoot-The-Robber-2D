using UnityEngine;
using System.Collections;

public class Helicopter : MonoBehaviour
{
    [SerializeField]
    private DelayTime _delayTime;
    [SerializeField]
    private GameObject _remote;
    private Animator _animator;
    private SpawnEnemySp02 _spawnEnemySp02;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _spawnEnemySp02 = GetComponent<SpawnEnemySp02>();
    }

    private void Start()
    {
        StartCoroutine(Move(10f));
    }

    private IEnumerator Move(float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        _remote.SetActive(true);
        _remote.GetComponent<RemoteSignal>().Call();
        _animator.SetTrigger("Move");
        AudioManager.Instance.PlaySFX("Helicopter");
        _spawnEnemySp02.SetSpawnNumber();
        StartCoroutine(Move(Random.Range(_delayTime.minDelayTime, _delayTime.maxDelayTime)));
    }

}
