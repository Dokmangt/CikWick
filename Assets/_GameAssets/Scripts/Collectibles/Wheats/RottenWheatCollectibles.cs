using UnityEngine;

public class RottenWheatCollectibles : MonoBehaviour,ICollectibles
{
   [SerializeField] private WheatDesignSO _wheatDesignSO;

    public void Collects(PlayerController playerController)
    {
         playerController.SetMovementSpeed(_wheatDesignSO._incraseDecreaseMultiplier, _wheatDesignSO._resetBoostDuration);
        Destroy(gameObject);
    }
}
