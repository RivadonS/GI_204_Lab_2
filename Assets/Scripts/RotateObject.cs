using UnityEngine;

public class RotateObject : MonoBehaviour
{
    [SerializeField] int torque;
    Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        //torque = 20;
    }

    // Update is called once per frame
    void Update()
    {
        rb.AddTorque(new Vector3(0, torque, 0));
    }
}
