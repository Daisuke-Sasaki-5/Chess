using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ナイトの動き
/// </summary>
public static class KnightMoveCollections
{
    public static List<Vector2Int> GetMoves(Board board, Piece piece, int x, int y)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        if(piece == null || piece.Type != PieceType.Knight) { return moves; }

        // ナイトのL字移動8方向
        int[,] directions =
        {
            {1, 2 },
            {2, 1 },
            {2, -1 },
            {1, -2 },
            {-1, -2 },
            {-2, -1 },
            {-2, 1 },
            {-1, 2 }
        };

        for(int i = 0; i < directions.GetLength(0); i++)
        {
            int targetX = x + directions[i, 0];
            int targetY = y + directions[i, 1];

            // 盤面外なら無視
            if(!IsInsideBoard(targetX, targetY)) { continue; }

            Piece targetPiece = board.GetPiece(targetX, targetY);

            // 空きマス、または敵の駒がいるマスなら移動可能
            if(targetPiece ==null || targetPiece.Color != piece.Color)
            {
                moves.Add(new Vector2Int(targetX, targetY));
            }
        }
        return moves;
    }

    private static bool IsInsideBoard(int x, int y)
    {
        return x >= 0 && x < 8 && y >= 0 && y < 8;
    }
}
