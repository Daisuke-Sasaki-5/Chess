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

        // 相手の色を取得
        PieceColor enemyColor = piece.Color == PieceColor.White ? PieceColor.Black : PieceColor.White;

        for (int i = 0; i < directions.GetLength(0); i++)
        {
            int targetX = x + directions[i, 0];
            int targetY = y + directions[i, 1];

            if (!IsInsideBoard(targetX, targetY)) { continue; }

            Piece targetPiece = board.GetPiece(targetX, targetY);

            // 味方の駒がいるマスには移動できない
            if (targetPiece != null && targetPiece.Color == piece.Color)
            {
                continue;
            }

            // 相手に攻撃されているマスには移動できない
            if(board.IsSquareAttacked(targetX, targetY, enemyColor))
            {
                Debug.Log($"移動不可: ({targetX}, {targetY}) 攻撃側: {enemyColor}");
                continue;
            }

            moves.Add(new Vector2Int(targetX, targetY));
        }
        return moves;
    }

    private static bool IsInsideBoard(int x, int y)
    {
        return x >= 0 && x < 8 && y >= 0 && y < 8;
    }
}
