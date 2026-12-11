using UnityEngine;

/// <summary>
/// CPUが優先する駒の価値を決める
/// </summary>
public class CpuMoveEvaluator
{
    // 駒の種類ごとの価値
    public static int GetPieceValue(PieceType type)
    {
        switch (type)
        {
            case PieceType.Pawn:
                return 1;

            case PieceType.Knight:
                return 3;

            case PieceType.Bishop:
                return 3;

            case PieceType.Rook:
                return 5;

            case PieceType.Queen:
                return 9;

            case PieceType.King:
                return 100;

            default:
                return 0;
        }
    }

    // 移動先が相手に攻撃されているか調べる
    public static bool IsMoveTargetAttacked(Board board, CpuPlayer.CpuMove move, PieceColor cpuColor)
    {
        // 移動元と移動先の駒を取得
        Piece movingPiece = board.GetPiece(move.FromX, move.FromY);
        Piece targetPiece = board.GetPiece(move.ToX, move.ToY);

        if (movingPiece == null)
            return false;

        // 相手の色を取得
        PieceColor enemyColor =
            cpuColor == PieceColor.White
            ? PieceColor.Black
            : PieceColor.White;

        // 駒を仮移動
        board.SetPiece(move.ToX, move.ToY, movingPiece);
        board.SetPiece(move.FromX, move.FromY, null);

        // 移動先が相手に攻撃されているか確認
        bool isAttacked =
            board.IsSquareAttacked(move.ToX, move.ToY, enemyColor);

        // 盤面を元に戻す
        board.SetPiece(move.FromX, move.FromY, movingPiece);
        board.SetPiece(move.ToX, move.ToY, targetPiece);

        return isAttacked;
    }

    // 1手の評価値を計算する
    public static int GetMoveScore(
        Board board,
        CpuPlayer.CpuMove move,
        PieceColor cpuColor)
    {
        Piece movingPiece = board.GetPiece(move.FromX, move.FromY);
        Piece targetPiece = board.GetPiece(move.ToX, move.ToY);

        if (movingPiece == null)
            return int.MinValue;

        // 相手の駒を取れる場合は、その駒の価値を加算
        int score = 0;

        if (targetPiece != null)
        {
            score += GetPieceValue(targetPiece.Type);
        }

        // 移動先が相手に攻撃されている場合
        if (IsMoveTargetAttacked(board, move, cpuColor))
        {
            // 自分の駒の価値を減算
            score -= GetPieceValue(movingPiece.Type);
        }

        return score;
    }
}