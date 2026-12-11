using UnityEngine;

public class Playerİnter : MonoBehaviour
{
    private PlayerController _playercontroller;

    void Awake()
    {
        _playercontroller = GetComponent<PlayerController>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<ICollectibles>(out var collectible))
        {
            collectible.Collects(_playercontroller);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent<IBoostable>(out var boostable))
        {
            boostable.Boost(_playercontroller);
        }
    }
}
