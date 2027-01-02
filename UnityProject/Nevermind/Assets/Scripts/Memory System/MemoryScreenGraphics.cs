using System.Collections.Generic;
using UnityEngine;

namespace Nevermind.MemorySystem
{
    public class MemoryScreenGraphics : MonoBehaviour
    {
        [SerializeField]
        private int pointsPerUnit = 20;
        [SerializeField]
        private AnimationCurve waveCurve;
                
        [Header("Base Wave Params")]
        [SerializeField]
        private float waveAmp = 0.5f;
        [SerializeField]
        private float waveFrequency = 2f;
        [SerializeField]
        private float waveDensity = 1f;
        
        [Header("Scrunched Wave Params")]
        [SerializeField]
        private float scrunchAmp = 0.5f;
        [SerializeField]
        private float scrunchFrequency = 2f;
        [SerializeField]
        private float scrunchDensity = 1f;
        [SerializeField]
        private float scrunchDuration = 1f;
        
        [Space]
        [SerializeField]
        private LineRenderer line;

        [SerializeField, HideInInspector]
        private Vector3 startPoint;
        [SerializeField, HideInInspector]
        private Vector3 endPoint;
        
        private float timer;
        private bool doScrunch;
        private struct PointData
        {
            public Vector3 Point;
            public Vector3 LineNormal;
            public float AmpMult;
            public float Along;
        }
        private List<PointData> points = new();
        
        private void Awake()
        {
            Debug.Log(startPoint);
            Debug.Log(endPoint);
            
            List<Vector3> pts = new();
            
            pts.Add(startPoint);
            points.Add(new PointData {Point = startPoint});
            
            Vector3 delta = (endPoint - startPoint);
            int pointNum = Mathf.CeilToInt(delta.magnitude * pointsPerUnit);
            delta /= pointNum;
            Vector3 normal = Vector3.Cross(delta.normalized, Vector3.forward);
            for (int j = 1; j < pointNum; j++)
            {
                Vector3 p = startPoint + delta * j;
                pts.Add(p);
                float along = (float)j / pointNum;
                points.Add(new PointData
                { Point = p, AmpMult = waveCurve.Evaluate(along), LineNormal = normal, Along = along });
            }
            
            pts.Add(endPoint);
            points.Add(new PointData {Point = endPoint});
            
            line.positionCount = pts.Count;
            line.SetPositions(pts.ToArray());
        }

        private void LateUpdate()
        {
            float amp = timer > 0 || doScrunch ? scrunchAmp : waveAmp;
            float density = timer > 0 || doScrunch ? scrunchDensity : waveDensity;
            float freq = timer > 0 || doScrunch ? scrunchFrequency : waveFrequency;
            
            timer -= Time.deltaTime;
            for (int i = 0; i < line.positionCount - 1; i++)
            {
                PointData p = points[i];
                line.SetPosition(i, p.Point + p.LineNormal * (p.AmpMult * amp * Mathf.Sin(
                    (p.Along * density + Time.time) * freq)));
            }
        }

        public void ScrunchOn()
        {
            doScrunch = true;
        }

        public void ScrunchOff()
        {
            timer = scrunchDuration;
            doScrunch = false;
        }
    }
}