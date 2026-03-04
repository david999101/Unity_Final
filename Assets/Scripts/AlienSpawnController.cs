using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class AlienSpawnController : MonoBehaviour
{
    [SerializeField] private int _initialAliensPerWave = 5; 
    private int _currentAliensPerWave;
    [SerializeField] private float _spawnDelay = 0.5f; 
    private int _currentWave;
    [SerializeField] private float _waveCooldown = 10f;
    [SerializeField] private int _initialAlienDamage = 10;
    [SerializeField] private int _increasedAliensCount = 2;
    [SerializeField] private int _bonusDamage = 10;
    [SerializeField] private float _initialAlienSpeed = 6f;
    [SerializeField] private float _bonusSpeed = 1f;
    [SerializeField] private float _initialDetectionRadius = 20f;
    [SerializeField] private float _bonusDetectionRadius = 20f;
    [SerializeField] private float _initialDetectionRadius2 = 20f;
    [SerializeField] private float _bonusDetectionRadius2 = 20f;
    [SerializeField] private float _initialStopChasingDistance = 25f;
    [SerializeField] private float _bonusChasingDistance = 20f; 
    private bool _inCooldown; 
    private float _cooldownCounter = 0; 
    [SerializeField]private List<Enemy> _currentEnemies;
    [SerializeField] private GameObject _alienPrefab;
    [SerializeField] TextMeshProUGUI _waveOverUGUI;
    [SerializeField] TextMeshProUGUI _cooldownCounterUGUI;
    [SerializeField] private TextMeshProUGUI _currentWaveUGUI;
    private bool _isSpawning;

    private void Start()
    {
        Alien alienScript = _alienPrefab.GetComponent<Alien>();
        if (alienScript != null && _currentAliensPerWave == 0)
        {
            alienScript._alienDamage = _initialAlienDamage;
        }
        _currentAliensPerWave = _initialAliensPerWave;
        GlobalReferences.Instance.waveNumber = _currentWave;
        StartNextWave();
    }

    private void StartNextWave()
    {
        _currentEnemies.Clear();
        _currentWave++;
        GlobalReferences.Instance.waveNumber = _currentWave;
        _currentWaveUGUI.text = "Wave: " + _currentWave.ToString();
        StartCoroutine(SpawnWave());
    }

    private IEnumerator SpawnWave()
    {
        _isSpawning = true;
        for (int i = 0; i < _currentAliensPerWave; i++)
        {
            Vector3 spawnOffset = new Vector3(Random.Range(-1f,1f), 0f, Random.Range(-1f, 1f));
            Vector3 spawnPosition = transform.position +  spawnOffset;
            
            var alien = Instantiate(_alienPrefab, spawnPosition, Quaternion.identity);
            
            Enemy enemyScript = alien.GetComponent<Enemy>();
            
            _currentEnemies.Add(enemyScript);
            
            Animator animator = alien.GetComponent<Animator>();
            var chaseState = animator.GetBehaviours<AlienChaseState>();
            var idleState = animator.GetBehaviours<AlienIdleState>();
            var patrollingState = animator.GetBehaviours<AlienPatrollingState>();

            if (chaseState.Length > 0 && idleState.Length > 0 && patrollingState.Length > 0)
            {
                if (_currentWave == 0)
                {
                    chaseState[0]._chasesSpeed = _initialAlienSpeed;
                    chaseState[0]._stopChasingDistance = _initialStopChasingDistance;
                    idleState[0]._detectionRadius = _initialDetectionRadius;
                    patrollingState[0]._detectionRadius = _initialDetectionRadius2;
                }
                else
                {
                    {
                        chaseState[0]._chasesSpeed = _initialAlienSpeed + (_currentWave * _bonusSpeed);
                        idleState[0]._detectionRadius +=  (_currentWave * _bonusDetectionRadius);
                        patrollingState[0]._detectionRadius = _initialDetectionRadius2 +  (_currentWave * _bonusDetectionRadius2);
                        chaseState[0]._stopChasingDistance += (_currentWave * _bonusChasingDistance);
                    }
                }
            }

            
            yield return new WaitForSeconds(_spawnDelay);
        }
        _isSpawning = false;
    }
    

    private void Update()
    {
        _currentEnemies.RemoveAll(item => item == null);
        
        int aliveCount = 0;
        foreach (Enemy e in _currentEnemies)
        {
            if (!e.isDead) aliveCount++;
        }
        
        if (_currentWave > 0 && !_inCooldown && !_isSpawning && aliveCount == 0)
        {
            StartCoroutine(WaveCooldown());
        }
        
        if (_inCooldown)
        {
            _cooldownCounter -= Time.deltaTime;
            _cooldownCounterUGUI.text = Mathf.Max(0, _cooldownCounter).ToString("F0");
        }
        else
        {
            _cooldownCounter = _waveCooldown;
        }
    }
    
    private IEnumerator WaveCooldown()
    {
        _inCooldown = true;
        _waveOverUGUI.gameObject.SetActive(true);
        
        
        yield return new WaitForSeconds(_waveCooldown);
        _inCooldown = false;
        _waveOverUGUI.gameObject.SetActive(false);
        _currentAliensPerWave += _increasedAliensCount;
        Alien alienScript = _alienPrefab.GetComponent<Alien>();
        if (alienScript != null)
        {
            alienScript._alienDamage += _bonusDamage;
        }
        StartNextWave();
    }
    
}
