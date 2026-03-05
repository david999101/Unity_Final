using UnityEngine;
using UnityEngine.AI;

public class TeammateAI : MonoBehaviour
{
    [Header("AI Settings")]
    [SerializeField] private float _detectionRange = 25f;
    [SerializeField] private float _shootingRange = 15f;
    [SerializeField] private Transform _activePlayer;
    private Animator _animator;
    
    private NavMeshAgent _agent;
    private Weapon _weapon;
    private Enemy _targetEnemy;

    void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
        _weapon = GetComponentInChildren<Weapon>();
        _animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (_animator != null)
        {
            float velocity = _agent.velocity.magnitude;
            _animator.SetBool("isMoving", velocity > 0.1f);
        }
        FindNearestEnemy();

        if (_targetEnemy != null)
        {
            float distance = Vector3.Distance(transform.position, _targetEnemy.transform.position);

            if (distance <= _shootingRange)
            {
                _agent.isStopped = true;
                LookAtTarget(_targetEnemy.transform.position);
                _weapon.FireWeapon(_targetEnemy.transform);
            }
            else if (distance <= _detectionRange)
            {
                _agent.isStopped = false;
                _agent.SetDestination(_targetEnemy.transform.position);
            }
        }
        else
        {
            FollowActivePlayer();
        }
    }

    private void FindNearestEnemy()
    {
        Enemy[] allEnemies = GameObject.FindObjectsOfType<Enemy>();
        float closestDistance = _detectionRange;
        _targetEnemy = null;

        foreach (Enemy e in allEnemies)
        {
            if (e.isDead) continue;
            float dist = Vector3.Distance(transform.position, e.transform.position);
            if (dist < closestDistance)
            {
                closestDistance = dist;
                _targetEnemy = e;
            }
        }
    }

    private void LookAtTarget(Vector3 targetPos)
    {
        Vector3 direction = (targetPos - transform.position).normalized;
        direction.y = 0;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 10f);
    }

    private void FollowActivePlayer()
    {
        int activeIdx = SquadManager.Instance.currentActiveIndex;
        Transform leader = SquadManager.Instance.squadMembers[activeIdx].transform;

        if (leader != transform)
        {
            _agent.isStopped = false;
            _agent.SetDestination(leader.position + new Vector3(2, 0, 2));
        }
    }
}
