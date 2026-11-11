using TMPro;
using UnityEngine;
using System.Collections.Generic;
using MEC;

public class ScoreDetection : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI[] _textScoreUI;
    private int _highScore = 0;
    private int _mainScore = 0;

    private void OnEnable()
    {
        Timing.RunCoroutine(_LoadData().CancelWith(gameObject), Segment.Update);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            Score();
            collision.gameObject.SetActive(false);
        }
    }

    private void Score()
    {
        _mainScore++;
        foreach (TextMeshProUGUI textScore in _textScoreUI)
        {
            textScore.text = _mainScore.ToString();
        }
    }

    private void OnDisable()
    {
        if (_mainScore > _highScore) SecurePlayerPref.SetString("HighScore", _mainScore.ToString());
    }

    private IEnumerator<float> _LoadData()
    {
        _highScore = int.Parse(SecurePlayerPref.GetString("HighScore", "0"));
        yield break;
    }
}
