using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace MobileUITemplate.Core
{
    /// <summary>
    /// Manages responsive behavior by detecting orientation changes
    /// and applying appropriate CSS classes to the root element.
    /// </summary>
    public class ResponsiveManager : MonoBehaviour
    {
        [Header("Stylesheets")]
        [SerializeField] private StyleSheet portraitStyleSheet;
        [SerializeField] private StyleSheet landscapeStyleSheet;
        
        private VisualElement root;
        private ScreenOrientation currentOrientation;
        private StyleSheet activeLayoutStyleSheet;
        private bool isChangingOrientation = false;
        
        private void Start()
        {
            // Get root element from UIManager
            root = UIManager.Instance.GetRoot();
            
            // Register for geometry changes
            root.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            
            // Apply initial orientation
            currentOrientation = Screen.orientation;
            ApplyOrientation(currentOrientation);
            
            Debug.Log("ResponsiveManager initialized");
        }
        
        private void Update()
        {
            // Check for orientation changes
            if (Screen.orientation != currentOrientation && !isChangingOrientation)
            {
                currentOrientation = Screen.orientation;
                StartCoroutine(HandleOrientationChange());
            }
        }
        
        private void OnGeometryChanged(GeometryChangedEvent evt)
        {
            // Only process if size actually changed
            if (evt.oldRect.width == evt.newRect.width && 
                evt.oldRect.height == evt.newRect.height)
            {
                return;
            }
            
            // Ignore zero-size events
            if (evt.newRect.width == 0 || evt.newRect.height == 0)
            {
                return;
            }
            
            // Determine orientation based on aspect ratio
            bool isPortrait = evt.newRect.height > evt.newRect.width;
            var detectedOrientation = isPortrait ? 
                ScreenOrientation.Portrait : ScreenOrientation.LandscapeLeft;
            
            if (detectedOrientation != currentOrientation && !isChangingOrientation)
            {
                currentOrientation = detectedOrientation;
                StartCoroutine(HandleOrientationChange());
            }
        }
        
        /// <summary>
        /// Handle orientation change with proper layout recalculation
        /// </summary>
        private IEnumerator HandleOrientationChange()
        {
            isChangingOrientation = true;
            
            // Wait a frame for screen dimensions to update
            yield return null;
            
            // Apply the new orientation
            ApplyOrientation(currentOrientation);
            
            // Reapply safe area (it changes with orientation)
            UIManager.Instance.ApplySafeArea();
            
            // Force layout recalculation
            root.MarkDirtyRepaint();
            
            // Wait another frame to ensure layout is recalculated
            yield return null;
            
            // Force all child elements to recalculate their layout
            ForceLayoutRecalculation(root);
            
            isChangingOrientation = false;
        }
        
        /// <summary>
        /// Recursively force layout recalculation on all elements
        /// </summary>
        private void ForceLayoutRecalculation(VisualElement element)
        {
            if (element == null) return;
            
            // Mark this element for repaint
            element.MarkDirtyRepaint();
            
            // Recursively process children
            foreach (var child in element.Children())
            {
                ForceLayoutRecalculation(child);
            }
        }
        
        /// <summary>
        /// Apply the appropriate orientation class and stylesheet
        /// </summary>
        private void ApplyOrientation(ScreenOrientation orientation)
        {
            if (root == null) return;
            
            // Remove previous orientation classes
            root.RemoveFromClassList("portrait");
            root.RemoveFromClassList("landscape");
            
            // Remove previous layout stylesheet
            if (activeLayoutStyleSheet != null)
            {
                root.styleSheets.Remove(activeLayoutStyleSheet);
            }
            
            // Apply new orientation
            bool isPortrait = orientation == ScreenOrientation.Portrait || 
                            orientation == ScreenOrientation.PortraitUpsideDown;
            
            if (isPortrait)
            {
                root.AddToClassList("portrait");
                if (portraitStyleSheet != null)
                {
                    root.styleSheets.Add(portraitStyleSheet);
                    activeLayoutStyleSheet = portraitStyleSheet;
                }
                Debug.Log("Applied portrait layout");
            }
            else
            {
                root.AddToClassList("landscape");
                if (landscapeStyleSheet != null)
                {
                    root.styleSheets.Add(landscapeStyleSheet);
                    activeLayoutStyleSheet = landscapeStyleSheet;
                }
                Debug.Log("Applied landscape layout");
            }
        }
        
        /// <summary>
        /// Get the current orientation
        /// </summary>
        public bool IsPortrait()
        {
            return currentOrientation == ScreenOrientation.Portrait || 
                   currentOrientation == ScreenOrientation.PortraitUpsideDown;
        }
        
        /// <summary>
        /// Get the current orientation
        /// </summary>
        public bool IsLandscape()
        {
            return !IsPortrait();
        }
    }
}
