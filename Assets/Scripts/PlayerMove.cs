using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    // 移動ベクトル
    private Vector3 vector_ = new Vector3(0.0f, 0.0f, 0.0f);

    private float fixedX_;
    //角速度
    private const float angularVelocity_ = 1.0f;
    // 移動量
    private const float scalar_ = 0.1f;

    private void Start()
    {
        fixedX_ = transform.localEulerAngles.x;
    }

    // Update is called once per frame
    void Update()
    {
        // 移動ベクトルをリセット
        vector_.x = 0;
        if(Input.GetKey(KeyCode.W))
        {
            vector_.x += scalar_;
        }
        if(Input.GetKey(KeyCode.S))
        {
            vector_.x -= scalar_;
        }
        
        // 角度を更新する
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Rotate(0, -angularVelocity_, 0);
            Vector3 euler = transform.localEulerAngles;
            transform.localEulerAngles = new Vector3(fixedX_, euler.y, euler.z);
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.Rotate(0, angularVelocity_, 0);
            Vector3 euler = transform.localEulerAngles;
            transform.localEulerAngles = new Vector3(fixedX_, euler.y, euler.z);
        }

        if (Input.GetKey(KeyCode.UpArrow))
        {
            transform.Rotate(0, 0, -angularVelocity_);
            Vector3 euler = transform.localEulerAngles;
            transform.localEulerAngles = new Vector3(fixedX_, euler.y, euler.z);
        }
        if(Input.GetKey(KeyCode.DownArrow))
        {
            transform.Rotate(0, 0, angularVelocity_);
            Vector3 euler = transform.localEulerAngles;
            transform.localEulerAngles = new Vector3(fixedX_, euler.y, euler.z);
        }
        // 現在の座標を取得する
        var pos = transform.position;

        // 現在の座標に移動ベクトルを加える
        pos.x += vector_.x;

        // 計算した座標を更新する
        transform.position = pos;
    }
}
