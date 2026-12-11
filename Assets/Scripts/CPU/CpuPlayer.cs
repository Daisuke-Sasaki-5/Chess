using System.Collections.Generic;
using UnityEngine;

public class CpuPlayer : MonoBehaviour
{
    [SerializeField] private Board board;

    public enum CpuMode
    {
        Random,
        CapturePriority
    }

    [SerializeField] private CpuMode cpuMode = CpuMode.CapturePriority;

    // CPUが選べる1手分の情報
    public struct CpuMove
    {
        public int FromX;
        public int FromY;
        public int ToX;
        public int ToY;

        public CpuMove(int fromX, int fromY, int toX, int toY)
        {
            FromX = fromX;
            FromY = fromY;
            ToX = toX;
            ToY = toY;
        }
    }

    // 指定した色の全合法手を取得する
    public List<CpuMove> GetAllLegalMoves(PieceColor color)
    {
        List<CpuMove> allMoves = new List<CpuMove>();

        for(int x = 0; x < 8; x++)
        {
            for(int y = 0; y < 8; y++)
            {
                Piece piece = board.GetPiece(x, y);

                // 駒がない、または指定した色でなければスキップ
                if(piece == null || piece.Color != color)
                {
                    continue;
                }

                List<Vector2Int> candidateMoves = new List<Vector2Int>();

                // 駒の種類の応じた移動候補を取得
                switch (piece.Type)
                {
                    case PieceType.Pawn:
                        candidateMoves = PawnMoveColections.GetForwardMoves(board, piece, x, y);
                        break;
                    case PieceType.Rook:
                        candidateMoves = RookMoveCollections.GetMoves(board, piece, x, y);
                        break;

                    case PieceType.Knight:
                        candidateMoves = KnightMoveCollections.GetMoves(board, piece, x, y);
                        break;

                    case PieceType.Bishop:
                        candidateMoves = BishopMoveCollections.GetMoves(board, piece, x, y);
                        break;

                    case PieceType.Queen:
                        candidateMoves = QueenMoveCollections.GetMoves(board, piece, x, y);
                        break;

                    case PieceType.King:
                        candidateMoves = KingMoveCollections.GetMoves(board, piece, x, y);
                        break;
                }

                // 自分のキングを危険にさらす手を除外
                List<Vector2Int> legalMoves = LegalMoveCalculator.GetLegalMoves(board, piece, x, y, candidateMoves);

                foreach(Vector2Int move in legalMoves)
                {
                    allMoves.Add(new CpuMove(x, y, move.x, move.y));
                }
            }
        }

        return allMoves;
    }

    // 合法手の中からランダムに1手選ぶ
    public CpuMove GetRandomMove()
    {
        List<CpuMove> legalMoves = GetAllLegalMoves(PieceColor.Black);

        // 合法手がなければ何もしない
        if (legalMoves.Count == 0)
        {
            return new CpuMove(-1, -1, -1, -1);
        }

        // ランダムな番号を取得
        int randomIndex = Random.Range(0, legalMoves.Count);

        return legalMoves[randomIndex];
    }
    // 駒の捕獲と移動先の危険度を考慮して手を選ぶ
    public CpuMove GetBestCaptureMove()
    {
        List<CpuMove> legalMoves = GetAllLegalMoves(PieceColor.Black);

        if (legalMoves.Count == 0)
        {
            return new CpuMove(-1, -1, -1, -1);
        }

        List<CpuMove> bestMoves = new List<CpuMove>();
        int bestScore = int.MinValue;

        foreach (CpuMove move in legalMoves)
        {
            int score = CpuMoveEvaluator.GetMoveScore(
                board,
                move,
                PieceColor.Black
            );

            if (score > bestScore)
            {
                bestScore = score;
                bestMoves.Clear();
                bestMoves.Add(move);
            }
            else if (score == bestScore)
            {
                bestMoves.Add(move);
            }
        }

        // 同じ評価値の手が複数ある場合はランダムに選ぶ
        int randomIndex = Random.Range(0, bestMoves.Count);

        return bestMoves[randomIndex];
    }

    // CPUの思考方式に応じて手を選ぶ
    public CpuMove GetNextMove()
    {
        switch (cpuMode)
        {
            case CpuMode.Random:
                return GetRandomMove();

            case CpuMode.CapturePriority:
                return GetBestCaptureMove();

            default:
                return GetRandomMove();
        }
    }
}
