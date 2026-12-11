using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class SquareClickHandler : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Board board;
    [SerializeField] private PieceSpawner pieceSpawner;
    [SerializeField] private CpuPlayer cpuPlayer;

    // 現在選択している駒
    private PieceObject selectPiece;

    // 選択前の位置
    private Vector3 originalPosition;

    [Header("選択時駒を浮かせる高さ")]
    [SerializeField] private float selectHeight = 0.3f;

    [Header("昇格UI")]
    [SerializeField] private GameObject promotionPanel;

    // 盤面のマスを座標で管理する
    private Square[,] squares = new Square[8, 8];

    // ハイライト中のマス
    private List<Square> highlightedSquares = new List<Square>();

    // ゲームの終了フラグ
    private bool isGameOver = false;

    // 現在の手番(最初は白)
    private PieceColor currentTurn = PieceColor.White;

    // ポーンの昇格選択中かどうか
    private bool isPromotionPending = false;

    // 昇格選択が終わるまで保持する情報
    private Piece pendingPromotionPiece;
    private PieceObject pendingPromotionObject;

    // 駒の移動処理中かどうか
    private bool isProcessingMove = false;

    private void Update()
    {
        if (isProcessingMove) return;

        // ゲーム終了後はクリック操作を受け付けない
        if (isGameOver) return;

        // 昇格選択中は通常の盤面操作を受け付けない
        if (isPromotionPending) return;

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
                MoveSelectPiece(selectPiece, pieceObject.X, pieceObject.Y, pieceObject);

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

            MoveSelectPiece(selectPiece, square.X, square.Y, null);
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

    // 指定座標にあるPieceObjectを取得
    private PieceObject GetPieceObjectAt(int x, int y)
    {
        PieceObject[] allPieces =
            FindObjectsByType<PieceObject>(FindObjectsSortMode.None);

        foreach (PieceObject pieceObject in allPieces)
        {
            if (pieceObject.X == x && pieceObject.Y == y)
            {
                return pieceObject;
            }
        }

        return null;
    }

    // 駒の移動処理
    private void MoveSelectPiece(PieceObject movingObject, int toX, int toY, PieceObject targetPiece)
    {
        // 移動前の座標
        int fromX = movingObject.X;
        int fromY = movingObject.Y;

        // 移動する駒の情報を取得
        Piece movingPiece = board.GetPiece(fromX, fromY);
        PieceColor movingColor = movingPiece.Color;

        // アンパッサン判定
        bool isEnPassant = false;
        Vector2Int enPassantPawnPosition = new Vector2Int(-1, -1);
        PieceObject enPassantPawnObject = null;

        if (movingPiece.Type == PieceType.Pawn &&
            targetPiece == null &&
            board.TryGetEnPassantPawn(
                movingColor,
                toX,
                toY,
                out enPassantPawnPosition))
        {
            Piece enPassantPawn = board.GetPiece(
                enPassantPawnPosition.x,
                enPassantPawnPosition.y);

            if (enPassantPawn != null &&
                enPassantPawn.Type == PieceType.Pawn &&
                enPassantPawn.Color != movingColor)
            {
                isEnPassant = true;

                // 捕獲するポーンのGameObjectを取得
                enPassantPawnObject = GetPieceObjectAt(
                    enPassantPawnPosition.x,
                    enPassantPawnPosition.y);
            }
        }

        // キャスリングかどうか
        bool isCastling = movingPiece.Type == PieceType.King && Mathf.Abs(toX - fromX) == 2;

        // キャスリング時のルーク情報
        Piece rook = null;
        PieceObject rookObject = null;

        int rookFromX = -1;
        int rookToX = -1;

        if (isCastling)
        {
            // キングが右に移動するなら右側のルーク、左なら左側
            rookFromX = toX > fromX ? 7 : 0;

            // ルークの移動先
            rookToX = toX > fromX ? toX - 1 : toX + 1;

            // 盤面データからルークを取得
            rook = board.GetPiece(rookFromX, fromY);

            // ルークのGameObjectを取得
            rookObject = GetPieceObjectAt(rookFromX, fromY);

            Debug.Log($"【キャスリング移動前】");
            Debug.Log($"キング: ({fromX}, {fromY}) / HasMoved: {movingPiece.HasMoved}");
            Debug.Log($"ルーク: ({rookFromX}, {fromY}) / HasMoved: {rook?.HasMoved}");

            if (rook == null || rookObject == null)
            {
                Debug.LogError("キャスリング時のルークが見つかりません！");
                return;
            }
        }

        // 駒が移動したことを記録
        movingPiece.HasMoved = true;

        // キャスリングの場合はルークも移動させる
        if (isCastling)
        {
            // ルークも移動済みにする
            rook.HasMoved = true;

            // 盤面データ上でルークを移動
            board.MovePiece(rookFromX, fromY, rookToX, fromY);
        }

        // 相手の色を取得
        PieceColor enemyColor = movingColor == PieceColor.White ? PieceColor.Black : PieceColor.White;

        // 通常の捕獲
        if (targetPiece != null)
        {
            Destroy(targetPiece.gameObject);
        }

        // アンパッサンの場合
        if (isEnPassant)
        {
            // 捕獲対象のGameObjectを削除
            if (enPassantPawnObject != null)
            {
                Destroy(enPassantPawnObject.gameObject);
            }

            // 盤面データから捕獲対象のポーンを削除
            board.SetPiece(
                enPassantPawnPosition.x,
                enPassantPawnPosition.y,
                null);
        }

        // 前のアンパッサン可能状態を解除
        board.ClearEnPassantTarget();

        // 盤面データを更新
        board.MovePiece(fromX, fromY, toX, toY);

        // ポーンが2マス進んだ場合、新しいアンパッサン可能状態を登録
        if (movingPiece.Type == PieceType.Pawn &&
            Mathf.Abs(toY - fromY) == 2)
        {
            int targetY = (fromY + toY) / 2;

            board.SetEnPassantTarget(
                targetX: toX,
                targetY: targetY,
                pawnX: toX,
                pawnY: toY,
                eligibleColor: enemyColor);
        }

        // 盤面上の駒を移動
        movingObject.MoveTo(toX, toY);

        // キャスリングの場合はルークのGameObjectも移動
        if (isCastling)
        {
            rookObject.MoveTo(rookToX, fromY);
        }

        // ポーンが最終弾に到達したか確認
        bool isPromotion = movingPiece.Type == PieceType.Pawn && ((movingColor == PieceColor.White && toY == 7) || (movingColor == PieceColor.Black && toY == 0));

        if (isPromotion)
        {
            // 昇格選択中の状態にする
            isPromotionPending = true;

            // 昇格完了まで必要な情報を保持
            pendingPromotionPiece = movingPiece;
            pendingPromotionObject = movingObject;

            // 駒の選択状態を解除
            selectPiece = null;

            // ハイライトを解除
            ClearHighlights();

            Debug.Log("ポーンの昇格");

            // CPU（黒）の場合は自動でクイーンに昇格
            if (movingColor == PieceColor.Black)
            {
                CompletePromotion(PieceType.Queen);
            }
            else
            {
                // プレイヤー（白）の場合は昇格先を選択
                promotionPanel.SetActive(true);
            }

            return;
        }

        if (isCastling)
        {
            Debug.Log("【キャスリング移動後】");
            Debug.Log($"キング: ({selectPiece.X}, {selectPiece.Y}) / HasMoved: {movingPiece.HasMoved}");
            Debug.Log($"ルーク: ({rookObject.X}, {rookObject.Y}) / HasMoved: {rook.HasMoved}");
            Debug.Log($"盤面データ キング移動先: {board.GetPiece(toX, toY)?.Type}");
            Debug.Log($"盤面データ ルーク移動先: {board.GetPiece(rookToX, fromY)?.Type}");
            Debug.Log($"盤面データ 元のルーク位置: {board.GetPiece(rookFromX, fromY)?.Type}");
        }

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

            if (currentTurn == PieceColor.Black)
            {
                StartCpuTurn();
            }
        }
    }

    // 昇格先が選択されたときに呼び出す
    public void CompletePromotion(PieceType newType)
    {
        if (!isPromotionPending) return;

        // 昇格可能な駒か確認
        if (newType != PieceType.Queen &&
            newType != PieceType.Rook &&
            newType != PieceType.Bishop &&
            newType != PieceType.Knight)
        {
            Debug.LogError("選択できない昇格先です");
            return;
        }

        // 昇格する側の色を保存
        PieceColor movingColor = pendingPromotionPiece.Color;

        // 相手の色を取得
        PieceColor enemyColor =
            movingColor == PieceColor.White
            ? PieceColor.Black
            : PieceColor.White;

        // 駒のGameObjectを置き換える
        PieceObject newPieceObject = pieceSpawner.ReplacePieceObject(
            pendingPromotionObject,
            newType,
            movingColor
        );

        // 置き換えに失敗した場合は中断
        if (newPieceObject == null) return;

        // 盤面データ上の駒を昇格
        pendingPromotionPiece.Promote(newType);

        Debug.Log($"ポーンが {newType} に昇格しました！");

        // 昇格選択パネルを非表示にする
        promotionPanel.SetActive(false);

        // 昇格待ちを解除
        isPromotionPending = false;
        pendingPromotionPiece = null;
        pendingPromotionObject = null;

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
        if (!isGameOver)
        {
            currentTurn = enemyColor;
            Debug.Log($"現在の手番:{currentTurn}");

            if (currentTurn == PieceColor.Black)
            {
                StartCoroutine(StartCpuTurnAfterFrame());
            }
        }
    }

    // CPUの駒を移動させる
    public void MoveCpuPiece(CpuPlayer.CpuMove move)
    {
        // 移動元の駒オブジェクトを取得
        PieceObject movingObject = GetPieceObjectAt(
            move.FromX,
            move.FromY);

        if (movingObject == null)
        {
            Debug.LogError("CPUの移動元の駒が見つかりません");
            return;
        }

        // 移動先の駒オブジェクトを取得（捕獲対象）
        PieceObject targetObject = GetPieceObjectAt(
            move.ToX,
            move.ToY);

        // 共通の移動処理を呼び出す
        MoveSelectPiece(movingObject, move.ToX, move.ToY, targetObject);
    }

    // CPUの手番を開始する
    private void StartCpuTurn()
    {
        if (isGameOver) return;
        if (isPromotionPending) return;
        if (currentTurn != PieceColor.Black) return;

        CpuPlayer.CpuMove move = cpuPlayer.GetNextMove();

        // 合法手がなければ何もしない
        if (move.FromX == -1) return;

        MoveCpuPiece(move);
    }

    private System.Collections.IEnumerator StartCpuTurnAfterFrame()
    {
        // Destroyの処理が完了するまで1フレーム待つ
        yield return null;

        StartCpuTurn();
    }

    public void PromoteToQueen()
    {
        CompletePromotion(PieceType.Queen);
    }

    public void PromoteToRook()
    {
        CompletePromotion(PieceType.Rook);
    }

    public void PromoteToBishop()
    {
        CompletePromotion(PieceType.Bishop);
    }

    public void PromoteToKnight()
    {
        CompletePromotion(PieceType.Knight);
    }
}
