using UnityEngine;
using UnityEngine.InputSystem;

public class SmallWorldGravity : MonoBehaviour
{
    public Transform planeta;
    public float gravedad = 100f;
    public float velocidadMovimiento = 5f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.WakeUp();
    }

    void FixedUpdate()
    {
        Vector3 direccion =
            (planeta.position - transform.position).normalized;

        // Gravedad personalizada
        rb.AddForce(
            direccion * gravedad,
            ForceMode.Acceleration
        );

        // Mantenerse de pie
        Quaternion rotacionObjetivo =
            Quaternion.FromToRotation(
                transform.up,
                -direccion
            ) * transform.rotation;

        transform.rotation =
            Quaternion.Slerp(
                transform.rotation,
                rotacionObjetivo,
                10f * Time.deltaTime
            );

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            transform.Rotate(
                0,
                -100f * Time.deltaTime,
                0
            );
        }

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            transform.Rotate(
                0,
                100f * Time.deltaTime,
                0
            );
        }

        //moverse
        Vector3 movimiento = Vector3.zero;

        if (Keyboard.current.upArrowKey.isPressed)
        {
            movimiento = transform.forward;
        }

        if (Keyboard.current.downArrowKey.isPressed)
        {
            movimiento = -transform.forward;
        }

        rb.MovePosition(
            rb.position +
            movimiento *
            velocidadMovimiento *
            Time.deltaTime
        );
    }

}