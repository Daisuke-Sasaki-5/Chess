using System.Collections.Generic;
using UnityEngine;

public static class LegalMoveCalculator
{
    public static List<Vector2Int> GetLegalMoves(
            Board board,
            Piece piece,
            int fromX,
            int fromY,
            List<Vector2Int> candidateMoves)
    {
        List<Vector2Int> legalMoves = new List<Vector2Int>();

        foreach (Vector2Int move in candidateMoves)
        {
            int toX = move.x;
            int toY = move.y;

            // 移動前の状態を保存
            Piece movingPiece = board.GetPiece(fromX, fromY);
            Piece targetPiece = board.GetPiece(toX, toY);

            // アンパッサンかどうか
            bool isEnPassant = false;
            Vector2Int enPassantPawnPosition = new Vector2Int(-1, -1);
            Piece enPassantPawn = null;

            if (piece.Type == PieceType.Pawn &&
                targetPiece == null &&
                board.TryGetEnPassantPawn(
                    piece.Color,
                    toX,
                    toY,
                    out enPassantPawnPosition))
            {
                enPassantPawn = board.GetPiece(
                    enPassantPawnPosition.x,
                    enPassantPawnPosition.y);

                if (enPassantPawn != null &&
                    enPassantPawn.Type == PieceType.Pawn &&
                    enPassantPawn.Color != piece.Color)
                {
                    isEnPassant = true;
                }
            }

            // キャスリングかどうか
            bool isCastling =
                piece.Type == PieceType.King &&
                Mathf.Abs(toX - fromX) == 2;

            // キャスリング時に移動するルーク
            Piece rook = null;
            int rookFromX = -1;
            int rookToX = -1;

            if (isCastling)
            {
                // 右側なら7、左側なら0
                rookFromX = toX > fromX ? 7 : 0;

                // 右側ならキングの右隣、左側ならキングの左隣
                rookToX = toX > fromX ? toX - 1 : toX + 1;

                rook = board.GetPiece(rookFromX, fromY);

                // ルークが存在しない場合は候補から除外
                if(rook == null || rook.Type != PieceType.Rook || rook.Color != piece.Color || rook.HasMoved)
                {
                    continue;
                }

                // ルークを仮移動
                board.SetPiece(rookToX, fromY, rook);
                board.SetPiece(rookFromX, fromY, null);
            }

            // アンパッサンの場合、捕獲されるポーンを一時的に取り除く
            if (isEnPassant)
            {
                board.SetPiece(
                    enPassantPawnPosition.x,
                    enPassantPawnPosition.y,
                    null);
            }

            // キングを仮移動
            board.SetPiece(toX, toY, movingPiece);
            board.SetPiece(fromX, fromY, null);

            // 自分のキングがチェックされていないか確認
            bool isInCheck = board.IsKingInCheck(piece.Color);

            // 盤面を元に戻す
            board.SetPiece(fromX, fromY, movingPiece);
            board.SetPiece(toX, toY, targetPiece);

            // アンパッサンで取り除いたポーンを元に戻す
            if (isEnPassant)
            {
                board.SetPiece(
                    enPassantPawnPosition.x,
                    enPassantPawnPosition.y,
                    enPassantPawn);
            }

            // ルークも元の位置に戻す
            if (isCastling)
            {
                board.SetPiece(rookFromX, fromY, rook);
                board.SetPiece(rookToX, fromY, null);
            }

            // チェックされていない手だけ採用
            if (!isInCheck)
            {
                legalMoves.Add(move);
            }
        }

        return legalMoves;
    }

    /// <summary>
    /// 指定した色のプレイヤーに合法手が残っているか
    /// </summary>
    public static bool HasAnyLegalMoves(Board board, PieceColor color)
    {
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Piece piece = board.GetPiece(x, y);

                // 駒がない、または指定した色ではない場合はスキップ
                if (piece == null || piece.Color != color)
                    continue;

                List<Vector2Int> candidateMoves = new List<Vector2Int>();

                // 駒の種類に応じて移動候補を取得
                if (piece.Type == PieceType.Pawn)
                {
                    candidateMoves = PawnMoveColections.GetForwardMoves(board, piece, x, y);
                }
                else if (piece.Type == PieceType.Rook)
                {
                    candidateMoves = RookMoveCollections.GetMoves(board, piece, x, y);
                }
                else if (piece.Type == PieceType.Knight)
                {
                    candidateMoves = KnightMoveCollections.GetMoves(board, piece, x, y);
                }
                else if (piece.Type == PieceType.Bishop)
                {
                    candidateMoves = BishopMoveCollections.GetMoves(board, piece, x, y);
                }
                else if (piece.Type == PieceType.Queen)
                {
                    candidateMoves = QueenMoveCollections.GetMoves(board, piece, x, y);
                }
                else if (piece.Type == PieceType.King)
                {
                    candidateMoves = KingMoveCollections.GetMoves(board, piece, x, y);
                }

                // 合法手を取得
                List<Vector2Int> legalMoves = GetLegalMoves(
                    board, piece, x, y, candidateMoves
                );

                // 1つでも合法手があれば true
                if (legalMoves.Count > 0)
                    return true;
            }
        }

        // 全ての駒を調べても合法手がなかった
        return false;
    }

    /// <summary>
    /// チェックメイトかどうかを判定
    /// </summary>
    public static bool IsCheckmate(Board board, PieceColor color)
    {
        // キングがチェックされていなければチェックメイトではない
        if (!board.IsKingInCheck(color))
            return false;

        // 合法手が1つもなければチェックメイト
        return !HasAnyLegalMoves(board, color);
    }

    /// <summary>
    /// ステイルメイトかどうかを判定
    /// </summary>
    public static bool IsStalemate(Board board, PieceColor color)
    {
        // チェックされている場合はステイルメイトではない
        if (board.IsKingInCheck(color))
            return false;

        // 合法手が1つもなければステイルメイト
        return !HasAnyLegalMoves(board, color);
    }
}
