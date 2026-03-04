using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField]private int _bulletDamage = 10;
    private void OnCollisionEnter(Collision objectWeHit)
    {
        if (objectWeHit.gameObject.CompareTag("Target"))
        {
            CreateBulletImpactEffect(objectWeHit);
            Destroy(gameObject);
        }
        
        if (objectWeHit.gameObject.CompareTag("Wall"))
        {
            CreateBulletImpactEffect(objectWeHit);
            Destroy(gameObject);
        }
        
        if (objectWeHit.gameObject.CompareTag("Enemy"))
        {
            if (objectWeHit.gameObject.GetComponent<Enemy>().isDead == false)
            {
                objectWeHit.gameObject.GetComponent<Enemy>().TakeDamage(_bulletDamage);
            }
            CreateBloodSprayEffect(objectWeHit);
            Destroy(gameObject);
        }
    }

    void CreateBulletImpactEffect(Collision objectWeHit)
    {
        ContactPoint contactPoint = objectWeHit.contacts[0];
        GameObject hole =  Instantiate(
            GlobalReferences.Instance.bulletImpactEffectPrefab,
            contactPoint.point,
            Quaternion.LookRotation(contactPoint.normal)
            );
        hole.transform.SetParent(objectWeHit.gameObject.transform);
    }

    private void CreateBloodSprayEffect(Collision objectWeHit)
    {
        ContactPoint contactPoint = objectWeHit.contacts[0];
        GameObject bloodSprayPrefab =  Instantiate(
            GlobalReferences.Instance.bloodSprayEffectPrefab,
            contactPoint.point,
            Quaternion.LookRotation(contactPoint.normal)
        );
        bloodSprayPrefab.transform.SetParent(objectWeHit.gameObject.transform);
    }
}
