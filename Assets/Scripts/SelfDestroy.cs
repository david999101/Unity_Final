using System;
using System.Collections;
using UnityEngine;

public class SelfDestroy : MonoBehaviour
{
    [SerializeField] private float _timeForDestruction;

    void Start()
    {
        StartCoroutine(DestroySelf(_timeForDestruction));
    }

    private IEnumerator DestroySelf(float time)
    {
        yield return new  WaitForSeconds(time);
        Destroy(gameObject);
    }
}
