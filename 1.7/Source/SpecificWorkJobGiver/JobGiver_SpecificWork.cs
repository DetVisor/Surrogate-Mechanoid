using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace SpecificWorkJobGiver;

public class JobGiver_SpecificWork : ThinkNode_JobGiver
{
	private float overridePriority = -1f;

	private WorkGiverDef workGiverDef = null;

	private bool factionOnly = true;

	private bool ignoreOtherReservations = false;

	private Dictionary<string, int> minNextJobTicks = new Dictionary<string, int>();

	public override ThinkNode DeepCopy(bool resolve = true)
	{
		JobGiver_SpecificWork jobGiver_SpecificWork = (JobGiver_SpecificWork)base.DeepCopy(resolve);
		jobGiver_SpecificWork.overridePriority = overridePriority;
		jobGiver_SpecificWork.workGiverDef = workGiverDef;
		jobGiver_SpecificWork.factionOnly = factionOnly;
		jobGiver_SpecificWork.ignoreOtherReservations = ignoreOtherReservations;
		return jobGiver_SpecificWork;
	}

	protected override Job TryGiveJob(Pawn pawn)
	{
		int ticksGame = Find.TickManager.TicksGame;
		minNextJobTicks.TryGetValue(pawn.ThingID, out var value);
		WorkGiver worker = workGiverDef.Worker;
		if (worker.ShouldSkip(pawn) || worker.MissingRequiredCapacity(pawn) != null || pawn.CurJobDef == JobDefOf.MechCharge || value > ticksGame)
		{
			return null;
		}
		Job job;
		if (worker is WorkGiver_Scanner workGiver_Scanner)
		{
			Thing thing = GenClosest.ClosestThingReachable(pawn.PositionHeld, pawn.MapHeld, workGiver_Scanner.PotentialWorkThingRequest, workGiver_Scanner.PathEndMode, TraverseParms.For(pawn), 9999f, Validator) ?? workGiver_Scanner.PotentialWorkThingsGlobal(pawn)?.Where(Validator).FirstOrFallback();
			if (thing == null)
			{
				return null;
			}
			job = workGiver_Scanner.JobOnThing(pawn, thing);
		}
		else
		{
			job = worker.NonScanJob(pawn);
		}
		if (job != null)
		{
			minNextJobTicks[pawn.ThingID] = ticksGame + ((value == ticksGame) ? 100 : 0);
		}
		return job;

		bool Validator(Thing x)
		{
			if (factionOnly && x.Faction != pawn.Faction)
			{
				return false;
			}
			if (x.IsForbidden(pawn))
			{
				return false;
			}
			CompPowerTrader compPowerTrader = x.TryGetComp<CompPowerTrader>();
			if (compPowerTrader != null && !compPowerTrader.PowerOn)
			{
				return false;
			}
			return pawn.CanReserve(x, 1, -1, null, ignoreOtherReservations) && ((WorkGiver_Scanner)worker).HasJobOnThing(pawn, x);
		}
	}

	public override float GetPriority(Pawn pawn)
	{
		return (overridePriority < 0f) ? 9f : overridePriority;
	}
}
