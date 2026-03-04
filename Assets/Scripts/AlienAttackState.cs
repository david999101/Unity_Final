using UnityEngine;
using UnityEngine.AI;

public class AlienAttackState : StateMachineBehaviour
{
    Transform _target; 
    NavMeshAgent _agent;
    
    [SerializeField] float _stopAttackingDistance = 2.5f;
    
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        _agent = animator.GetComponent<NavMeshAgent>();
        _target = GetClosestMember(animator.transform);
    }
    
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (SoundManager.Instance.alienChannel.isPlaying == false)
        {
            SoundManager.Instance.alienChannel.PlayOneShot(SoundManager.Instance.alienAttack);
        }
        
        _target = GetClosestMember(animator.transform);

        if (_target != null)
        {
            LookAtTarget();
            float distanceToTarget = Vector3.Distance(_target.position, animator.transform.position);
            
            if (distanceToTarget > _stopAttackingDistance)
            {
                animator.SetBool("isAttacking", false);
            }
        }
    }

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        SoundManager.Instance.alienChannel.Stop();
    }

    private void LookAtTarget()
    {
        if (_target == null) return;
        Vector3 direction = _target.position - _agent.transform.position;
        _agent.transform.rotation = Quaternion.LookRotation(direction);
        var yRotation = _agent.transform.eulerAngles.y;
        _agent.transform.rotation = Quaternion.Euler(0, yRotation, 0);
    }

    private Transform GetClosestMember(Transform enemy)
    {
        float minCritterDist = Mathf.Infinity;
        Transform closest = null;
        foreach (Player p in SquadManager.Instance.squadMembers)
        {
            if (p == null || p.HP <= 0) continue; 
            float d = Vector3.Distance(enemy.position, p.transform.position);
            if (d < minCritterDist) { minCritterDist = d; closest = p.transform; }
        }
        return closest;
    }
}


