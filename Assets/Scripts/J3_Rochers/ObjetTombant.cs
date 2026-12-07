using UnityEngine;

public class ObjetTombant : MonoBehaviour
{
    public float limiteBas = -2f;

    void Update()
    {
        if (transform.position.y < limiteBas)
        {
            Destroy(gameObject);
        }
    }
}