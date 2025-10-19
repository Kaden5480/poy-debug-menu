using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

using HarmonyLib;

namespace DebugMenu.Patches {
    [HarmonyPatch(typeof(StemFoot), "AddForceToPlayer", MethodType.Enumerator)]
    public static class PatchCrampons {
        public static void Postfix() {
            Cache cache = Plugin.cache;

            Climbing climbing = Plugin.cache.climbing;
            PlayerMove playerMove = Plugin.cache.playerMove;
            StemFoot stemFoot = Plugin.cache.stemFoot;

            if (climbing == null
                || playerMove == null
                || stemFoot == null
            ) {
                return;
            }

            if (playerMove.currentlyJumping
                && stemFoot.cramponsJumpUsed == 1
                && climbing.grabbingLeft == false
                && climbing.grabbingRight == false
            ) {
                Console.WriteLine("Added the extra force");
            }
            else {
                Console.WriteLine("Didn't add the extra force");
            }
        }
    }
}
