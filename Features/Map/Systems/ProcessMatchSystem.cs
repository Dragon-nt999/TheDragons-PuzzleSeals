using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using TheDragonsPuzzleSeals.Core;
using TheDragonsPuzzleSeals.Core.Data;
using TheDragonsPuzzleSeals.Features.Seals;

namespace TheDragonsPuzzleSeals.Features.Map
{
	public class ProcessMatchSystem(MapContextModel ctx, 
                                    List<HashSet<Seal>> matches)
    {
        private readonly MapContextModel _ctx = ctx;
        private List<HashSet<Seal>> _initialMatches = matches;
        public async Task Process()
        {
            while (_initialMatches.Count > 0)
            {
                HashSet<Seal> matchToDestroy = [];
                List<HashSet<Seal>> initSpecialMatchList = [];

                for (var i = _initialMatches.Count - 1; i >= 0; i--)
                {
                    var match = _initialMatches[i];
                    if (match.Count <= 3)
                    {
                        matchToDestroy.UnionWith(match);
                    } else
                    {
                        initSpecialMatchList.Add(match);
                    }
                    _initialMatches.RemoveAt(i);
                }

                // Destroy seal in match-3
                if(matchToDestroy.Count > 0)
                {
                    // Play destroy Seal
                    await MapAnimService.PlayDestroy(matchToDestroy);
                    await MapAnimService.PlayFlySealPowerVfx(matchToDestroy);
                    new DestroyCommand(_ctx, matchToDestroy).Execute();
                }
                
                // Execute Special Matches
                if(initSpecialMatchList.Count > 0)
                {
                    // Process and get data
                    SpecialSealsData specialSealsData = new ResolveSpecialMatchSystem(_ctx, initSpecialMatchList).Process();

                    // Udapte data
                    new ResolveSpecialMatchCommand(_ctx, specialSealsData.SealToMergeList).Execute();

                    // Merge and destroy seals
                    _= MapAnimService.PlayMergeSpecialSealsAndDestroy(specialSealsData.SealToMergeList);

                    // Spawn special seal
                    await MapAnimService.PlaySpawnSpecialSeals(specialSealsData.SpecialSeals); 
                }
                
                // Cascade and Fill seal
                List<Seal> sealsCascadeList = new CascadeSystem(_ctx).Process();
                if(sealsCascadeList.Count > 0)
                {
                    await MapAnimService.PlayCascade(sealsCascadeList);
                }
                
                // Reset All Seals with SealAction: Swap, Fall, Refill
                _ctx.ResetAllSeals();

                // Find Matches
                _initialMatches = new MatchSystem(_ctx).Process();
            }
        }
    }
}