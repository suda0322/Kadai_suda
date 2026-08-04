using UnityEngine;

public class SausageController : MonoBehaviour
{
   
    [SerializeField] private float minJumpPower = 3f;      // 最小のジャンプ力
    [SerializeField] private float maxJumpPower = 7f;      // 最大のジャンプ力
    [SerializeField] private float horizontalPower = 1.5f; // 左右に跳ねる力の最大値

    private Rigidbody2D rb;
    public bool isStuck = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

   
    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (!isStuck && collision.gameObject.CompareTag("FryingPan"))
        {
            float randomJumpPower = Random.Range(minJumpPower, maxJumpPower);

           
            float randomHorizontalForce = Random.Range(-horizontalPower, horizontalPower);

            
            Vector2 jumpForce = new Vector2(randomHorizontalForce, randomJumpPower);

            
            rb.AddForce(jumpForce, ForceMode2D.Impulse);
        }
    }

    //つまようじにソーセージが刺さったときの処理
    public void GetStuck(Transform parentToothpick)
    {
        isStuck = true; // 状態を「刺さった」に変更

       
        Destroy(rb);

        // このスクリプト自体を無効にしてジャンプしないようにする
        this.enabled = false;

        gameObject.layer = LayerMask.NameToLayer("Default");

        // つまようじを「親」にして、くっついて動くようにする
        transform.SetParent(parentToothpick);
    }
}