using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using static CharacterAfflictions;

namespace MagicBingBong
{
    [BepInPlugin("PEAK.MagicBingBong.Kiyotaka", "MagicBingBong", "0.1.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static string Id => "PEAK.MagicBingBong.Kiyotaka";
        public static string Name => "MagicBingBong";
        public static string Version => "0.1.0";

        private Harmony _harmony = null;
        internal static ManualLogSource Log { get; private set; }
        private void Awake()
        {
            Plugin.Log = base.Logger;
            this._harmony = new Harmony(Plugin.Id);
            this._harmony.PatchAll();
            Plugin.Log.LogInfo("Magic BingBong is loaded!");
        }
    }

    [HarmonyPatch(typeof(Action_AskBingBong), "RunAction")]
    public static class MagicBingBong
    {
        private static bool Prefix(Action_AskBingBong __instance)
        {
            Item item = Traverse.Create(__instance).Field("item").GetValue<Item>();
            if (item == null)
            {
                Plugin.Log.LogError("Failed to get item");
                return true;
            }
            item.holderCharacter.AddExtraStamina(0.05f);
            item.holderCharacter.refs.afflictions.SubtractStatus(CharacterAfflictions.STATUSTYPE.Injury, Mathf.Abs(0.05f));
            return true;
        }
    }
}