using System.Collections.Generic;
using TheDragonsPuzzleSeals.Features.Seals;

namespace TheDragonsPuzzleSeals.Core.Data
{
    public record SpecialSealsData
    {
        public HashSet<Seal> specialSeals { get; init; } = [];
        public HashSet<Seal> sealToMergeList { get; init; } = [];
    }
}
