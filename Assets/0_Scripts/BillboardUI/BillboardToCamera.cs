using _0_Scripts.BaseClass;
using TMPro;
using UnityEngine;

namespace _0_Scripts.BillboardUI
{
    public class BuildCostOverlay:SingletonMono<BuildCostOverlay>
    {
        public Camera mainCamera;
        public RectTransform uiRoot;
        public TextMeshProUGUI text;
        public Canvas canvas;
        
        public Vector2 pixelOffset = new Vector2(0f, 0f);
        public bool clampInsideScreen = true;
        public Vector2 margin = new Vector2(10f, 10f);
        public float followLerp = 25f;

        private bool _visible;
        private Vector3 _worldPos;
        private Vector3 _targetScreenPos;
        private Vector3 _currScreenPos;

        protected override void Awake()
        {
            base.Awake();
            if (!mainCamera) mainCamera = Camera.main;
            if (!canvas) canvas = GetComponentInParent<Canvas>();
            SetVisible(false);
        }

        void Update()
        {
            if (!_visible) return;
            
            var vp = mainCamera.WorldToViewportPoint(_worldPos);
            if (vp.z <= 0f)
            {
                SetVisible(false);
                return;
            }
            
            _targetScreenPos = mainCamera.WorldToScreenPoint(_worldPos);
            _targetScreenPos += (Vector3)pixelOffset;
            
            if (clampInsideScreen)
            {
                var w = Screen.width;
                var h = Screen.height;
                _targetScreenPos.x = Mathf.Clamp(_targetScreenPos.x, margin.x, w - margin.x);
                _targetScreenPos.y = Mathf.Clamp(_targetScreenPos.y, margin.y, h - margin.y);
            }
            
            _currScreenPos = Vector3.Lerp(_currScreenPos, _targetScreenPos, Time.deltaTime * followLerp);
            
            uiRoot.position = _currScreenPos;
        }

        public void Show(Vector3 worldPos, string cost, bool affordable = true)
        {
            _worldPos = worldPos;
            text.text = $"{cost}";
            
            _currScreenPos = mainCamera.WorldToScreenPoint(_worldPos) + (Vector3)pixelOffset;
            uiRoot.position = _currScreenPos;

            SetVisible(true);
        }

        public void Hide() => SetVisible(false);

        private void SetVisible(bool v)
        {
            if (_visible == v) return;
            _visible = v;
            uiRoot.gameObject.SetActive(v);
        }
    }
}
