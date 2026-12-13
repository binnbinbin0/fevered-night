using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Enemy enemy;
    [SerializeField] private Transform target;
    [SerializeField] private Statue statue;
    [SerializeField] private LayerMask collisionLayer;

    private void Awake()
    {
        StartCoroutine(SpawnCycle());
    }
    private IEnumerator SpawnCycle()
    {
        yield return new WaitForSeconds(Random.Range(3,8));
        Enemy currentEnemy = Instantiate(enemy, transform.position, Quaternion.identity);
        currentEnemy.Init(statue, target, collisionLayer);
        StartCoroutine(SpawnCycle());
    }

}
