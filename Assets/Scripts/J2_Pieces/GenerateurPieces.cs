using UnityEngine;

public class GenerateurPieces : MonoBehaviour
{
    public GameObject prefabPiece;
    public float periode = 2f;
    public int maxPieces = 8;
    public float demiLargeur = 12f;
    float chrono = 0f;

    void Update()
    {
        chrono += Time.deltaTime;
        if (chrono < periode) return;
        chrono = 0f;

        if (GameObject.FindGameObjectsWithTag("Piece").Length >= maxPieces) return;

        Vector3 pos = new Vector3(Random.Range(-demiLargeur, demiLargeur), 1f,
                                  Random.Range(-demiLargeur, demiLargeur));
        Instantiate(prefabPiece, pos, prefabPiece.transform.rotation);
    }
}