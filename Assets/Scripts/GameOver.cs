using Unity.VisualScripting;
using UnityEngine;

public class GameOver : MonoBehaviour
{
    [SerializeField]
    private GameObject activeObject;
    [SerializeField]
    private GameObject[] deactiveObjects;
    [SerializeField]
    private GameObject[] deactiveObjectsBeforeNextScene;

    public void SetActivePopupMenu(bool status)
    {
        activeObject.SetActive(status);
    }

    public void SetActiveObjects(bool status)
    {
        foreach (var obj in deactiveObjects)
        {
            obj.SetActive(status);
        }
    }

    public void PlayGameOverSound()
    {
        AudioManager.Instance.PlaySFX("GameOver");
        AudioManager.Instance.PlayMusic("Theme");
    }

    private void OnDisable()
    {
        foreach (var obj in deactiveObjectsBeforeNextScene)
        {
            if (!obj.IsDestroyed()) obj.SetActive(false);

        }
    }
}
