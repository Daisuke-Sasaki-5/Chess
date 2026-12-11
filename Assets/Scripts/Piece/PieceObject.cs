
using System.Collections;
using UnityEngine;

public class PieceObject : MonoBehaviour
{
    public int X { get; private set; }
    public int Y { get; private set; }

    [SerializeField] private float moveDuration = 0.25f;

    private Coroutine moveCoroutine;

    public bool IsMoving => moveCoroutine != null;

    public void SetCoordinates(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void MoveTo(int x, int y)
    {
        X = x;
        Y = y;

        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
        }

        Vector3 targetPosition = new Vector3(X, 0.5f, Y);

        moveCoroutine = StartCoroutine(
            MoveAnimation(targetPosition)
        );
    }

    private IEnumerator MoveAnimation(Vector3 targetPosition)
    {
        Vector3 startPosition = transform.position;
        float elapsedTime = 0f;

        while (elapsedTime < moveDuration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.Clamp01(elapsedTime / moveDuration);

            transform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                t
            );

            yield return null;
        }

        transform.position = targetPosition;
        moveCoroutine = null;
    }
}
