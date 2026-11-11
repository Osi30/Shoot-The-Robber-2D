using UnityEngine;

public class PanelController : MonoBehaviour
{
    [SerializeField]
    private GameObject[] _panel;

    /// <summary>
    /// Set active for panel with tag name. Deactive the other panels.
    /// </summary>
    /// <param name="tag"></param>
    public void SetActivePanelWithTag(string tag)
    {
        if (!tag.Equals("TargetPanel")) AudioManager.Instance.PlaySFX("ButtonPress");
        foreach (var panel in _panel)
        {
            if (panel.gameObject.CompareTag(tag)) panel.SetActive(true);
            else panel.SetActive(false);
        }
    }
}
