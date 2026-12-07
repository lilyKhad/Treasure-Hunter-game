using UnityEngine;
using UnityEngine.InputSystem;

// Uniquement pour la scène Test_Ile : une capsule (tag Player) qu'on déplace au clavier
// pour tester la caméra sans le prefab Explorateur.
public class TestCible : MonoBehaviour
{
    public float vitesse = 8f;
    public float limite = 13f;

    void Update()
    {
        Keyboard k = Keyboard.current;
        if (k == null) return;
        float x = 0f, z = 0f;
        if (k.leftArrowKey.isPressed || k.aKey.isPressed) x -= 1f;
        if (k.rightArrowKey.isPressed || k.dKey.isPressed) x += 1f;
        if (k.upArrowKey.isPressed || k.wKey.isPressed) z += 1f;
        if (k.downArrowKey.isPressed || k.sKey.isPressed) z -= 1f;

        Vector3 p = transform.position + new Vector3(x, 0f, z).normalized * vitesse * Time.deltaTime;
        p.x = Mathf.Clamp(p.x, -limite, limite);
        p.z = Mathf.Clamp(p.z, -limite, limite);
        transform.position = p;
    }
}
