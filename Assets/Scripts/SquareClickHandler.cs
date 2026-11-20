using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class SquareClickHandler : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Board board;

    // 現在選択している駒
    private PieceObject selectPiece;

    // 選択前の位置
    private Vector3 originalPosition;

    [Header("選択時駒を浮かせる高さ")]
    [SerializeField] private float selectHeight = 0.3f;

    // 盤面のマスを座標で管理する
    private Square[,] squares = new Square[8, 8];

    // ハイライト中のマス
    private List<Square> highlightedSquares = new List<Square>();

    // ゲームの終了フラグ
    private bool isGameOver = false;

    // 現在の手番(最初は白)
    private PieceColor currentTurn = PieceColor.White;

    private void Update()
    {
        // ゲーム終了後はクリック操作を受け付けない
        if (isGameOver) return;

        if(Mouse.current == null) {  return; }
        if(!Mouse.current.leftButton.wasPressedThisFrame) { return; }

        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

        if(!Physics.Raycast(ray, out RaycastHit hitInfo)) { return; }

        // クリックしたものが駒か確認
        PieceObject pieceObject = hitInfo.collider.GetComponentInParent<PieceObject>();

        if(pieceObject != null)
        {
            // 別の駒が選択されていて、クリック先が移動可能なら捕獲
            if (selectPiece != null && selectPiece != pieceObject && IsHighlighted(pieceObject.X, pieceObject.Y))
            {
                MoveSelectPiece(pieceObject.X, pieceObject.Y, pieceObject);

                return;
            }

            // 選択中の駒をもう一度クリックした場合は解除
            if (selectPiece == pieceObject)
            {
                // 元の位置に戻す
                selectPiece.transform.position = originalPosition;

                selectPiece = null;
                ClearHighlights();
                Debug.Log("駒の選択を解除");

                return;
            }

            // 別の駒が選択されているなら元の位置に戻す
            if (selectPiece != null)
            {
                selectPiece.transform.position = originalPosition;
                selectPiece = null;
            }

            ClearHighlights();

            // 自分の手番ではない駒は選択できない
            Piece clickedPiece = board.GetPiece(pieceObject.X, pieceObject.Y);

            if (clickedPiece == null || clickedPiece.Color != currentTurn)
            {
                Debug.Log("相手の手番です");
                return;
            }
            {
                
            }

            // 選択対象を切り替える
            selectPiece = pieceObject;
            originalPosition = selectPiece.transform.position;

            // 少し上に浮かせる
            selectPiece.transform.position += Vector3.up * selectHeight;

            // マスの情報を取得
            if (squares[0,0] == null)
            {
                CacheSquares();
            }

            // ポーンの移動先を表示
            ShowMoves(selectPiece);

            Piece piece = board.GetPiece(pieceObject.X, pieceObject.Y);

            Debug.Log($"駒を選択:{piece.Type} / {piece.Color} / 座標({pieceObject.X},{pieceObject.Y}");
            return;
        }


        // 駒でなければマスか確認
        Square square = hitInfo.collider.GetComponent<Square>();

        if (square != null)
        {
            // 駒が選択されていなければ何もしない
            if (selectPiece == null) return;

            // 移動可能なマスか確認
            if (!highlightedSquares.Contains(square)) return;

            MoveSelectPiece(square.X, square.Y, null);
        }
    }

    private void CacheSquares()
    {
        Square[] allSqares = FindObjectsByType<Square>(FindObjectsSortMode.None);

        foreach (Square square in allSqares)
        {
            squares[square.X, square.Y] = square;
        }
    }

    private void ClearHighlights()
    {
        foreach(Square square in highlightedSquares) { square.SetHeight(false); }
        highlightedSquares.Clear();
    }

    private void ShowMoves(PieceObject pieceObject)
    {
        Piece piece = board.GetPiece(pieceObject.X, pieceObject.Y);

        if (piece == null) { return; }

        Debug.Log($"選択した駒の種類: {piece.Type}");

        List<Vector2Int> moves = new List<Vector2Int>();

        // ポーンの移動先表示
        if(piece.Type == PieceType.Pawn)
        {
            moves = PawnMoveColections.GetForwardMoves(board, piece, pieceObject.X, pieceObject.Y);
        }

        // ルークの移動先表示
        else if(piece.Type == PieceType.Rook)
        {
            moves = RookMoveCollections.GetMoves(board, piece, pieceObject.X, pieceObject.Y);
        }

        // ナイトの移動先表示
        else if(piece.Type == PieceType.Knight)
        {
            moves = KnightMoveCollections.GetMoves(board, piece, pieceObject.X, pieceObject.Y);
        }

        // ビショップの移動先表示
        else if(piece.Type == PieceType.Bishop)
        {
            moves = BishopMoveCollections.GetMoves(board, piece, pieceObject.X, pieceObject.Y);
        }

        // クイーンの移動先表示
        else if(piece.Type == PieceType.Queen)
        {
            moves = QueenMoveCollections.GetMoves(board, piece, pieceObject.X, pieceObject.Y);
        }

        // キングの移動先表示
        else if(piece.Type == PieceType.King)
        {
            moves = KingMoveCollections.GetMoves(board, piece, pieceObject.X, pieceObject.Y);
        }

        // 移動候補から合法手だけを残す
        moves = LegalMoveCalculator.GetLegalMoves(board, piece, pieceObject.X, pieceObject.Y, moves);

        // 合法手のマスだけハイライト
        foreach (Vector2Int move in moves)
        {
            Square square = squares[move.x, move.y];

            if (square == null) continue;

            square.SetHeight(true);
            highlightedSquares.Add(square);
        }
    }

    // 移動可能なマスか調べる
    private bool IsHighlighted(int x, int y)
    {
        foreach(Square square in highlightedSquares)
        {
            if(square.X == x && square.Y == y) return true;
        }
        return false;
    }

    // 駒の移動処理
    private void MoveSelectPiece(int toX, int toY, PieceObject targetPiece)
    {
        // 移動前の座標
        int fromX = selectPiece.X;
        int fromY = selectPiece.Y;

        // 移動する駒の情報を取得
        Piece movingPiece = board.GetPiece(fromX, fromY);
        PieceColor movingColor = movingPiece.Color;

        // 駒が移動したことを記録
        movingPiece.HasMoved = true;

        // 相手の色を取得
        PieceColor enemyColor = movingColor == PieceColor.White ? PieceColor.Black : PieceColor.White;

        // 捕獲対象がいる場合は削除
        if(targetPiece != null)
        {
            Destroy(targetPiece.gameObject);
        }

        // 盤面データを更新
        board.MovePiece(fromX, fromY, toX, toY);

        // 盤面上の駒を移動
        selectPiece.MoveTo(toX, toY);

        // 選択状態を解除
        selectPiece = null;

        // ハイライトを解除
        ClearHighlights();

        Debug.Log($"駒を移動:({fromX},{fromY}) → ({toX},{toY})");

        // 相手のキングがチェックされているか確認
        bool isCheck = board.IsKingInCheck(enemyColor);

        // 相手に合法手が残っているか確認
        bool hasLegalMoves =
            LegalMoveCalculator.HasAnyLegalMoves(board, enemyColor);

        if (isCheck && !hasLegalMoves)
        {
            Debug.Log($"{movingColor}の勝利！チェックメイト！");
            isGameOver = true;
        }
        else if (!isCheck && !hasLegalMoves)
        {
            Debug.Log("ステイルメイト！引き分け！");
            isGameOver = true;
        }
        else if (isCheck)
        {
            Debug.Log($"{enemyColor}のキングがチェックされています！");
        }

        // ゲームが終了していなければ手番を交代
        if(!isGameOver)
        {
            currentTurn = enemyColor;
            Debug.Log($"現在の手番:{currentTurn}");
        }
    }
}
