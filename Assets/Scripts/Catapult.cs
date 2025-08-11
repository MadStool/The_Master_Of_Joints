using System.Collections;
using UnityEngine;

public class Catapult : MonoBehaviour
{
    private const float MinVelocity = 0.1f;

    [Header("Physics Components")]
    [SerializeField] private SpringJoint _springJoint;
    [SerializeField] private Rigidbody _rigidbody;

    [Header("Projectile Settings")]
    [SerializeField] private Transform _projectilePlace;
    [SerializeField] private Projectile _projectile;

    [Header("Input System")]
    [SerializeField] private InputReader _inputReader;

    [Header("Spring Parameters")]
    [SerializeField] private float _minSpring = 0f;
    [SerializeField] private float _maxSpring = 1000f;
    [SerializeField] private float _maxDamper = 200f;
    [SerializeField] private float _minDamper = 1f;

    private bool _isTensed = true;
    private Coroutine _springCoroutine;

    void Start()
    {
        _springJoint.spring = 1000f;
    }

    void Update()
    {
        if (_inputReader.CanThrow)
            ToggleSpring();
    }

    void ToggleSpring()
    {
        if (_springCoroutine != null)
            return;

        if (_isTensed)
        {
            ReleaseSpring();
        }
        else
        {
            _springCoroutine = StartCoroutine(TensionSpring());
        }

        _isTensed = _isTensed == false;
    }

    private void ReleaseSpring()
    {
        _springJoint.spring = _minSpring;
        _rigidbody.AddForce(transform.up, ForceMode.Impulse);
    }

    private IEnumerator TensionSpring()
    {
        _springJoint.spring = _maxSpring;
        _springJoint.damper = _maxDamper;

        while (_rigidbody.velocity.magnitude > MinVelocity)
        {
            yield return null;
        }

        _springJoint.damper = _minDamper;
        _projectile.TeleportToPosition(_projectilePlace);
        _springCoroutine = null;
    }
}