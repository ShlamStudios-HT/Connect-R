using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Events;

public class BoardManager : MonoBehaviour
{
    public static BoardManager Instance;

    //n = rows, m = columns, r = amount needed to win
    public int m = 7;
    public int n = 6;
    public int r = 4;

    public int turnNum;

    public TMP_InputField mInputGui;
    public TMP_InputField nInputGui;
    public TMP_InputField rInputGui;

    public TextMeshProUGUI currentTurn; //displays who's turn it is
    //public TextMeshProUGUI killDisplay; 

    //Controls the columns on the board, board will have n amount amount of columns with m amount of tiles
    public GameObject columnPrefab;
    public List<GameObject> columnList;
    public List<Column> colScriptList;

    [SerializeField] public int[,] boardState;
    [SerializeField] int[,] undoBoard;

    public Player redPlayer;
    public Player blackPlayer;

    public UnityEvent updateBoard;

    public enum Game {Play, End }
    public Game thisState;

    private void Awake()
    {
        if(Instance != null)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }

        thisState = Game.End;
        turnNum = 1;
        boardState = new int[n,m];
        undoBoard = boardState.Clone() as int[,];
    }
    private void Update()
    {
        //keeps track of whos turn it is 
        if (turnNum%2 != 0 && thisState == Game.Play)
        {
            currentTurn.text = "Red's Turn";
            redPlayer.currentTurn = true;
            blackPlayer.currentTurn = false;
        }
        else if (turnNum%2 == 0 && thisState == Game.Play) 
        {
            currentTurn.text = "Black's Turn";
            redPlayer.currentTurn= false;
            blackPlayer.currentTurn = true;
        }

        if(turnNum == (n*m)+1)
        {
            thisState = Game.End;
        }
       
    }
    public void instantiateBoard()
    {
        if(thisState == Game.End)
        {
            clearBoard();
        }
        columnList = new List<GameObject>();
        float yPosition = m / 2;
        float columnPosition = (-m / 2);
        for (int i = 0; i<m; i++)
        {
            GameObject temp = Instantiate(columnPrefab, new Vector3(columnPosition, yPosition, 0), transform.rotation);
            temp.GetComponent<Column>().setColumn(n, i);
            columnList.Add(temp);
            colScriptList.Add(temp.GetComponent<Column>());

            columnPosition += 1;
        }
    }

    public void inputChange()
    {
        if (int.TryParse(mInputGui.text, out int result))
        {
            n = result;
        }
        else
        {
            Debug.Log("Attempted Conversion from text to n input");
            Debug.Log(mInputGui.ToString());
        }
        if (int.TryParse(nInputGui.text, out int resultM))
        {
            m = resultM;
        }
        else
        {
            Debug.Log("Attempted Conversion from text to m input");
            Debug.Log(nInputGui.ToString());
        }
        if (int.TryParse(rInputGui.text, out int result3))
        {
            r = result3;
        }
        else
        {
            Debug.Log("Attempted Conversion from text to r input");
            Debug.Log(rInputGui.ToString());
        }

    }

    public void copyBoardToArr()
    {
        boardState = new int[n, m];
        for(int i = 0; i<m; i++)
        {
            for(int j = 0; j < n; j++)
            {
                if (colScriptList[i].returnTileState(j) == Tile.State.Empty)
                {
                    boardState[j, i] = 0;
                }
                else if (colScriptList[i].returnTileState(j) == Tile.State.Red)
                {
                    boardState[j,i] = 1;
                }
                else if (colScriptList[i].returnTileState(j) == Tile.State.Black)
                {
                    boardState[j,i] = 2;
                }
            }
        }
    }

    public void copyArrToBoard()
    {
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++)
            {
                colScriptList[i].assignTileState(j, boardState[j, i]);

            }
        }
    }

    public void undoBoardClone()
    {
        undoBoard = new int[n, m];
        undoBoard = boardState.Clone() as int[,];
    }

    public void undoButton()
    {
        boardState = undoBoard.Clone() as int[,];

        //changes it within the actual onscreen board
        copyArrToBoard();
        turnNum -= 2;
    }    


    //resets the board
    void clearBoard()
    {
        for(int i = 0; i<colScriptList.Count; i++)
        {
            colScriptList[0].destroyTiles();
            Destroy(columnList[i]);
        }
        columnList.Clear();
        colScriptList.Clear();
        thisState = Game.Play;
        turnNum = 1;
        boardState = new int[n, m];
        redPlayer.Reset();
        blackPlayer.Reset();
        updateBoard.AddListener(checkWinner);
    }
  

    public void checkWinner()
    {
        //tracks the best score for each player so far
        int bestRScore = 0;
        int bestBScore = 0;

        copyBoardToArr();

        for (int i = 0; i < columnList.Count; i++)
        {
            for (int j = 0; j < n; j++) {
                bestBScore = 0;
                bestRScore = 0;

                //Keeps track of diagonal scores then compares them
                int RDiaUpCount = 0;
                int RDiaDownCount = 0;
                int BDiaUpCount = 0;
                int BDiaDownCount = 0;

                //First if statement checks the diagonals to the right of the coloumn at i 
                for (int k = 0; k < r; k++) {
                    int diaUp = j+k;
                    int diaDown = j-k;

                    int columnDia = i + k;

                    //something is wrong with this if state
                    if (diaUp < n && columnDia<columnList.Count)
                    {
                        //Debug.Log("Comparing diagonal up"+ boardState[j, i]+"\t" + boardState[diaUp,columnDia]);
                        //keeps track of diagonal up pieces in a row
                        if (boardState[j, i] == boardState[diaUp, columnDia])
                        {
                            
                            if (boardState[j, i] == 1)
                            {
                                RDiaUpCount++;
                                //Debug.Log("Red scored 1 ");
                            }
                            if (boardState[j, i] == 2)
                            {
                                BDiaUpCount++;
                                //Debug.Log("Black scored 1 ");
                            }
                        }
                    }
                    if(diaDown >= 0 && columnDia < columnList.Count)
                    {
                        //Debug.Log("Comparing diagonal down" + boardState[j, i] + "\t" + boardState[diaDown, columnDia]);
                        //keeps track of diagonal down pieces in a row
                        if (boardState[j, i] == boardState[diaDown, columnDia])
                        {
                            if (colScriptList[i].returnTileState(j) == Tile.State.Red )
                            {
                                RDiaDownCount++;
                                //Debug.Log("Red scored 1 ");
                            }
                            if (colScriptList[i].returnTileState(j) == Tile.State.Black)
                            {
                                BDiaDownCount++;
                                //Debug.Log("Black scored 1 ");
                            }
                        }
                    }
                   
                    if(RDiaDownCount >= RDiaUpCount)
                    {
                        bestRScore = RDiaDownCount;
                    }
                    else
                    {
                        bestRScore = RDiaUpCount;
                    }

                    if (BDiaUpCount >= BDiaDownCount) {
                        bestBScore = BDiaUpCount;
                    }
                    else
                    {
                        bestBScore = BDiaDownCount;
                    }
                }

                //counters that keep a temporary count of the pieces in a row 

                int tempRUp = 0;
                int tempRRight = 0;
                int tempBUp = 0;
                int tempBRight = 0;
                //after checking diagonals, this checks horizontal and vertical pieces
                for(int p = 0; p < r; p++)
                {
                    int piecesToRight = i + p;
                    int piecesUp = j + p;

                    if(piecesToRight<columnList.Count)
                    {
                        //Debug.Log("Comparing Horizontal " + boardState[j, i] + "\t" + boardState[j, piecesToRight]);
                        if (boardState[j,i] == boardState[j,piecesToRight])
                        {
                            if (boardState[j,i] == 1)
                            {
                                tempRRight++;
                                //Debug.Log("Red scored 1 on turn "+turnNum);
                            }
                            else if (boardState[j, i] == 2)
                            {
                                tempBRight++;
                                //Debug.Log("Black scored 1 on turn "+turnNum);
                            }
                        }
                    }
                    if(piecesUp<n)
                    {
                        //Debug.Log("Comparing Vertical " + boardState[j, i] + "\t" + boardState[piecesUp,i]);
                        if (boardState[j, i] == boardState[piecesUp, i])
                        {
                            if (boardState[j, i] == 1)
                            {
                                tempRUp++;
                                //Debug.Log("Red scored 1 on turn "+turnNum);
                            }
                            else if (boardState[j, i] == 2)
                            {
                                tempBUp++;
                                //Debug.Log("Black scored 1 on turn "+turnNum);
                            }
                        }
                    }
                    
                    if (redPlayer.currentPoints < tempRUp)
                    {
                        redPlayer.currentPoints = tempRUp;
                    }
                    else if (redPlayer.currentPoints < tempRRight)
                    {
                        redPlayer.currentPoints = tempRRight;
                    }
                    else if (redPlayer.currentPoints < bestRScore)
                    {
                        redPlayer.currentPoints = bestRScore;
                    }
                    if (blackPlayer.currentPoints < tempBUp)
                    {
                        blackPlayer.currentPoints = tempBUp;
                    }
                    else if(blackPlayer.currentPoints < tempBRight)
                    {
                        blackPlayer.currentPoints = tempBRight;
                    }
                    else if (blackPlayer.currentPoints < bestBScore)
                    {
                        blackPlayer.currentPoints = bestBScore;
                    }
                }
            }
            //if win condition is met then activate the code to show the winner and stop the game
            if(blackPlayer.currentPoints>=r)
            {
                playerWon(blackPlayer);
            }
            if(redPlayer.currentPoints>=r)
            {
                playerWon(redPlayer);
            }
        }
    }

    //in the case that more things need to happen when a player has won, for now it shows the text and stops the game from continually
    public void playerWon(Player winner)
    {
        thisState = Game.End;
        currentTurn.text = "Player " + winner.playerNumber + " Won!";
    }
}


