using HarmonyLib;
using UnityEngine;

namespace DebugMenu {
    public class Cache {
        public Transform cameraTransform { get; private set; }
        public Climbing climbing         { get; private set; }
        public IceAxe iceAxes            { get; private set; }
        public StemFoot stemFoot         { get; private set; }
        public PlayerMove playerMove     { get; private set; }
        public Rigidbody playerRb        { get; private set; }

        /**
         * <summary>
         * Gets a field of type `FT` from a provided instance of an object of type `T`.
         * </summary>
         * <param name="instance">The instance to access the field for</param>
         * <param name="fieldName">The name of the field to access</param>
         */
        public static FT GetField<T, FT>(T instance, string fieldName) {
            return (FT) AccessTools.Field(typeof(T), fieldName).GetValue(instance);
        }

        /**
         * <summary>
         * Sets a field of type `FT` for a provided instance of an object of type `T`.
         * </summary>
         * <param name="instance">The instance to change the field for</param>
         * <param name="fieldName">The name of the field to set</param>
         * <param name="value">The value to set the field to</param>
         */
        public static void SetField<T, FT>(T instance, string fieldName, FT value) {
            AccessTools.Field(typeof(T), fieldName).SetValue(instance, value);
        }

        /**
         * <summary>
         * Finds objects in the scene and caches them.
         * </summary>
         */
        public void FindObjects() {
            climbing = GameObject.FindObjectOfType<Climbing>();
            iceAxes = GameObject.FindObjectOfType<IceAxe>();
            stemFoot = GameObject.FindObjectOfType<StemFoot>();
            if (stemFoot != null) {
                playerMove = GetField<StemFoot, PlayerMove>(stemFoot, "playerMove");
                playerRb = GetField<StemFoot, Rigidbody>(stemFoot, "playerRB");
                cameraTransform = GetField<StemFoot, Transform>(stemFoot, "playerCameraHolderTransform");
            }
        }

        /**
         * <summary>
         * Clears the cache of all objects.
         * </summary>
         */
        public void Clear() {
            cameraTransform =  null;
            climbing = null;
            iceAxes = null;
            playerMove = null;
            playerRb = null;
            stemFoot = null;
        }
    }
}
