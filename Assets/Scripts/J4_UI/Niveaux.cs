using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Niveaux : MonoBehaviour
{
    static int niveau = 1; // 0 = Facile, 1 = Moyen, 2 = Difficile (garde apres Rejouer)

    // public static : l'interface s'en sert pour afficher le meilleur score de chaque niveau
    public static readonly string[] noms = { "Facile", "Moyen", "Difficile" };
    readonly int[] vies = { 5, 3, 2 };
    readonly int[] pieces = { 8, 10, 15 };
    readonly float[] periode = { 1.5f, 1f, 0.7f };
    readonly float[] periodeMin = { 0.8f, 0.4f, 0.25f };
    readonly float[] viser = { 0.35f, 0.6f, 0.85f };

    void Start() { Appliquer(); }

    void Appliquer()
    {
        GameManager.instance.vies = vies[niveau];
        GameManager.instance.piecesPourTresor = pieces[niveau];
        GameManager.instance.ChoisirNiveau(noms[niveau]);   // charge le record de ce niveau

        Generateur rochers = FindAnyObjectByType<Generateur>();
        if (rochers == null) return;
        rochers.periode = periode[niveau];
        rochers.periodeMin = periodeMin[niveau];
        rochers.chanceViser = viser[niveau];
    }

    void Update()
    {
        // M : revenir au menu pour changer de niveau (en pause ou a la fin)
        EtatJeu etat = GameManager.instance.etat;
        if (etat == EtatJeu.Menu || etat == EtatJeu.Jeu || Keyboard.current == null) return;
        // la touche M d'un clavier AZERTY correspond a semicolonKey
        if (Keyboard.current.semicolonKey.wasPressedThisFrame)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnGUI()
    {
        EtatJeu etat = GameManager.instance.etat;
        if (etat == EtatJeu.Jeu)
        {
            // Bouton pause, sous le chronometre
            GUIStyle petit = new GUIStyle(GUI.skin.button);
            petit.fontSize = Mathf.RoundToInt(Screen.height * 0.03f);
            Rect coin = new Rect(Screen.width * 0.86f, Screen.height * 0.12f,
                                 Screen.width * 0.12f, Screen.height * 0.07f);
            if (GUI.Button(coin, "Pause", petit)) GameManager.instance.Pause();
            return;
        }

        // Bouton de retour au menu (pause, victoire, defaite)
        if (etat != EtatJeu.Menu)
        {
            GUIStyle grand = new GUIStyle(GUI.skin.button);
            grand.fontSize = Mathf.RoundToInt(Screen.height * 0.035f);
            Rect bas = new Rect(Screen.width * 0.35f, Screen.height * 0.88f,
                                Screen.width * 0.3f, Screen.height * 0.09f);
            if (GUI.Button(bas, "Menu principal", grand))
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        float largeur = Screen.width * 0.2f;
        float hauteur = Screen.height * 0.09f;
        GUIStyle style = new GUIStyle(GUI.skin.button);
        style.fontSize = Mathf.RoundToInt(hauteur * 0.4f);

        for (int i = 0; i < noms.Length; i++)
        {
            Rect zone = new Rect(Screen.width * 0.18f + i * largeur * 1.1f,
                                 Screen.height * 0.88f, largeur, hauteur);
            if (GUI.Button(zone, noms[i], style))
            {
                niveau = i;
                Appliquer();
                GameManager.instance.Jouer();
            }
        }
    }
}
