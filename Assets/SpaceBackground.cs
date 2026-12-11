using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer))]
public sealed class SpaceBackground : MonoBehaviour
{
    [SerializeField] private Camera camera;

    private SpriteRenderer image;

    private void OnEnable()
    {
        image = GetComponent<SpriteRenderer>();
        Adjust();
    }

    private void LateUpdate()
    {
        Adjust();
    }

    private void Adjust()
    {
        if (camera == null || image.sprite == null)
            return;

        Vector2 size = image.sprite.bounds.size;
        float height = 2f * camera.orthographicSize;
        float scale = Mathf.Max(height * camera.aspect / size.x, height / size.y);
        transform.localScale = new Vector3(scale, scale, 1f);
    }
}
