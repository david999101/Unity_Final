using UnityEngine;
using UnityEngine.AI;

public class AlienChaseState : StateMachineBehaviour
{
    NavMeshAgent _agent;
    [HideInInspector]public float _chasesSpeed;
    [HideInInspector]public float _stopChasingDistance;
    [SerializeField] private float _attackingDistance = 2.5f;
    
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        _agent = animator.GetComponent<NavMeshAgent>();
        _agent.speed = _chasesSpeed;
    }
    
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (SoundManager.Instance.alienChannel.isPlaying == false)
        {
            SoundManager.Instance.alienChannel.PlayOneShot(SoundManager.Instance.alienChase);
        }
        
        Transform target = null;
        float minCritterDist = Mathf.Infinity;
        foreach (Player p in SquadManager.Instance.squadMembers)
        {
            if (p == null || p.HP <= 0) continue; 
            float d = Vector3.Distance(animator.transform.position, p.transform.position);
            if (d < minCritterDist) { minCritterDist = d; target = p.transform; }
        }

        if (target != null && _agent != null && _agent.isActiveAndEnabled && _agent.isOnNavMesh)
        {
            _agent.SetDestination(target.position);
            animator.transform.LookAt(target);

            float distance = Vector3.Distance(target.position, animator.transform.position);

            if (distance > _stopChasingDistance)
            {
                animator.SetBool("isChasing", false);
                return;
            }
            
            if (distance < _attackingDistance)
            {
                animator.SetBool("isAttacking", true);
            }
        }
    }
    
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (_agent != null && _agent.isActiveAndEnabled && _agent.isOnNavMesh)
        {
            _agent.SetDestination(animator.transform.position);
        }
        SoundManager.Instance.alienChannel.Stop();
    }
}