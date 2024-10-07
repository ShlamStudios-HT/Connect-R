using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;
using static BoardManager;
using static AI;

public class Column : MonoBehaviour
{
    public GameObject prefab;
    public GameObject colButton;

    public int columnNum;
    public int mValue; //how many total columns and rows
    public List<Tile> tilesCol = new List<Tile>(); //list of tile scripts
    List<GameObject> tileObject = new List<GameObject>(); //list of the object of the tiles with the renderer

    public void dropPiece()
    {

        //saves the state of theb baord before the player's input goes through
        if (Opponent.aiPlayer.currentTurn == false)
        {
            Instance.undoBoardClone();
        }
        Tile.State pInput;
        if(Instance.turnNum%2 != 0)
        {
            pInput = Tile.State.Red;
        }
        else
        {
            pInput = Tile.State.Black;
        }

        Instance.turnNum++;
        

        //starts at the top of the column and goes down
        for (int i = tilesCol.Count-1; i>-1; i--)
        {
            if(tilesCol[i].tileState == Tile.State.Empty)
            {
                tilesCol[i].tileState = pInput;
                //Debug.Log(i);
                break; //stops the loop
            }
            else if(i == 0)
            {
                //gives that player their turn again because their move was invalid
                Instance.turnNum--;
                //Debug.Log("Move Invalid");
            }
            else
            {
                //Debug.Log("This slot has something.");
            }
        }

        Instance.updateBoard.Invoke();

    }

    //Shows the GUI of each column on the board
    //initializing the column + its position with the tiles going down, everything defaults with no queen
    public void setColumn(int nInput, int colInput)
    {
        float yPosition = this.transform.position.y;
        float columnPosition = ((float)mValue / 10) + columnNum;
        mValue = nInput;
        columnNum = colInput;
        colButton.transform.position = new Vector3(this.transform.position.x, yPosition+1, 0);
        for (int i = 0; i < mValue; i++)
        {
            
            GameObject tempTile = Instantiate(prefab, new Vector3(this.transform.position.x, yPosition, 0), transform.rotation, this.transform);
            yPosition -= 1;
            tempTile.GetComponent<Tile>().row = i;
            tilesCol.Add(tempTile.GetComponent<Tile>());
            tileObject.Add(tempTile);

        }

        Debug.Log("Tile count: " + tilesCol.Count);
    }

    public void destroyTiles()
    {
        Destroy(this.gameObject);
    }
    public void resetTiles()
    {
        for (int i = 0; i < mValue; i++)
        {
            tilesCol[i].tileState = Tile.State.Empty;
        }
    }

    public Tile.State returnTileState(int m)
    {
        return tilesCol[m].tileState;
    }

    public void assignTileState(int row, int tileState)
    {
        if(tileState == 0)
        {
            tilesCol[row].tileState = Tile.State.Empty;
        }
        else if (tileState == 1)
        {
            tilesCol[row].tileState = Tile.State.Red;
        }
        else if (tileState == 2)
        {
            tilesCol[row].tileState = Tile.State.Black;
        }
    }
}

