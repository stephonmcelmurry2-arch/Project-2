using UnityEngine;
using UnityEngine.UIElements;

namespace DefaultNamespace.UI
{
    public class BombTimerController : MonoBehaviour
    {
        private void Start()
        {
            PanelRenderer renderer = GetComponent<PanelRenderer>();
            renderer.RegisterUIReloadCallback(RenderUI);
        }
        
        
        private void RenderUI(PanelRenderer _, VisualElement root, int version)
        {
            root.Q<Label>("Timer").dataSource = GameObject.Find("Bomb").GetComponent<BombTimer>();
        }
        
    }
}