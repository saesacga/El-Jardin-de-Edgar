// This code is part of the Fungus library (https://github.com/snozbot/fungus)
// It is released for free under the MIT open source license (https://github.com/snozbot/fungus/blob/master/LICENSE)

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Fungus
{
    /// <summary>
    /// Detects mouse clicks and touches on a Game Object, and sends an event to all Flowchart event handlers in the scene.
    /// The Game Object must have a Collider or Collider2D component attached.
    /// Use in conjunction with the ObjectClicked Flowchart event handler.
    /// </summary>
    public class Clickable2D : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [Tooltip("Is object clicking enabled")]
        public bool clickEnabled;// = true;

        [Tooltip("Mouse texture to use when hovering mouse over object")]
        [SerializeField] protected Texture2D hoverCursor;

        [Tooltip("Use the UI Event System to check for clicks. Clicks that hit an overlapping UI object will be ignored. Camera must have a PhysicsRaycaster component, or a Physics2DRaycaster for 2D colliders.")]
        [SerializeField] protected bool useEventSystem;

        public float activatedistance;
        public float doubleClickDistance;
        private bool doubleClickTime;
        public string clickablename;

        private Verb verb;
        private Inventory inventory;
        private float click = 0f;
        [SerializeField] protected Vector2 hotSpotValues;

        private void Start()
        {
            verb = FindObjectOfType<Verb>();
            inventory = FindObjectOfType<Inventory>();
        }

        private void Update()
        {
            clickEnabled = !inventory.canvasgroup.interactable;
        }
        
        protected virtual void ChangeCursor(Texture2D cursorTexture, Vector2 hotSpot)
        {
            if (!clickEnabled)
            {
                return;
            }

            Cursor.SetCursor(cursorTexture, hotSpot, CursorMode.ForceSoftware);
        }

        protected virtual void DoPointerClick(PointerEventData eventData)
        {
            if (!clickEnabled)
            {
                return;
            }

            click = click + 1f;
            StartCoroutine(TimeDoubleClick());
            if (click >= 2f)
            {
                activatedistance = doubleClickDistance;
                click = 0f;
            }

            var eventDispatcher = FungusManager.Instance.EventDispatcher;

            eventDispatcher.Raise(new ObjectClicked.ObjectClickedEvent(this));
        }

        IEnumerator TimeDoubleClick()
        {
            yield return new WaitForSecondsRealtime(0.5f);
            click = 0f;
        }
        protected virtual void DoPointerEnter()
        {
            ChangeCursor(hoverCursor,hotSpotValues);
            verb.UpdateVerbTextBox(clickablename);
        }

        protected virtual void DoPointerExit()
        {
            // Always reset the mouse cursor to be on the safe side
            SetMouseCursor.ResetMouseCursor();
            verb.UpdateVerbTextBox(null);
        }

        #region Legacy OnMouseX methods

        protected virtual void OnMouseDown()
        {
            if (!useEventSystem)
            {
                DoPointerClick(null);
            }
        }

        protected virtual void OnMouseEnter()
        {
            if (!useEventSystem)
            {
                DoPointerEnter();
            }
        }

        protected virtual void OnMouseExit()
        {
            if (!useEventSystem)
            {
                DoPointerExit();
            }
        }

        #endregion

        #region Public members

        /// <summary>
        /// Is object clicking enabled.
        /// </summary>
        public bool ClickEnabled { set { clickEnabled = value; } }

        #endregion

        #region IPointerClickHandler implementation

        public void OnPointerClick(PointerEventData eventData)
        {
            if (useEventSystem)
            {
                DoPointerClick(null);
            }
        }

        #endregion

        #region IPointerEnterHandler implementation

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (useEventSystem)
            {
                DoPointerEnter();
            }
        }

        #endregion

        #region IPointerExitHandler implementation

        public void OnPointerExit(PointerEventData eventData)
        {
            if (useEventSystem)
            {
                DoPointerExit();
            }
        }

        #endregion
    }
}
