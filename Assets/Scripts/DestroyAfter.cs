using System.Collections;
using UnityEngine;

public class DestroyAfter : MonoBehaviour
{
    [SerializeField]
    private float _delayTime = 1f;

    private void Awake()
    {
        StartCoroutine(DestroyGOAfter());
    }

    IEnumerator DestroyGOAfter()
    {
        yield return new WaitForSeconds(_delayTime);
        Destroy(gameObject);
    }
}
