using UnityEngine;

public sealed class LootboxContainer : MonoBehaviour
{
    [SerializeField]
    private bool _drawGizmos = true;

    [SerializeField]
    private Transform[] _spawnPoints;

    [SerializeField]
    private PickableItemView _prefab;

    [ContextMenu(nameof(SpawnItems))]
    private void SpawnItems()
    {
        var container = transform;

        for (int i = 0; i < _spawnPoints.Length; i++)
        {
            var point = _spawnPoints[i];
            var item = Instantiate(_prefab, point.position, point.rotation, container);
        }
    }


    [ContextMenu(nameof(DeleteItems))]
    private void DeleteItems()
    {
        var container = transform;

        var items = container.GetComponentsInChildren<PickableItemView>();

        for (int i = 0; i < items.Length; i++)
        {
            var item = items[i];
            DestroyImmediate(item.gameObject);
        }
    }

    private void OnDrawGizmos()
    {
        if (!_drawGizmos)
        {
            return;
        }

        Gizmos.color = Color.blue;

        for (int i = 0; i < _spawnPoints.Length; i++)
        {
            var point = _spawnPoints[i];
            Gizmos.DrawWireSphere(point.position, 0.1f);
        }
    }
}
