using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragAndDrop : MonoBehaviour{

    private Camera mCamara;
    Vector3 mousePos;
    public float startX, startY;
    public bool isHeld;

    public SpriteRenderer sr;
    public Color original;
    public Color over;

    private void Awake()
    {
        mCamara = Camera.main;
    }

    private void Start()
    {
        original = sr.color;
    }

    // Update is called once per frame
    void Update(){
        if (isHeld){
            mousePos = Input.mousePosition;
            mousePos = mCamara.ScreenToWorldPoint(mousePos);

            this.gameObject.transform.localPosition = new Vector3(mousePos.x-startX, mousePos.y-startY,0);
        }
    }

    private void OnMouseDown(){
        mousePos = Input.mousePosition;
        mousePos = mCamara.ScreenToWorldPoint(mousePos);

        startX = mousePos.x - this.transform.position.x;
        startY = mousePos.y - this.transform.position.y;
        isHeld = true;
    }

    private void OnMouseUp(){
        isHeld = false;
    }

    private void OnMouseOver(){
        sr.color = over;
    }

    private void OnMouseExit(){
        sr.color = original;
    }
}
