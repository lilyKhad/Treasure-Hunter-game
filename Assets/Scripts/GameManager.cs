using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Les états de la partie (comme dans Météores : MENU, JEU, PAUSE, FIN)
public enum EtatJeu { Menu, Jeu, Pause, Victoire, Defaite }

public class GameManager : MonoBehaviour
{
    // --- Contrat commun : ne pas renommer (utilisé par Explorateur et GestionTresor) ---
    public static GameManager instance;
    public int vies = 3;
    public int score = 0;
    public int piecesCollectees = 0;
    public int piecesPourTresor = 10;

    // --- P4 : états, répit, temps, meilleur score ---
    public int valeurPiece = 10;
    public int bonusVictoireParVie = 50;    // bonus de fin : vies restantes x 50
    public float dureeRepit = 1f;           // après un choc, on est intouchable 1 s
    // false par défaut : les scènes de test des autres démarrent directement en jeu.
    // Le prefab GameManager_UI (avec l'interface) l'active pour afficher le menu.
    public bool afficherMenuAuDemarrage = false;

    // Niveau en cours (fixé par Niveaux). Vide dans les scènes de test : un seul meilleur score.
    public string niveau = "";

    public EtatJeu etat { get; private set; } = EtatJeu.Menu;
    public float tempsJeu { get; private set; }
    public int meilleurScore { get; private set; }
    public bool nouveauRecord { get; private set; }   // la partie qui vient de finir a battu le record
    public bool EnRepit => repit > 0f;
    public bool TresorDisponible => piecesCollectees >= piecesPourTresor;

    float repit = 0f;
    static bool rejouerDirect = false;      // après « Rejouer », on saute le menu

    void Awake()
    {
        instance = this;
        meilleurScore = LireMeilleurScore(niveau);

        if (afficherMenuAuDemarrage && !rejouerDirect) ChangerEtat(EtatJeu.Menu);
        else ChangerEtat(EtatJeu.Jeu);
        rejouerDirect = false;
    }

    void Update()
    {
        if (etat == EtatJeu.Jeu)
        {
            tempsJeu += Time.deltaTime;
            if (repit > 0f) repit -= Time.deltaTime;
        }

        Keyboard k = Keyboard.current;
        if (k == null) return;
        bool entree = k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame;
        bool pause = k.pKey.wasPressedThisFrame || k.escapeKey.wasPressedThisFrame;

        if (etat == EtatJeu.Menu && entree) Jouer();
        else if (etat == EtatJeu.Jeu && pause) Pause();
        else if (etat == EtatJeu.Pause && pause) Reprendre();
        else if ((etat == EtatJeu.Victoire || etat == EtatJeu.Defaite) && entree) Rejouer();
    }

    // ---------- Appelées par l'explorateur (contrat commun) ----------
    public void AjouterPiece()
    {
        if (etat != EtatJeu.Jeu) return;
        piecesCollectees++;
        score += valeurPiece;
        Debug.Log("Piece");
    }

    public void PerdreVie()
    {
        if (etat != EtatJeu.Jeu || EnRepit) return;
        vies = Mathf.Max(0, vies - 1);
        repit = dureeRepit;
        Debug.Log("Vie perdue");
        if (vies == 0) Terminer(EtatJeu.Defaite);
    }

    public void Victoire()
    {
        if (etat != EtatJeu.Jeu) return;
        score += vies * bonusVictoireParVie;
        Debug.Log("Victoire");
        Terminer(EtatJeu.Victoire);
    }

    // ---------- Transitions (clavier ou boutons de l'interface) ----------
    public void Jouer()     { if (etat == EtatJeu.Menu) ChangerEtat(EtatJeu.Jeu); }
    public void Pause()     { if (etat == EtatJeu.Jeu) ChangerEtat(EtatJeu.Pause); }
    public void Reprendre() { if (etat == EtatJeu.Pause) ChangerEtat(EtatJeu.Jeu); }

    public void Rejouer()
    {
        rejouerDirect = true;
        Time.timeScale = 1f;
        Scene scene = SceneManager.GetActiveScene();
        if (scene.buildIndex >= 0) SceneManager.LoadScene(scene.buildIndex);
#if UNITY_EDITOR
        // scène de test absente des Build Settings : on la recharge quand même dans l'éditeur
        else UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(
                 scene.path, new LoadSceneParameters(LoadSceneMode.Single));
#endif
    }

    // ---------- Meilleur score : un par niveau (PlayerPrefs) ----------
    // Appelée par Niveaux quand le joueur choisit Facile, Moyen ou Difficile.
    public void ChoisirNiveau(string nom)
    {
        niveau = nom;
        meilleurScore = LireMeilleurScore(nom);
    }

    public static int LireMeilleurScore(string nom)
    {
        return PlayerPrefs.GetInt(CleMeilleurScore(nom), 0);
    }

    // « meilleurScore_Facile », « meilleurScore_Moyen »... ou « meilleurScore » sans niveau
    static string CleMeilleurScore(string nom)
    {
        return nom == "" ? "meilleurScore" : "meilleurScore_" + nom;
    }

    void Terminer(EtatJeu fin)
    {
        nouveauRecord = score > meilleurScore;
        if (nouveauRecord)
        {
            meilleurScore = score;
            PlayerPrefs.SetInt(CleMeilleurScore(niveau), meilleurScore);
            PlayerPrefs.Save();
        }
        ChangerEtat(fin);
    }

    void ChangerEtat(EtatJeu nouvel)
    {
        etat = nouvel;
        // le monde ne bouge que pendant le jeu (générateurs, rochers, explorateur)
        Time.timeScale = (etat == EtatJeu.Jeu) ? 1f : 0f;
    }
}
