using _0_Scripts.BillboardUI;
using _0_Scripts.GridGen;
using _0_Scripts.MapInitializeSys;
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
        private bool _subscribed; // 防重复订阅（保险）

        private VertexY _targetVertexY;
        private VertexY _preTargetVertexY;
        private VertexY _selectedVertexY;
        private VertexY _preSelectedVertexY;

        private void Awake()
        {
            _playerInputActions = new PlayerInputActions();
        }

        private void OnEnable()
        {
            // 订阅 + 开启
            if (_playerInputActions == null) _playerInputActions = new PlayerInputActions();

            var build = _playerInputActions.Build;
            if (!_subscribed)
            {
                build.Add.performed += Add;
                build.Delete.performed += Delete;
                _subscribed = true;
            }

            build.Enable(); // 只启用你需要的 ActionMap
            // 如果你还有别的 Map，用到再 Enable
        }

        private void OnDisable()
        {
            // 退订 + 关闭，避免跨场景遗留回调
            if (_playerInputActions != null)
            {
                var build = _playerInputActions.Build;
                if (_subscribed)
                {
                    build.Add.performed -= Add;
                    build.Delete.performed -= Delete;
                    _subscribed = false;
                }

                build.Disable();
            }
        }

        private void OnDestroy()
        {
            // 彻底释放生成类（它实现了 IDisposable）
            _playerInputActions?.Dispose();
            _playerInputActions = null;
        }

        private void Update()
        {
            FindTarget();
            UpdateCursor();
            UpdateText();
        }

        private void UpdateText()
        {
            if (_targetVertexY == null) return;
            var pos = _targetVertexY.WorldPosition;
            string cost;
            if (!_targetVertexY.CanActivate) cost = "∞";
            else cost = _targetVertexY.Vertex.Price.ToString();
            var affordable = Cursor.Instance.canCreate;
            BuildCostOverlay.Instance.Show(pos, cost, affordable);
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

            if (_targetVertexY.SubQuadCubes[0].State == CubeState.Wall)
            {
                foreach (var vertexY in _targetVertexY.Vertex.VertexYs)
                {
                    if (vertexY.Y != 0 && vertexY.Y < WallInitializeSystem.Instance.height && !vertexY.IsActive)
                    {
                        WaveFunctionCollapse.Instance.isDelete = false;
                        SoundManager.Instance.PlayBuildSound();
                        vertexY.IsActive = true;
                        SlotColliderSystem.Instance.CreateSlotCollider(vertexY);
                        foreach (var cube in vertexY.SubQuadCubes)
                        {
                            CubeUpdateManager.Instance.MarkForUpdate(cube);
                        }
                    }
                }

                ProductionManager.Instance.Build(_targetVertexY);

                CubeUpdateManager.Instance.ProcessUpdates();

                return;
            }

            WaveFunctionCollapse.Instance.isDelete = false;
            SoundManager.Instance.PlayBuildSound();
            ProductionManager.Instance.Build(_targetVertexY);
            _targetVertexY.FlipActive();
            SlotColliderSystem.Instance.CreateSlotCollider(_targetVertexY);
            WaveFunctionCollapse.Instance.WFC();
        }

        private void Delete(InputAction.CallbackContext context)
        {
            if (_selectedVertexY != null && _selectedVertexY.IsActive)
            {
                WaveFunctionCollapse.Instance.isDelete = true;
                SoundManager.Instance.PlayDestroySound();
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