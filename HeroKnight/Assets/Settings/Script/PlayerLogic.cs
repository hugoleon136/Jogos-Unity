using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerLogic : MonoBehaviour //Lógica do personagem
{
    [Header("Movimentação")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 15f; 
    private float inputDirection;

    private Rigidbody2D rb2d;
    private Animator anim; 
    
    private bool isGrounded;
    private bool querPular; 

    private float tamanhoOriginalX; 
    private float tamanhoOriginalY;

    [Header("Status e Vida")]
    // Vida do HeroKnight
    public int vida = 4;
    public int vidaMaxima = 4;
    
    [Header("Combate")]
    public bool taInvencivel = false; 
    public bool sofrendoKnockback = false; 
    
    [Tooltip("Tempo que o personagem fica travado para terminar o golpe")]
    public float tempoDoAtaque = 0.4f; 
    public bool estaAtacando = false;  
    
    private Collider2D colisorDoInimigo; 
    
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>(); 

        tamanhoOriginalX = Mathf.Abs(transform.localScale.x);
        tamanhoOriginalY = transform.localScale.y;

        // Mostra os corações no primeiro segundo do jogo para mostrar a vida cheia
        FindAnyObjectByType<HeartScript>().AtualizarCoracoes(vida, vidaMaxima);
    } 

    void Update()
    {
        inputDirection = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump") && isGrounded && !estaAtacando)
        {
            querPular = true; 
        }

        if (!estaAtacando)
        {
            ViraPersonagem();
        }

        if (inputDirection != 0f && !estaAtacando)
        {
            anim.SetBool("isWalking", true); 
        }
        else
        {
            anim.SetBool("isWalking", false); 
        }
        
        if ((Input.GetKeyDown(KeyCode.Z) || Input.GetButtonDown("Fire1")) && !estaAtacando && !sofrendoKnockback)
        {
            anim.SetTrigger("Atacar");
            estaAtacando = true; 
            
            rb2d.linearVelocity = new Vector2(0f, rb2d.linearVelocity.y);
            
            Invoke("FimDoAtaque", tempoDoAtaque); 
        }

        anim.SetBool("isJumping", !isGrounded);
    }

    private void FixedUpdate()
    {
        if (!sofrendoKnockback && !estaAtacando)
        {
            rb2d.linearVelocity = new Vector2(inputDirection * moveSpeed, rb2d.linearVelocity.y);
        }

        if (querPular && !sofrendoKnockback && !estaAtacando)
        {
            rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x, jumpForce);
            querPular = false; 
            isGrounded = false; 
        }
    }

    void ViraPersonagem()
    {
        if (inputDirection > 0f)
        {
            transform.localScale = new Vector3(tamanhoOriginalX, tamanhoOriginalY, 1f);
        }
        else if (inputDirection < 0f)
        {
            transform.localScale = new Vector3(-tamanhoOriginalX, tamanhoOriginalY, 1f);
        }
    }

    // --- SISTEMA DE COLISÃO ---

    private void OnCollisionEnter2D(Collision2D collision)
    {
        AvaliarColisao(collision);
        if (collision.gameObject.CompareTag("Inimigo"))
        {
            SofrerDano(collision.collider);
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        AvaliarColisao(collision);
        if (collision.gameObject.CompareTag("Inimigo"))
        {
            SofrerDano(collision.collider); 
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }

    private void AvaliarColisao(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector2 direcaoSuperficie = collision.contacts[i].normal;
            if (direcaoSuperficie.y > 0.5f)
            {
                isGrounded = true;
                return; 
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("AtaqueInimigo"))
        {
            SofrerDano(collision); 
        }
    }
    
    // --- SISTEMA DE DANO ---
    
    private void SofrerDano(Collider2D colisorAtaque)
    {
        if (taInvencivel) return; 

        taInvencivel = true;
        sofrendoKnockback = true; 
        estaAtacando = false; 

        if (colisorAtaque.CompareTag("AtaqueInimigo"))
        {
            if (colisorAtaque.transform.parent != null)
            {
                colisorDoInimigo = colisorAtaque.transform.parent.GetComponent<Collider2D>();
            }
        }
        else
        {
            colisorDoInimigo = colisorAtaque;
        }

        if (colisorDoInimigo != null)
        {
            Physics2D.IgnoreCollision(GetComponent<Collider2D>(), colisorDoInimigo, true);
        }

        Invoke("DesligarInvencibilidade", 1.5f);
        Invoke("FimDoKnockback", 0.3f); 

        rb2d.linearVelocity = new Vector2(0f, rb2d.linearVelocity.y);

        // 1. O herói perde a vida
        vida -= 1;

        // 2. Avisa o HeartScript para apagar um coração na tela
        FindAnyObjectByType<HeartScript>().AtualizarCoracoes(vida, vidaMaxima);

        // 3. Checa a quantidade vida para ver se morreu
        if (vida <= 0)
        {
            anim.SetTrigger("Morreu");
            rb2d.linearVelocity = Vector2.zero; 
            this.enabled = false; 

            rb2d.bodyType = RigidbodyType2D.Kinematic;
            GetComponent<Collider2D>().enabled = false;

            Invoke("ReiniciarFase", 2f); 
        }
        else
        {
            anim.SetTrigger("TomouDano"); 
        }
    }
    
    // --- FUNÇÕES TEMPORIZADAS ---
    
    private void DesligarInvencibilidade()
    {
        taInvencivel = false; 
        
        if (colisorDoInimigo != null)
        {
            Physics2D.IgnoreCollision(GetComponent<Collider2D>(), colisorDoInimigo, false);
            colisorDoInimigo = null; 
        }
    }

    private void FimDoKnockback()
    {
        sofrendoKnockback = false; 
    }

    private void FimDoAtaque()
    {
        estaAtacando = false;
    }
    
    private void ReiniciarFase()
    {
        FindAnyObjectByType<GameManager>().PerderVida();
    }

    // --- FUNÇÃO DE CURA PARA PEGAR CORAÇÕES NO CHÃO ---
    public void ReceberCura(int quantidade)
    {
        // Só cura se a vida atual for menor que a vida máxima
        if (vida < vidaMaxima)
        {
            vida += quantidade;
            
            // Avisa o HeartScript para acender um coração na tela!
            FindAnyObjectByType<HeartScript>().AtualizarCoracoes(vida, vidaMaxima);
        }
    }
}