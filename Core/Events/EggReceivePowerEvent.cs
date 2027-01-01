using TheDragonsPuzzleSeals.Features.Seals;

namespace TheDragonsPuzzleSeals.Core.Events
{
	public sealed record EggReceivePowerEvent(
		SealType SealType
	);
}

