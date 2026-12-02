using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    public void Move(Vector2 value)
    {
        value *= 10;
        _rb.linearVelocity = new(value.x, _rb.linearVelocity.y, value.y);
    }

    public void Jump(float value)
    {
        value *= 10;
        _rb.linearVelocity = new(_rb.linearVelocity.x, value, _rb.linearVelocity.z);
    }
}
