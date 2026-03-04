using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AlienPatrollingState : StateMachineBehaviour
{
    float _timer;
    [SerializeField] private float _patrollingTime = 10f;
    
    Transform _player;
    NavMeshAgent _agent;
    
    [SerializeField]private float _patrolSpeed = 2f;
    [HideInInspector]public float _detectionRadius = 18f;
    
    List<Transform> waypointsList = new List<Transform>();

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        _player = GameObject.FindGameObjectWithTag("Player").transform;
        _agent = animator.GetComponent<NavMeshAgent>();
        _agent.speed = _patrolSpeed;
        _timer = 0;
        
        GameObject waypointCluster = GameObject.FindGameObjectWithTag("Waypoints");
        waypointsList.Clear();
        foreach (Transform waypoint in waypointCluster.transform)
        {
            waypointsList.Add(waypoint);
        }
        
        if (waypointsList.Count > 0 && _agent.isActiveAndEnabled && _agent.isOnNavMesh)
        {
            MoveToRandomWaypoint();
        }
    }
    
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (SoundManager.Instance.alienChannel.isPlaying == false)
        {
            SoundManager.Instance.alienChannel.clip = SoundManager.Instance.alienWalking;
            SoundManager.Instance.alienChannel.PlayDelayed(1f);
        }
        
        if (_agent != null && _agent.isActiveAndEnabled && _agent.isOnNavMesh)
        {
            if (_agent.remainingDistance <= _agent.stoppingDistance)
            {
                MoveToRandomWaypoint();
            }
        }

        _timer += Time.deltaTime;
        if (_timer >= _patrollingTime)
        {
            animator.SetBool("isPatrolling", false);
        }
        
        foreach (Player member in SquadManager.Instance.squadMembers)
        {
            if (member == null || member.HP <= 0) continue;
            float d = Vector3.Distance(animator.transform.position, member.transform.position);
            if (d < _detectionRadius)
            {
                animator.SetBool("isChasing", true);
                break; 
            }
        }
    }
    
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (_agent != null && _agent.isActiveAndEnabled && _agent.isOnNavMesh)
        {
            _agent.SetDestination(_agent.transform.position);
        }
        SoundManager.Instance.alienChannel.Stop();
    }
    
    private void MoveToRandomWaypoint()
    {
        int index = Random.Range(0, waypointsList.Count);
        _agent.SetDestination(waypointsList[index].position);
    }
}