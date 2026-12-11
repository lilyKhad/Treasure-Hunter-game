using UnityEngine;

public class LookExplorateur : MonoBehaviour
{
    void Awake()
    {
        // Cache l'ancienne capsule (le collider reste actif)
        foreach (Renderer r in GetComponentsInChildren<Renderer>()) r.enabled = false;

        Color peau = new Color(0.95f, 0.75f, 0.55f);
        Color chemise = new Color(0.80f, 0.25f, 0.15f);
        Color pantalon = new Color(0.20f, 0.25f, 0.40f);
        Color cuir = new Color(0.40f, 0.22f, 0.10f);
        Color chapeau = new Color(0.70f, 0.52f, 0.25f);

        // Jambes
        Piece(PrimitiveType.Cube, new Vector3(-0.2f, -0.65f, 0f), new Vector3(0.28f, 0.7f, 0.3f), pantalon);
        Piece(PrimitiveType.Cube, new Vector3(0.2f, -0.65f, 0f), new Vector3(0.28f, 0.7f, 0.3f), pantalon);
        // Corps et sac a dos
        Piece(PrimitiveType.Cube, new Vector3(0f, 0f, 0f), new Vector3(0.75f, 0.65f, 0.45f), chemise);
        Piece(PrimitiveType.Cube, new Vector3(0f, 0.02f, -0.38f), new Vector3(0.55f, 0.55f, 0.32f), cuir);
        // Bras
        Piece(PrimitiveType.Cube, new Vector3(-0.50f, 0f, 0f), new Vector3(0.2f, 0.6f, 0.22f), peau);
        Piece(PrimitiveType.Cube, new Vector3(0.50f, 0f, 0f), new Vector3(0.2f, 0.6f, 0.22f), peau);
        // Tete et yeux
        Piece(PrimitiveType.Sphere, new Vector3(0f, 0.65f, 0f), Vector3.one * 0.65f, peau);
        Piece(PrimitiveType.Sphere, new Vector3(-0.13f, 0.68f, 0.30f), Vector3.one * 0.1f, Color.black);
        Piece(PrimitiveType.Sphere, new Vector3(0.13f, 0.68f, 0.30f), Vector3.one * 0.1f, Color.black);
        // Chapeau
        Piece(PrimitiveType.Cylinder, new Vector3(0f, 0.92f, 0f), new Vector3(1.05f, 0.04f, 1.05f), chapeau);
        Piece(PrimitiveType.Cylinder, new Vector3(0f, 1.08f, 0f), new Vector3(0.55f, 0.15f, 0.55f), chapeau);
    }

    void Piece(PrimitiveType type, Vector3 position, Vector3 taille, Color couleur)
    {
        GameObject o = GameObject.CreatePrimitive(type);
        DestroyImmediate(o.GetComponent<Collider>()); // pas de collisions en plus
        o.transform.SetParent(transform, false);
        o.transform.localPosition = position;
        o.transform.localScale = taille;
        o.GetComponent<Renderer>().material.color = couleur;
    }
}
