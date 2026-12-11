using UnityEngine;

public class LookIle : MonoBehaviour
{
    void Awake()
    {
        Colorer("Herbe", new Color(0.30f, 0.58f, 0.22f));
        Colorer("Sable", new Color(0.93f, 0.78f, 0.50f));
        Colorer("Eau", new Color(0.05f, 0.62f, 0.72f));

        Material clair = Matiere(new Color(0.37f, 0.65f, 0.25f));
        Material herbe = Matiere(new Color(0.18f, 0.45f, 0.15f));
        Material blanc = Matiere(Color.white);
        Material rose = Matiere(new Color(0.95f, 0.40f, 0.60f));
        Material galet = Matiere(new Color(0.62f, 0.60f, 0.55f));

        // Taches d'herbe claire (tres plates, a des hauteurs differentes)
        for (int i = 0; i < 25; i++)
        {
            float d = Random.Range(2f, 5f);
            Poser(PrimitiveType.Cylinder, 15f, 0.002f + i * 0.0002f, new Vector3(d, 0.001f, d), clair);
        }
        // Touffes d'herbe, fleurs et galets
        for (int i = 0; i < 200; i++)
            Poser(PrimitiveType.Cube, 17f, 0.15f, new Vector3(0.08f, 0.3f, 0.08f), herbe);
        for (int i = 0; i < 80; i++)
            Poser(PrimitiveType.Sphere, 17f, 0.12f, Vector3.one * 0.2f, i % 2 == 0 ? blanc : rose);
        for (int i = 0; i < 30; i++)
            Poser(PrimitiveType.Sphere, 17f, 0.05f, new Vector3(0.5f, 0.2f, 0.4f), galet);
    }

    void Colorer(string nom, Color couleur)
    {
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
            if (r.name == nom) r.material.color = couleur;
    }

    Material Matiere(Color couleur)
    {
        // Copie le materiau de l'herbe pour rester compatible avec URP
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
            if (r.name == "Herbe") return new Material(r.sharedMaterial) { color = couleur };
        return null;
    }

    void Poser(PrimitiveType type, float rayon, float y, Vector3 taille, Material matiere)
    {
        GameObject o = GameObject.CreatePrimitive(type);
        DestroyImmediate(o.GetComponent<Collider>()); // decor seulement
        Vector2 p = Random.insideUnitCircle * rayon;
        o.transform.SetParent(transform, false);
        o.transform.localPosition = new Vector3(p.x, y, p.y);
        o.transform.localScale = taille;
        o.GetComponent<Renderer>().sharedMaterial = matiere;
    }
}
