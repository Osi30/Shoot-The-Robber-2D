using System.Collections;
using UnityEngine;

public class Ground : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed = 5f;
    [SerializeField]
    private float limit = 1f;
    [SerializeField]
    private Transform _endPosition;

    // Delay 1s if this Ground is belong to Player
    private void Start()
    {
        if (gameObject.transform.parent.CompareTag("PGround"))
        {
            StartCoroutine(Delay());
        }
    }

    // Set moveSpeed to 5 after 1s
    private IEnumerator Delay()
    {
        yield return new WaitForSeconds(1f);
        moveSpeed = 5f;
    }

    // Call the Move Method
    private void Update()
    {
        if (_endPosition != null) MoveToEndPos(Distance());
    }

    // Return Distance btw this and End Pos
    private float Distance()
    {
        return Vector2.Distance(transform.position, _endPosition.position);
    }
    
    // If Distance > 1 ? MoveToward End Pos : Destroy Ground Obj
    private void MoveToEndPos(float distance)
    {
        if (distance > limit) transform.parent.position = Vector2.MoveTowards(transform.parent.position, _endPosition.position, moveSpeed * Time.deltaTime);
        else Destroy(transform.parent.gameObject);
    }

    // Place for Ground Manamgement to set End Pos
    public void UpdateEndPositions(Transform endPosition)
    {
        _endPosition = endPosition;
    }
}
