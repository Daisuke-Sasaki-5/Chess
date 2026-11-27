using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ポーンの動き
/// </summary>
public static class PawnMoveColections
{
    public static List<Vector2Int> GetForwardMoves(Board board, Piece piece, int x, int y)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        if(piece == null || piece.Type != PieceType.Pawn) { return moves; }
        
        // 白はY方向にプラス、黒はマイナス方向に進む
        int direction = piece.Color == PieceColor.White ? 1 : -1;
        int oneStepY = y + direction;

        // 盤面外、または前方方向が埋まっていたら進めない
        if (IsInsideBoard(x, oneStepY) && board.GetPiece(x, oneStepY) == null)
        {
            moves.Add(new Vector2Int(x, oneStepY));

            // 初期位置なら2マス先も確認する
            int startY = piece.Color == PieceColor.White ? 1 : 6;

            if (y == startY)
            {
                int twoStepY = y + direction * 2;

                if (IsInsideBoard(x, twoStepY) && board.GetPiece(x, twoStepY) == null)
                {
                    moves.Add(new Vector2Int(x, twoStepY));
                }
            }
        }

        // 斜め前方の捕獲判定
        for(int dx = -1; dx <= 1; dx += 2)
        {
            int targetX = x + dx;
            int targetY = y + direction;

            // 盤面外なら無視
            if(!IsInsideBoard(targetX, targetY)){ continue; }

            // 移動先に駒がいるか確認
            Piece targetPiece = board.GetPiece(targetX,targetY);

            // 相手の駒がいる場合だけ移動可能
            if(targetPiece != null && targetPiece.Color != piece.Color)
            {
                moves.Add(new Vector2Int(targetX, targetY));
            }
        }

        // アンパッサン判定
        for (int dx = -1; dx <= 1; dx += 2)
        {
            int targetX = x + dx;
            int targetY = y + direction;

            // 盤面外なら無視
            if (!IsInsideBoard(targetX, targetY)) continue;

            // アンパッサン可能な移動先か確認
            if (board.TryGetEnPassantPawn(
                piece.Color,
                targetX,
                targetY,
                out Vector2Int pawnPosition))
            {
                // 捕獲対象が相手のポーンか確認
                Piece targetPawn = board.GetPiece(
                    pawnPosition.x,
                    pawnPosition.y);

                if (targetPawn != null &&
                    targetPawn.Type == PieceType.Pawn &&
                    targetPawn.Color != piece.Color)
                {
                    moves.Add(new Vector2Int(targetX, targetY));
                }
            }
        }

        return moves;
    }

    private static bool IsInsideBoard(int x, int y)
    {
        return x >= 0 && x < 8 && y >= 0 && y < 8;
    }
}
