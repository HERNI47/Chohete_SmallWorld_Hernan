using UnityEngine;
using UnityEngine.InputSystem;

public class Cohete : MonoBehaviour
{
    private Rigidbody rb;

    // Fuerza del motor 
    public float fuerza = 300000f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // Hay que mantener espacio para que tenga impuslo continuo
        if (Keyboard.current.spaceKey.isPressed)
        {
            rb.AddForce(Vector3.up * fuerza, ForceMode.Force);
        }
    }
}