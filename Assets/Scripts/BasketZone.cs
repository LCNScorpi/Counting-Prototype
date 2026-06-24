using UnityEngine;

public class BasketZone : MonoBehaviour
{

    private bool isTopTriggerPassed = false;

    // This method will be called by our sensors
    public void BallEnteredTrigger(bool isTopTrigger)
    {

        if (isTopTrigger)
        {
            // The ball went into the top trigger
            isTopTriggerPassed = true;
        }
        else
        {

            // The ball went into the bottom trigger.we check if it went into the top one before that?
            if (isTopTriggerPassed)
            {
                GoalScored();
            }
            // We reset the flag in any case, since the throw cycle is completed
            isTopTriggerPassed = false;
        }
    }

    private void GoalScored()
    {
        Debug.Log("You scored! clear goal from top to bottom");
        //We will add the score here in the future

        // Calling the addition of points via the Singleton!
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(1);
        }
    }

    public void ResetTrigger()
    {
        // If the ball flew away and the player missed, we reset the status after 2 seconds,
        // so as not to break the next throw
        isTopTriggerPassed = false;
    }


}
