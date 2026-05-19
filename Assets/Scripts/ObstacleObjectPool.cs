using System.Collections.Generic;
using UnityEngine;

public class ObstacleObjectPool : MonoBehaviour
{
    public GameObject obstacleBarrelPrefab;
    public GameObject obstacleBarrierPrefab;
    public GameObject obstacleStoneWallPrefab;
    public int poolSize = 10;

    private List<GameObject> obstacleBarrelPool;
    private List<GameObject> obstacleBarrierPool;
    private List<GameObject> obstacleStoneWallPool;

    void Awake()
    {
        obstacleBarrelPool = new List<GameObject>();
        obstacleBarrierPool = new List<GameObject>();
        obstacleStoneWallPool = new List<GameObject>();

        for (int i = 0; i < poolSize; i++)
        {
            GameObject barrel = Instantiate(obstacleBarrelPrefab);
            barrel.SetActive(false);
            obstacleBarrelPool.Add(barrel);

            GameObject barrier = Instantiate(obstacleBarrierPrefab);
            barrier.SetActive(false);
            obstacleBarrierPool.Add(barrier);

            GameObject stoneWall = Instantiate(obstacleStoneWallPrefab);
            stoneWall.SetActive(false);
            obstacleStoneWallPool.Add(stoneWall);
        }
    }

    public GameObject Acquire(int obstacleType)
    {
        GameObject obstacle = null;

        if (obstacleType == 0)
        {
            if (obstacleBarrelPool.Count > 0)
            {
                obstacle = obstacleBarrelPool[0];
                obstacleBarrelPool.RemoveAt(0);
            }
            else
            {
                obstacle = Instantiate(obstacleBarrelPrefab);
            }
        }
        else if (obstacleType == 1)
        {
            if (obstacleBarrierPool.Count > 0)
            {
                obstacle = obstacleBarrierPool[0];
                obstacleBarrierPool.RemoveAt(0);
            }
            else
            {
                obstacle = Instantiate(obstacleBarrierPrefab);
            }
        }
        else if (obstacleType == 2)
        {
            if (obstacleStoneWallPool.Count > 0)
            {
                obstacle = obstacleStoneWallPool[0];
                obstacleStoneWallPool.RemoveAt(0);
            }
            else
            {
                obstacle = Instantiate(obstacleStoneWallPrefab);
            }
        }

        MoveLeft moveLeft = obstacle.GetComponent<MoveLeft>();
        moveLeft.obstacleObjectPool = this;
        moveLeft.obstacleType = obstacleType;

        obstacle.SetActive(true);

        return obstacle;
    }

    public void Release(GameObject obstacle, int obstacleType)
    {
        obstacle.SetActive(false);

        if (obstacleType == 0)
        {
            obstacleBarrelPool.Add(obstacle);
        }
        else if (obstacleType == 1)
        {
            obstacleBarrierPool.Add(obstacle);
        }
        else if (obstacleType == 2)
        {
            obstacleStoneWallPool.Add(obstacle);
        }
    }
}