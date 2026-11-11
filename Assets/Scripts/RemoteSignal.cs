using System.Collections;
using UnityEngine;

public class RemoteSignal : MonoBehaviour
{
    [SerializeField]
    private GameObject _light;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Call()
    {
        StartCoroutine(RemoteCall());
    }

    private IEnumerator RemoteCall()
    {
        _animator.SetTrigger("Call");
        _light.SetActive(true);
        AudioManager.Instance.PlaySFX("Remote");
        yield return new WaitForSeconds(0.5f);
        _light.SetActive(false);
        gameObject.SetActive(false);
    }
}
