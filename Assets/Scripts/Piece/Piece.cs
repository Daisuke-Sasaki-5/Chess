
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

    /// <summary>
    /// ƒ|[ƒ“‚ğ¸Ši‚³‚¹‚é
    /// </summary>
    public void Promote(PieceType newType)
    {
        if (Type != PieceType.Pawn) return;

        // ¸Ši‰Â”\‚È‹î‚¾‚¯‚ğ‹–‰Â‚·‚é
        if (newType != PieceType.Queen &&
            newType != PieceType.Rook &&
            newType != PieceType.Bishop &&
            newType != PieceType.Knight)
        {
            return;
        }

        Type = newType;
    }
}
