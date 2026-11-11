using UnityEngine;

public class Hit : MonoBehaviour
{
    [SerializeField]
    private GameObject _explodeObject;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameOver();
        }
        if (collision.gameObject.CompareTag("Bullet"))
        {
            AudioManager.Instance.PlaySFX("ShotExplode");
            SpawnExplode(collision.transform);
            Destroy(collision.gameObject);
            if (!this.gameObject.CompareTag("Robber")) Destroy(gameObject);
        }
        if (collision.gameObject.CompareTag("EndGround"))
        {
            Destroy(gameObject);
        }
    }

    private void GameOver()
    {
        GameOver gameOverManagement = GameObject.FindGameObjectWithTag("GameOver").GetComponent<GameOver>();
        StopAllCoroutines();
        DestroyAllEnemy();
        Time.timeScale = 0;
        gameOverManagement.PlayGameOverSound();
        gameOverManagement.SetActivePopupMenu(true);
        gameOverManagement.SetActiveObjects(false);
    }

    private void SpawnExplode(Transform transform)
    {
        GameObject explodeObject = Instantiate(_explodeObject, transform.position, transform.rotation);
        explodeObject.SetActive(true);
    }

    private void OnDisable()
    {
        Destroy(gameObject);
    }

    private void DestroyAllEnemy()
    {
        GameObject[] enemySp = GameObject.FindGameObjectsWithTag("EnemySp");
        if (enemySp.Length != 0)
        {
            foreach (GameObject enemy in enemySp)
            {
                Destroy(enemy);
            }
        }
    }
}
