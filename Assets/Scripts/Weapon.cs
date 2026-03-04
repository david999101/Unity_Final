using System;
using System.Collections;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    
    [Header("Shooting")]
    private bool _isShooting, _readyToShoot;
    private bool _allowReset = true;
    [SerializeField] private float _shootingDelay = 0.5f;
    float nextFireTime = 0f;
    [HideInInspector]public bool isPlayerControlled;
    
    [Header("Burst")]
    [SerializeField] private int _bulletsPerBurst = 4;
    [SerializeField] private int _burstBulletsLeft;
    
    [Header("Spread")]
    [SerializeField] private float _spreadIntensity = 0.5f;
    
    [Header("Bullet")]
    [SerializeField]private GameObject _bulletPrefab;
    [SerializeField]private Transform _bulletSpawn;
    [SerializeField]private float _bulletSpeed = 30f;
    [SerializeField]private float _bulletPrefabLifeTime = 3f;

    [Header("Animations")]
    [SerializeField] private GameObject _muzzleEffect;
    [SerializeField] private GameObject _soldier;
    private Animator _animator;

    public enum ShootingMode
    {
        Single,
        Burst,
        Auto
    }

    public ShootingMode _currentShootingMode;

    private void Awake()
    {
        _readyToShoot = true;
        _burstBulletsLeft = _bulletsPerBurst;
        _animator = _soldier.GetComponent<Animator>();
    }
    
    void Update()
    {
        if (_currentShootingMode == ShootingMode.Auto)
        {
            _isShooting = Input.GetKey(KeyCode.Mouse0);
        }
        else if (_currentShootingMode == ShootingMode.Single ||
_currentShootingMode == ShootingMode.Burst)
        {
            _isShooting = Input.GetKeyDown(KeyCode.Mouse0);
        }

        if (_readyToShoot && _isShooting)
        {
            _burstBulletsLeft =  _bulletsPerBurst;
            FireWeapon();
        }
    }
    
    
    public void FireWeapon()
    {
        if (!gameObject.activeInHierarchy) return;

        if (Time.time < nextFireTime) return;
    
        _muzzleEffect.GetComponent<ParticleSystem>().Play();
        _animator.SetTrigger("FIRE");

        SoundManager.Instance.gunShootingSound.Play();
    
        _readyToShoot = false;
        Vector3 shootingDirection = CalculateDirectionAndSpread().normalized;
        
        GameObject bullet = Instantiate(_bulletPrefab, _bulletSpawn.position, Quaternion.identity);
        
        bullet.transform.forward = shootingDirection;
        
        bullet.GetComponent<Rigidbody>().AddForce(shootingDirection * _bulletSpeed, ForceMode.Impulse);
        
        StartCoroutine(DestroyBulletAfterTime(bullet, _bulletPrefabLifeTime));
        
        if (_allowReset)
        {
            Invoke("ResetShot", _shootingDelay);
            _allowReset = false;
        }
        
        if (_currentShootingMode == ShootingMode.Burst && _burstBulletsLeft > 1)

        {
            _readyToShoot = false;
            _burstBulletsLeft--;
            Invoke("FireWeapon", _shootingDelay);
            nextFireTime = Time.time + _shootingDelay;
        }
        nextFireTime = Time.time + _shootingDelay;
    }

    private void ResetShot()
    {
        _readyToShoot = true;
        _allowReset = true;
    }
    
    private Vector3 CalculateDirectionAndSpread()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        if (!isPlayerControlled)
        {
            ray = new Ray(_bulletSpawn.position, _bulletSpawn.forward);
        }
        
        RaycastHit hit;
        Vector3 targetPoint;
        if (Physics.Raycast(ray, out hit))
        {
            targetPoint = hit.point;
        }
        else
        {
            targetPoint = ray.GetPoint(100);
        }
        
        Vector3 direction = targetPoint - _bulletSpawn.position;
        
    
        float currentSpread = isPlayerControlled ? _spreadIntensity : _spreadIntensity * 0.1f;
        float x = UnityEngine.Random.Range(-_spreadIntensity, _spreadIntensity);
        float y = UnityEngine.Random.Range(-_spreadIntensity, _spreadIntensity);
        
        return direction +  new Vector3(x, y, 0);
    }
    

    private IEnumerator DestroyBulletAfterTime(GameObject bullet, float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(bullet);
    }
}
