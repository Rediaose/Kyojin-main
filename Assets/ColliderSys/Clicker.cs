using System;
using GridGen;
using UnityEngine;
using UnityEngine.InputSystem;
using WFC;

namespace ColliderSys
{
    public enum RayHitType
    {
        None,
        Ground,
        Slot
    }

    public class Clicker : MonoBehaviour
    {
        private GridGenerator _gridGen;
        private ColliderSystem _colliderSystem;
        private SlotColliderSystem _slotColliderSystem;
        private PlayerInputActions _playerInputActions;
        private WaveFunctionCollapse _waveFunctionCollapse;
        private RaycastHit _hit;
        private RayHitType _hitType;
        [SerializeField] private LayerMask clickerLayerMask;
        [SerializeField] private float raycastRange = 100f;
        [SerializeField] private Cursor cursor;

        private VertexY _targetVertexY;
        private VertexY _preTargetVertexY;
        private VertexY _selectedVertexY;
        private VertexY _preSelectedVertexY;

        private void Awake()
        {
            _gridGen = GetComponentInParent<WorldMaster>().gridGen;
            _colliderSystem = GetComponentInParent<WorldMaster>().colliderSystem;
            _slotColliderSystem = GetComponentInParent<WorldMaster>().slotColliderSystem;
            _waveFunctionCollapse = GetComponentInParent<WorldMaster>().waveFunctionCollapse;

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
                cursor.UpdateCursor(_hit,_hitType, _selectedVertexY, _targetVertexY);
            }
        }

        public void FindTarget()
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
                    
                    _hitType= RayHitType.Ground;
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

        public void Add(InputAction.CallbackContext context)
        {
            if (_targetVertexY != null && !_targetVertexY.IsActive)
            {
                _targetVertexY.FlipActive();
                _slotColliderSystem.CreateSlotCollider(_targetVertexY);
                _waveFunctionCollapse.WFC();
            }
        }

        public void Delete(InputAction.CallbackContext context)
        {
            if (_selectedVertexY != null && _selectedVertexY.IsActive)
            {
                _selectedVertexY.FlipActive();
                _slotColliderSystem.DestroyCollider(_selectedVertexY);
                _waveFunctionCollapse.WFC();
            }
        }

        bool RaycastHit(out RaycastHit hit)
        {
            // 从摄像机发射射线，检测鼠标点击的位置
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            return Physics.Raycast(ray, out hit, raycastRange, clickerLayerMask);
        }

        private void OnDrawGizmos()
        {
            if (_targetVertexY != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawSphere(_targetVertexY.WorldPosition, 0.1f);
            }

            if (_selectedVertexY != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawSphere(_selectedVertexY.WorldPosition, 0.3f);
            }
        }
    }
}