using System.Collections;
using UnityEngine;

public class DifficultManagement : MonoBehaviour
{
    [SerializeField]
    private int maxLevel = 11;
    [SerializeField]
    private float delayTimeLevel = 30f;

    public int GetMaxLevel() => maxLevel;

    private void Start()
    {
        StartCoroutine(DelayLevel());
    }

    IEnumerator DelayLevel()
    {
        yield return new WaitForSeconds(delayTimeLevel);
        if (maxLevel > 2)
        {
            maxLevel--;
            StartCoroutine(DelayLevel());
        }
    }

}
