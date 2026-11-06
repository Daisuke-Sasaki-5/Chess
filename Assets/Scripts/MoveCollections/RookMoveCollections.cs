using UnityEngine;
using System.Collections.Generic;
using System;

/// <summary>
/// ルークの動き
/// </summary>
public static class RookMoveCollections
{
    public static List<Vector2Int>GetMoves(Board board, Piece piece, int x, int y)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        if(piece == null || piece.Type != PieceType.Rook && piece.Type != PieceType.Queen) { return moves; }

        // 上下左右の移動方向
        int[,] directions =
        {
            { 0, 1 },
            { 0, -1 },
            { 1, 0 },
            { -1, 0 },
        };

        // 4方向それぞれについて移動先を調べる
        for(int i = 0; i < directions.GetLength(0); i++)
        {
            int dx = directions[i, 0];
            int dy = directions[i, 1];

            int targetX = x + dx;
            int targetY = y + dy;

            while(IsInsidedBoard(targetX, targetY))
            {
                Piece targetPiece = board.GetPiece(targetX, targetY);

                // 駒がいなければ移動可能
                if(targetPiece == null)
                {
                    moves.Add(new Vector2Int(targetX, targetY));
                }
                else
                {
                    // 敵の駒なら捕獲可能
                    if(targetPiece.Color != piece.Color)
                    {
                        moves.Add(new Vector2Int(targetX, targetY));
                    }

                    // 味方・敵どちらでも、その先に進めない
                    break;
                }

                // さらに同じ方向ヘ進む
                targetX += dx;
                targetY += dy;
            }
        }
        return moves;
    }

    // 盤面内かどうか
    private static bool IsInsidedBoard(int x, int y)
    {
        return x >= 0 && x < 8 && y >= 0 && y < 8;
    }
}
