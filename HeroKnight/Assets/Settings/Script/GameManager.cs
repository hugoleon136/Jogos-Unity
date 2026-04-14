using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro; 

public class GameManager : MonoBehaviour
{
    public static int pontosGlobais = 0;
    public static int vidasGlobais = 3;

    [Header("Textos da Tela")]
    public TextMeshProUGUI textoPontos; 
    public TextMeshProUGUI textoVidas;
    
    [Header("Tela de Derrota")]
    public GameObject telaGameOver;

    void Start()
    {
        if (telaGameOver != null) telaGameOver.SetActive(false);
        // Garante que o jogo comece rodando normal e não pausado
        Time.timeScale = 1f; 
        
        AtualizarTela();
    }

    void Update()
    {
        // --- O TRUQUE DO TECLADO ---
        // Se a tela preta de Game Over estiver ligada aparecendo na tela...
        if (telaGameOver != null && telaGameOver.activeSelf)
        {
            // ...e o jogador apertar a tecla Enter (Return) ou o Enter do teclado numérico
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                // Dispara a função de reiniciar!
                ReiniciarJogo();
            }
        }
    }

    public void GanharPontos(int valor)
    {
        pontosGlobais += valor;
        AtualizarTela();
    }

    public void PerderVida()
    {
        vidasGlobais -= 1;
        AtualizarTela();

        if (vidasGlobais <= 0)
        {
            // Fim de jogo definitivo
            if (telaGameOver != null) telaGameOver.SetActive(true);
            Time.timeScale = 0f; // Congela o mundo
        }
        else
        {
            // Morreu mas ainda tem vida, recarrega a fase
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void AtualizarTela()
    {
        if (textoPontos != null) textoPontos.text = "Pontos: " + pontosGlobais;
        if (textoVidas != null) textoVidas.text = "Vidas: " + vidasGlobais;
    }

    // --- FUNÇÃO DE RECOMEÇAR O JOGO DO ZERO ---
    public void ReiniciarJogo()
    {
        // 1. Zera os pontos e devolve as 3 vidas
        pontosGlobais = 0;
        vidasGlobais = 3;

        // 2. Descongela o tempo (Senão a fase recarrega travada!)
        Time.timeScale = 1f; 

        // 3. Carrega a fase de novo
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}