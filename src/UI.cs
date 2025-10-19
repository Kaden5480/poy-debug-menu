using UnityEngine;

namespace DebugMenu {
    public class UI {
        private Cache cache;
        private Config config;

        private bool enabled;

        private const float width = 300;
        private const float height = 500;
        private const float padding = 20;

        private Vector2 scrollPosition = Vector2.zero;

        /**
         * <summary>
         * Constructs a UI.
         * </summary>
         * <param name="config">The config to use</param>
         * <param name="cache">The cache to get objects from</param>
         */
        public UI(Config config, Cache cache) {
            this.cache = cache;
            this.config = config;

            enabled = config.showByDefault.Value;
        }

        /**
         * <summary>
         * Renders crampon info.
         * </summary>
         */
        private void RenderCrampons() {
            StemFoot stemFoot = cache.stemFoot;

            if (stemFoot == null) {
                return;
            }

            int cramponsJumpUsed = stemFoot.cramponsJumpUsed;
            float upwardsForce = stemFoot.upwardsForce;
            float usableForceForJump = Cache.GetField<StemFoot, float>(
                stemFoot, "usableForceForJump"
            );
            bool using6Pt = Cache.GetField<StemFoot, bool>(
                stemFoot, "using6Pt"
            );
            bool wasAQuickGrab = Cache.GetField<StemFoot, bool>(
                stemFoot, "wasAQuickGrab"
            );

            GUILayout.Label("===== Crampons =====");
            GUILayout.Label($"cramponsJumpUsed: {cramponsJumpUsed}");
            GUILayout.Label($"upwardsForce: {upwardsForce}");
            GUILayout.Label($"usableForceForJump: {usableForceForJump}");
            GUILayout.Label($"using6Pt: {using6Pt}");
            GUILayout.Label($"wasAQuickGrab: {wasAQuickGrab}");
        }

        /**
         * <summary>
         * Renders ice axe info.
         * </summary>
         */
        private void RenderIceAxes() {
            IceAxe iceAxes = cache.iceAxes;

            if (iceAxes == null) {
                return;
            }

            bool allowHitL = Cache.GetField<IceAxe, bool>(
                iceAxes, "allowHitL"
            );
            bool allowHitR = Cache.GetField<IceAxe, bool>(
                iceAxes, "allowHitR"
            );
            float detectTimeL = Cache.GetField<IceAxe, float>(
                iceAxes, "detectTimeL"
            );
            float detectTimeR = Cache.GetField<IceAxe, float>(
                iceAxes, "detectTimeR"
            );

            GUILayout.Label("===== IceAxes =====");
            GUILayout.Label($"allowHitL: {allowHitL}");
            GUILayout.Label($"allowHitR: {allowHitR}");
            GUILayout.Label($"detectTimeL: {detectTimeL}");
            GUILayout.Label($"detectTimeR: {detectTimeR}");
            GUILayout.Label($"successfulLeft: {iceAxes.successfulLeft}");
            GUILayout.Label($"successfulRight: {iceAxes.successfulRight}");
            GUILayout.Label($"usingIceAxeL: {iceAxes.usingIceAxeL}");
            GUILayout.Label($"usingIceAxeR: {iceAxes.usingIceAxeR}");
        }

        /**
         * <summary>
         * Renders player info.
         * </summary>
         */
        private void RenderPlayer() {
            Transform cameraTransform = cache.cameraTransform;
            PlayerMove playerMove = cache.playerMove;
            Rigidbody playerRb = cache.playerRb;

            if (cameraTransform == null
                || playerMove == null
                || playerRb == null
            ) {
                return;
            }

            Vector3 cameraHolderForward = cameraTransform.forward;
            bool currentlyJumping = playerMove.currentlyJumping;
            Vector3 velocity = playerRb.velocity;

            GUILayout.Label("===== Player =====");
            GUILayout.Label($"currentlyJumping: {currentlyJumping}");
            GUILayout.Label($"cameraHolderForward: {cameraHolderForward}");
            GUILayout.Label($"-cameraHolderForward: {-cameraHolderForward}");
            GUILayout.Label("== Velocity ==");
            GUILayout.Label($"magnitude: {velocity.magnitude:F2}");
            GUILayout.Label($"x: {velocity.x:F2}");
            GUILayout.Label($"y: {velocity.y:F2}");
            GUILayout.Label($"z: {velocity.z:F2}");
        }

        /**
         * <summary>
         * Renders the UI.
         * </summary>
         */
        public void Render() {
            if (enabled == false) {
                return;
            }

            GUILayout.BeginArea(
                new Rect(10, 10, width, height),
                GUI.skin.box
            );
            scrollPosition = GUILayout.BeginScrollView(
                scrollPosition,
                GUILayout.Width(width - padding),
                GUILayout.Height(height - padding)
            );

            RenderCrampons();
            RenderPlayer();
            RenderIceAxes();

            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        /**
         * <summary>
         * Toggles the UI on/off.
         * </summary>
         */
        public void Toggle() {
            enabled = !enabled;
        }
    }
}
