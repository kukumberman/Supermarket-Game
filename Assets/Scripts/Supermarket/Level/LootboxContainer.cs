using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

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
        // https://answers.unity.com/questions/630071/keeping-prefab-references-when-creating-an-object.html

        var container = transform;

        for (int i = 0; i < _spawnPoints.Length; i++)
        {
            var point = _spawnPoints[i];

#if UNITY_EDITOR
            var item = PrefabUtility.InstantiatePrefab(_prefab, container) as PickableItemView;
            item.transform.position = point.position;
            item.transform.rotation = point.rotation;
#endif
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
