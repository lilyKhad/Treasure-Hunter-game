using UnityEngine;
public class GameManager : MonoBehaviour
{
 public static GameManager instance;
 public int vies = 3;
 public int score = 0;
 public int piecesCollectees = 0;
 public int piecesPourTresor = 10;
 void Awake() { instance = this; }
 public void AjouterPiece() { piecesCollectees++; score += 10; Debug.Log("Piece"); }
 public void PerdreVie() { vies--; Debug.Log("Vie perdue"); }
 public void Victoire() { Debug.Log("Victoire"); }
}