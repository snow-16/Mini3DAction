using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float _speed;
    [SerializeField]
    private float _jumpPower;

    private Rigidbody _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        transform.eulerAngles = new(0, Camera.main.transform.eulerAngles.y, 0);
    }

    public void Move(Vector2 value)
    {
        value *= _speed;
        _rb.linearVelocity = Quaternion.LookRotation(transform.forward, Vector3.up) * new Vector3(value.x, _rb.linearVelocity.y, value.y);
    }

    public void Jump(float value)
    {
        value *= _jumpPower;
        _rb.linearVelocity = new(_rb.linearVelocity.x, value, _rb.linearVelocity.z);
    }
}
