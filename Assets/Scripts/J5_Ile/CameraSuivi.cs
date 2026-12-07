using UnityEngine;

// P5 : la caméra suit l'explorateur de haut, en douceur, sans trop s'éloigner du centre de l'île.
public class CameraSuivi : MonoBehaviour
{
    public Transform cible;                               // l'explorateur (trouvé par le tag Player si vide)
    public Vector3 decalage = new Vector3(0f, 16f, -12f); // au-dessus et en arrière
    public float douceur = 5f;                            // plus grand = suit plus vite
    public float limite = 7f;                             // le point suivi reste dans ±7 : on voit toujours l'île

    void Start()
    {
        if (cible == null) Chercher();
        transform.rotation = Quaternion.LookRotation(-decalage);   // angle fixe : pas de tremblement
        if (cible != null) transform.position = PositionVoulue();
    }

    void LateUpdate()
    {
        if (cible == null) { Chercher(); if (cible == null) return; }
        transform.position = Vector3.Lerp(transform.position, PositionVoulue(), douceur * Time.deltaTime);
    }

    Vector3 PositionVoulue()
    {
        Vector3 p = cible.position;
        p.x = Mathf.Clamp(p.x, -limite, limite);
        p.z = Mathf.Clamp(p.z, -limite, limite);
        p.y = 0f;
        return p + decalage;
    }

    void Chercher()
    {
        GameObject joueur = GameObject.FindWithTag("Player");
        if (joueur != null) cible = joueur.transform;
    }
}
