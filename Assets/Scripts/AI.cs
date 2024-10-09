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
            //needs to evaluate the first move because of the way my node class works
            Node boardCopy = new Node(i, Instance.boardState, true);
            //if(boardCopy.winMove(aiPlayer.playerNumber))
            //{
            //    bestMove = i;
            //    score = 1000000000000000000f;
            //}
            if (boardCopy.score > (score))
            {
                score = boardCopy.score;
                bestMove = i;
            }

            float testNum = miniMax(1, false, boardCopy, int.MinValue, int.MaxValue);
            if (testNum > (score))
            {
                score = testNum;
                bestMove = i;
            }
            Debug.Log("Minmax board score: " + score + " at column " + i);
        }
        return bestMove;
    }

    

    static float miniMax(int depth, bool isMax, Node board, float alpha, float beta)
    {
        if(board.winMove(board.playerID))
        {
            float temp = (-100000000000);
            return temp;
        }
        if (board.winMove(board.aiID))
        {
            float temp = (100000000000);
            return temp;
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

                if (newNode.winMove(board.aiID))
                {
                    float temp = 100000000000 / (1+depth);
                    return temp ;
                }

                if (newNode.validMove)
                {
                    float eval = miniMax(depth + 1, false, newNode, alpha, beta);
                    eval = eval / (2+depth);
                    maxEval = Mathf.Max(maxEval, eval);
                    alpha = Mathf.Max(alpha,eval);
                }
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
                if (newNode.winMove(board.playerID))
                {
                    float temp = (100000000000 / (1+depth));
                    return temp;
                }
                if (newNode.validMove)
                {
                    float eval = miniMax(depth + 1, true, newNode, alpha, beta);
                    eval = eval / (depth+2);
                    minEval = Mathf.Min(minEval, eval);
                    beta = Mathf.Min(beta, eval);
                    //prune branch   
                    
                }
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
            score = checkWinCon2(this.boardCopy);
        }
        else
        {
            score = -1000000;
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


    //2nd heuristics because first one sucks 
    public float checkWinCon2(int[,] board)
    {
        //if(winMove(aiID))
        //{
        //    return 100000000000;
        //}
        //if(winMove(playerID))
        //{
        //    return -100000000000;
        //}
        float boardScore = 0;
        
        //checks every single piece on the board, empty or not
        for(int col = 0; col<Instance.m; col++)
        {
            for(int row = 0; row<Instance.n; row++)
            {
                //checks for the ai pieces found within a row
                if (checkDirection(row, col, aiID, 1, 0, Instance.r-1))
                {
                    int temp = Instance.r +1;
                    boardScore -= temp;
                }
                if (checkDirection(row, col, aiID, 0, 1, Instance.r - 1))
                {
                    int temp = Instance.r+1;
                    boardScore -= temp;
                }
                if (checkDirection(row, col, aiID, 1, 1, Instance.r - 1))
                {
                    int temp = Instance.r +1;
                    boardScore -= temp;
                }
                if (checkDirection(row, col, aiID, 1, -1, Instance.r - 1))
                {
                    int temp = Instance.r +1;
                    boardScore -= temp;
                }
                //checks for the ai pieces found within a row
                if (checkDirection(row, col, playerID, 1, 0, Instance.r - 1))
                {
                    int temp = Instance.r-1;
                    boardScore += temp;
                }
                if (checkDirection(row, col, playerID, 0, 1, Instance.r - 1))
                {
                    int temp = Instance.r-1;
                    boardScore += temp;
                }
                if (checkDirection(row, col, playerID, 1, 1, Instance.r - 1))
                {
                    int temp = Instance.r -1;
                    boardScore += temp;
                }
                if (checkDirection(row, col, playerID, 1, -1, Instance.r - 1))
                {
                    int temp = Instance.r-1;
                    boardScore += temp;
                }
                for (int samePiece = 1; samePiece<=Instance.r; samePiece++)
                {
                    //checks for the empty pieces found within a row
                    if (checkDirection(row, col, 0, 1, 0, samePiece))
                    {
                        int temp = samePiece + 1;
                        boardScore -= samePiece;
                    }
                    if (checkDirection(row, col, 0, 0, 1, samePiece))
                    {
                        int temp = samePiece + 1;
                        boardScore -= samePiece;
                    }
                    if (checkDirection(row, col, 0, 1, 1, samePiece))
                    {
                        int temp = samePiece + 1;
                        boardScore -= samePiece;
                    }
                    if (checkDirection(row, col, 0, 1, -1, samePiece))
                    {
                        int temp = samePiece + 1;
                        boardScore -= samePiece;
                    }
                    //checks for the ai pieces found within a row
                    if (checkDirection(row, col, aiID, 1, 0, samePiece))
                    {
                        int temp = samePiece + 1;
                        boardScore += temp * samePiece ;
                    }
                    if(checkDirection(row, col, aiID, 0, 1, samePiece))
                    {
                        int temp = samePiece + 1;
                        boardScore += temp * samePiece ;
                    }
                    if (checkDirection(row, col, aiID, 1, 1, samePiece))
                    {
                        int temp = samePiece + 1;
                        boardScore += temp * samePiece;
                    }
                    if (checkDirection(row, col, aiID, 1, -1, samePiece))
                    {
                        int temp = samePiece + 1;
                        boardScore += temp * samePiece;
                    }
                    //checks the players 
                    if (checkDirection(row, col, playerID, 1, 0, samePiece))
                    {
                        int temp = samePiece + 1;
                        boardScore -= temp * samePiece;
                    }
                    if (checkDirection(row, col, playerID, 0, 1, samePiece))
                    {
                        int temp = samePiece + 1;
                        boardScore -= temp * samePiece;
                    }
                    if (checkDirection(row, col, playerID, 1, 1, samePiece))
                    {
                        int temp = samePiece + 1;
                        boardScore -= temp * samePiece;
                    }
                    if (checkDirection(row, col, playerID, 1, -1, samePiece))
                    {
                        int temp = samePiece + 1;
                        boardScore -= temp * samePiece;
                    }
                }
            }
        }
        return boardScore;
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
        if (colInput == 0)
        {
            totalWinPotential = -1;
            totalLosePotential = 1;
        }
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
                        if (rowPoints == Instance.r-2)
                        {
                            totalWinPotential++;
                        }
                        if (rowPoints == Instance.r - 1)
                        {
                            totalWinPotential += 2;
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
                        if (colPoints == Instance.r - 2)
                        {
                            totalWinPotential++;
                        }
                        if (colPoints == Instance.r - 1)
                        {
                            totalWinPotential += 2;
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
                        if (diaUpPoints == Instance.r - 2)
                        {
                            totalWinPotential++;
                        }
                        if (diaUpPoints == Instance.r - 1)
                        {
                            totalWinPotential += 2;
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
                        if (diaDownPoints == Instance.r - 2)
                        {
                            totalWinPotential++;
                        }
                        if (diaDownPoints == Instance.r - 1)
                        {
                            totalWinPotential += 2;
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
                        if (rowPoints == Instance.r - 1)
                        {
                            switch (aiTurn)
                            {
                                case true:
                                    totalLosePotential += 2;
                                    totalWinPotential -= 2;
                                    break;
                                case false:
                                    totalWinPotential += 2;
                                    totalLosePotential -= 2;
                                    break;
                            }
                        }
                        if (rowPoints == Instance.r - 2)
                        {
                            totalWinPotential++;
                        }
                        if(rowPoints == Instance.r)
                        {
                            totalLosePotential = -100000;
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
                        if (colPoints == Instance.r - 1)
                        {
                            switch (aiTurn)
                            {
                                case true:
                                    totalLosePotential += 2;
                                    totalWinPotential -= 2;
                                    break;
                                case false:
                                    totalWinPotential += 2;
                                    totalLosePotential -= 2;
                                    break;
                            }

                        }
                        if (colPoints == Instance.r - 2)
                        {
                            totalWinPotential++;
                        }
                        if (colPoints == Instance.r)
                        {
                            totalLosePotential = -100000;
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
                        if (diaUpPoints == Instance.r - 1)
                        {
                            switch (aiTurn)
                            {
                                case true:
                                    totalLosePotential += 2;
                                    totalWinPotential -= 2;
                                    break;
                                case false:
                                    totalWinPotential += 2;
                                    totalLosePotential -= 2;
                                    break;
                            }
                        }
                        if(diaUpPoints == Instance.r -2)
                        {
                            totalWinPotential++;
                        }
                        if (diaUpPoints == Instance.r)
                        {
                            totalLosePotential = -100000;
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
                        if (diaDownPoints == Instance.r - 1)
                        {
                            switch (aiTurn)
                            {
                                case true:
                                    totalLosePotential += 2;
                                    totalWinPotential -= 2;
                                    break;
                                case false:
                                    totalWinPotential += 2;
                                    totalLosePotential -= 2;
                                    break;
                            }
                        }
                        if (diaDownPoints == Instance.r - 2)
                        {
                            totalWinPotential++;
                        }
                        if (diaDownPoints == Instance.r)
                        {
                            totalLosePotential = -100000;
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
        //multiplies the points by how many 3 in a rows there are 
        if(totalWinPotential != 0)
        {
            totalPoints = totalWinPotential * totalPoints;
        }
        if(totalLosePotential != 0)
        {
            totalPoints = totalPoints / totalLosePotential;
        }

        
        return totalPoints;
    }

    public bool winMove(int player)
    {
        for(int col = 0; col<Instance.m; col++)
        {
            for(int row = 0; row<Instance.n; row++)
            {
                if (boardCopy[row,col] == player && checkForR(row, col, player))
                {
                    return true;
                }
            }
        }
        return false;
    }

    public bool checkForR(int row, int col, int player)
    {
        if(checkDirection(row,col,player,1,0, Instance.r) == true || checkDirection(row, col, player, 0, 1, Instance.r) == true 
            || checkDirection(row, col, player, 1, 1, Instance.r) == true || checkDirection(row, col, player, 1, -1, Instance.r) == true)
        {
            return true;
        }
        return false;
    }

    public bool checkDirection(int row, int col, int player, int rowDir, int colDir, int winNum)
    {
        int count = 0;
        for(int i = 0; i<winNum; i++)
        {
            //gives the direction, at rowDir = 0 -> horizontal, at colDir = 0 ->Vertitcal
            int r = row + i + rowDir;
            int c = col + i + colDir;

            if(r>=0 && r<Instance.n && c>=0 && c<Instance.m && boardCopy[r,c]==player)
            {
                count++;
                
            }
            else
            {
                break;
            }
        }
        if(count!=winNum)
        {
            return false;
        }
        return true;
    }

    //public bool winMove(int player)
    //{
    //    //checks if the player has r in a row, vertical, or diagonally
    //    for (int i = 0; i < Instance.n; i++)
    //    {
    //        for (int j = 0; j <= Instance.m - Instance.r; j++)
    //        {
    //            if (checkHorizontal(i, j, player) == true)
    //            {
    //                //Debug.Log("Winner found horizontal "+ player);
    //                return true;
    //            }

    //        }
    //    }

    //    //this function is being weird, check back on it at some point
    //    for(int i = 0; i < Instance.m; i++)
    //    {
    //        for(int j = 0; j <=Instance.n - Instance.r; j++)
    //        {
    //            if (checkVertical(j, i, player) == true)
    //            {
    //                //Debug.Log("Winner found vertical "+ player);
    //                return true;
    //            }
    //        }
    //    }

    //    for(int i = Instance.r - 1; i< Instance.n; i++)
    //    {
    //        for(int j = 0; j < Instance.m-Instance.r; j++)
    //        {
    //            if (checkDiagonalDown(i, j, player) == true)
    //            {
    //                //Debug.Log("Winner found diagonal down "+ player);
    //                return true;
    //            }
    //        }
    //    }

    //    for(int i = 0; i<= Instance.n - Instance.r; i++)
    //    {
    //        for(int j = 0; j<= Instance.m - Instance.r;j++)
    //        {
    //            if (checkDiagonalUp(i, j, player) == true)
    //            {
    //                //Debug.Log("Winner found diagonal up "+ player);
    //                return true;
    //            }
    //        }    
    //    }

    //    //Debug.Log("No winner found ");
    //    return false;
    //}

    //bool checkHorizontal(int row, int col, int player)
    //{
    //    for(int i = 0; i<Instance.r;i++)
    //    {
    //        if (boardCopy[row,col+i] != player)
    //        {
    //            return false;
    //        }
    //    }
    //    return true;
    //}

    //bool checkVertical(int row, int col, int player)
    //{
    //    int same = 0;
    //    for (int i = 0; i < Instance.r; i++)
    //    {
    //        same++;
    //       if (boardCopy[row+i, col] != player)
    //        {
    //            return false;
    //        }
    //    }
    //    if(same != Instance.r)
    //    {
    //        return false;
    //    }
    //    return true;
    //}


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
