using UnityEngine;

public class LookRocher : MonoBehaviour
{
    public float irregularite = 0.45f;
    Mesh mesh;

    void Awake()
    {
        MeshFilter filtre = GetComponent<MeshFilter>();
        Mesh source = filtre.sharedMesh;
        Vector3[] anciens = source.vertices;
        int[] triangles = source.triangles;

        // Un sommet par coin de triangle = facettes nettes (style low poly)
        Vector3[] sommets = new Vector3[triangles.Length];
        int[] indices = new int[triangles.Length];
        Vector3 graine = Random.insideUnitSphere * 100f;

        for (int i = 0; i < triangles.Length; i++)
        {
            Vector3 v = anciens[triangles[i]];
            Vector3 p = v * 4f + graine;
            float bruit = (Mathf.PerlinNoise(p.x, p.y) + Mathf.PerlinNoise(p.y, p.z)) / 2f;
            sommets[i] = v * (1f + (bruit - 0.5f) * 2f * irregularite);
            indices[i] = i;
        }

        mesh = new Mesh();
        mesh.vertices = sommets;
        mesh.triangles = indices;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        filtre.mesh = mesh;

        // Teinte brune differente pour chaque rocher
        Color brun = new Color(0.45f, 0.32f, 0.22f);
        Color sombre = new Color(0.25f, 0.22f, 0.20f);
        GetComponent<Renderer>().material.color = Color.Lerp(brun, sombre, Random.value);

        // Taille variable et rotation pendant la chute
        transform.localScale *= Random.Range(1f, 1.4f);
        GetComponent<Rigidbody>().angularVelocity = Random.insideUnitSphere * 4f;
    }

    void OnDestroy() { Destroy(mesh); }
}
