using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SMPLXBenchmark : MonoBehaviour
{
    public GameObject target;
    public Text statusText;

    private SkinnedMeshRenderer _smr;
    private bool _animate = false;
    private int _numShapes = 0;

    // Start is called before the first frame update
    void Start()
    {
        _smr = target.GetComponentInChildren<SkinnedMeshRenderer>();
        if (statusText != null)
            statusText.text = "Active Blendshapes: 0";

    }

    void ResetBlendshapes()
    {
        int blendShapeCount = _smr.sharedMesh.blendShapeCount;
        for (int i=0; i<blendShapeCount; i++)
            _smr.SetBlendShapeWeight(i, 0.0f);
    }

    int GetActiveBlendshapes()
    {
        int activeBlendshapes = 0;
        int blendShapeCount = _smr.sharedMesh.blendShapeCount;
        for (int i=0; i<blendShapeCount; i++)
        {
            if (_smr.GetBlendShapeWeight(i) != 0.0f)
                activeBlendshapes++;
        }

        return activeBlendshapes;
        
    }

    // Update is called once per frame
    void Update()
    {
        if (_animate)
        {
            for (int i=0; i<_numShapes; i++)
            {
                float value = Mathf.Sin(2*Mathf.PI * Time.time)*50 + 100.0f;
                _smr.SetBlendShapeWeight(i, value);
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape))
            Application.Quit();

        if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            _animate = false;
            ResetBlendshapes();

            if (statusText != null)
                statusText.text = string.Format("Active Blendshapes: {0}", GetActiveBlendshapes());
        }
        else if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ResetBlendshapes();
            _numShapes = 10;
            for (int i=0; i<_numShapes; i++)
                _smr.SetBlendShapeWeight(i, 200.0f);

            if (statusText != null)
                statusText.text = string.Format("Active Blendshapes: {0}", GetActiveBlendshapes());
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            ResetBlendshapes();
            _numShapes = 20;
            for (int i=0; i<_numShapes; i++)
                _smr.SetBlendShapeWeight(i, 200.0f);

            if (statusText != null)
                statusText.text = string.Format("Active Blendshapes: {0}", GetActiveBlendshapes());
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            ResetBlendshapes();
            _numShapes = 506;
            for (int i=0; i<_numShapes; i++)
                _smr.SetBlendShapeWeight(i, 200.0f);

            if (statusText != null)
                statusText.text = string.Format("Active Blendshapes: {0}", GetActiveBlendshapes());
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            _animate = !_animate;
        }

        
    }
}
