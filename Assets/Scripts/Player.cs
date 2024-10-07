using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Player : MonoBehaviour
{
    public int currentPoints;

    public int playerNumber;
    //denotes which color the player is, player 1 = red and player 2 = black

    public bool currentTurn;

    Tile.State playerColor;

    public Player(int pNum)
    {
        currentPoints = 0;
        playerNumber = pNum;
        playerColor = new Tile.State();
        if (playerNumber == 1)
        {
            currentTurn = true;
            playerColor = Tile.State.Red;
        }
        else
        {
            currentTurn = false;
            playerColor = Tile.State.Black;
        }
    }

    public void Reset()
    {
        currentPoints = 0;
        if (playerNumber == 1)
        {
            currentTurn = true;
            playerColor = Tile.State.Red;
        }
        else
        {
            currentTurn = false;
            playerColor = Tile.State.Black;
        }
    }

    private void Update()
    {
        
    }

}
