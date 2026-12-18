//using System.ComponentModel.DataAnnotations.Schema;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public PlayerStats playerStats;
    public Inventory inventory;
    public bool inventoryShowing = false;

    // Komponenty gracza
    private Rigidbody2D rb;
    private BoxCollider2D coll;
    private SpriteRenderer sprite;
    //private Animator anim;

    public int digSpeed = 20;
    private int pressTime = 0, pressTimeL = 0, pressTimeR = 0;


    // Warstwa określająca, co uważamy za podłoże, na którym gracz może skakać
    [SerializeField] private LayerMask isOnGround;

    // Parametry ruchu gracza
    private float dirX = 0f, dirY = 0f;
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float flySpeed = 4f;
    [SerializeField] private Transform player;

    // Enumeracja określająca różne stany ruchu gracza
    private enum MovementState { idle, running, flying, falling }
    public TerrainGeneration terrainGenerator;

    // Efekt dźwiękowy lotu
    //[SerializeField] private AudioSource jumpSoundEffect;

    // Metoda wywoływana przy starcie gry
    private void Start()
    {
        // Inicjalizacja komponentów
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<BoxCollider2D>();
        sprite = GetComponent<SpriteRenderer>();
        // anim = GetComponent<Animator>();
        inventory = GetComponent<Inventory>();
    }

    // Metoda wywoływana co klatkę gry
    private void Update()
    {
        // Odczyt wejścia gracza
        dirX = Input.GetAxisRaw("Horizontal");
        dirY = Input.GetAxis("Vertical");

        if (Input.GetKeyDown(KeyCode.Q))                //kliknięcie q zmienia zmienną poka ekwiupunek
        {
            inventoryShowing = !inventoryShowing;
        }

        // Aktualizacja prędkości gracza
        if (dirY > 0)
        {
            // Jeśli gracz naciska strzałkę w górę, leci do góry z prędkością flySpeed 
            rb.velocity = new Vector2(dirX * moveSpeed, dirY * flySpeed);

        }
        else
        {
            // Jeśli gracz naciska strzałki w lewo lub w prawo porusza sie horyzontalnie 
            rb.velocity = new Vector2(dirX * moveSpeed, rb.velocity.y);
        }

        // Zwiększ paliwo niezależnie od tego, czy gracz leci czy nie


        inventory.inventoryUI.SetActive(inventoryShowing);

        // Aktualizacja stanu animacji
        // UpdateAnimationState();

    }


    private void FixedUpdate()
    {
        dirX = Input.GetAxisRaw("Horizontal");
        dirY = Input.GetAxis("Vertical");

        if (dirY < 0)       //psucie bloku poniżej
        {
            if (IsGrounded())//jeżeli gracz jest na ziemi
            {
                if (digSpeed < pressTime)
                {//usuwa kratke o odpowiedniej pozycji
                    terrainGenerator.RemoveTile(Mathf.RoundToInt(player.position.x - 0.5f),
                                                Mathf.RoundToInt(player.position.y - 1.5f));
                    pressTime = 0;
                    playerStats.AddCurFuel(-1); //zmniejsza paliwo 

                }
                ++pressTime;
            }
        }

        else { pressTime = 0; }

        if (dirX < 0) //psucie bloku w prawo i w lewo
        {
            if (IsGrounded())
            {
                if (digSpeed < pressTimeL)
                {
                    terrainGenerator.RemoveTile(Mathf.RoundToInt(player.position.x - 1.5f),
                                                Mathf.RoundToInt(player.position.y - 0.5f));
                    pressTimeL = 0;
                    playerStats.AddCurFuel(-1);

                }
                ++pressTimeL;

            }
            else { pressTimeL = 0; }
        }
        else if (dirX > 0)
        {
            if (IsGrounded())
            {
                if (digSpeed < pressTimeR)
                {
                    terrainGenerator.RemoveTile(Mathf.RoundToInt(player.position.x + 0.5f),
                                                Mathf.RoundToInt(player.position.y - 0.5f));
                    pressTimeR = 0;
                    playerStats.AddCurFuel(-1);
                }
                ++pressTimeR;

            }


        }
        else { pressTimeR = 0; }


    }

    // Metoda aktualizująca stan animacji w zależności od ruchu gracza
    private void UpdateAnimationState()
    {
        MovementState state;

        // Sprawdzenie kierunku ruchu gracza
        if (dirX > 0f)
        {
            state = MovementState.running;
            sprite.flipX = false;
        }
        else if (dirX < 0f)
        {
            state = MovementState.running;
            sprite.flipX = true;
        }
        else
        {
            state = MovementState.idle;
        }

        // Sprawdzenie, czy gracz leci lub opada
        if (rb.velocity.y > .1f)
        {
            state = MovementState.flying;
        }
        else if (rb.velocity.y < -.1f)
        {
            state = MovementState.falling;
        }

        // Ustawienie odpowiedniego stanu animacji
        // anim.SetInteger("state", (int)state);
    }

    // Metoda sprawdzająca, czy gracz jest na ziemi
    private bool IsGrounded()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, .1f, isOnGround);
    }


}
