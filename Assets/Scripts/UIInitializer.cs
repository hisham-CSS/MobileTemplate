using UnityEngine;
using UnityEngine.UIElements;
using MobileUITemplate.Core;

namespace MobileUITemplate
{
    /// <summary>
    /// Example script showing how to initialize the UI system and register screens.
    /// Attach this to a GameObject in your scene.
    /// </summary>
    public class UIInitializer : MonoBehaviour
    {
        [Header("Screen Templates")]
        [SerializeField] private VisualTreeAsset mainMenuTemplate;
        [SerializeField] private VisualTreeAsset settingsTemplate;
        
        private void Start()
        {
            InitializeUI();
        }
        
        private void InitializeUI()
        {
            // Wait for UIManager to be ready
            if (UIManager.Instance == null)
            {
                Debug.LogError("UIManager not found! Make sure it's attached to the UI GameObject.");
                return;
            }
            
            // Register all screens
            RegisterScreens();
            
            // Set up button callbacks
            SetupMainMenuCallbacks();
            
            // Show the initial screen
            UIManager.Instance.ShowScreen("MainMenu", clearStack: true);
            
            Debug.Log("UI initialized successfully");
        }
        
        private void RegisterScreens()
        {
            if (mainMenuTemplate != null)
            {
                UIManager.Instance.RegisterScreen("MainMenu", mainMenuTemplate);
            }
            else
            {
                Debug.LogWarning("Main Menu template not assigned!");
            }
            
            if (settingsTemplate != null)
            {
                UIManager.Instance.RegisterScreen("Settings", settingsTemplate);
            }
            else
            {
                Debug.LogWarning("Settings template not assigned!");
            }
        }
        
        private void SetupMainMenuCallbacks()
        {
            // Get the root element
            var root = UIManager.Instance.GetRoot();
            
            // We'll set up callbacks after screens are loaded
            // This is a simple approach - in production you'd use screen controllers
            StartCoroutine(SetupCallbacksAfterDelay());
        }
        
        private System.Collections.IEnumerator SetupCallbacksAfterDelay()
        {
            // Wait one frame for screen to be instantiated
            yield return null;
            
            var root = UIManager.Instance.GetRoot();
            
            // Main Menu buttons
            var playButton = root.Q<Button>("PlayButton");
            if (playButton != null)
            {
                playButton.clicked += () => {
                    Debug.Log("Play button clicked!");
                    // Add your play logic here
                };
            }
            
            var settingsButton = root.Q<Button>("SettingsButton");
            if (settingsButton != null)
            {
                settingsButton.clicked += () => {
                    Debug.Log("Opening settings...");
                    UIManager.Instance.ShowScreen("Settings");
                };
            }
            
            var shopButton = root.Q<Button>("ShopButton");
            if (shopButton != null)
            {
                shopButton.clicked += () => {
                    Debug.Log("Shop button clicked!");
                    // Add your shop logic here
                };
            }
            
            var quitButton = root.Q<Button>("QuitButton");
            if (quitButton != null)
            {
                quitButton.clicked += () => {
                    Debug.Log("Quit button clicked!");
                    #if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
                    #else
                    Application.Quit();
                    #endif
                };
            }
            
            // Settings screen buttons
            SetupSettingsCallbacks(root);
        }

        private void SetupSettingsCallbacks(VisualElement root)
        {
            var backButton = root.Q<Button>("BackButton");
            if (backButton != null)
            {
                backButton.clicked += () => {
                    Debug.Log("Going back...");
                    UIManager.Instance.GoBack();
                };
            }
            
            var darkModeToggle = root.Q<Toggle>("DarkModeToggle");
            if (darkModeToggle != null)
            {
                darkModeToggle.RegisterValueChangedCallback(evt => {
                    Debug.Log($"Dark mode: {evt.newValue}");
                    if (evt.newValue)
                    {
                        ThemeManager.Instance.SetTheme(ThemeManager.Theme.Dark);
                    }
                    else
                    {
                        ThemeManager.Instance.SetTheme(ThemeManager.Theme.Default);
                    }
                });
            }
            
            var saveButton = root.Q<Button>("SaveButton");
            if (saveButton != null)
            {
                saveButton.clicked += () => {
                    Debug.Log("Settings saved!");
                    // Add your save logic here
                    UIManager.Instance.GoBack();
                };
            }
            
            var resetButton = root.Q<Button>("ResetButton");
            if (resetButton != null)
            {
                resetButton.clicked += () => {
                    Debug.Log("Settings reset to defaults");
                    // Add your reset logic here
                };
            }
        }
    }
}
