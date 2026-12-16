using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class Scating : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CharacterRotation _charRotation;
    [SerializeField] private Rigidbody _playerRB;

    [Header("Settings")]
    [SerializeField] private bool _isUsingScateMovement;
    [SerializeField] private ScateData _scateData;
    [SerializeField] private float _timeBetweenScates;
    [SerializeField] private float _rotationAngleRounding = 0.1f;

    public bool IsUsingScateMovement => _isUsingScateMovement;
    public bool IsScating { get; private set; }

    private Vector2 _moveInput;
    private bool _isMoving;
    private bool _scateWasStopped = false;

    public void OnMove(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
    }

    public void PerformScate(ScateData data)
    {
        StartCoroutine(Scate(data));
    }
    
    public void StopScate()
    {
        _scateWasStopped = true;
    }

    public void StartScateLoop()
    {
        _isMoving = true;
        StartCoroutine(ScateMovementLoop());
    }
    
    public void StopScateLoop()
    {
        _isMoving = false;
    }

    private IEnumerator Scate(ScateData data)
    {
        float scateTimer = 0;
        float turnAngle = 0;
        float scateSpeed = data.ScateSpeed;
        _scateWasStopped = false;

        while (scateTimer <= data.ScateTime && !_scateWasStopped)
        {
            scateTimer += Time.deltaTime;

            //apply force
            Vector3 forward = _charRotation.GetBodyPartForward(EPlayerBodyPart.legs);
            _playerRB.linearVelocity = forward * scateSpeed;
            scateSpeed -= data.SpeedLossRate * Time.deltaTime;

            //rotate player
            Vector3 moveInput = new Vector3(_moveInput.x, 0, _moveInput.y);
            turnAngle = Vector3.SignedAngle(forward, moveInput, Vector3.up);
            if (turnAngle <= _rotationAngleRounding && turnAngle >= -_rotationAngleRounding)
                turnAngle = 0;
            turnAngle *= data.TurnAngle;
            _charRotation.RotateBodyPart(turnAngle * Time.deltaTime, EPlayerBodyPart.legs);

            yield return null;
        }
    }

    private IEnumerator ScateMovementLoop()
    {
        while (_isMoving)
        {
            yield return StartCoroutine(Scate(_scateData));
            yield return new WaitForSeconds(_timeBetweenScates);
        }
    }
}
