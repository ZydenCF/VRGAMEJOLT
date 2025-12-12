using UnityEngine;
using GameJolt.API;
using GameJolt.API.Objects;
using System.Collections;

public class GameJoltManager : MonoBehaviour
{
    public static GameJoltManager Instance;

    [SerializeField] private string username = "Zack_144";
    [SerializeField] private string token = "5fLrTg";
    [SerializeField] private int firstTrophyId = 285529;
    [SerializeField] private int secondTrophyId = 285534;
    [SerializeField] private float loginTimeout = 5f; 

    private bool logged = false;
    private bool loginAttempted = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            StartCoroutine(LoginWithTimeout());
        }
        else
        {
            Destroy(gameObject);
        }
    }

    IEnumerator LoginWithTimeout()
    {
        LoginUser();

        
        float timer = 0;
        while (!loginAttempted && timer < loginTimeout)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        if (!loginAttempted)
        {
            Debug.LogWarning("GameJolt: Timeout en login. Continuando sin autenticacion.");
            logged = false;
            loginAttempted = true;
        }
    }

    void LoginUser()
    {
        try
        {
            User user = new User(username, token);
            user.SignIn(success =>
            {
                logged = success;
                loginAttempted = true;

                if (success)
                {
                    Debug.Log("GameJolt: Login correcto.");
                }
                else
                {
                    Debug.Log("GameJolt: Error en login.");
                }
            });
        }
        catch (System.Exception e)
        {
            Debug.LogError("GameJolt: Excepción en login - " + e.Message);
            logged = false;
            loginAttempted = true;
        }
    }

    public void UnlockFirstTrophy()
    {
        if (!logged)
        {
            Debug.LogWarning("Trofeo 1: Usuario no autenticado, no se puede desbloquear");
            return;
        }

        try
        {
            Trophies.Unlock(firstTrophyId, success =>
            {
                if (success)
                    Debug.Log("Trofeo 1 desbloqueado correctamente");
                else
                    Debug.LogError("Error al desbloquear Trofeo 1");
            });
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error desbloqueando Trofeo 1: " + e.Message);
        }
    }

    public void UnlockSecondTrophy()
    {
        if (!logged)
        {
            Debug.LogWarning("Trofeo 2: Usuario no autenticado, no se puede desbloquear");
            return;
        }

        try
        {
            Trophies.Unlock(secondTrophyId, success =>
            {
                if (success)
                    Debug.Log("Trofeo 2 desbloqueado correctamente");
                else
                    Debug.LogError("Error al desbloquear Trofeo 2");
            });
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error desbloqueando Trofeo 2: " + e.Message);
        }
    }

   
    public bool IsReady()
    {
        return loginAttempted;
    }
}