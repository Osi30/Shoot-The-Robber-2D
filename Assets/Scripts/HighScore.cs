using TMPro;
using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;

public class GetHighScore : MonoBehaviour
{
    [SerializeField]
    private Image _image;
    [SerializeField]
    private int[] _scoreLevel;
    [SerializeField]
    private Sprite[] _trophies;
    private TextMeshProUGUI _score;

    private void Awake()
    {
        _score = GetComponent<TextMeshProUGUI>();
    }

    private void Start()
    {
        string score = SecurePlayerPref.GetString("HighScore", "0");
        _score.text = score;
        if (int.Parse(score) >= _scoreLevel[_scoreLevel.Length - 1])
        {
            _image.sprite = _trophies[_scoreLevel.Length - 1];
        }
        else
        {
            for (int i = 0; i < _scoreLevel.Length; i++)
            {
                if (int.Parse(score) < _scoreLevel[i])
                {
                    _image.sprite = _trophies[i];
                    break;
                }
            }
        }
    }
}
