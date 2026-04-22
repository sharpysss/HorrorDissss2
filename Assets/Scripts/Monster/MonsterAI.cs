using UnityEngine;
using UnityEngine.AI;

public class MonsterAI : MonoBehaviour
{
    //Gives the Monster different possible states, foundation of State Machine pattern
    public enum MonsterState
    {
        Idle,
        Patrol,
        Suspicious,
        Chase,
        Attack
    }

  [Header("State")]
  public MonsterState currentState = MonsterState.Idle;

   [Header("Detection")]
   public float sightRange = 10f;
   public float attackRange = 2f;
   public float fieldOfView = 90f;
   public LayerMask playerLayer;

   [Header("Patrol")]
   //Possible points the monster can walk too between when is the patrol state
   public Transform[] patrolPoints;
   private int currentPatrolIndex = 0;

  [Header("Speed")]
  public float patrolSpeed = 2f;
  public float chaseSpeed = 5f;

    private NavMeshAgent agent;
    private Transform player;

   private void Awake()
   {
    agent = GetComponent<NavMeshAgent>();
    //Finds gameobject tagged "Player" stores its transform in player
    player = GameObject.FindGameObjectWithTag("Player").transform;
   }

    private void Update()
    {
        //Switch statements to control the monsters state and enable unity to check what state is present
         switch (currentState)
        {
            case MonsterState.Idle:
             HandleIdle();
             break;
            case MonsterState.Patrol:
              HandlePatrol();
              break;
            case MonsterState.Suspicious:
            HandleSuspicious();
            break;
            case MonsterState.Chase:
            HandleChase();
            break;
            case MonsterState.Attack:
            HandleAttack();
            break;
        
     
        }
}

    private void HandleIdle()
    {
        if(CanSeePlayer())
        {
            ChangeState(MonsterState.Chase);
        }
        else{
            ChangeState(MonsterState.Patrol);
        }
    }

    private void HandlePatrol()
    {
        agent.speed = patrolSpeed;
        if(patrolPoints.Length ==0) return;

        if(agent.remainingDistance < 0.5f)
        {
            currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
            agent.SetDestination(patrolPoints[currentPatrolIndex].position);
        }
        if (CanSeePlayer())
        {
            ChangeState(MonsterState.Chase);
        }
    }

    private void HandleSuspicious()
    {
        //Monster moves towards player last known position at patrol speed
        agent.speed = patrolSpeed;
        agent.SetDestination(player.position);
        if(CanSeePlayer())
        {
            ChangeState(MonsterState.Chase); //If the player is seen then monster speeds up at chase speed
        }
    }

    private void HandleChase()
    {
        agent.speed = chaseSpeed;
        agent.SetDestination(player.position);
        
        TensionController.Instance.SetTension(0.8f);

        if(Vector3.Distance(transform.position, player.position) <= attackRange)
        {
            ChangeState(MonsterState.Attack);
        }
        else if (!CanSeePlayer())
        {
            ChangeState(MonsterState.Suspicious);
        }
    }

    private void HandleAttack()
    {
        agent.SetDestination(transform.position);
        transform.LookAt(player);

        TensionController.Instance.SetTension(1f);

        if(Vector3.Distance(transform.position, player.position) > attackRange) //If monster is out of range of attack then reverts back to chase state
        {
            ChangeState(MonsterState.Chase);
        }
    }

   private bool CanSeePlayer()
   {
    Vector3 directionToPlayer = (player.position - transform.position).normalized;
    float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer);

    if(angleToPlayer < fieldOfView / 2f)
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        if(distanceToPlayer <= sightRange)
        {
            //Use of raycasting to make the monster seem intelligent in game recognising walls etc.
            RaycastHit hit;
            if(Physics.Raycast(transform.position, directionToPlayer, out hit, sightRange))
            {
                if(hit.transform == player)
                {
                    return true;
                }
            }
        }
            
        
    }
    return false;
   }

    private void ChangeState(MonsterState newState)
    {
        currentState = newState;
    }
}