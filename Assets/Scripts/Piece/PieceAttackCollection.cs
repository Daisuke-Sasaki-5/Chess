using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// 駒の攻撃範囲を取得する
/// </summary>
public static class PieceAttackCollection
{
    public static List<Vector2Int> GetAttackMoves(Board board, Piece piece, int x, int y)
    {
        List<Vector2Int> attacks = new List<Vector2Int>();

        if (piece == null)
        {
            return attacks;
        }

        // ポーン
        if (piece.Type == PieceType.Pawn)
        {
            int direction = piece.Color == PieceColor.White ? 1 : -1;

            // 斜め前方2方向
            for (int dx = -1; dx <= 1; dx += 2)
            {
                int targetX = x + dx;
                int targetY = y + direction;

                if (IsInsideBoard(targetX, targetY))
                {
                    attacks.Add(new Vector2Int(targetX, targetY));
                }
            }
        }

        // ルーク
        else if (piece.Type == PieceType.Rook)
        {
            AddSlideingAttacks(board, piece, x, y, attacks,
                new int[,]
                {
                    {0, 1}, {0, -1},
                    {1, 0}, {-1, 0},
                });
        }

        // ビショップ
        else if (piece.Type == PieceType.Bishop)
        {
            AddSlideingAttacks(board, piece, x, y, attacks,
                new int[,]
                {
                    {1, 1}, {1, -1},
                    {-1, 1}, {-1, -1},
                });
        }

        // クイーン
        else if (piece.Type == PieceType.Queen)
        {
            AddSlideingAttacks(board, piece, x, y, attacks,
                new int[,]
                {
                    // ルーク方向
                    {0, 1}, {0, -1},
                    {1, 0}, {-1, 0},

                    // ビショップ方向
                    {1, 1}, {1, -1},
                    {-1, 1}, {-1, -1}
                });
        }

        // ナイト
        else if (piece.Type == PieceType.Knight)
        {
            int[,] directions =
            {
                { 1, 2}, { 2, 1},
                { 2, -1}, { 1, -2},
                { -1, -2}, { -2, -1},
                { -2, 1}, { -1, 2}
            };

            for (int i = 0; i < directions.GetLength(0); i++)
            {
                int targetX = x + directions[i, 0];
                int targetY = y + directions[i, 1];

                if (IsInsideBoard(targetX, targetY))
                {
                    attacks.Add(new Vector2Int(targetX, targetY));
                }
            }
        }

        // キング
        else if(piece.Type == PieceType.King)
        {
            for(int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;

                    int targetX = x + dx;
                    int targetY = y + dy;

                    if(IsInsideBoard(targetX, targetY))
                    {
                        attacks.Add(new Vector2Int(targetX, targetY));
                    }
                }
            }
        }
        return attacks;
    }
    // ルーク・ビショップ・クイーンのように直線方向へ進む駒
    private static void AddSlideingAttacks(Board board, Piece piece, int x, int y, List<Vector2Int> attacks, int[,] directions)
    {
        for(int i =0; i < directions.GetLength(0); i++)
        {
            int dx = directions[i, 0];
            int dy = directions[i, 1];

            int targetX = x + dx;
            int targetY = y + dy;

            while(IsInsideBoard(targetX, targetY))
            {
                attacks.Add(new Vector2Int(targetX, targetY));

                // 駒にぶつかったら、そのマスまでで終了
                if(board.GetPiece(targetX, targetY) != null){ break; }

                targetX += dx;
                targetY += dy;
            }
        }
    }

    private static bool IsInsideBoard(int x, int y)
    {
        return x >= 0 && x < 8 && y >= 0 && y < 8;
    }
}
