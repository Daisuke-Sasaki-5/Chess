using UnityEngine;

public class PieceObject : MonoBehaviour
{
    public int X { get; private set; }
    public int Y { get; private set; }

    public void SetCoordinates(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void MoveTo(int  x, int y)
    {
        X = x; Y = y;

        // PieceSpawnerÇÃheighOffSetÇ∆ìØÇ∂çÇÇ≥Ç…Ç∑ÇÈ
        transform.position = new Vector3(X, 0.5f, Y);
    }
}
