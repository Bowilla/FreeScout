using HarmonyLib;
using MelonLoader;
using UnityEngine;

namespace FreeScout
{
    public class FreeScoutMod : MelonMod
    {

    }

    [HarmonyPatch(typeof(PlayerController), "Flying")]
    public class Patch
    {
        static bool Prefix(PlayerController __instance)
        {
            Vector3 forward = __instance.cam.transform.forward;
            forward.Scale(new Vector3(1f, 0f, 1f));
            forward.Normalize();
            
            Vector3 movementVector = Vector3.zero + forward * PlayerInput.SmoothInputVector.z + __instance.cam.transform.right * PlayerInput.SmoothInputVector.x;
            Vector3 velocity = __instance.ct.velocity;
            velocity.x = movementVector.x * 20f;
            velocity.z = movementVector.z * 20f;
            if (__instance.spaceHeld)
            {
                velocity.y = 20f;
            }
            else if (__instance.isSneaking)
            {
                velocity.y = -20f;
            }
            else
            {
                velocity.y = 0f;
            }
            __instance.ct.velocity = velocity;

            return false;
        }
    }
}
