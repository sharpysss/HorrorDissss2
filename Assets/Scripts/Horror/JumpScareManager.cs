using UnityEngine;
using System.Collections;

public class JumpScareManager : MonoBehaviour
{
    public static JumpScareManager Instance{get; private set;}
  //Creates section in the Inspector 
    [Header("Jump Scare Settings")]
    public AudioSource jumpScareAudio;
    public AudioClip jumpScareSound;
    public Animator jumpScareAnimator;
    //Sets length of the jumpscare
    public float scareDuration = 2f;
    public float scareCooldown = 10f;
    private float lastScareTime = -10f;
   //Prevents multiple jumpscares triggering
    private bool isScaring = false;
   

   private void Awake()
   {
    if(Instance != null && Instance != this)
    {
        Destroy(gameObject);
        return;
    }
    Instance = this;
   }

   public void TriggerJumpScare()
   {
     //If the jumpscare is not happening runs the Coroutine, also checks if the scare cooldown is active
    
    if (!isScaring && Time.time > lastScareTime + scareCooldown)
    {
        StartCoroutine(JumpScareSequence());
    }
   }

    private IEnumerator JumpScareSequence()
    {  
        //Jumpscare is active, no duplicates can trigger
        isScaring = true;

        if(jumpScareAudio != null && jumpScareSound != null)
        {
            jumpScareAudio.PlayOneShot(jumpScareSound);
        }
        if (jumpScareAnimator != null)
        {
            jumpScareAnimator.SetTrigger("Scare");
        }
        //Sets Tension to maximum;Singleton and Observer patterns working cohesively
        TensionController.Instance.SetTension(1f);
        //Pauses execution for the set duration of the scare 
        yield return new WaitForSeconds(scareDuration);

        TensionController.Instance.DecreaseTension(0.5f);
        isScaring = false;
        lastScareTime = Time.time;
    }
}
