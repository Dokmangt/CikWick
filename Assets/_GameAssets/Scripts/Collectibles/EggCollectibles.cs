using UnityEngine;

public class EggCollectibles : MonoBehaviour, ICollectibles
{
    private bool _isCollected;

    private void Awake()
    {
        Collider[] colliders = GetComponents<Collider>();
        if (colliders.Length == 0)
        {
            SphereCollider sphereCollider = gameObject.AddComponent<SphereCollider>();
            Transform visual = transform.Find("EggVisual");
            if (visual != null)
            {
                sphereCollider.center = transform.InverseTransformPoint(visual.position);
            }

            colliders = new Collider[] { sphereCollider };
        }

        foreach (Collider eggCollider in colliders)
        {
            eggCollider.isTrigger = true;
        }
    }

    public void Collects(PlayerController playerController)
    {
        if (_isCollected)
        {
            return;
        }

        _isCollected = true;
        GameManager.Instance.OnEggCollected();
        Destroy(gameObject);
    }
}
