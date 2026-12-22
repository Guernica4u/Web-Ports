using UnityEngine;
using UnityEngine.EventSystems;

namespace WebPort
{
    // TEMPORARY diagnostics for the UI input path: logs EventSystem/module/mouse state once a second.
    public class WebInputProbe : MonoBehaviour
    {
        float next;
        int frames;

        void Start()
        {
            foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                Debug.Log("[Probe] Canvas '" + c.name + "' renderMode=" + c.renderMode + " raycaster=" + (c.GetComponent<BaseRaycaster>() != null));
        }

        void Update()
        {
            frames++;
            if (Time.unscaledTime < next) return;
            next = Time.unscaledTime + 1f;
            var es = EventSystem.current;
            string mods = "";
            if (es != null) foreach (var m in es.GetComponents<BaseInputModule>()) mods += m.GetType().Name + "(en=" + m.enabled + ") ";
            Debug.Log("[Probe] f=" + frames + " es=" + (es == null ? "null" : es.name + " active=" + es.isActiveAndEnabled)
                + " cur=" + (es != null && es.currentInputModule != null ? es.currentInputModule.GetType().Name : "null")
                + " mods=[" + mods + "] mousePresent=" + Input.mousePresent + " mouse=" + Input.mousePosition
                + " btn0=" + Input.GetMouseButton(0) + " down0=" + Input.GetMouseButtonDown(0));
        }
    }
}
