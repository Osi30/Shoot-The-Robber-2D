using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField]
    private GameObject _player;
    [SerializeField]
    private float _jumpForce = 4f;
    [SerializeField]
    private float[] _jumpForceUpLevel;
    [SerializeField]
    private float[] _jumpForceDownLevel;
    [SerializeField]
    private Animator _animator;
    private string _jumpAudio;
    private Rigidbody2D _rb;
    private Queue<int> _jumpIndexes;
    private bool canJump = true;

    // Setup for Robber and Player
    private void Awake()
    {
        // Setup for Both
        _rb = _player.GetComponent<Rigidbody2D>();
        _jumpIndexes = new Queue<int>();
        // Setup for Player
        if (_player.CompareTag("Player"))
        {
            _jumpAudio = "PlayerJump";
            StartCoroutine(SetupForPlayer());
        }
        // Setup for Enemy
        else
        {
            _jumpAudio = "EnemyJump";
            Jump();
            SetAnimatorAndPlaySFX();
        }
    }

    // Setup for Player after 1s
    private IEnumerator SetupForPlayer()
    {
        yield return new WaitForSeconds(1f);
        Jump();
        SetAnimatorAndPlaySFX();
    }

    // Calculate jump force and jump
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Jump"))
        {
            if (canJump)
            {
                CalCulateJumpForce();
                Jump();
                if (_jumpForce != 0)
                {
                    SetAnimatorAndPlaySFX();
                }
            }
            else
            {
                _jumpIndexes.Dequeue();
            }
        }
        if (collision.gameObject.CompareTag("Teleport") && !canJump)
        {
            _player.transform.position = new Vector3(_player.transform.position.x, collision.transform.position.y - 3f + 0.3f, _player.transform.position.z);
            canJump = true;
        }
    }

    // Play Animate and SFX
    private void SetAnimatorAndPlaySFX()
    {
        _animator.SetTrigger("Jump");
        AudioManager.Instance.PlaySFX(_jumpAudio);
    }

    // Jump
    private void Jump()
    {
        _rb.AddForce(new Vector2(0f, _jumpForce), ForceMode2D.Impulse);
    }

    // Get Value from Queue and Calculate Jump Force
    private void CalCulateJumpForce()
    {
        int jumpIndex = _jumpIndexes.Dequeue();
        if (jumpIndex >= 0) _jumpForce = _jumpForceUpLevel[jumpIndex];
        else _jumpForce = _jumpForceDownLevel[Mathf.Abs(jumpIndex)];
    }

    // Place for Ground Management to update index for Queue
    public void UpdateIndex(int indexDistance)
    {
        _jumpIndexes.Enqueue(indexDistance);
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("EndGround"))
        {
            canJump = false;
        }
    }

}
