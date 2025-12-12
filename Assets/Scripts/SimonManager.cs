using System.Collections;
using UnityEngine;

public class SimonGame : MonoBehaviour
{
    [SerializeField] private Renderer panelRojo;
    [SerializeField] private Renderer panelVerde;
    [SerializeField] private Renderer panelAzul;

    private int[] patron = new int[3];
    private int progreso = 0;
    private float tiempoInicio;
    private bool jugando = false;

    private Color normalRojo;
    private Color normalVerde;
    private Color normalAzul;

    void Start()
    {
        normalRojo = panelRojo.material.color;
        normalVerde = panelVerde.material.color;
        normalAzul = panelAzul.material.color;

        // Espera 2 segundos antes de comenzar
        StartCoroutine(IniciarConRetraso());
    }

    IEnumerator IniciarConRetraso()
    {
        yield return new WaitForSeconds(2f);

        GenerarPatron();
        StartCoroutine(MostrarPatron());
    }

    void GenerarPatron()
    {
        for (int i = 0; i < 3; i++)
        {
            patron[i] = Random.Range(0, 3);
        }
    }

    IEnumerator MostrarPatron()
    {
        jugando = false;
        yield return new WaitForSeconds(1f);

        for (int i = 0; i < patron.Length; i++)
        {
            Iluminar(patron[i]);
            yield return new WaitForSeconds(0.6f);
            Apagar();
            yield return new WaitForSeconds(0.3f);
        }

        progreso = 0;
        jugando = true;
        tiempoInicio = Time.time;
    }

    void Iluminar(int id)
    {
        if (id == 0) panelRojo.material.color = Color.white;
        if (id == 1) panelVerde.material.color = Color.white;
        if (id == 2) panelAzul.material.color = Color.white;
    }

    void Apagar()
    {
        panelRojo.material.color = normalRojo;
        panelVerde.material.color = normalVerde;
        panelAzul.material.color = normalAzul;
    }

    public void Press(int id)
    {
        if (!jugando) return;

        if (patron[progreso] == id)
        {
            progreso++;

            if (progreso == patron.Length)
            {
                Ganar();
            }
        }
        else
        {
            StartCoroutine(Reiniciar());
        }
    }

    IEnumerator Reiniciar()
    {
        jugando = false;
        Apagar();
        yield return new WaitForSeconds(1f);

        GenerarPatron();
        StartCoroutine(MostrarPatron());
    }

    void Ganar()
    {
        if (PlayerPrefs.GetInt("CompletedOnce", 0) == 0)
        {
            PlayerPrefs.SetInt("CompletedOnce", 1);
            GameJoltManager.Instance.UnlockFirstTrophy();
        }
        else
        {
            GameJoltManager.Instance.UnlockSecondTrophy();
        }

        StartCoroutine(Reiniciar());
    }
}