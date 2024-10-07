using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Tile : MonoBehaviour
{
    public int row;
    public SpriteRenderer spriteRenderer;
    public Sprite redSprite;
    public Sprite blackSprite;
    public Sprite blankSprite;
    
    public enum State {Empty, Red, Black };
    public State tileState;

    // Start is called before the first frame update
    void Awake()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        tileState = State.Empty;
    }


    //changes the sprite depending on the state 
    void spriteChange()
    {
        if (tileState == State.Empty)
        {
            spriteRenderer.sprite = blankSprite;
        }
        else if (tileState == State.Red) {
            spriteRenderer.sprite = redSprite;
        }
        else if(tileState == State.Black)
        {
            spriteRenderer.sprite = blackSprite;
        }
    }

    public int returnTileState()
    {
        if (tileState == State.Empty)
        {
            return 0;
        }
        else if (tileState == State.Red)
        {
            return 1;
        }
        else if (tileState == State.Black)
        {
            return 2;
        }
        return -1;
    }

    // Update is called once per frame
    void Update()
    {
        spriteChange();
    }
}
