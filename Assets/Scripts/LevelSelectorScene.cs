using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using GameJolt.UI;

public class LevelSelectorScene : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button trophiesButton;
    [SerializeField] private Button rankingButton;

    private void Start()
    {
        playButton.onClick.AddListener(PlayVRGame);
        trophiesButton.onClick.AddListener(OpenTrophies);
        rankingButton.onClick.AddListener(OpenRanking);
    }

    void PlayVRGame()
    {
        SceneManager.LoadScene("VrMode");
    }

    void OpenTrophies()
    {
        GameJoltUI.Instance.ShowTrophies();
    }

    void OpenRanking()
    {
        GameJoltUI.Instance.ShowLeaderboards();
    }
}