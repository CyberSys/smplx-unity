using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif


public class SMPLX : MonoBehaviour
{
    public const int NUM_BETAS = 10;
    public const int NUM_EXPRESSIONS = 10;

    public bool initialized = false;
    public float[] betas = new float[NUM_BETAS];
    public float[] expressions = new float[NUM_EXPRESSIONS];

    private SkinnedMeshRenderer _smr = null;
    private int _numShapes;
    private int _numExpressions;
    private int _numPoseCorrectives;

    private Mesh _bakedMesh = null;

    public void Awake()
    {
        if (_smr != null)
            return;

        _smr = GetComponentInChildren<SkinnedMeshRenderer>();

        // Get skinned mesh blend shape values
        _numShapes = 0;
        _numExpressions = 0;
        _numPoseCorrectives = 0;

        int blendShapeCount = _smr.sharedMesh.blendShapeCount;
        for (int i=0; i<blendShapeCount; i++)
        {
            string name = _smr.sharedMesh.GetBlendShapeName(i);
            if (name.StartsWith("Shape"))
                _numShapes++;
            else if (name.StartsWith("Exp"))
                _numExpressions++;
            else if (name.StartsWith("Pose"))
                _numPoseCorrectives++;
        }

        if (_numShapes < NUM_BETAS)
            Debug.LogError("ERROR: Invalid amount of shape components: " + _numShapes + "<" + NUM_BETAS);
        if (_numExpressions < NUM_EXPRESSIONS)
            Debug.LogError("ERROR: Invalid amount of expression components: " + _numExpressions + "<" + NUM_EXPRESSIONS);
    }

    public void SetBetaShapes()
    {
        for (int i=0; i<NUM_BETAS; i++)
            _smr.SetBlendShapeWeight(i, betas[i] * 100); // blend shape weights are specified in percentage
    }

    public void SetExpressions()
    {
        for (int i=0; i<NUM_EXPRESSIONS; i++)
            _smr.SetBlendShapeWeight(i + NUM_BETAS, expressions[i] * 100); // blend shape weights are specified in percentage
    }

    public void SnapToGroundPlane()
    {
        if (_bakedMesh == null)
            _bakedMesh = new Mesh();

        _smr.BakeMesh(_bakedMesh);
        Vector3[] vertices =_bakedMesh.vertices;
        float yMin = vertices[0].y;
        for (int i=1; i<vertices.Length; i++)
        {
            float y = vertices[i].y;

            if (y < yMin)
                yMin = y;
        }

        Vector3 localPosition = gameObject.transform.localPosition;
        if (Mathf.Abs(yMin) < 0.000001)
            yMin = 0.0f;

        localPosition.y = -yMin;
        gameObject.transform.localPosition = localPosition;

    }

    public void GetModelInfo(out int shapes, out int expressions, out int poseCorrectives)
    {
        shapes = _numShapes;
        expressions = _numExpressions;
        poseCorrectives = _numPoseCorrectives;
    }

    // Update is called once per frame
    void Update()
    {
        // TODO auto-update corrective poseshapes if desired
    }
}

////////////////////////////////////////////////////////////////////////////////
// Custom editor code
////////////////////////////////////////////////////////////////////////////////
#if UNITY_EDITOR
[CustomEditor(typeof(SMPLX))]
public class SMPLX_Editor : Editor {

    private SMPLX _target;
    private bool _showShape = true;
    private bool _showExpression = true;
    private bool _autoSnapToGroundPlane = true;
    private string _modelInfoText;

    void Awake() 
    {
        _target = (SMPLX)target;
        _target.Awake(); // initialize member values in Editor mode

        int shapes, expressions, poseCorrectives;
        _target.GetModelInfo(out shapes, out expressions, out poseCorrectives);
        _modelInfoText = string.Format("Model: {0} shapes, {1} expressions, {2} pose correctives", shapes, expressions, poseCorrectives);
    }

    public override void OnInspectorGUI()
    {
        Undo.RecordObject(_target, _target.name); // allow GUI undo in custom editor

        using (new EditorGUILayout.VerticalScope("Box")) 
        {
            // Info
            EditorGUILayout.HelpBox(_modelInfoText, MessageType.None);

            // Shape
            using (new EditorGUILayout.VerticalScope("Box")) 
            {
                if (GUILayout.Button("Shape"))
                    _showShape = ! _showShape;
            }
            if (_showShape)
            {
                _autoSnapToGroundPlane = EditorGUILayout.Toggle("Snap Feet To Local Ground Plane", _autoSnapToGroundPlane);

                using (new EditorGUILayout.VerticalScope("Box")) 
                {
                    for (int i=0; i<SMPLX.NUM_BETAS; i++)
                    {
                        EditorGUILayout.BeginHorizontal();
                        EditorGUILayout.LabelField("Beta " + i);
                        _target.betas[i] = EditorGUILayout.Slider(_target.betas[i], -2, 2);
                        // no effect: GUILayout.FlexibleSpace();
                        EditorGUILayout.EndHorizontal();
                    }
                }
                using (new EditorGUILayout.VerticalScope("Box")) 
                {
                    EditorGUILayout.BeginHorizontal();
                    if (GUILayout.Button("Set"))
                    {
                        _target.SetBetaShapes();
                        if (_autoSnapToGroundPlane)
                            _target.SnapToGroundPlane();
                    }
                    if (GUILayout.Button("Random"))
                    {
                        for (int i=0; i<SMPLX.NUM_BETAS; i++)
                        {
                            _target.betas[i] = Random.Range(-2.0f, 2.0f);
                        }
                        _target.SetBetaShapes();
                        if (_autoSnapToGroundPlane)
                            _target.SnapToGroundPlane();
                    }
                    if (GUILayout.Button("Reset"))
                    {
                        for (int i=0; i<SMPLX.NUM_BETAS; i++)
                        {
                            _target.betas[i] = 0.0f;
                        }
                        _target.SetBetaShapes();
                        if (_autoSnapToGroundPlane)
                            _target.SnapToGroundPlane();
                    }
                    EditorGUILayout.EndHorizontal();
                }
            }

            // Expression
            using (new EditorGUILayout.VerticalScope("Box")) 
            {
                if (GUILayout.Button("Expression"))
                    _showExpression = ! _showExpression;
            }

            if (_showExpression)
            {
                using (new EditorGUILayout.VerticalScope("Box")) 
                {
                    for (int i=0; i<SMPLX.NUM_BETAS; i++)
                    {
                        EditorGUILayout.BeginHorizontal();
                        EditorGUILayout.LabelField("Exp " + i);
                        _target.expressions[i] = EditorGUILayout.Slider(_target.expressions[i], -2, 2);
                        EditorGUILayout.EndHorizontal();
                    }
                }
                using (new EditorGUILayout.VerticalScope("Box")) 
                {
                    EditorGUILayout.BeginHorizontal();
                    if (GUILayout.Button("Set"))
                    {
                        _target.SetExpressions();
                    }
                    if (GUILayout.Button("Random"))
                    {
                        for (int i=0; i<SMPLX.NUM_EXPRESSIONS; i++)
                        {
                            _target.expressions[i] = Random.Range(-2.0f, 2.0f);
                        }
                        _target.SetExpressions();
                    }
                    if (GUILayout.Button("Reset"))
                    {
                        for (int i=0; i<SMPLX.NUM_EXPRESSIONS; i++)
                        {
                            _target.expressions[i] = 0.0f;
                        }
                        _target.SetExpressions();
                    }
                    EditorGUILayout.EndHorizontal();
                }
            }
        }
    }
}
#endif // UNITY_EDITOR
