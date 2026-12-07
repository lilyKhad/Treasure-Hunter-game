using UnityEngine;
using UnityEngine.InputSystem;

// Uniquement pour la scène Test_UI : on simule les contacts de l'explorateur au clavier,
// pour tester le GameManager et l'interface sans les prefabs des autres branches.
public class TestInterface : MonoBehaviour
{
    void Update()
    {
        Keyboard k = Keyboard.current;
        if (k == null || GameManager.instance == null) return;

        if (k.digit1Key.wasPressedThisFrame || k.numpad1Key.wasPressedThisFrame) GameManager.instance.AjouterPiece();
        if (k.digit2Key.wasPressedThisFrame || k.numpad2Key.wasPressedThisFrame) GameManager.instance.PerdreVie();
        if (k.digit3Key.wasPressedThisFrame || k.numpad3Key.wasPressedThisFrame) GameManager.instance.Victoire();
    }

    void OnGUI()
    {
        GUI.Label(new Rect(10, Screen.height - 30, 600, 25),
                  "TEST : 1 = pièce   2 = rocher   3 = trésor   P = pause   Entrée = jouer / rejouer");
    }
}
