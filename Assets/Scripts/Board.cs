using System.Collections.Generic;
using UnityEngine;

public class Board : MonoBehaviour
{
    private const int BoardSize = 8;

    private Piece[,] pieces = new Piece[BoardSize,BoardSize];

    public void Intialize()
    {
        SetupIntialPosition();
    }

    [ContextMenu("Test Check")]
    public void TestCheck()
    {
        Debug.Log($"White King Check: {IsKingInCheck(PieceColor.White)}");
        Debug.Log($"Black King Check: {IsKingInCheck(PieceColor.Black)}");
    }

    // 指定したマスの駒を取得する
    public Piece GetPiece(int x, int y)
    {
        if(!IsInsideBoard(x, y))
        {
            return null;
        }
        return pieces[x,y];
    }

    // 指定したマスに駒を配置する
    public void SetPiece(int x, int y, Piece piece)
    {
        if(!IsInsideBoard(x, y))
        {
            return;
        }

        pieces[x,y] = piece;
    }

    // 駒の移動処理
    public void MovePiece(int fromX, int fromY, int toX, int toY)
    {
        Piece piece = GetPiece(fromX, fromY);
        if (piece == null) return;

        SetPiece(toX, toY, piece);
        SetPiece(fromX, fromY, null);
    }

    //座標が盤面の範囲内か確認する
    private bool IsInsideBoard(int x, int y)
    {
        return x >= 0 && x < BoardSize && y >= 0 && y < BoardSize;
    }

    public void SetupIntialPosition()
    {
        // 左から順番に並ぶ後列の駒
        PieceType[] backColor =
        {
            PieceType.Rook,
            PieceType.Knight,
            PieceType.Bishop,
            PieceType.Queen,
            PieceType.King,
            PieceType.Bishop,
            PieceType.Knight,
            PieceType.Rook
        };

        for(int x = 0; x < BoardSize; x++)
        {
            // 白のポーンと後列
            SetPiece(x, 1, new Piece(PieceType.Pawn, PieceColor.White));
            SetPiece(x, 0, new Piece(backColor[x], PieceColor.White));

            // 黒のポーンと後列
            SetPiece(x, 6, new Piece(PieceType.Pawn, PieceColor.Black));
            SetPiece(x, 7, new Piece(backColor[x], PieceColor.Black));
        }
    }

    /// <summary>
    /// 指定した色のキングの位置を取得する
    /// </summary>
    public bool TryGetKingPosition(PieceColor color, out Vector2Int kingPosition)
    {
        for (int x = 0; x < BoardSize; x++)
        {
            for (int y = 0; y < BoardSize; y++)
            {
                Piece piece = GetPiece(x, y);

                // キングかつ指定した色なら位置を返す
                if (piece != null &&
                    piece.Type == PieceType.King &&
                    piece.Color == color)
                {
                    kingPosition = new Vector2Int(x, y);
                    return true;
                }
            }
        }

        // キングが見つからなかった場合
        kingPosition = new Vector2Int(-1, -1);
        return false;
    }

    /// <summary>
    /// 指定した色のキングがチェックされているか
    /// </summary>
    public bool IsKingInCheck(PieceColor kingColor)
    {
        // キングの位置を取得
        if (!TryGetKingPosition(kingColor, out Vector2Int kingPosition))
        {
            return false;
        }

        // 相手の色を取得
        PieceColor enemyColor =
            kingColor == PieceColor.White
            ? PieceColor.Black
            : PieceColor.White;

        // キングの位置が相手に攻撃されているか確認
        return IsSquareAttacked(
            kingPosition.x,
            kingPosition.y,
            enemyColor
        );
    }

    /// <summary>
    /// 指定したマスが指定した色の駒に攻撃されているか
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="attackerColor"></param>
    /// <returns></returns>
    public bool IsSquareAttacked(int x, int y, PieceColor attackerColor)
    {
        for(int boardX = 0; boardX < 8; boardX++)
        {
            for(int boardY = 0; boardY < 8; boardY++)
            {
                Piece piece = GetPiece(boardX, boardY);

                // 駒が存在しない、または攻撃側の色ではない場合スキップ
                if(piece == null || piece.Color != attackerColor)
                {
                    continue;
                }

                // その駒の攻撃範囲を取得
                List<Vector2Int> attacks = PieceAttackCollection.GetAttackMoves(this, piece, boardX, boardY);

                // 調べたいマスが攻撃範囲に含まれているか
                if(attacks.Contains(new Vector2Int(x, y))) { return true; }
            }
        }
        return false;
    }
}
