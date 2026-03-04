using UnityEngine;

public class AlienIdleState : StateMachineBehaviour
{
    float _timer;

    [SerializeField] private float _idleTime = 0f;

    Transform _player;
    
    [HideInInspector]public float _detectionRadius;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        _timer = 0f;
        _player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //transition to patrol state
        _timer += Time.deltaTime;
        if (_timer > _idleTime)
        {
            animator.SetBool("isPatrolling", true);
        }
        
        foreach (Player member in SquadManager.Instance.squadMembers)
        {
            if (member == null || member.HP <= 0) continue;

            float distanceToMember = Vector3.Distance(animator.transform.position, member.transform.position);
        
            if (distanceToMember < _detectionRadius)
            {
                animator.SetBool("isChasing", true);
                break; 
            }
        }
    }

// OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    // override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    // {
    //     
    // }

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
