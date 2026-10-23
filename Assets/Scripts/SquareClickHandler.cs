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

    private void Update()
    {
        if(Mouse.current == null) {  return; }
        if(!Mouse.current.leftButton.wasPressedThisFrame) { return; }

        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

        if(!Physics.Raycast(ray, out RaycastHit hitInfo)) { return; }

        // クリックしたものが駒か確認
        PieceObject pieceObject = hitInfo.collider.GetComponentInParent<PieceObject>();

        if(pieceObject != null)
        {
            // 選択中の駒をもう一度クリックした場合は解除
            if(selectPiece == pieceObject)
            {
                // 元の位置に戻す
                selectPiece.transform.position = originalPosition;

                selectPiece = null;
                ClearHighlights();
                Debug.Log("駒の選択を解除");

                return;
            }

            // 別の駒が選択されているなら元の位置に戻す
            if(selectPiece != null)
            {
                selectPiece.transform.position = originalPosition;
                selectPiece = null;
            }

            ClearHighlights();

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
            ShowPawnMoves(selectPiece);

            Piece piece = board.GetPiece(pieceObject.X, pieceObject.Y);

            Debug.Log($"駒を選択:{piece.Type} / {piece.Color} / 座標({pieceObject.X},{pieceObject.Y}");
            return;
        }

        // 駒でなければマスか確認
        Square square = hitInfo.collider.GetComponent<Square>();

        if (square != null)
        {
            Debug.Log($"マスをクリック({square.X},{square.Y}");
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

    private void ShowPawnMoves(PieceObject pieceObject)
    {
        Piece piece = board.GetPiece(pieceObject.X, pieceObject.Y);

        if(piece == null || piece.Type != PieceType.Pawn) { return; }

        List<Vector2Int> moves = PawnMoveColections.GetForwardMoves(board, piece,pieceObject.X, pieceObject.Y);

        foreach (Vector2Int move in moves)
        {
            Square square = squares[move.x, move.y];

            if (square == null) continue;

            square.SetHeight(true);
            highlightedSquares.Add(square);
        }
    }
}
