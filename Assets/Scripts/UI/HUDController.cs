using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace DefaultNamespace.UI
{
    public class HUDController: MonoBehaviour
    {
        private GameManager gameManager;
        
        private PlayerController playerController;

        public void OnEnable()
        {
            playerController = GameObject.Find("Player").GetComponent<PlayerController>();
            
            PanelRenderer renderer = GetComponent<PanelRenderer>();
            renderer.RegisterUIReloadCallback(RenderUI);
        }

        private void RenderUI(PanelRenderer _, VisualElement root, int version)
        {
            root.Q<ProgressBar>("HealthBar").dataSource = playerController;
        }
    }
}