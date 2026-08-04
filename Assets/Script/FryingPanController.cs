using UnityEngine;

public class FryingPanController : MonoBehaviour
{
    // フライパン調整用
    [Header("揺れの速さ")]
    [SerializeField] private float shakeSpeed = 2f;

    [Header("回転の揺れ幅（角度）")]
    [SerializeField] private float rotationAmount = 1.5f;

    [Header("位置の揺れ幅（横方向）")]
    [SerializeField] private float positionAmount = 0.03f;
    

    private Vector3 initialPosition; // 初期の位置を保存する変数
    private Quaternion initialRotation; // 初期の回転を保存する変数

   
    void Start()
    {
        initialPosition = transform.position;
        initialRotation = transform.rotation;
    }

    void Update()
    {
        //フライパン揺れのコード
        float shake = Mathf.Sin(Time.time * shakeSpeed);

        float newRotationZ = initialRotation.eulerAngles.z + shake * rotationAmount;
        
        transform.rotation = Quaternion.Euler(0f, 0f, newRotationZ);

        float newPositionX = initialPosition.x + shake * positionAmount;
        
        transform.position = new Vector3(newPositionX, initialPosition.y, initialPosition.z);
    }
}