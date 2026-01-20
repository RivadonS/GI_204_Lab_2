using UnityEngine;

public class ChangeColorOnTrigger : MonoBehaviour
{

    [Header("Trigger Settings")]
    public Color triggerColor = new Color();

    private Renderer objRenderer;

    void Start()
    {
        objRenderer = GetComponent<Renderer>();
    }

    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (objRenderer != null)
        {
            objRenderer.material.color = triggerColor;
            other.GetComponent<Renderer>().material.color = Color.lightGreen;
        }
    }
}