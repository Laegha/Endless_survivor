using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PointsManager : MonoBehaviour
{
    int _gatheredPoints;
    static PointsManager instance;
    public int GatheredPoints { get { return _gatheredPoints; } }
    public static PointsManager pm
    {
        get { return  instance; }
    }
    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        EnemySpawnManager.esm.OnEnemySpawned += (enemyControl) => enemyControl.EnemyHP.OnDeath += AddPoints;
    }
    void AddPoints(EnemyControl killedEnemy)
    {
        _gatheredPoints += ScalingFunctions.PointsFromEnemy(killedEnemy);
        Debug.Log("PPOINTS " + _gatheredPoints);
    }
}
