using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

// P4 : l'interface lit le GameManager à chaque image et affiche l'écran qui correspond à son état.
public class InterfaceJeu : MonoBehaviour
{
    [Header("HUD (pendant le jeu)")]
    public GameObject hud;
    public Text texteScore;
    public Text texteVies;
    public Text textePieces;
    public Text texteTemps;
    public Text texteMessage;          // « Le trésor est apparu ! »

    [Header("Écrans")]
    public GameObject panneauMenu;
    public GameObject panneauPause;
    public GameObject panneauFin;
    public Text texteObjectifMenu;
    public Text texteMeilleurMenu;
    public Text texteTitreFin;
    public Text texteDetailFin;

    [Header("Boutons")]
    public Button boutonJouer;
    public Button boutonReprendre;
    public Button boutonRejouerPause;
    public Button boutonRejouerFin;

    public Color couleurNormale = Color.white;
    public Color couleurDanger = new Color(1f, 0.3f, 0.3f);
    public Color couleurVictoire = new Color(1f, 0.85f, 0.2f);

    void Awake()
    {
        // Les boutons ont besoin d'un EventSystem (avec le nouveau Input System du projet)
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }

        boutonJouer.onClick.AddListener(() => GameManager.instance.Jouer());
        boutonReprendre.onClick.AddListener(() => GameManager.instance.Reprendre());
        boutonRejouerPause.onClick.AddListener(() => GameManager.instance.Rejouer());
        boutonRejouerFin.onClick.AddListener(() => GameManager.instance.Rejouer());
    }

    void Update()
    {
        GameManager gm = GameManager.instance;
        if (gm == null) return;
        EtatJeu etat = gm.etat;

        // ---------- Quel écran ? ----------
        hud.SetActive(etat != EtatJeu.Menu);
        panneauMenu.SetActive(etat == EtatJeu.Menu);
        panneauPause.SetActive(etat == EtatJeu.Pause);
        panneauFin.SetActive(etat == EtatJeu.Victoire || etat == EtatJeu.Defaite);

        // ---------- HUD ----------
        texteScore.text = "Score : " + gm.score;
        texteVies.text = "Vies : " + gm.vies;
        // pendant le répit, le compteur de vies clignote en rouge
        bool clignote = gm.EnRepit && Mathf.FloorToInt(Time.unscaledTime * 8f) % 2 == 0;
        texteVies.color = (clignote || gm.vies <= 1) ? couleurDanger : couleurNormale;
        textePieces.text = "Pièces : " + Mathf.Min(gm.piecesCollectees, gm.piecesPourTresor)
                           + " / " + gm.piecesPourTresor;
        texteTemps.text = FormatTemps(gm.tempsJeu);
        texteMessage.gameObject.SetActive(etat == EtatJeu.Jeu && gm.TresorDisponible);

        // ---------- Textes des écrans ----------
        if (etat == EtatJeu.Menu)
        {
            texteObjectifMenu.text = "Ramasse " + gm.piecesPourTresor
                                   + " pièces pour faire apparaître le trésor, et évite les rochers !";
            texteMeilleurMenu.text = gm.niveau == ""
                                   ? "Meilleur score : " + gm.meilleurScore
                                   : MeilleursParNiveau();
        }

        if (panneauFin.activeSelf)
        {
            bool gagne = etat == EtatJeu.Victoire;
            texteTitreFin.text = gagne ? "VICTOIRE !" : "PARTIE TERMINÉE";
            texteTitreFin.color = gagne ? couleurVictoire : couleurDanger;
            string niveau = gm.niveau == "" ? "" : "   (niveau " + gm.niveau + ")";
            string record = gm.nouveauRecord ? "   NOUVEAU RECORD !" : "";
            texteDetailFin.text = "Score : " + gm.score + niveau
                                + "\nMeilleur score : " + gm.meilleurScore + record
                                + "\nTemps : " + FormatTemps(gm.tempsJeu)
                                + "\n\nEntrée pour rejouer";
        }
    }

    // « Records :  Facile 120   Moyen 80   Difficile 0 »
    static string MeilleursParNiveau()
    {
        string texte = "Records : ";
        foreach (string nom in Niveaux.noms)
            texte += "  " + nom + " " + GameManager.LireMeilleurScore(nom);
        return texte;
    }

    static string FormatTemps(float t)
    {
        int s = Mathf.FloorToInt(t);
        return (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
    }
}
