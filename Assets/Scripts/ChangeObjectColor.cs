using UnityEngine;

public class ChangeObjectColor : MonoBehaviour
{
    [Header("Color Settings")]
    public Color targetColor = new Color();

    private Color originalColor;
    private Renderer objRenderer;

    void Start()
    {
        objRenderer = GetComponent<Renderer>();

        if (objRenderer != null)
        {
            originalColor = objRenderer.material.color;
        }
    }

    void Update()
    {

    }

   
    private void OnCollisionEnter(Collision collision)
    {
        if (objRenderer != null)
        {
            objRenderer.material.color = targetColor;
        }
    }
    /*private void OnCollisionExit(Collision collision)
    {
        if (objRenderer != null)
        {
            objRenderer.material.color = originalColor;
        }
    }*/
}