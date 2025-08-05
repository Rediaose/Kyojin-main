using UnityEngine;

namespace _0_Scripts.InputSys
{
    public class CameraController : MonoBehaviour
    {
        public float speed;
        public float rotateSpeed;

        private PlayerInputActions _playerInputActions;
        private Vector3 _moveInput;
        private Vector2 _rotateInput;
        private bool _isRotating = false;
        private float _pitch;

        private void Awake()
        {
            _playerInputActions = new PlayerInputActions();
            _playerInputActions.Build.Enable();
            _playerInputActions.Build.Move.performed += ctx => _moveInput = ctx.ReadValue<Vector3>();
            _playerInputActions.Build.Move.canceled += ctx => _moveInput = Vector3.zero;
            _playerInputActions.Build.Rotate.performed += ctx => _rotateInput = ctx.ReadValue<Vector2>();
            _playerInputActions.Build.Rotate.canceled += ctx => _rotateInput = Vector2.zero;
            _playerInputActions.Build.TryRotate.performed += ctx => _isRotating = true;
            _playerInputActions.Build.TryRotate.canceled += ctx => _isRotating = false;
            _pitch = transform.localEulerAngles.x;
        }

        private void Update()
        {
            Move();
            Rotate();
        }

        public void Move()
        {
            if (_moveInput == Vector3.zero) return;
            //进行了一些单位化的操作优化移动手感
            Vector3 horizonMoveDirection = new Vector3(_moveInput.x, 0, _moveInput.z).normalized;
            Vector3 horizontalForward = transform.forward - Vector3.Project(transform.forward, Vector3.up);
            Vector3 horizontalRight = transform.right - Vector3.Project(transform.right, Vector3.up);
            transform.position +=
                (horizontalForward * horizonMoveDirection.z + horizontalRight * horizonMoveDirection.x +
                 Vector3.up * (_moveInput.y * 0.5f)) * (speed * Time.deltaTime);
            ;
        }


        public void Rotate()
        {
            if (_isRotating && _rotateInput != Vector2.zero)
            {
                float horizontal = _rotateInput.x * rotateSpeed * Time.deltaTime;
                float vertical = _rotateInput.y * rotateSpeed * 0.2f * Time.deltaTime;

                // 水平旋转绕Y轴
                transform.Rotate(Vector3.up, horizontal, Space.World);

                // 限制俯仰角，避免翻车
                _pitch -= vertical;
                _pitch = Mathf.Clamp(_pitch, -30f, 80f);

                Vector3 currentEuler = transform.eulerAngles;
                transform.eulerAngles = new Vector3(_pitch, currentEuler.y, 0f); // 可选：z清0防止斜着歪
            }
        }
    }
}