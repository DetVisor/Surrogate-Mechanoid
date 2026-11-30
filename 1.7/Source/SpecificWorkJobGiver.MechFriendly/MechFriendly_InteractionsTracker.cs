using HarmonyLib;
using RimWorld;
using Verse;

namespace SpecificWorkJobGiver.MechFriendly;

[HarmonyPatch(typeof(PawnComponentsUtility), nameof(PawnComponentsUtility.AddAndRemoveDynamicComponents))]
public static class MechFriendly_InteractionsTracker
{
	public static void Postfix(Pawn pawn)
	{
		if (pawn.interactions == null && pawn.def.defName == "Mech_Surrogate")
		{
			pawn.interactions = new Pawn_InteractionsTracker(pawn);
		}
	}
}
