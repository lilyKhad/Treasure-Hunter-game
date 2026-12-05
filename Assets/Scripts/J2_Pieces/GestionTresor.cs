using UnityEngine;

public class GestionTresor : MonoBehaviour
{
    public GameObject tresor; // le coffre, désactivé au départ

    void Update()
    {
        if (tresor == null) return; // le trésor a été touché et détruit
        if (!tresor.activeSelf &&
            GameManager.instance.piecesCollectees >= GameManager.instance.piecesPourTresor)
            tresor.SetActive(true);
    }
}