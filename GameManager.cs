using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public Transform spawnPoint;
    public GameObject playerPrefab;

    void Awake() => Instance = this;

    public void SpawnNewPlayerAndDestroyOld(GameObject old)
    {
        Instantiate(playerPrefab, spawnPoint.position, Quaternion.identity);
        Destroy(old);
    }
}
