using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// クイーンの動き
/// ルークとビショップの移動方法をそのまま使用
/// </summary>
public static class QueenMoveCollections
{
    public static  List<Vector2Int> GetMoves(Board board, Piece piece, int x, int y)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        if(piece == null || piece.Type != PieceType.Queen) { return moves; }

        // ルークの移動先を取得
        moves.AddRange(RookMoveCollections.GetMoves(board, piece, x, y));

        // ビショップの移動先を取得
        moves.AddRange(BishopMoveCollections.GetMoves(board, piece, x, y));

        return moves;
    }
}
