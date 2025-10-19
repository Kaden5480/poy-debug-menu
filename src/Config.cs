using BepInEx.Configuration;
using UnityEngine;

namespace DebugMenu {
    public class Config {
        public ConfigEntry<bool> showByDefault;
        public ConfigEntry<KeyCode> toggleKeybind;
    }
}
