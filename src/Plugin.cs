using BepInEx;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

using Cfg = DebugMenu.Config;

namespace DebugMenu {
    [BepInPlugin("com.github.Kaden5480.poy-debug-menu", "Debug Menu", PluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin {
        public static Cache cache { get; private set; }

        private Cfg config;
        private UI ui;

        /**
         * <summary>
         * Executes when the plugin is being loaded.
         * </summary>
         */
        private void Awake() {
            config = new Cfg();
            config.showByDefault = Config.Bind(
                "General", "showByDefault", false,
                "Whether to show the UI by default"
            );
            config.toggleKeybind = Config.Bind(
                "General", "toggleKeybind", KeyCode.PageDown,
                "The key to toggle the UI"
            );

            cache = new Cache();
            ui = new UI(config, cache);

            SceneManager.sceneLoaded += OnSceneLoaded;
            SceneManager.sceneUnloaded += OnSceneUnloaded;

            Harmony.CreateAndPatchAll(typeof(Patches.PatchCrampons));
        }

        /**
         * <summary>
         * Executes when the plugin is being destroyed.
         * </summary>
         */
        private void OnDestroy() {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneUnloaded -= OnSceneUnloaded;
        }

        /**
         * <summary>
         * Executes when a scene was loaded.
         * </summary>
         * <param name="scene">The scene which loaded</param>
         * <param name="mode">The mode the scene was loaded with</param>
         */
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
            cache.FindObjects();
        }

        /**
         * <summary>
         * Executes when a scene was unloaded.
         * </summary>
         * <param name="scene">The scene which unloaded</param>
         */
        private void OnSceneUnloaded(Scene scene) {
            cache.Clear();
        }

        /**
         * <summary>
         * Executes each frame.
         * </summary>
         */
        private void Update() {
            if (Input.GetKeyDown(config.toggleKeybind.Value) == true) {
                ui.Toggle();
            }
        }

        /**
         * <summary>
         * Executes to render a UI.
         * </summary>
         */
        private void OnGUI() {
            ui.Render();
        }
    }
}
