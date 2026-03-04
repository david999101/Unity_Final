using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField] private int HP = 100;
    private Animator _animator;
    private NavMeshAgent _agent;
    public bool isDead;

    void Start()
    {
        _animator = GetComponent<Animator>();
        _agent = GetComponent<NavMeshAgent>();
    }

    public void TakeDamage(int damage)
    {
        HP -= damage;

        if (HP <= 0 && !isDead)
        {
            isDead = true; 
            _animator.SetBool("isChasing", false);
            _animator.SetBool("isAttacking", false);
            _animator.SetBool("isPatrolling", false);
            _animator.ResetTrigger("DAMAGE");
            _animator.SetTrigger("DEATH");
            
            if (_agent != null)
            {
                _agent.isStopped = true;
                _agent.enabled = false;
            }

            SoundManager.Instance.alienChannel2.PlayOneShot(SoundManager.Instance.alienDeath);
            StartCoroutine(RemoveEnemy());
        }
        else if (!isDead)
        {
            _animator.SetTrigger("DAMAGE");
            SoundManager.Instance.alienChannel2.PlayOneShot(SoundManager.Instance.alienHurt);
        }
    }

    private IEnumerator RemoveEnemy()
    {
        yield return new WaitForSeconds(3f);
        Destroy(gameObject);
    }
}