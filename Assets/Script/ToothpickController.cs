using UnityEngine;

public class ToothpickController : MonoBehaviour
{
    [SerializeField] private float fireSpeed = 10f;
    [SerializeField] private float minY = -4f;
    [SerializeField] private float maxY = 4f;

    private Rigidbody2D rb;
    private Camera mainCamera;
    private bool isFired = false;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (!isFired)
        {
            //上下移動と発射
            Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            float targetY = Mathf.Clamp(mousePosition.y, minY, maxY);
            transform.position = new Vector3(transform.position.x, targetY, transform.position.z);

            if (Input.GetMouseButtonDown(0))
            {
                Fire();
            }
        }
        else //発射された後の処理
        {
            
            if (transform.position.x < -10f) 
            {
                GameManager.Instance.GameOver();

                Destroy(gameObject);
            }
        }
    }

    private void Fire()
    {
        isFired = true;
        rb.linearVelocity = Vector2.left * fireSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Sausage"))
        {
            SausageController sausage = collision.gameObject.GetComponent<SausageController>();

            if (sausage != null && !sausage.isStuck)
            {
                sausage.GetStuck(this.transform);

                GameManager.Instance.AddScore(1);
            }
        }
    }
}