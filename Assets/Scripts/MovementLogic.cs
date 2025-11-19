using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementLogic : MonoBehaviour
{
    private Rigidbody rb;
    public float walkspeed = 3f, runspeed = 6f, jumppower = 5f, fallspeed = 2f, airMultiplier = 0.3f;
    public Transform PlayerOrientation;
    private float horizontalInput;
    private float verticalInput;
    private Vector3 moveDirection;
    private bool grounded = true;
    private bool aerialboost = true;

    public Animator anim;
    public CameraLogic camlogic;

    // STATUS HIDUP
    private bool isDead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (isDead) return; // jika mati, hentikan semua kontrol

        Movement();
        Jump();
        TasbihLogic();
        QTEAyatKursi();
        InteractLogic();

        // Contoh pemicu kematian sementara (bisa diganti dengan logika serangan musuh)
        if (Input.GetKeyDown(KeyCode.K))
        {
            Die();
        }
    }

    private void Movement()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
        moveDirection = PlayerOrientation.forward * verticalInput + PlayerOrientation.right * horizontalInput;

        float speed = Input.GetKey(KeyCode.LeftShift) ? runspeed : walkspeed;

        if (moveDirection != Vector3.zero)
        {
            rb.velocity = new Vector3(moveDirection.normalized.x * speed, rb.velocity.y, moveDirection.normalized.z * speed);
            anim.SetBool("Walk", !Input.GetKey(KeyCode.LeftShift));
            anim.SetBool("Run", Input.GetKey(KeyCode.LeftShift));
        }
        else
        {
            rb.velocity = new Vector3(0, rb.velocity.y, 0);
            anim.SetBool("Walk", false);
            anim.SetBool("Run", false);
        }
    }

    private void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && grounded)
        {
            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            rb.AddForce(Vector3.up * jumppower, ForceMode.Impulse);
            grounded = false;
            anim.SetBool("Jump", true);
        }
        else if (!grounded)
        {
            rb.AddForce(Vector3.down * fallspeed * rb.mass, ForceMode.Force);

            if (aerialboost)
            {
                rb.AddForce(moveDirection.normalized * walkspeed * 10f * airMultiplier, ForceMode.Impulse);
                aerialboost = false;
            }
        }
    }

    public void groundedchanger()
    {
        grounded = true;
        aerialboost = true;
        anim.SetBool("Jump", false);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            groundedchanger();
        }
    }

    private void TasbihLogic()
    {
        if (Input.GetKey(KeyCode.Mouse1))
        {
            anim.SetBool("ShowTasbih", true);

            if (camlogic != null)
                camlogic.CameraModeChanger(false, true); // masuk mode AIM (tasbih)
        }
        else 
        {
            anim.SetBool("ShowTasbih", false);

            if (camlogic != null)
                camlogic.CameraModeChanger(true, false); // kembali ke TPS mode
        }
    }


    private void QTEAyatKursi()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            anim.SetTrigger("AyatKursi");
            // TODO: tambahkan efek "pukul mundur hantu"
        }
    }

    private void InteractLogic()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            anim.SetTrigger("Interact");
            // TODO: interaksi ambil huruf / bicara ustadz
        }
    }

    private void Die()
    {
        isDead = true;
        anim.SetTrigger("Die");
        rb.velocity = Vector3.zero;
        rb.isKinematic = true; // biar tubuh gak jatuh aneh
        // TODO: Tambah efek suara / game over di sini
    }
}
