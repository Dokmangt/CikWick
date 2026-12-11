using UnityEngine;

public class HolyWheatCollectibles : MonoBehaviour,ICollectibles
{
     [SerializeField] private WheatDesignSO _wheatDesignSO;
   
   public void Collects(PlayerController playerController)
    {
        playerController.SetJumpForce(_wheatDesignSO._incraseDecreaseMultiplier, _wheatDesignSO._resetBoostDuration);
        Destroy(gameObject);
    }
}
