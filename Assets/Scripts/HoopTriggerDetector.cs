using UnityEngine;

public class HoopTriggerDetector : MonoBehaviour
{

    [Header("Trigger Settings")]
    public bool isTopTrigger; // Set true for the top one, false for the bottom one
    public BasketZone basketZone; // Link to the parent brain

    private void OnTriggerEnter(Collider other)
    {
        //// We check that it was the ball that flew into us
        if (other.CompareTag("Ball"))
        {
            if(basketZone != null)
            {
                basketZone.BallEnteredTrigger(isTopTrigger);
            }
        }
    }
    
}
