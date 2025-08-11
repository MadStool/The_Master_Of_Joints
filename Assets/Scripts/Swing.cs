using UnityEngine;

public class Swing : MonoBehaviour
{
    [Header("Physics Components")]
    [SerializeField] private Rigidbody _rigidbody;

    [SerializeField] private float _force = 200f;

    [Header("Input System")]
    [SerializeField] private InputReader _inputReader;

    void Update()
    {
        if (_inputReader.CanPushSwing)
        {
            _rigidbody.AddForce(Vector3.right * _force, ForceMode.Force);
        }
    }
}