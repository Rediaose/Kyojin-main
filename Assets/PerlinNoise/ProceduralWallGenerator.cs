using System.Collections.Generic;
using UnityEngine;

namespace PerlinNoise
{
    [ExecuteInEditMode] // 支持编辑器模式预览
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class ProceduralWallGenerator : MonoBehaviour
    {
        [Header("基础参数")]
        [Tooltip("城墙总长度")] public float totalLength = 100f;
        [Tooltip("城墙段宽度")] public float segmentWidth = 4f;
        [Tooltip("城墙段间隙")] public float gapWidth = 1f;
        [Tooltip("城墙基础高度")] public float baseHeight = 3f;
        [Tooltip("城墙高度变化范围")] public float heightVariation = 2f;

        [Header("噪声参数")]
        [Tooltip("噪声缩放")] public float noiseScale = 0.1f;
        [Tooltip("噪声偏移")] public Vector2 noiseOffset;
        [Tooltip("城墙厚度")] public float wallThickness = 0.8f;
        [Tooltip("城墙底部宽度")] public float baseWidth = 1.2f;

        [Header("进阶设置")]
        [Tooltip("动态更新")] public bool liveUpdate = false;
        [Tooltip("平滑过渡曲线")] public AnimationCurve heightCurve = AnimationCurve.Linear(0, 0, 1, 1);
        [Tooltip("生成墙垛")] public bool generateBattlements = true;
        [Range(0, 1)] public float battlementProbability = 0.7f;
        [Tooltip("墙垛预制件")] public GameObject battlementPrefab;

        private Mesh mesh;
        private List<Vector3> vertices = new List<Vector3>();
        private List<int> triangles = new List<int>();
        private List<Vector3> battlementPositions = new List<Vector3>();
        private GameObject battlementContainer;

        void Start()
        {
            GenerateWall();
            if (Application.isPlaying)
            {
                CreateBattlements();
            }
        }

        void Update()
        {
            if ((liveUpdate && Application.isEditor) || 
                (Application.isPlaying && noiseOffset != Vector2.zero))
            {
                GenerateWall();
                if (Application.isPlaying && generateBattlements)
                {
                    ClearBattlements();
                    CreateBattlements();
                }
            }
        }

        [ContextMenu("生成城墙")]
        public void GenerateWall()
        {
            InitializeComponents();
            CalculateWallSegments();
            UpdateMesh();
            if (Application.isEditor && !Application.isPlaying)
            {
                DrawDebugGizmos();
            }
        }

        void InitializeComponents()
        {
            if (mesh == null)
            {
                mesh = new Mesh();
                mesh.name = "Procedural Wall";
                GetComponent<MeshFilter>().mesh = mesh;
            }

            vertices.Clear();
            triangles.Clear();
            battlementPositions.Clear();
        }

        void CalculateWallSegments()
        {
            int segmentCount = Mathf.FloorToInt(totalLength / (segmentWidth + gapWidth));
            float wallDirection = 1f; // 1 = X轴方向

            // 为每个城墙段生成几何数据
            for (int i = 0; i <= segmentCount; i++)
            {
                float xPos = i * (segmentWidth + gapWidth);
                float noiseTime = Time.time * 0.1f;
            
                // 柏林噪声采样
                float noiseValue = Mathf.PerlinNoise(
                    xPos * noiseScale + noiseOffset.x,
                    noiseOffset.y + noiseTime
                );
            
                // 应用平滑曲线
                float curvedHeight = heightCurve.Evaluate(noiseValue);
            
                // 计算当前段高度
                float currentHeight = baseHeight + curvedHeight * heightVariation;
            
                // 记录墙垛位置
                if (i < segmentCount && generateBattlements)
                {
                    battlementPositions.Add(new Vector3(
                        xPos + segmentWidth * 0.5f,
                        currentHeight,
                        0
                    ));
                }
            
                // 生成城墙段的8个顶点（两侧+顶部）
                // 底部顶点
                vertices.Add(new Vector3(xPos, 0, -baseWidth)); // 左后
                vertices.Add(new Vector3(xPos, 0, baseWidth));  // 左前
                // 顶部顶点
                vertices.Add(new Vector3(xPos, currentHeight, -wallThickness)); // 左上后
                vertices.Add(new Vector3(xPos, currentHeight, wallThickness));  // 左上前
            
                // 如果还有下一段，添加斜坡
                if (i < segmentCount)
                {
                    // 计算下一段高度
                    float nextXPos = (i+1) * (segmentWidth + gapWidth);
                    float nextNoise = Mathf.PerlinNoise(
                        nextXPos * noiseScale + noiseOffset.x,
                        noiseOffset.y + noiseTime
                    );
                    float nextHeight = baseHeight + heightCurve.Evaluate(nextNoise) * heightVariation;
                
                    // 添加斜坡顶点
                    vertices.Add(new Vector3(xPos + segmentWidth, 0, -baseWidth)); // 右后
                    vertices.Add(new Vector3(xPos + segmentWidth, 0, baseWidth));  // 右前
                    vertices.Add(new Vector3(xPos + segmentWidth, nextHeight, -wallThickness)); // 右上后
                    vertices.Add(new Vector3(xPos + segmentWidth, nextHeight, wallThickness));  // 右上前
                
                    // 生成本段和斜坡的三角形
                    GenerateSegmentTriangles(i * 8);
                }
            }
        }

        void GenerateSegmentTriangles(int baseIndex)
        {
            // 底部 (左半)
            AddQuad(baseIndex, baseIndex+1, baseIndex+5, baseIndex+4);
        
            // 前侧面
            AddQuad(baseIndex+1, baseIndex+3, baseIndex+7, baseIndex+5);
        
            // 后侧面
            AddQuad(baseIndex+4, baseIndex+6, baseIndex+2, baseIndex+0);
        
            // 顶部平台
            AddQuad(baseIndex+2, baseIndex+3, baseIndex+7, baseIndex+6);
        
            // 左侧面
            AddTriangle(baseIndex+0, baseIndex+2, baseIndex+3);
            AddTriangle(baseIndex+0, baseIndex+3, baseIndex+1);
        
            // 右侧面
            AddTriangle(baseIndex+4, baseIndex+5, baseIndex+7);
            AddTriangle(baseIndex+4, baseIndex+7, baseIndex+6);
        }

        void AddQuad(int a, int b, int c, int d)
        {
            triangles.Add(a); triangles.Add(b); triangles.Add(c);
            triangles.Add(c); triangles.Add(d); triangles.Add(a);
        }

        void AddTriangle(int a, int b, int c)
        {
            triangles.Add(a); triangles.Add(b); triangles.Add(c);
        }

        void UpdateMesh()
        {
            mesh.Clear();
            mesh.vertices = vertices.ToArray();
            mesh.triangles = triangles.ToArray();
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
        
            // 自动添加碰撞体
            if (GetComponent<MeshCollider>() == null)
            {
                gameObject.AddComponent<MeshCollider>();
            }
            else
            {
                GetComponent<MeshCollider>().sharedMesh = mesh;
            }
        }

        void CreateBattlements()
        {
            if (battlementPrefab == null || battlementPositions.Count == 0)
                return;
        
            // 创建容器
            if (battlementContainer == null)
            {
                battlementContainer = new GameObject("Battlements");
                battlementContainer.transform.SetParent(transform);
                battlementContainer.transform.localPosition = Vector3.zero;
            }
        
            // 生成墙垛
            foreach (Vector3 pos in battlementPositions)
            {
                if (Random.value <= battlementProbability)
                {
                    GameObject battlement = Instantiate(battlementPrefab, 
                        transform.position + pos,
                        Quaternion.identity,
                        battlementContainer.transform);
                
                    // 随机缩放增加变化
                    float scale = Random.Range(0.8f, 1.2f);
                    battlement.transform.localScale = new Vector3(
                        scale, scale * Random.Range(0.9f, 1.1f), scale
                    );
                }
            }
        }

        void ClearBattlements()
        {
            if (battlementContainer != null)
            {
                foreach (Transform child in battlementContainer.transform)
                {
                    Destroy(child.gameObject);
                }
            }
        }

        void DrawDebugGizmos()
        {
            for (int i = 0; i < battlementPositions.Count; i++)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawSphere(transform.position + battlementPositions[i], 0.5f);
            }
        }

        // 在检视面板添加按钮
        [ContextMenu("创建墙垛预制件")]
        void CreateBattlementPrefab()
        {
            GameObject tempBattlement = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tempBattlement.transform.localScale = new Vector3(0.5f, 1.2f, 0.3f);
        
#if UNITY_EDITOR
            // 保存为预制件
            string path = "Assets/Wall_Battlement.prefab";
            UnityEditor.PrefabUtility.SaveAsPrefabAsset(tempBattlement, path);
            battlementPrefab = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);
            Debug.Log($"墙垛预制件创建于: {path}");
#endif
        
            DestroyImmediate(tempBattlement);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(transform.position, transform.position + Vector3.right * totalLength);
            Gizmos.color = new Color(1, 0.5f, 0, 0.5f);
            Gizmos.DrawCube(transform.position + Vector3.right * totalLength/2, 
                new Vector3(totalLength, baseHeight, baseWidth * 2));
        }
    }
}