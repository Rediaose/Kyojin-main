using _0_Scripts.GridGen;
using _0_Scripts.ProductionSys;
using _0_Scripts.WFC;
using UnityEngine;
using UnityEngine.InputSystem;
using Cursor = _0_Scripts.ColliderSys.Cursor;

namespace _0_Scripts.ColliderSys
{
    public enum RayHitType
    {
        None,
        Ground,
        Slot
    }

    public class Clicker : MonoBehaviour
    {
        private PlayerInputActions _playerInputActions;
        private RaycastHit _hit;
        private RayHitType _hitType;
        [SerializeField] private LayerMask clickerLayerMask;
        [SerializeField] private float raycastRange = 100f;

        private VertexY _targetVertexY;
        private VertexY _preTargetVertexY;
        private VertexY _selectedVertexY;
        private VertexY _preSelectedVertexY;

        private void Awake()
        {
            _playerInputActions = new PlayerInputActions();
            _playerInputActions.Build.Enable();
            _playerInputActions.Build.Add.performed += Add;
            _playerInputActions.Build.Delete.performed += Delete;
        }

        private void Update()
        {
            FindTarget();
            UpdateCursor();
        }

        private void UpdateCursor()
        {
            if (_preSelectedVertexY != _selectedVertexY ||
                _preTargetVertexY != _targetVertexY)
            {
                Cursor.Instance.UpdateCursor(_hit, _hitType, _selectedVertexY, _targetVertexY);
            }

            Cursor.Instance.UpdateState(_targetVertexY);
        }

        private void FindTarget()
        {
            _preTargetVertexY = _targetVertexY;
            _preSelectedVertexY = _selectedVertexY;
            if (RaycastHit(out _hit))
            {
                if (_hit.transform.GetComponent<GroundColliderQuad>())
                {
                    var aim = _hit.point;
                    var subQuad = _hit.transform.GetComponent<GroundColliderQuad>().SubQuad;
                    _selectedVertexY = null;

                    Vector3 a = subQuad.A.CurrPlanePosition;
                    Vector3 b = subQuad.B.CurrPlanePosition;
                    Vector3 c = subQuad.C.CurrPlanePosition;
                    Vector3 d = subQuad.D.CurrPlanePosition;

                    Vector3 ab = (a + b) / 2;
                    Vector3 cd = (c + d) / 2;
                    Vector3 bc = (b + c) / 2;
                    Vector3 da = (d + a) / 2;

                    float abCd = (aim.z - ab.z) * (aim.x - cd.x) - (aim.z - cd.z) * (aim.x - ab.x);
                    float bcDa = (aim.z - bc.z) * (aim.x - da.x) - (aim.z - da.z) * (aim.x - bc.x);

                    float aAbCd = (a.z - ab.z) * (a.x - cd.x) - (a.z - cd.z) * (a.x - ab.x);
                    float aBcDa = (a.z - bc.z) * (a.x - da.x) - (a.z - da.z) * (a.x - bc.x);

                    bool onAdSide = abCd * aAbCd >= 0;
                    bool onAbSide = bcDa * aBcDa >= 0;

                    if (onAdSide && onAbSide)
                    {
                        _targetVertexY = subQuad.A.VertexYs[1];
                    }
                    else if (onAdSide && !onAbSide)
                    {
                        _targetVertexY = subQuad.D.VertexYs[1];
                    }
                    else if (!onAdSide && onAbSide)
                    {
                        _targetVertexY = subQuad.B.VertexYs[1];
                    }
                    else
                    {
                        _targetVertexY = subQuad.C.VertexYs[1];
                    }

                    _hitType = RayHitType.Ground;
                }
                else if (_hit.transform.GetComponent<SlotCollider>())
                {
                    _selectedVertexY = _hit.transform.GetComponent<SlotCollider>().VertexY;
                    _targetVertexY = _hit.transform.GetComponent<SlotCollider>().NeighborVertexY;
                    _hitType = RayHitType.Slot;
                }
            }
            else
            {
                _hitType = RayHitType.None;
                _targetVertexY = null;
                _selectedVertexY = null;
            }
        }

        private void Add(InputAction.CallbackContext context)
        {
            if (_targetVertexY == null || !_targetVertexY.CanActivate || _targetVertexY.IsActive ||
                !Cursor.Instance.canCreate) return;

            WaveFunctionCollapse.Instance.isDelete = false;
            ProductionManager.Instance.productionValue -= _targetVertexY.Vertex.Price;
            _targetVertexY.FlipActive();
            SlotColliderSystem.Instance.CreateSlotCollider(_targetVertexY);
            WaveFunctionCollapse.Instance.WFC();
        }

        private void Delete(InputAction.CallbackContext context)
        {
            if (_selectedVertexY != null && _selectedVertexY.IsActive)
            {
                WaveFunctionCollapse.Instance.isDelete = true;
                _selectedVertexY.FlipActive();
                SlotColliderSystem.Instance.DestroyCollider(_selectedVertexY);
                WaveFunctionCollapse.Instance.WFC();
            }
        }

        bool RaycastHit(out RaycastHit hit)
        {
            // 从摄像机发射射线，检测鼠标点击的位置
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            return Physics.Raycast(ray, out hit, raycastRange, clickerLayerMask);
        }
    }
}