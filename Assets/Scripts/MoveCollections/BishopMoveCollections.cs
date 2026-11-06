using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ビショップの動き
/// </summary>
public static class BishopMoveCollections
{
    public static List<Vector2Int> GetMoves(Board board, Piece piece, int x, int y)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        if(piece == null || piece.Type != PieceType.Bishop && piece.Type != PieceType.Queen) { return moves; }

        // 斜め4方向
        int[,] directions =
        {
            {1,1 },
            {1, -1 },
            {-1, 1 },
            {-1, -1 }
        };

        for(int i = 0; i < directions.GetLength(0); i++)
        {
            int dx = directions[i, 0];
            int dy = directions[i, 1];

            int targetX = x + dx;
            int targetY = y + dy;

            while(IsInsideBoard(targetX, targetY))
            {
                Piece targetPiece = board.GetPiece(targetX, targetY);

                if(targetPiece == null)
                {
                    moves.Add(new Vector2Int(targetX, targetY));
                }
                else
                {
                    if(targetPiece.Color != piece.Color)
                    {
                        moves.Add(new Vector2Int(targetX, targetY));
                    }
                    break;
                }
                targetX += dx;
                targetY += dy;
            }
        }
        return moves;
    }

    private static bool IsInsideBoard(int x, int y)
    {
        return x >= 0 && x < 8 && y >= 0 && y < 8;
    }
}
