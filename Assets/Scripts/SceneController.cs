using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public static SceneController Instance;
    [SerializeField]
    private Animator _animator;

    private void Awake()
    {
        KeepSceneControllerInstance();
    }

    private void KeepSceneControllerInstance()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private IEnumerator SetAnimationTrigger(string trigger)
    {
        _animator.SetTrigger(trigger);
        yield return null;
    }

    private IEnumerator LoadSceneFade(int sceneId)
    {
        _animator.SetTrigger("Start");
        yield return new WaitForSeconds(_animator.GetCurrentAnimatorStateInfo(0).length);
        SceneManager.LoadScene(sceneId);
        StartCoroutine(SetAnimationTrigger("End"));
    }

    public void LoadSceneWithNoAnimation(int sceneId)
    {
        SceneManager.LoadScene(sceneId);
    }

    public void LoadSceneWithAnimation(int sceneId)
    {
        StartCoroutine(LoadSceneFade(sceneId));
    }
}
