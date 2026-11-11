using UnityEngine;

public class RevivePlayer : MonoBehaviour
{
    private GameOver _gameOver;

    private void Awake()
    {
        _gameOver = GetComponent<GameOver>();
    }

    public void Revive()
    {
        _gameOver.SetActivePopupMenu(false);
        _gameOver.SetActiveObjects(true);
        Time.timeScale = 1f;
        AudioManager.Instance.PlayMusic("Scene1");
    }
}
