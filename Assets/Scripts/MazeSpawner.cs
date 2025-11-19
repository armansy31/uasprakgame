using UnityEngine;
using System.Collections.Generic;

public class MazeSpawner : MonoBehaviour
{
    public static MazeSpawner Instance;

    public List<Transform> spawnPoints;
    public GameObject hijaiyahPrefab;

    private List<GameObject> spawnedLetters = new List<GameObject>();

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        RespawnLetters();
    }

    public void RespawnLetters()
    {
        // 🔥 Hapus huruf lama dengan null check
        for (int i = spawnedLetters.Count - 1; i >= 0; i--)
        {
            if (spawnedLetters[i] != null)
            {
                Destroy(spawnedLetters[i]);
            }
        }

        // Kosongkan list setelah destroy
        spawnedLetters.Clear();

        // 🔥 Spawn ulang huruf baru
        for (int i = 0; i < GameManager.Instance.lettersNeeded; i++)
        {
            Transform point = spawnPoints[Random.Range(0, spawnPoints.Count)];

            if (hijaiyahPrefab != null)
            {
                GameObject newLetter = Instantiate(hijaiyahPrefab, point.position, Quaternion.identity);
                spawnedLetters.Add(newLetter);
            }
            else
            {
                Debug.LogError("❌ hijaiyahPrefab belum di-assign ke MazeSpawner!");
            }
        }

        Debug.Log("✅ Respawn huruf success tanpa error.");
    }
}
