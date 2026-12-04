using System;
using UnityEngine;

public class PieceSpawner : MonoBehaviour
{
    [Header("Board")]
    [SerializeField] private Board board;

    [Header("White Piece Prefab")]
    [SerializeField] private GameObject whitePawnPrefab;
    [SerializeField] private GameObject whiteRookPrefab;
    [SerializeField] private GameObject whiteKnightPrefab;
    [SerializeField] private GameObject whiteBishopPrefab;
    [SerializeField] private GameObject whiteQueenPrefab;
    [SerializeField] private GameObject whiteKingPrefab;

    [Header("Black Piece Prefab")]
    [SerializeField] private GameObject blackPawnPrefab;
    [SerializeField] private GameObject blackRookPrefab;
    [SerializeField] private GameObject blackKnightPrefab;
    [SerializeField] private GameObject blackBishopPrefab;
    [SerializeField] private GameObject blackQueenPrefab;
    [SerializeField] private GameObject blackKingPrefab;

    [Header("Position")]
    [SerializeField] private float heightOffset = 0.5f;

    [SerializeField] private PieceSpawner pieceSpawner;

    private void Start()
    {
        board.Intialize();
        SpawnPiece();
    }

    private void SpawnPiece()
    {
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Piece piece = board.GetPiece(x, y);

                // 駒がなければスキップ
                if (piece == null) { continue; }

                // 駒の種類と色からPrefabを取得
                GameObject prefab = GetPiecePrefab(piece.Type, piece.Color);

                // 駒を盤面上に生成
                Vector3 position = new Vector3(x, heightOffset, y);

                GameObject pieceObject = Instantiate(prefab, position, prefab.transform.rotation);

                PieceObject pieceInfo = pieceObject.GetComponent<PieceObject>();
                pieceInfo.SetCoordinates(x, y);
            }
        }
    }

    private GameObject GetPiecePrefab(PieceType type, PieceColor color)
    {
        if (color == PieceColor.White)
        {
            switch (type)
            {
                case PieceType.Pawn:
                    return whitePawnPrefab;
                case PieceType.Rook:
                    return whiteRookPrefab;
                case PieceType.Knight:
                    return whiteKnightPrefab;
                case PieceType.Bishop:
                    return whiteBishopPrefab;
                case PieceType.Queen:
                    return whiteQueenPrefab;
                case PieceType.King:
                    return whiteKingPrefab;
                default:
                    return null;
            }
        }
        else
        {
            switch (type)
            {
                case PieceType.Pawn:
                    return blackPawnPrefab;
                case PieceType.Rook:
                    return blackRookPrefab;
                case PieceType.Knight:
                    return blackKnightPrefab;
                case PieceType.Bishop:
                    return blackBishopPrefab;
                case PieceType.Queen:
                    return blackQueenPrefab;
                case PieceType.King:
                    return blackKingPrefab;
                default:
                    return null;
            }
        }
    }

    // 盤上の駒を別の種類の駒に置き換える
    public PieceObject ReplacePieceObject(PieceObject oldPieceObject, PieceType newType, PieceColor color)
    {
        if (oldPieceObject == null)
        {
            Debug.LogError("置き換える駒が見つかりません！");
            return null;
        }

        // 昇格先のPrefabを取得
        GameObject prefab = GetPiecePrefab(newType, color);

        if (prefab == null)
        {
            Debug.LogError($"Prefabが設定されていません: {newType} / {color}");
            return null;
        }

        // 元の駒の位置と座標を保存
        Vector3 position = oldPieceObject.transform.position;
        Quaternion rotation = prefab.transform.rotation;

        int x = oldPieceObject.X;
        int y = oldPieceObject.Y;

        // 新しい駒を生成
        GameObject newObject = Instantiate(
            prefab,
            position,
            rotation
        );

        // 座標情報を設定
        PieceObject newPieceObject = newObject.GetComponent<PieceObject>();

        if (newPieceObject == null)
        {
            Debug.LogError("新しいPrefabにPieceObjectがありません！");
            Destroy(newObject);
            return null;
        }

        newPieceObject.SetCoordinates(x, y);

        // 古い駒を削除
        Destroy(oldPieceObject.gameObject);

        return newPieceObject;
    }
}
