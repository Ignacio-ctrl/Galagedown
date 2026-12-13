using UnityEngine;
using TMPro;
using System.Collections.Generic;
using Galagedon.Estructuras;

public class ScoreboardManager : MonoBehaviour
{
    public static ScoreboardManager Instance { get; private set; }

    private AVL<ScoreEntry> scoreboardTree;

    [Header("Configuracion de UI")]
    [SerializeField] private GameObject panelScoreboard;
    [SerializeField] private TextMeshProUGUI textoListaPuntajes;

    private void Awake()
    {
        Instance = this;

        scoreboardTree = new AVL<ScoreEntry>();
    }

    private void Start()
    {
        LoadScores();

        MostrarScoreboard();
    }

    // Guardamos el puntaje de una partida terminada
    public static void SaveMatchScore(int score)
    {
        int count = PlayerPrefs.GetInt("ScoreCount", 0);

        PlayerPrefs.SetInt("Score_" + count, score);

        PlayerPrefs.SetInt("ScoreCount", count + 1);

        PlayerPrefs.Save();
    }

    // Cargamos las partidas anteriores en el AVL
    private void LoadScores()
    {
        int count = PlayerPrefs.GetInt("ScoreCount", 0);

        for (int i = 0; i < count; i++)
        {
            int score = PlayerPrefs.GetInt("Score_" + i, 0);

            string name = "Partida " + (i + 1);

            AddScoreToBoard(name, score);
        }
    }

    public void AddScoreToBoard(string name, int score)
    {
        scoreboardTree.Insert(new ScoreEntry(name, score));
    }

    public void MostrarScoreboard()
    {
        if (textoListaPuntajes == null)
            return;

        var topScores = scoreboardTree.GetDescendingElements(7);

        textoListaPuntajes.text =
            "=== TABLA DE POSICIONES ===\n\n";

        for (int i = 0; i < topScores.Count; i++)
        {
            ScoreEntry entry = topScores[i];

            textoListaPuntajes.text +=
                $"#{i + 1} - {entry.PlayerName}: {entry.Points} pts\n";
        }

    }
}