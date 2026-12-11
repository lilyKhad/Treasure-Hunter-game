using UnityEngine;

public class Generateur : MonoBehaviour
{
    public GameObject prefabRocher;
    public float periode = 1.5f;
    public float periodeMin = 0.5f;
    public float acceleration = 0.02f;
    public float hauteur = 10f;
    public float demiLargeur = 13f;
    public float demiProfondeur = 13f;

    public float chanceViser = 0.6f; // part des rochers qui visent le joueur

    float chrono = 0f;
    Transform joueur;
    Vector3 anciennePosition;
    Vector3 vitesseJoueur;

    void Start()
    {
        GameObject j = GameObject.FindWithTag("Player");
        if (j == null) return;
        joueur = j.transform;
        anciennePosition = joueur.position;
    }

    void Update()
    {
        // Vitesse du joueur, pour viser un peu devant lui
        if (joueur != null && Time.deltaTime > 0f)
        {
            Vector3 mesure = (joueur.position - anciennePosition) / Time.deltaTime;
            vitesseJoueur = Vector3.Lerp(vitesseJoueur, mesure, 10f * Time.deltaTime);
            anciennePosition = joueur.position;
        }

        chrono += Time.deltaTime;
        if (chrono < periode) return;
        chrono = 0f;

        Vector3 position = new Vector3(
            Random.Range(-demiLargeur, demiLargeur),
            hauteur,
            Random.Range(-demiProfondeur, demiProfondeur));

        if (joueur != null && Random.value < chanceViser)
        {
            float tempsChute = Mathf.Sqrt(2f * (hauteur - 1f) / -Physics.gravity.y);
            Vector3 cible = joueur.position + vitesseJoueur * tempsChute * Random.Range(0.3f, 1f);
            position.x = Mathf.Clamp(cible.x, -demiLargeur, demiLargeur);
            position.z = Mathf.Clamp(cible.z, -demiProfondeur, demiProfondeur);
        }

        Instantiate(prefabRocher, position, Quaternion.identity);

        periode = Mathf.Max(periodeMin, periode - acceleration);
    }
}