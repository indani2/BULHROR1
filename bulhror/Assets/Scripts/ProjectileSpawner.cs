using UnityEngine;

public class ProjectileSpawner : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform player;
    public Transform[] spawnPoints;
    public float spawnDelay = 1.5f;

    void Start()
    {
        InvokeRepeating("SpawnProjectile", 1f, spawnDelay);
    }

    void SpawnProjectile()
    {
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        GameObject proj = Instantiate(projectilePrefab, spawnPoint.position, Quaternion.identity);

        Vector2 direction = (player.position - spawnPoint.position);
        proj.GetComponent<Projectile>().SetDirection(direction);
    }
}