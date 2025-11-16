using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System;
using static HealthManager;

namespace mx74.Silksong
{
    [BepInPlugin("mx74.Silksong.SkillsRegainSilk", "Skills Regain Silk", "0.1.0")]
    public class SkillsRegainSilkMod : BaseUnityPlugin
    {
        new protected internal static ManualLogSource Logger { get; private set; } = null;

		public const int MAX_SILK_REGAIN_ADJUST = 0;

        protected internal void Awake()
        {
            Logger = base.Logger;
            Harmony.CreateAndPatchAll(typeof(SkillsRegainSilkMod));
			Logger.LogInfo("Plugin loaded");
		}

		[HarmonyPatch(typeof(HealthManager), "TakeDamage")]
		[HarmonyPostfix]
		protected static void SkillSilkRegain(HealthManager __instance, HitInstance hitInstance)
        {
			hitInstance.SilkGeneration = true
					// Check if valid target
					&& __instance.EnemyType != EnemyTypes.Armoured
					&& __instance.EnemyType != EnemyTypes.Shade
					&& !__instance.DoNotGiveSilk
					// Check if silk skill
					&& hitInstance.IsHeroDamage
					&& hitInstance.IsUsingNeedleDamageMult
					&& !hitInstance.IsNailDamage
					&& hitInstance.DamageDealt > 0
					// Check if silk is below max
					&& IsSilkBelowMax(hitInstance)
				? HitSilkGeneration.Full
				: HitSilkGeneration.None;

			HeroController.instance.SilkGain(hitInstance);
		}

		protected internal static bool IsSilkBelowMax(HitInstance hitInstance)
		{
			var playerData = HeroController.instance.playerData;
			int silkRegainMax = playerData.CurrentSilkRegenMax;

			int finalMaxSilkRegainAdjust = MAX_SILK_REGAIN_ADJUST;

			finalMaxSilkRegainAdjust += hitInstance.RepresentingTool?.name == "Silk Boss Needle"
				? -1
				: 0;

			silkRegainMax = silkRegainMax > 0 ? Math.Max(1, silkRegainMax + finalMaxSilkRegainAdjust) : 0;

			return playerData.silk < silkRegainMax;
		}

		protected internal static bool WouldBeOP(HitInstance hitInstance)
		{
			return hitInstance.RepresentingTool?.name == "Silk Boss Needle";
		}
	}
}
