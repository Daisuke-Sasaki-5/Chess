using System.Collections.Generic;
using UnityEngine;

public class CpuPlayer : MonoBehaviour
{
    [SerializeField] private Board board;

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
}
