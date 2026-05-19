using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform spawnPoint;
    public ObstacleObjectPool obstacleObjectPool;

    void Start()
    {
        InvokeRepeating(nameof(Spawn), 0, 2f);
    }

    void Spawn()
    {
        // 1.18 stop moving left when the game is over
        GameObject player = GameObject.Find("Player");
        bool isGameOver = player.GetComponent<PlayerController>().gameOver;
        if (isGameOver)
        {
            return;
        }

        int obstacleType = Random.Range(0, 3);

        GameObject obstacle = obstacleObjectPool.Acquire(obstacleType);

        if (obstacle == null)
        {
            return;
        }

        obstacle.transform.position = new Vector3(
            spawnPoint.position.x,
            spawnPoint.position.y,
            player.transform.position.z
        );
    }
}