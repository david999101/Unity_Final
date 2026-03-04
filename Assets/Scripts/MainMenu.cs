using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField]private TMP_Text _highScoreUI;
    string newGamescene = "SampleScene";
    public AudioClip bgMusic;
    public AudioSource mainChannel;
    void Start()
    {
        mainChannel.clip = bgMusic;
        mainChannel.loop = true;
        mainChannel.PlayDelayed(0f);
        
        int highScore = SaveLoadManager.Instance.LoadHighScore();
        _highScoreUI.text = $"Top Wave Survived: {highScore}";
    }

    public void StartNewGame()
    {
        mainChannel.Stop();
        SceneManager.LoadScene(newGamescene);
    }

    public void ExitApplication()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
