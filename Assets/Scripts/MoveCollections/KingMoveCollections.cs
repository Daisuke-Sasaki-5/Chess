using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// キングの動き
/// </summary>
public static class KingMoveCollections
{
    public static List<Vector2Int> GetMoves(Board board, Piece piece, int x, int y)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        if (piece == null || piece.Type != PieceType.King) { return moves; }

        // 周囲8方向
        int[,] directions =
        {
            {0, 1 },
            {0, -1 },
            {1, 0 },
            {-1, 0 },
            {1, 1 },
            {1, -1 },
            {-1, 1 },
            {-1, -1 }
        };

        for (int i = 0; i < directions.GetLength(0); i++)
        {
            int targetX = x + directions[i, 0];
            int targetY = y + directions[i, 1];

            if (!IsInsideBoard(targetX, targetY)) { continue; }

            Piece targetPiece = board.GetPiece(targetX, targetY);

            // 空きマス、または敵の駒がいるマスなら移動可能
            if (targetPiece == null || targetPiece.Color != piece.Color)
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
