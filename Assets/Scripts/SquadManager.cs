using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class SquadManager : MonoBehaviour
{
    public static SquadManager Instance { get; private set; }

    [Header("Squad Settings")]
    public List<Player> squadMembers = new List<Player>();
    public int currentActiveIndex = 0;
    public List<TextMeshProUGUI> teammateHealthUI = new List<TextMeshProUGUI>();
    [SerializeField] private TextMeshProUGUI _globalHPUI;
    private bool _gameOverTriggered = false;
    [SerializeField] private GameObject _gameOverUI;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void Start()
    {
        for (int i = 0; i < squadMembers.Count; i++)
        {
            TogglePlayerControl(squadMembers[i], i == 0);
            teammateHealthUI[i].text = $"P{i+1}: {squadMembers[i].HP}";
        }
    }
    
    private void Update()
    {
        if (_gameOverTriggered) return;
        
        if (Input.GetKeyDown(KeyCode.Alpha1)) SwitchToPlayer(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SwitchToPlayer(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SwitchToPlayer(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) SwitchToPlayer(3);
        if (Input.GetKeyDown(KeyCode.Alpha5)) SwitchToPlayer(4);
        
        bool currentPlayerIsInvalid = squadMembers[currentActiveIndex] == null || 
                                      squadMembers[currentActiveIndex].HP <= 0 || 
                                      squadMembers[currentActiveIndex]._isDead;

        if (currentPlayerIsInvalid)
        {
            FindNextAvailablePlayer();
        }
        
        if (squadMembers[currentActiveIndex] != null)
        {
            _globalHPUI.text = $"HP: {squadMembers[currentActiveIndex].HP}";
        }

        displaySquadHealth();

        CheckSquadStatus();
    }

    private void displaySquadHealth()
    {
        for (int i = 0; i < teammateHealthUI.Count; i++)
        {
            teammateHealthUI[i].text = $"P{i+1}: {squadMembers[i].HP}";
            teammateHealthUI[i].gameObject.SetActive(true);
            if (i == currentActiveIndex || squadMembers[i]._isDead || squadMembers[i].HP <= 0)
            {
                teammateHealthUI[i].gameObject.SetActive(false);
            }
        }
    }
    
    private void CheckSquadStatus()
    {
        if (_gameOverTriggered) return;
        bool anyAlive = false;
        foreach (Player p in squadMembers)
        {
            if (p != null && p.HP > 0)
            {
                anyAlive = true;
                break;
            }
        }

        if (!anyAlive)
        {        
            _gameOverTriggered = true; 
            GetComponent<ScreenFader>().StartFade();
            StartCoroutine(ShowGameOverUI());
        }
    }
    
    
    private void FindNextAvailablePlayer()
    {
        for (int i = 0; i < squadMembers.Count; i++)
        {
            int testIndex = (currentActiveIndex + i) % squadMembers.Count;
    
            if (squadMembers[testIndex] != null && squadMembers[testIndex].HP > 0)
            {
                SwitchToPlayer(testIndex);
                return; 
            }
        }
    }
    
    
    public void SwitchToPlayer(int index)
    {
        if (index < 0 || index >= squadMembers.Count) return;
        
        if (squadMembers[index] == null || squadMembers[index].HP <= 0) return;

        currentActiveIndex = index;

        for (int i = 0; i < squadMembers.Count; i++)
        {
            if (squadMembers[i] != null)
            {
                TogglePlayerControl(squadMembers[i], i == index);
            }
        }
    }
    
     private void TogglePlayerControl(Player player, bool isHumanControlled)
    {
        player.GetComponent<PlayerMovement>().enabled = isHumanControlled;
        
        if (player.GetComponentInChildren<MouseMovementScript>() != null)
        {
            player.GetComponentInChildren<MouseMovementScript>().enabled = isHumanControlled;
        }
    
        Weapon weaponScript = player.GetComponentInChildren<Weapon>();
        if (weaponScript != null)
        {
            weaponScript.enabled = isHumanControlled;
        }
        
        Weapon weapon = player.GetComponentInChildren<Weapon>();

        if (weapon != null)
        {
            weapon.isPlayerControlled = isHumanControlled;
        }
        
        if (!isHumanControlled)
        {
            Transform camTransform = player.GetComponentInChildren<Camera>().transform;
            
            Vector3 currentEuler = camTransform.localEulerAngles;
            camTransform.localRotation = Quaternion.Euler(0, currentEuler.y, 0);
        }
        
        NavMeshAgent agent = player.GetComponent<NavMeshAgent>();
        MonoBehaviour aiScript = player.GetComponent("TeammateAI") as MonoBehaviour;
    
        if (agent != null) 
        {
            agent.enabled = !isHumanControlled;
            if (!isHumanControlled) agent.Warp(player.transform.position); 
        }
    
        if (aiScript != null) aiScript.enabled = !isHumanControlled;
        
        Camera cam = player.GetComponentInChildren<Camera>();
        if (cam != null) cam.enabled = isHumanControlled;
    
        AudioListener listener = player.GetComponentInChildren<AudioListener>();
        if (listener != null) listener.enabled = isHumanControlled;
        
        Animator anim = player.GetComponentInChildren<Animator>();
        if (anim != null && !isHumanControlled)
        {
            anim.SetBool("isMoving", false);
        }
    }

    
    private IEnumerator ShowGameOverUI()
    {
        SoundManager.Instance.soundsMuted = true;
        SoundManager.Instance.playerChannel.clip = SoundManager.Instance.gameOverMusic;
        SoundManager.Instance.playerChannel.PlayDelayed(1f);
        yield return new WaitForSeconds(1f);
        _gameOverUI.SetActive(true);
        
        int waveSurvived = GlobalReferences.Instance.waveNumber;

        if (waveSurvived - 1 > SaveLoadManager.Instance.LoadHighScore())
        {
            SaveLoadManager.Instance.SaveHighScore(waveSurvived - 1);
        }

        StartCoroutine(ReturnToMainMenu());
    }
    
    private IEnumerator ReturnToMainMenu()
    {
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene("MainMenu");
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
