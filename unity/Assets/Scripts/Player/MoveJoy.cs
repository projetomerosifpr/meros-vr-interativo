using UnityEngine;

public class MoveJoy : MonoBehaviour
{
    public float speed = 12f;

    private Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        Vector3 move = Camera.main.transform.forward * Input.GetAxis("Vertical") * speed;
        rb.linearVelocity = move * speed * Time.deltaTime; // SÓ ISSO E O BIXO PARA DE CLIPAR UKOYFGIUYGFVOIUGOVI
        // transform.Translate(move * Time.deltaTime, Space.Self);
        // rb.linearVelocity = Vector3.zero;
    }
}
