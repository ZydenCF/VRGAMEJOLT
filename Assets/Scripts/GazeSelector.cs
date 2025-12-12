using UnityEngine;

public class GazeSelector : MonoBehaviour
{
    [SerializeField] private float gazeTime = 1f;

    private float timer = 0f;
    private SimonGame simon;

    void Start()
    {
        GameObject manager = GameObject.Find("SimonManager");
        simon = manager.GetComponent<SimonGame>();
    }

    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            if (hit.collider.CompareTag("Panel"))
            {
                timer += Time.deltaTime;

                if (timer >= gazeTime)
                {
                    PanelIndex id = hit.collider.GetComponent<PanelIndex>();
                    simon.Press(id.index);
                    timer = 0f;
                }
            }
            else
            {
                timer = 0f;
            }
        }
        else
        {
            timer = 0f;
        }
    }
}
