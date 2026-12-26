using UnityEngine;

namespace Nevermind.Interactables
{
    public class GrabbableGraphics : InteractableGraphics
    {
        private static readonly int OutlineColor = Shader.PropertyToID("_SolidOutline");

        [SerializeField]
        private Color droppableColor = Color.yellow;
        [SerializeField]
        private Color overlappingColor = Color.red;
        
        private Grabbable grabbable;

        private void Awake()
        {
            grabbable = Interactable as Grabbable;
            
            if (!grabbable)
                Debug.LogError("GrabbableGraphics has no Grabbable component");
        }

        private void Update()
        {
            foreach (SpriteRenderer sR in objectSprites)
                sR.material.SetColor(OutlineColor, grabbable.IsOverlapping ? overlappingColor : droppableColor);
        }
    }
}