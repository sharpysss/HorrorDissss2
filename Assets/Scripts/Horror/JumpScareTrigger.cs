using UnityEngine;

public class JumpScareTrigger : MonoBehaviour

{
    //Tracks if trigger has been already fired, prevents repeats
    private bool isTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        //Check if it is the player entering the trigger
        if(other.CompareTag("Player") && !isTriggered)
        {
            isTriggered = true;
            //Fire the jump scare via singleton
            JumpScareManager.Instance.TriggerJumpScare();
        }
    }
}
