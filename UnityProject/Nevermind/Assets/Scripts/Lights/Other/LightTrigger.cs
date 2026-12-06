using UnityEngine;
using UnityEngine.Events;

namespace Nevermind.Lights
{
    [SelectionBase]
    [RequireComponent(typeof(Collider2D))]
    public class LightTrigger : MonoBehaviour, 
        ISolidLightTrigger, IToxicLightTrigger, IDefaultLightTrigger
    {
        [SerializeField, Tooltip("Trigger sprite")]
        private SpriteRenderer triggerSprite;
        
        [SerializeField]
        private UnityEvent OnHit;
        [SerializeField]
        private UnityEvent OnUnhit;
        
        private bool _hit = false;
        private bool _lastHit = false;
        
        private void FixedUpdate()
        {
            triggerSprite.color = _hit ? Color.green : Color.red;
            
            if (!_lastHit && _hit)
                OnHit?.Invoke();
            else if (_lastHit && !_hit)
                OnUnhit?.Invoke();
            
            _lastHit = _hit;
            _hit = false;
        }

        public void OnSolidLightBeamHit()
        {
            _hit = true;
        }

        public void OnToxicLightBeamHit()
        {
            _hit = true;
        }

        public void OnDefaultLightBeamHit()
        {
            _hit = true;
        }
    }
}