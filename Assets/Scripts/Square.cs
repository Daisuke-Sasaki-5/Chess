using UnityEngine;

public class Square : MonoBehaviour
{
    /// <summary>
    /// 各マスが自身の座標を持つ
    /// </summary>
    public int X {  get; private set; }
    public int Y { get; private set; }

    private Renderer squareRenderer;
    private Color originalColor;
    private bool originalColorSaved;

    private void Awake()
    {
        squareRenderer = GetComponent<Renderer>();
    }

    public void SetCoordainates(int x, int y)
    {
        X = x; Y = y;
    }

    public void SetHeight(bool enabled)
    {
        if (squareRenderer == null) return;

        if(enabled)
        {
            // 最初にハイライトする際の色を保存
            if(!originalColorSaved)
            {
                originalColor = squareRenderer.material.color;
                originalColorSaved = true;
            }

            squareRenderer.material.color = Color.yellow;
        }
        else if(originalColorSaved)
        {
            // 元の色に戻す
            squareRenderer.material.color = originalColor;
        }
    }
}
