using System.Collections.Generic;
using UnityEngine;

public class PawnMoveColections : MonoBehaviour
{
    public static List<Vector2Int> GetForwardMoves(Board board, Piece piece, int x, int y)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        if(piece == null || piece.Type != PieceType.Pawn) { return moves; }
        
        // 白はY方向にプラス、黒はマイナス方向に進む
        int direction = piece.Color == PieceColor.White ? 1 : -1;
        int oneStepY = y + direction;

        // 盤面外、または前方方向が埋まっていたら進めない
        if(!IsInsideBoard(x, oneStepY) || board.GetPiece(x, oneStepY) != null)return moves;

        moves.Add(new Vector2Int(x, oneStepY));

        // 初期位置なら2マス先も確認する
        int startY = piece.Color == PieceColor.White ? 1 : 6;

        if(y == startY)
        {
            int twoStepY = y + direction * 2;

            if(IsInsideBoard(x, twoStepY) && board.GetPiece(x, twoStepY) == null)
            {
                moves.Add(new Vector2Int(x, twoStepY));
            }
        }

        return moves;
    }

    private static bool IsInsideBoard(int x, int y)
    {
        return x >= 0 && x < 8 && y >= 0 && y < 8;
    }
}
