using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MovePlayer2D : MonoBehaviour {

    public float movHor = 0;
    public float velMov = 0;
    public float upMove = 0;
    public float suavizado;

    Vector3 vel = Vector3.zero; //new Vector3(0,0,0)

    //Variable misteriosa
    public bool derecha = true;
    public bool isGround;
    public bool jump;

    public Rigidbody2D rb2d;
    public Animator anim;

    public LayerMask suelo;
    public Transform nivelSuelo;
    public Vector3 dimensiones;

    public int points = 0;

    public Transform originalParent;
    public TMP_Text frutas;


    private void Start(){
        originalParent = this.transform.parent;
        rb2d = this.GetComponent<Rigidbody2D>();
        frutas.text = points.ToString();
    }

    // Update is called once per frame
    void Update() {
        movHor = Input.GetAxisRaw("Horizontal") * velMov; //-1,0,1

        if ((Input.GetButtonDown("Jump") && isGround)){
            rb2d.AddForce(new Vector2(0, upMove));
        }

        if (Mathf.Abs(movHor) > 0){
            anim.SetBool("IsRunning",true);
        } else {
            anim.SetBool("IsRunning", false);
        }

        isGround = Physics2D.OverlapBox(nivelSuelo.position, dimensiones,0,suelo);

        anim.SetBool("Jump", isGround);
        frutas.text = points.ToString();
    }

    private void FixedUpdate() {
        mover(movHor * Time.deltaTime);

    }
    
    public void mover(float m){
        Vector3 velI = new Vector3(m, rb2d.velocity.y,0);

        rb2d.velocity = Vector3.SmoothDamp(rb2d.velocity,velI,ref vel, suavizado);

        if(m > 0 && !derecha){
            voltear();
        } else if (m < 0 && derecha){
            voltear();
        }
    }

    public void voltear(){
        derecha = !derecha;
        Vector3 escala = this.transform.localScale;
        escala.x *= -1; //escala.x*-1
        this.transform.localScale = escala;
    }

    private void OnTriggerEnter2D(Collider2D collision){
        if(collision.gameObject.tag == "Fruta"){
            points += 100;
            collision.gameObject.GetComponent<Animator>().SetTrigger("Grab");
            Destroy(collision.gameObject,1.0f);
        }
    }

    public void SetParent(Transform newParent){
        originalParent = this.transform.parent;
        this.transform.parent = newParent;
    }

    public void ResetParent()
    {
        this.transform.parent = originalParent;
    }


    void OnDrawGizmos()
    {
        Gizmos.color = isGround ? Color.red : Color.yellow;
        Gizmos.DrawWireCube(nivelSuelo.position, dimensiones);
    }



}
