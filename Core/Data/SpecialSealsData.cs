using System.Collections.Generic;
using TheDragonsPuzzleSeals.Features.Seals;

namespace TheDragonsPuzzleSeals.Core.Data
{
    public record SpecialSealsData
    {
        public HashSet<Seal> SpecialSeals { get; init; } = [];
        public HashSet<Seal> SealToMergeList { get; init; } = [];
    }
}
