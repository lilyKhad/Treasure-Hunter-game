using UnityEngine;

public class Tourne : MonoBehaviour
{
    public float vitesseRotation = 90f; // degrés par seconde

    void Update()
    {
        transform.Rotate(0f, vitesseRotation * Time.deltaTime, 0f, Space.World);
    }
}