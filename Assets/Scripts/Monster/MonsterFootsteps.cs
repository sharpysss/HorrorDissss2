using UnityEngine;

public class MonsterFootsteps : MonoBehaviour
{
    [Header ("Footstep Settings")]
    public AudioSource footstepSource;
    public AudioClip footstepClip;
    public float walkStepInterval = 0.6f;
    public float chaseStepInterval = 0.3f;

    private MonsterAI monsterAI;
    private float stepTimer = 0f;

    private void Awake()
    {
        monsterAI = GetComponent<MonsterAI>();

    }
    private void Update()
    {
        //Only play when monster is moving
        if(monsterAI.currentState == MonsterAI.MonsterState.Patrol ||
        monsterAI.currentState == MonsterAI.MonsterState.Chase ||
        monsterAI.currentState == MonsterAI.MonsterState.Suspicious)
        {
            //Use faster interval when chasing
            float interval = monsterAI.currentState == MonsterAI.MonsterState.Chase 
            ? chaseStepInterval
            : walkStepInterval;
            stepTimer += Time.deltaTime;

            if(stepTimer >= interval)
            {
                PlayFootstep();
                stepTimer = 0f;
            }
        }
        else
        {
            //Reset timer when not moving
            stepTimer = 0f;

        }
    }
        private void PlayFootstep()
        {
            if (footstepSource != null && footstepClip != null)
            {
                footstepSource.PlayOneShot(footstepClip);
            }
        }
        
    
}