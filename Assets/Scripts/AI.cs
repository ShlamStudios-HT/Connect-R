using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using static BoardManager;
using static AI;
using Unity.VisualScripting;
using UnityEngine.UIElements;
using System.Data;
using System.ComponentModel.Design.Serialization;
using UnityEngine.Rendering;


public class AI : MonoBehaviour
{
    static public AI Opponent;
    public Player aiPlayer;

    // Start is called before the first frame update
    void Start()
    {
        if(Opponent != null)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Opponent = this;
        }
    }

    // Update is called once per frame
    void Update()
    {
        //if its the AI's turn then it will perform this function of making a move 
        if(aiPlayer.currentTurn && Instance.thisState == Game.Play)
        {
            makeMove();
        }
    }

    

    public void changeAIplayer(int input)
    {
        if(input == 0)
        {
            aiPlayer = Instance.redPlayer;
        }
        else
        {
            aiPlayer = Instance.blackPlayer;
        }
    }

    public void makeMove()
    {
        Instance.colScriptList[calculateMove()].dropPiece();
    }

    //this is where it calculates the best move with a tree in order to then be placed within the board inside the makeMove() function
    int calculateMove()
    {
        int bestMove = 0;
        float score = int.MinValue;
        for(int i = 0; i<Instance.m; i++)
        {
            Node boardCopy = new Node(i, Instance.boardState, true);
            float testNum = miniMax(0, true, boardCopy, int.MinValue, int.MaxValue);
            if (testNum > score)
            {
                score = testNum;
                bestMove = i;
                Debug.Log("Minmax board score: " + score+" at column "+i);
            }
        }
        return bestMove;
    }

    

    static float miniMax(int depth, bool isMax, Node board, float alpha, float beta)
    {
        if (board.winMove(board.playerID))
        {
            return board.score;
        }
        if (board.winMove(board.aiID))
        {
            return board.score;
        }

        //depth will change depending on the win condition of the game. depth starts at 1
        if (depth == 7)
        {
            return board.score;
        }

        //make a new board for each minimax in order for the AI to test out different trees or boards 
        if (isMax)
        {
            float maxEval = int.MinValue;   
            for (int i = 0; i < Instance.m; i++)
            {
                Node newNode = new Node(i, board.boardCopy, true);
                float eval = int.MinValue + 1;
                if(board.validMove)
                {
                    eval = miniMax(depth + 1, false, newNode, alpha, beta);
                   
                }
                maxEval = Mathf.Max(maxEval, eval);
                alpha = Mathf.Max(alpha, eval);
                //prune branch
                if (beta <= alpha)
                {
                    break;
                }
            }
            return maxEval;
        }
        else
        {
            float minEval = int.MaxValue;
            for (int i = 0; i < Instance.m; i++)
            {
                Node newNode = new Node(i, board.boardCopy, false);
                float eval = int.MaxValue - 1;
                if (board.validMove)
                {
                    eval = miniMax(depth + 1, true, newNode, alpha, beta);  
                    
                }
                minEval = Mathf.Min(minEval, eval);
                beta = Mathf.Min(beta, eval);
                //prune branch  
                if (beta <= alpha)
                {
                    break;
                }
            }
            return minEval;
        }
    }
}

public class Node
{
    public int colInput;
    public float score;
    public int[,] boardCopy;
    public int aiID;
    public int playerID;
    public bool validMove;
    public bool aiTurn;


    public Node(int colInput, int[,] boardCopy, bool aiTurn)
    {
        this.colInput = colInput;
        this.boardCopy = boardCopy.Clone() as int[,];
        this.aiID = Opponent.aiPlayer.playerNumber;

        score = 0;

        if(aiID == 1)
        {
            playerID = 2;
        }
        else
        {
            playerID = 1;
        }

        validMove = emulateBoardDrop(colInput, aiTurn);
        if(validMove == true)
        {
            score = checkWinCon(this.boardCopy);
        }
        else
        {
            score = -100000000;
        }
        
    }

    //emulates the drop function for the board on a copy of the board for the ai to explore
    bool emulateBoardDrop(int col, bool aiTurn)
    {
        int moveID;
        if (aiTurn)
        {
            moveID = Opponent.aiPlayer.playerNumber;
        }
        else
        {
            moveID = playerID;
        }

        for (int j = Instance.n - 1; j >= 0; j--)
        {
            if (boardCopy[j, col] == 0)
            {
                boardCopy[j, col] = moveID;
                return true; //returns true if the move was possible
            }
            else
            {   
                score = int.MinValue;
                //Debug.Log("Board is full.");
            }
        }

        return false;
    }

    //heuristics, this function scores the move based on how many spaces can make connect r
    public float checkWinCon(int[,] board)
    {
        
        //the potential score keeps track of how many r-1 in a row there is. This means that there is a higher potential of winning if they have more of these, so the board will be higher scored
        int totalWinPotential = 0;
        int totalLosePotential = 0;
        int totalPoints = 0;
        //tracks how many ways it can get r in a row in these directions in order to be added up later
        int rowPoints = 0;
        int colPoints = 0;
        int diaUpPoints = 0;
        int diaDownPoints = 0;
        for (int i = 0; i<Instance.m; i++)
        {
            for (int j = Instance.n - 1; j > 0; j--)
            {
                rowPoints = 0;
                colPoints = 0;
                diaDownPoints = 0;
                diaDownPoints = 0;
                //calculates if there are pieces in a row
                for (int k = 1; k <= Instance.r; k++)
                {
                    if (i + k < Instance.m && board[j, i + k] == 0)
                    {
                        totalPoints += k;
                    }
                    if (j + k < Instance.n && board[j + k, i] == 0)
                    {

                        totalPoints += k;
                    }
                    if (i + k < Instance.m && j + k < Instance.n && board[j + k, i + k] == 0)
                    {
    
                        totalPoints += k;
                    }
                    if (i + k < Instance.m && j - k > Instance.n - 1 && board[j - k, i + k] == 0)
                    {

                        totalPoints += k;
                    }
                }

                rowPoints = 0;
                colPoints = 0;
                diaDownPoints = 0;
                diaDownPoints = 0;

                for (int p = 1; p<=Instance.r; p++)
                {
                    if (i + p < Instance.m && board[j, i + p] == aiID)
                    {
                        rowPoints++;
                        totalPoints += (rowPoints * p);
                        if (rowPoints == Instance.r-1)
                        {
                            totalWinPotential++;
                        }
                    }
                    else
                    {
                        rowPoints = 0;
                    }
                    if (j + p < Instance.n && board[j + p, i] == aiID)
                    {
                        colPoints++;
                        totalPoints += (colPoints * p);
                        if (colPoints == Instance.r - 1)
                        {
                            totalWinPotential++;
                        }
                    }
                    else
                    {
                        colPoints = 0;
                    }
                    if (i + p < Instance.m && j + p < Instance.n && board[j + p, i + p] == aiID)
                    {
                        diaUpPoints++;
                        totalPoints += (diaUpPoints * p);
                        if (diaUpPoints == Instance.r - 1)
                        {
                            totalWinPotential++;
                        }
                    }
                    else
                    {
                        diaUpPoints = 0;
                    }
                    if (i + p < Instance.m && j - p > Instance.n - 1 && board[j - p, i + p] == aiID)
                    {
                        diaDownPoints++;
                        totalPoints += (diaDownPoints * p);
                        if (diaDownPoints == Instance.r - 1)
                        {
                            totalWinPotential++;
                        }
                    }
                    else
                    {
                        diaDownPoints = 0;
                    }
                }

                rowPoints = 0;
                colPoints = 0;
                diaDownPoints = 0;
                diaDownPoints = 0;
                for (int h = 1; h<=Instance.r; h++)
                {
                    if (i + h < Instance.m && board[j, i + h] == playerID)
                    {
                        rowPoints++;
                        totalPoints -= (rowPoints * h);
                        if (rowPoints >= Instance.r - 1)
                        {
                            totalLosePotential++;
                        }
                    }
                    else
                    {
                        rowPoints = 0;
                    }
                    if (j + h < Instance.n && board[j + h, i] == playerID)
                    {
                        colPoints++;
                        totalPoints -= (colPoints * h);
                        if (colPoints >= Instance.r - 1)
                        {
                            totalLosePotential++;
                        }
                    }
                    else
                    {
                        colPoints = 0;
                    }
                    if (i + h < Instance.m && j + h < Instance.n && board[j + h, i + h] == playerID)
                    {
                        diaUpPoints++;
                        totalPoints -= (diaUpPoints * h);
                        if (diaUpPoints >= Instance.r - 1)
                        {
                            totalLosePotential++;
                        }
                    }
                    else
                    {
                        diaUpPoints = 0;
                    }
                    if (i + h < Instance.m && j - h > Instance.n - 1 && board[j - h, i + h] == playerID)
                    {
                        diaDownPoints++;
                        totalPoints -= (diaDownPoints * h);
                        if (diaDownPoints >= Instance.r - 1)
                        {
                            totalLosePotential++;
                        }
                    }
                    else
                    {
                        diaDownPoints = 0;
                    }
                }
                //add the points for that spot
            }

        }

        if(totalWinPotential != 0)
        {
            totalPoints = totalWinPotential * totalPoints;
        }
        if(totalLosePotential != 0)
        {
            totalPoints = totalPoints / totalLosePotential;
        }

        if (winMove(playerID))
        {
            return (-100000000000);
        }
        if (winMove(aiID))
        {
            return totalPoints*100000000000;
        }
        
        return totalPoints;
    }


    //Really old evaluate that broke but is here as backup
    //public bool winMove(int player)
    //{
    //    int count = 0;
    //    for (int i = 0; i < Instance.m; i++)
    //    {
    //        for (int j = 0; j < Instance.n; j++)
    //        {

    //            //Keeps track of diagonal scores then compares them
    //            int DiaUpCount = 0;
    //            int DiaDownCount = 0;


    //            //First if statement checks the diagonals to the right of the coloumn at i 
    //            for (int k = 0; k < Instance.r; k++)
    //            {
    //                int diaUp = j + k;
    //                int diaDown = j - k;

    //                int columnDia = i + k;

    //                //something is wrong with this if state
    //                if (diaUp < Instance.n && columnDia < Instance.m)
    //                {
    //                    //Debug.Log("Comparing diagonal up"+ boardState[j, i]+"\t" + boardState[diaUp,columnDia]);
    //                    //keeps track of diagonal up pieces in a row
    //                    if (boardCopy[j, i] == boardCopy[diaUp, columnDia])
    //                    {

    //                        if (boardCopy[j, i] == player)
    //                        {
    //                            DiaUpCount++;
    //                            //Debug.Log("Red scored 1 ");
    //                        }

    //                    }
    //                }
    //                if (diaDown >= 0 && columnDia < Instance.m)
    //                {
    //                    //Debug.Log("Comparing diagonal down" + boardState[j, i] + "\t" + boardState[diaDown, columnDia]);
    //                    //keeps track of diagonal down pieces in a row
    //                    if (boardCopy[j, i] == boardCopy[diaDown, columnDia])
    //                    {
    //                        if (boardCopy[j, i] == player)
    //                        {
    //                            DiaDownCount++;
    //                            //Debug.Log("Red scored 1 ");
    //                        }

    //                    }
    //                }
    //            }

    //            //counters that keep a temporary count of the pieces in a row 

    //            int tempUp = 0;
    //            int tempRight = 0;

    //            //after checking diagonals, this checks horizontal and vertical pieces
    //            for (int p = 0; p < Instance.r; p++)
    //            {
    //                int piecesToRight = i + p;
    //                int piecesUp = j + p;

    //                if (piecesToRight < Instance.m)
    //                {
    //                    //Debug.Log("Comparing Horizontal " + boardState[j, i] + "\t" + boardState[j, piecesToRight]);
    //                    if (boardCopy[j, i] == boardCopy[j, piecesToRight])
    //                    {
    //                        if (boardCopy[j, i] == player)
    //                        {
    //                            tempRight++;
    //                            //Debug.Log("Red scored 1 on turn "+turnNum);
    //                        }
    //                    }
    //                }
    //                if (piecesUp < Instance.n)
    //                {
    //                    //Debug.Log("Comparing Vertical " + boardState[j, i] + "\t" + boardState[piecesUp,i]);
    //                    if (boardCopy[j, i] == boardCopy[piecesUp, i])
    //                    {
    //                        if (boardCopy[j, i] == player)
    //                        {
    //                            tempUp++;
    //                            //Debug.Log("Red scored 1 on turn "+turnNum);
    //                        }
    //                    }
    //                }
    //            }

    //            if(tempRight == Instance.r|| tempUp == Instance.r||DiaDownCount == Instance.r ||  DiaUpCount == Instance.r)
    //            {
    //                return true;
    //            }
    //            //Debug.Log(tempRight + "\t" + tempUp + "\t" + DiaDownCount + "\t" + DiaUpCount);
    //        }
    //    }
    //    return false;
    //}

    public bool winMove(int player)
    {
        //checks if the player has r in a row, vertical, or diagonally
        for (int i = 0; i < Instance.n; i++)
        {
            for (int j = 0; j <= Instance.m - Instance.r; j++)
            {
                if (checkHorizontal(i, j, player) == true)
                {
                    //Debug.Log("Winner found horizontal "+ player);
                    return true;
                }

            }
        }

        //this function is being weird, check back on it at some point
        for(int i = 0; i < Instance.m; i++)
        {
            for(int j = 0; j <=Instance.n - Instance.r; j++)
            {
                if (checkVertical(j, i, player) == true)
                {
                    //Debug.Log("Winner found vertical "+ player);
                    return true;
                }
            }
        }

        for(int i = Instance.r - 1; i< Instance.n; i++)
        {
            for(int j = 0; j < Instance.m-Instance.r; j++)
            {
                if (checkDiagonalDown(i, j, player) == true)
                {
                    //Debug.Log("Winner found diagonal down "+ player);
                    return true;
                }
            }
        }

        for(int i = 0; i<= Instance.n - Instance.r; i++)
        {
            for(int j = 0; j<= Instance.m - Instance.r;j++)
            {
                if (checkDiagonalUp(i, j, player) == true)
                {
                    //Debug.Log("Winner found diagonal up "+ player);
                    return true;
                }
            }    
        }

        //Debug.Log("No winner found ");
        return false;
    }

    bool checkHorizontal(int row, int col, int player)
    {
        for(int i = 0; i<Instance.r;i++)
        {
            if (boardCopy[row,col+i] != player)
            {
                return false;
            }
        }
        return true;
    }

    bool checkVertical(int row, int col, int player)
    {
        int same = 0;
        for (int i = 0; i < Instance.r; i++)
        {
            same++;
           if (boardCopy[row+i, col] != player)
            {
                return false;
            }
        }
        if(same != Instance.r)
        {
            return false;
        }
        return true;
    }


    bool checkDiagonalDown(int row, int col, int player)
    {
        for(int i = 0; i<Instance.r; i++)
        {
            if(row-i < 0 || col+i>=Instance.m)
            {
                return false;
            }
            else if (boardCopy[row-i,col+i] != player)
            {
                return false;
            }
        }
        return true;
    }

    bool checkDiagonalUp(int row, int col, int player) 
    {
        for (int i = 0; i < Instance.r; i++)
        {
            if (row + i >= Instance.n || col + i >= Instance.m)
            {
                return false;
            }
            else if (boardCopy[row + i, col + i] != player)
            {
                return false;
            }
        }
        return true;
    }
}
