using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace MobileUITemplate.Core
{
    /// <summary>
    /// Central manager for handling UI screens, navigation, and transitions.
    /// Manages a stack of screens for proper back navigation.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("UI Document")]
        [SerializeField] private UIDocument uiDocument;
        
        [Header("Screen Prefabs")]
        [SerializeField] private List<VisualTreeAsset> screenTemplates = new List<VisualTreeAsset>();
        
        // Core UI elements
        private VisualElement root;
        private VisualElement screenContainer;
        private VisualElement safeArea;
        
        // Screen management
        private Stack<VisualElement> screenStack = new Stack<VisualElement>();
        private Dictionary<string, VisualElement> screenRegistry = new Dictionary<string, VisualElement>();
        
        // Singleton instance
        private static UIManager instance;
        public static UIManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<UIManager>();
                }
                return instance;
            }
        }
        
        private void Awake()
        {
            // Ensure singleton
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            DontDestroyOnLoad(gameObject);
            
            InitializeUI();
        }
        
        private void InitializeUI()
        {
            if (uiDocument == null)
            {
                uiDocument = GetComponent<UIDocument>();
            }
            
            // Get root elements
            root = uiDocument.rootVisualElement;
            safeArea = root.Q<VisualElement>("SafeArea");
            screenContainer = root.Q<VisualElement>("ScreenContainer");
            
            // Apply safe area
            ApplySafeArea();
            
            Debug.Log("UIManager initialized successfully");
        }
        
        /// <summary>
        /// Register a screen template with a unique name
        /// </summary>
        public void RegisterScreen(string screenName, VisualTreeAsset template)
        {
            if (!screenRegistry.ContainsKey(screenName))
            {
                var templateInstance = template.Instantiate();
                screenRegistry.Add(screenName, templateInstance);

                Debug.Log($"Screen registered: {screenName}");
            }
            else
            {
                Debug.LogWarning($"Screen already registered: {screenName}");
            }
        }
        
        /// <summary>
        /// Show a screen by name, optionally clearing the stack
        /// </summary>
        public void ShowScreen(string screenName, bool clearStack = false)
        {
            if (!screenRegistry.ContainsKey(screenName))
            {
                Debug.LogError($"Screen not found: {screenName}");
                return;
            }
            
            // Clear stack if requested
            if (clearStack)
            {
                ClearScreenStack();
            }
            
            // Hide current screen
            if (screenStack.Count > 0)
            {
                var currentScreen = screenStack.Peek();
                currentScreen.style.display = DisplayStyle.None;
            }
            
            // Load and show new screen
            var template = screenRegistry[screenName];

            screenContainer.Add(template);
            screenStack.Push(template);
            
            Debug.Log($"Screen shown: {screenName}");
        }
        
        /// <summary>
        /// Go back to the previous screen
        /// </summary>
        public void GoBack()
        {
            if (screenStack.Count <= 1)
            {
                Debug.LogWarning("Cannot go back - no previous screen");
                return;
            }
            
            // Remove current screen
            var currentScreen = screenStack.Pop();
            screenContainer.Remove(currentScreen);
            
            // Show previous screen
            if (screenStack.Count > 0)
            {
                var previousScreen = screenStack.Peek();
                previousScreen.style.display = DisplayStyle.Flex;
                Debug.Log($"Returned to screen: {previousScreen.name}");
            }
        }
        
        /// <summary>
        /// Clear all screens from the stack
        /// </summary>
        public void ClearScreenStack()
        {
            while (screenStack.Count > 0)
            {
                var screen = screenStack.Pop();
                screenContainer.Remove(screen);
            }
            Debug.Log("Screen stack cleared");
        }
        
        /// <summary>
        /// Apply safe area padding for devices with notches
        /// </summary>
        public void ApplySafeArea()
        {
            if (safeArea == null) return;
            
            var safeAreaRect = Screen.safeArea;
            var screenWidth = Screen.width;
            var screenHeight = Screen.height;
            
            // Calculate padding
            var left = safeAreaRect.x + 10;
            var right = screenWidth - (safeAreaRect.x + safeAreaRect.width) - 10;
            var top = screenHeight - (safeAreaRect.y + safeAreaRect.height) - 10;
            var bottom = safeAreaRect.y + 10;
            
            // Apply padding
            safeArea.style.paddingLeft = left;
            safeArea.style.paddingRight = right;
            safeArea.style.paddingTop = top;
            safeArea.style.paddingBottom = bottom;
            
            Debug.Log($"Safe area applied - L:{left} R:{right} T:{top} B:{bottom}");
        }
        
        /// <summary>
        /// Get the root visual element
        /// </summary>
        public VisualElement GetRoot()
        {
            return root;
        }
    }
}
