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

        // キャスリングの候補を追加
        if (CanCastle(board, piece, x, y, 1))
        {
            moves.Add(new Vector2Int(x + 2, y));
        }

        if (CanCastle(board, piece, x, y, -1))
        {
            moves.Add(new Vector2Int(x - 2, y));
        }

        return moves;
    }

    /// <summary>
    /// キャスリングが可能か判定
    /// </summary>
    private static bool CanCastle(
        Board board,
        Piece king,
        int x,
        int y,
        int direction)
    {
        // キングが移動済みなら不可
        if (king.HasMoved)
            return false;

        // ルークの位置
        int rookX = direction == 1 ? 7 : 0;

        Piece rook = board.GetPiece(rookX, y);

        // ルークが存在しない、または味方のルークでない場合は不可
        if (rook == null ||
            rook.Type != PieceType.Rook ||
            rook.Color != king.Color)
        {
            return false;
        }

        // ルークが移動済みなら不可
        if (rook.HasMoved)
            return false;

        // キングとルークの間に駒がないか確認
        int startX = direction == 1 ? x + 1 : x - 1;
        int endX = direction == 1 ? rookX - 1 : rookX + 1;

        for (int checkX = startX;
             direction == 1 ? checkX <= endX : checkX >= endX;
             checkX += direction)
        {
            if (board.GetPiece(checkX, y) != null)
                return false;
        }

        // 相手の色を取得
        PieceColor enemyColor =
            king.Color == PieceColor.White
            ? PieceColor.Black
            : PieceColor.White;

        // キングが現在チェックされている場合は不可
        if (board.IsSquareAttacked(x, y, enemyColor))
            return false;

        // キングが通過するマスが攻撃されている場合は不可
        if (board.IsSquareAttacked(x + direction, y, enemyColor))
            return false;

        // キングの移動先が攻撃されている場合は不可
        if (board.IsSquareAttacked(x + direction * 2, y, enemyColor))
            return false;

        return true;
    }

    private static bool IsInsideBoard(int x, int y)
    {
        return x >= 0 && x < 8 && y >= 0 && y < 8;
    }
}
