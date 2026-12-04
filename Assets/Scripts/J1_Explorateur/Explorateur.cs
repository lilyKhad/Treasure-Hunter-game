using UnityEngine;
using UnityEngine.InputSystem;

public class Explorateur : MonoBehaviour
{
    public float vitesse = 8f;
    public float limite = 13f;
    public float multiplicateurVitesse = 1f;  // pour un futur bonus de vitesse
    public float vitesseRotation = 15f;

    Rigidbody rb;
    Vector3 direction;

    void Start() { rb = GetComponent<Rigidbody>(); }

    void Update()
    {
        Keyboard k = Keyboard.current;
        float x = 0f, z = 0f;
        if (k.leftArrowKey.isPressed || k.aKey.isPressed) x -= 1f;   // Q en AZERTY
        if (k.rightArrowKey.isPressed || k.dKey.isPressed) x += 1f;
        if (k.upArrowKey.isPressed || k.wKey.isPressed) z += 1f;     // Z en AZERTY
        if (k.downArrowKey.isPressed || k.sKey.isPressed) z -= 1f;
        direction = new Vector3(x, 0f, z).normalized;
    }

    void FixedUpdate()
    {
        Vector3 p = rb.position + direction * vitesse * multiplicateurVitesse * Time.fixedDeltaTime;
        p.x = Mathf.Clamp(p.x, -limite, limite);
        p.z = Mathf.Clamp(p.z, -limite, limite);
        rb.MovePosition(p);

        if (direction != Vector3.zero)
        {
            Quaternion cible = Quaternion.LookRotation(direction);
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, cible, vitesseRotation * Time.fixedDeltaTime));
        }
    }

    void OnTriggerEnter(Collider autre)
    {
        if (autre.CompareTag("Piece")) GameManager.instance.AjouterPiece();
        else if (autre.CompareTag("Rocher")) GameManager.instance.PerdreVie();
        else if (autre.CompareTag("Tresor")) GameManager.instance.Victoire();
        else return;
        Destroy(autre.gameObject);
    }
}