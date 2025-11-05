using UnityEngine;
using UnityEngine.UIElements;

namespace MobileUITemplate.Core
{
    /// <summary>
    /// Manages theme switching (light/dark mode) by swapping stylesheets
    /// </summary>
    public class ThemeManager : MonoBehaviour
    {
        public enum Theme
        {
            Default,
            Dark
        }
        
        [Header("Theme Stylesheets")]
        [SerializeField] private StyleSheet defaultTheme;
        [SerializeField] private StyleSheet darkTheme;
        
        private VisualElement root;
        private Theme currentTheme = Theme.Default;
        private StyleSheet activeThemeStyleSheet;
        
        // Singleton instance
        private static ThemeManager instance;
        public static ThemeManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindObjectOfType<ThemeManager>();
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
        }
        
        private void Start()
        {
            // Get root element from UIManager
            root = UIManager.Instance.GetRoot();
            
            // Apply default theme
            ApplyTheme(currentTheme);
            
            Debug.Log("ThemeManager initialized");
        }
        
        /// <summary>
        /// Switch to a specific theme
        /// </summary>
        public void SetTheme(Theme theme)
        {
            if (currentTheme == theme) return;
            
            currentTheme = theme;
            ApplyTheme(theme);
        }
        
        /// <summary>
        /// Toggle between light and dark themes
        /// </summary>
        public void ToggleTheme()
        {
            var newTheme = currentTheme == Theme.Default ? Theme.Dark : Theme.Default;
            SetTheme(newTheme);
        }
        
        /// <summary>
        /// Apply the specified theme
        /// </summary>
        private void ApplyTheme(Theme theme)
        {
            if (root == null) return;
            
            // Remove previous theme class and stylesheet
            root.RemoveFromClassList("theme-default");
            root.RemoveFromClassList("theme-dark");
            
            if (activeThemeStyleSheet != null)
            {
                root.styleSheets.Remove(activeThemeStyleSheet);
            }
            
            // Apply new theme
            switch (theme)
            {
                case Theme.Default:
                    root.AddToClassList("theme-default");
                    if (defaultTheme != null)
                    {
                        root.styleSheets.Add(defaultTheme);
                        activeThemeStyleSheet = defaultTheme;
                    }
                    Debug.Log("Applied default theme");
                    break;
                    
                case Theme.Dark:
                    root.AddToClassList("theme-dark");
                    if (darkTheme != null)
                    {
                        root.styleSheets.Add(darkTheme);
                        activeThemeStyleSheet = darkTheme;
                    }
                    Debug.Log("Applied dark theme");
                    break;
            }
        }
        
        /// <summary>
        /// Get the current theme
        /// </summary>
        public Theme GetCurrentTheme()
        {
            return currentTheme;
        }
        
        /// <summary>
        /// Check if dark mode is active
        /// </summary>
        public bool IsDarkMode()
        {
            return currentTheme == Theme.Dark;
        }
    }
}
