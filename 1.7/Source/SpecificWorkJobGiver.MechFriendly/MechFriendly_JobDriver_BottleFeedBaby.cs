using System;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace SpecificWorkJobGiver.MechFriendly;

[HarmonyPatch(typeof(JobDriver_BottleFeedBaby), "FeedBabyFoodFromInventory")]
public static class MechFriendly_JobDriver_BottleFeedBaby
{
	private static readonly AccessTools.FieldRef<JobDriver_FeedBaby, float> initialFoodPercentage = AccessTools.FieldRefAccess<JobDriver_FeedBaby, float>("initialFoodPercentage");

	public static void Postfix(JobDriver_BottleFeedBaby __instance, Toil __result)
	{
		if (__instance.pawn.needs?.mood != null || __result?.finishActions == null)
		{
			return;
		}
		int index = __result.finishActions.FindIndex(action => action.Method.DeclaringType == typeof(JobDriver_BottleFeedBaby));
		if (index < 0)
		{
			return;
		}
		__result.finishActions[index] = () => FinishFeeding(__instance);
	}

	private static void FinishFeeding(JobDriver_BottleFeedBaby driver)
	{
		Pawn baby = driver.job.GetTarget(TargetIndex.A).Pawn;
		if (baby?.needs?.food == null)
		{
			return;
		}
		if (baby.needs.food.CurLevelPercentage - initialFoodPercentage(driver) > 0.6f)
		{
			baby.needs.mood?.thoughts.memories.TryGainMemory(ThoughtDefOf.FedMe, driver.pawn);
		}
		if (baby.CurJobDef == JobDefOf.BabySuckle)
		{
			baby.jobs.EndCurrentJob(JobCondition.Succeeded);
		}
	}
}
