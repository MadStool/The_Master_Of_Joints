using UnityEngine;

public class InputReader : MonoBehaviour
{
    [Header("Key Bindings")]
    [SerializeField] private KeyCode _throwKey = KeyCode.Space;
    [SerializeField] private KeyCode _pushSwingKey = KeyCode.E;

    public bool CanThrow => Input.GetKeyDown(_throwKey);
    public bool CanPushSwing => Input.GetKeyDown(_pushSwingKey);
}