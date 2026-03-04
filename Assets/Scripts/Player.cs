using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public int HP = 100;
    [SerializeField] private GameObject _bloodyScreen;
    [SerializeField] private TextMeshProUGUI _playerHPUI;
    [HideInInspector]public bool _isDead;
    [SerializeField] Camera _camera;
    [SerializeField] GameObject _weapon;
    
    private void Start()
    {
        _playerHPUI.text = $"HP: {HP}";
    }

    public void  TakeDamage(int damage)
    {
        HP -= damage;
        if (HP <= 0)
        {
            PlayerDead();
            _isDead = true;

        }
        else
        {
            StartCoroutine(BloodyScreenEffect());
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("AlienHand"))
        {
            if (_isDead == false)
            {
                TakeDamage(other.gameObject.GetComponent<AlienHand>().damage);
            }
            
        }
    }

    private IEnumerator BloodyScreenEffect()
    {
        int myIndex = SquadManager.Instance.squadMembers.IndexOf(this);
        
        if (myIndex != SquadManager.Instance.currentActiveIndex)
        {
            yield break; 
        }
        
        if (_bloodyScreen.activeInHierarchy == false)
        {
            _bloodyScreen.SetActive(true);
        }
        
        var image = _bloodyScreen.GetComponentInChildren<Image>();
        
        Color startColor = image.color;
        startColor.a = 1f;
        image.color = startColor;
 
        float duration = 2f;
        float elapsedTime = 0f;
 
        while (elapsedTime < duration)
        {
            float alpha = Mathf.Lerp(1f, 0f, elapsedTime / duration);
            
            Color newColor = image.color;
            newColor.a = alpha;
            image.color = newColor;
            
            elapsedTime += Time.deltaTime;
 
            yield return null; ;
        }
        
        if (_bloodyScreen.activeInHierarchy)
        {
            _bloodyScreen.SetActive(false);
        }
    }

    private void PlayerDead()
    {
        _camera.GetComponent<MouseMovementScript>().enabled = false;
        GetComponentInChildren<Animator>().SetTrigger("DEATH");
        GetComponent<PlayerMovement>().enabled = false;
        _weapon.SetActive(false);
        GetComponent<CharacterController>().enabled = false;
        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        if (agent != null) agent.enabled = false;
    
        MonoBehaviour aiScript = GetComponent("TeammateAI") as MonoBehaviour;
        if (aiScript != null) aiScript.enabled = false;
        bool otherPlayersAlive = false;
        foreach(Player p in SquadManager.Instance.squadMembers)
        {
            if (p != null && p != this && p.HP > 0)
            {
                otherPlayersAlive = true;
                break;
            }
        }
    
        if (otherPlayersAlive)
        {
            Destroy(gameObject, 3f);
        }
    }
}