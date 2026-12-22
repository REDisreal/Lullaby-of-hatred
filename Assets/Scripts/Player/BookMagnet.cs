using UnityEngine;

public class BookMagnet : MonoBehaviour
{
    [Header("Book Magnet")]
    [SerializeField] private float magnetRadius = 5f;
    [SerializeField] private LayerMask bookLayer;

    private void Update()
    {
        Collider2D[] books = Physics2D.OverlapCircleAll(
            transform.position,
            magnetRadius,
            bookLayer
        );

        foreach (Collider2D col in books)
        {
            BookPickup book = col.GetComponentInParent<BookPickup>();

            if (book != null)
            {
                book.SetMagnetTarget(transform);
            }
        }
    }
    public void IncreaseMagnetRadius(float amount)
    {
        magnetRadius += amount;
    }
    
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, magnetRadius);
    }
}