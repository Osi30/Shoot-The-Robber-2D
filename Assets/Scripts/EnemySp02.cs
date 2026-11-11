using UnityEngine;

public class EnemySp02 : MonoBehaviour
{
    [SerializeField]
    private float _minXAxis;
    [SerializeField]
    private float _maxXAxis;
    [SerializeField]
    private float _minYAxis;
    [SerializeField]
    private float _maxYAxis;

    private Rigidbody2D _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        _rb.AddForce(new Vector2(Random.Range(_minXAxis, _maxXAxis), Random.Range(_minYAxis, _maxYAxis)), ForceMode2D.Impulse);
        AudioManager.Instance.PlaySFX("EnemyJump");
    }
}
