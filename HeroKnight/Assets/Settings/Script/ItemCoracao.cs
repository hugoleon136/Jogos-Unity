using UnityEngine;

public class ItemCoracao : MonoBehaviour //Função para os corações da tela que permitem recarregar as vidas
{
    public int quantidadeDeCura = 1;

    private void OnTriggerEnter2D(Collider2D outro)
    {
        // 1. Verifica se quem encostou foi o Herói
        if (outro.CompareTag("groundCheck"))
        {
            // 2. Pega o script do Herói para conversar com ele
            PlayerLogic heroi = outro.GetComponent<PlayerLogic>();

            if (heroi != null)
            {
                // 3. Verifica se o herói está precisando de cura (Vida menor que 4)
                if (heroi.vida < heroi.vidaMaxima)
                {
                    // 4. Manda o herói se curar!
                    heroi.ReceberCura(quantidadeDeCura);
                    
                    // 5. Destrói este coração da tela (faz ele sumir)
                    Destroy(gameObject); 
                }
                // Se a vida já for igual à vidaMaxima, o código simplesmente
                // ignora e o coração continua lá flutuando!
            }
        }
    }
}