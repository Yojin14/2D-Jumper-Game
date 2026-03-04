using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Spawns platforms infinitely upward. Direction is UP. Keeps a buffer of platforms above the player.
/// </summary>
public class PlatformSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private GameObject platformPrefab;

    [Header("Spawn")]
    [SerializeField] private float platformSpacing = 3f;
    [SerializeField] private float spawnHeightAbovePlayer = 15f;
    [SerializeField] private float despawnHeightBelowPlayer = -10f;
    [SerializeField] private float horizontalSpread = 4f;

    private float _nextSpawnY;
    private readonly List<GameObject> _platforms = new List<GameObject>();

    private void Start()
    {
        if (player == null) player = FindFirstObjectByType<JumperCharacterController>()?.transform;
        if (player == null) return;

        _nextSpawnY = player.position.y;
        SpawnBatch();
    }

    private void Update()
    {
        if (player == null) return;

        while (_nextSpawnY < player.position.y + spawnHeightAbovePlayer)
            SpawnPlatform();

        for (int i = _platforms.Count - 1; i >= 0; i--)
        {
            if (_platforms[i] == null) { _platforms.RemoveAt(i); continue; }
            if (_platforms[i].transform.position.y < player.position.y + despawnHeightBelowPlayer)
            {
                Destroy(_platforms[i]);
                _platforms.RemoveAt(i);
            }
        }
    }

    private void SpawnBatch()
    {
        for (int i = 0; i < 8; i++)
            SpawnPlatform();
    }

    private void SpawnPlatform()
    {
        float x = Random.Range(-horizontalSpread, horizontalSpread);
        Vector3 pos = new Vector3(x, _nextSpawnY, 0f);
        GameObject p = platformPrefab != null
            ? Instantiate(platformPrefab, pos, Quaternion.identity, transform)
            : CreateDefaultPlatform(pos);
        _platforms.Add(p);
        _nextSpawnY += platformSpacing;
    }

    private GameObject CreateDefaultPlatform(Vector3 pos)
    {
        var go = new GameObject("Platform");
        go.transform.SetParent(transform);
        go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = CreateSquareSprite();
        sr.color = new Color(0.3f, 0.6f, 0.9f);
        var col = go.AddComponent<BoxCollider2D>();
        col.size = Vector2.one * 2f;
        go.layer = LayerMask.NameToLayer("Default");
        return go;
    }

    private static Sprite CreateSquareSprite()
    {
        var tex = new Texture2D(4, 4);
        for (int y = 0; y < 4; y++)
            for (int x = 0; x < 4; x++)
                tex.SetPixel(x, y, Color.white);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f));
    }
}
