using UnityEngine;
namespace ARCampusNavigation { public class Destination:MonoBehaviour { public string displayName; [TextArea] public string instruction; public Transform waypoint; public Renderer[] highlightRenderers; public void Highlight(bool on){foreach(var r in highlightRenderers)if(r)r.material.EnableKeyword("_EMISSION");} } }
