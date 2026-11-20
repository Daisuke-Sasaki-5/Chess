using UnityEngine;

public class Piece
{
    public PieceType Type { get; private set; }
    public PieceColor Color { get; private set; }

    // ‚±‚Ì‹î‚ªˆÚ“®‚µ‚½‚±‚Æ‚ª‚ ‚é‚©
    public bool HasMoved { get; set; } = false;

    public Piece(PieceType type, PieceColor color)
    {
        Type = type;
        Color = color;
    }
}
