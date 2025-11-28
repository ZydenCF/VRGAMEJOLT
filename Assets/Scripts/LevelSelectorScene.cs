using GameJolt.API;
using UnityEngine;

public class LevelSelectorScene : MonoBehaviour
{

    private void Start()
    {

        int count = PlayerPrefs.GetInt("logged", 0);
        count++;
        PlayerPrefs.SetInt("logged", count);

        Scores.Add(count, $"Se logueo {count} veces", 1045716, "", (success) =>
        {
            if (success)
            {
                Debug.Log("Score added successfully.");
            }
            else
            {
                Debug.Log("Failed to add score.");
            }
        });


        Trophies.TryUnlock(284306);
    }

}
