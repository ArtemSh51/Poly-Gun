using UnityEngine;
using UnityEngine.Pool;

public abstract class Spawner<T> : MonoBehaviour where T : Component
{
    [SerializeField] private int _defaultCount;
    [SerializeField] private int _maxSize;

    protected ObjectPool<T> _pool;

    protected virtual void Awake()
    {
        _pool = new ObjectPool<T>
        (
            createFunc: CreateItem,
            actionOnGet: OnGetItem,
            actionOnRelease: OnReleaseItem,
            actionOnDestroy: OnDestroyItem,
            collectionCheck: true,
            defaultCapacity: _defaultCount,
            maxSize: _maxSize
        );
    }

    protected abstract T CreateItem();

    protected virtual void OnGetItem(T item)
    {
        item.transform.rotation = transform.rotation;
        item.gameObject.SetActive(true);
    }

    protected virtual void OnReleaseItem(T item)
    {
        item.gameObject.SetActive(false);
        item.transform.position = Vector3.zero;

        if (item.TryGetComponent(out Rigidbody rigidbody))
        {
            rigidbody.velocity = Vector3.zero;
            rigidbody.angularVelocity = Vector3.zero;
        }
    }

    protected virtual void OnDestroyItem(T item)
    {
        Destroy(item.gameObject);
    }
}