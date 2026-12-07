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

    float chrono = 0f;

    void Update()
    {
        chrono += Time.deltaTime;
        if (chrono < periode) return;
        chrono = 0f;

        Vector3 position = new Vector3(
            Random.Range(-demiLargeur, demiLargeur),
            hauteur,
            Random.Range(-demiProfondeur, demiProfondeur));
        Instantiate(prefabRocher, position, Quaternion.identity);

        periode = Mathf.Max(periodeMin, periode - acceleration);
    }
}