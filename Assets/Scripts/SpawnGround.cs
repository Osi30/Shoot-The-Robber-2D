using System.Collections.Generic;
using MEC;
using UnityEngine;

public class SpawnGround : MonoBehaviour
{
    [SerializeField]
    private Transform[] startPositions;
    [SerializeField]
    private Transform[] endPositions;
    [SerializeField]
    private GameObject[] groundObject;
    [SerializeField]
    private Sprite[] sprites;
    [SerializeField]
    private DelayTime[] delayTimes;
    [SerializeField]
    private Player[] playerComponents;
    [SerializeField]
    private DifficultManagement difficultManagement;
    private int currentPositionIndex = 1;
    private int previousPositionIndex = 1;
    private int objectIndex = 0;
    private int spriteIndex = 0;

    // Spawn 1 Ground Obj
    private void Start()
    {
        SpawnObject();
    }

    // Instantiate, Set Parent, Set End Pos, Set Sprite, Set Active to Ground Obj
    private void SpawnObject()
    {
        GameObject ground = Instantiate(groundObject[objectIndex], startPositions[currentPositionIndex].position, startPositions[currentPositionIndex].rotation);
        //if (transform.parent.gameObject.activeInHierarchy) ground.transform.SetParent(transform.parent);
        SetEndPosition(ground);
        SetSprite(ground);
        SetEnemy(ground);
        ground.SetActive(true);
    }

    // Set active for enemy 
    private void SetEnemy(GameObject ground)
    {
        int level = Random.Range(0, difficultManagement.GetMaxLevel());
        if (level != 0) ground.transform.Find("EnemySprite").gameObject.SetActive(false);
    }

    // Random Cur Pos, Object, Sprite Index and Set PrevPos to CurPos
    private void RandomIndex()
    {
        previousPositionIndex = currentPositionIndex;
        currentPositionIndex = Random.Range(0, startPositions.Length);
        objectIndex = Random.Range(0, groundObject.Length);
        spriteIndex = Random.Range(0, sprites.Length);
    }

    // Find Component "Ground" from GFX (child - ground obj) and Set End Pos
    private void SetEndPosition(GameObject ground)
    {
        Ground groundComponent = ground.transform.Find("GroundGFX").GetComponent<Ground>();
        groundComponent.UpdateEndPositions(endPositions[currentPositionIndex]);
    }

    // Find Component "SpriteRenderer" from GFX (child - ground obj) and Set Sprite Index
    private void SetSprite(GameObject ground)
    {
        SpriteRenderer spriteRenderer = ground.transform.Find("GroundSprite").GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = sprites[spriteIndex];
    }

    // Random Index, Update Difference Index, Spawn Ground Obj 
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") && collision != null)
        {
            RandomIndex();
            UpdateIndexForPlayer();
            if (previousPositionIndex == currentPositionIndex) SpawnObject();
            else Timing.RunCoroutine(DelaySpawn(RandomDelayTime()).CancelWith(gameObject));
            //StartCoroutine(DelaySpawn(RandomDelayTime()));
        }
    }

    // Update Difference Index Jump for Player
    private void UpdateIndexForPlayer()
    {
        foreach (Player player in playerComponents)
        {
            player.UpdateIndex(currentPositionIndex - previousPositionIndex);
        }
    }

    // Random Delay Time for 2 level of Ground Obj
    private float RandomDelayTime()
    {
        int difference = Mathf.Abs(currentPositionIndex - previousPositionIndex);
        float delayTime = 0;
        switch (difference)
        {
            case 1:
                delayTime = Random.Range(delayTimes[0].minDelayTime, delayTimes[0].maxDelayTime);
                break;
            case 2:
                delayTime = Random.Range(delayTimes[1].minDelayTime, delayTimes[1].maxDelayTime);
                break;
        }
        return delayTime;
    }

    // Spawn Ground Obj after delay
    IEnumerator<float> DelaySpawn(float delayTime)
    {
        yield return Timing.WaitForSeconds(delayTime);
        SpawnObject();
    }
}
