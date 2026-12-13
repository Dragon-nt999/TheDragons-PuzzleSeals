using Godot;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using TheDragonsPuzzleSeals.Features.Seals;

namespace TheDragonsPuzzleSeals.Features.Map
{
    public class MatchSystem(MapContextModel ctx)
    {
        private readonly MapContextModel _ctx = ctx;
        private readonly IReadOnlyList<SealType> AllowSealType=
        [
            SealType.blue,
            SealType.red,
            SealType.green,
            SealType.yellow
        ];

        /// <summary>
        /// Find and group match by number of seals
        /// </summary>
        /// <returns></returns>
        public List<HashSet<Seal>> Process()
        {
            if (_ctx.SealViews == null || _ctx.SealViews.Count == 0) return null;
            List<HashSet<Seal>> finalMatches = [];
            List<HashSet<Seal>> rawMatches = FindAllMatch();

            if(rawMatches.Count == 0) return finalMatches;

            // Group match by type (match 4 or L, T)
            foreach(var group in rawMatches)
            {
                var mergeGroup = new HashSet<Seal>(group);
                for(int i = finalMatches.Count - 1; i >= 0; i--)
                {
                    if(mergeGroup.Overlaps(finalMatches[i]))
                    {
                        mergeGroup.UnionWith(finalMatches[i]);
                        finalMatches.RemoveAt(i);
                    }
                }

                finalMatches.Add(mergeGroup);
            }
            
            return finalMatches;
        }

        /// <summary>
        /// Find all matches on Map with with and height
        /// </summary>
        /// <returns></returns>
        private List<HashSet<Seal>> FindAllMatch()
        {
            List<HashSet<Seal>> results = [];
            HashSet<Seal> temps = [];

            //  Find by Horizonal
            for(int y = 0; y < _ctx.Height; y++)
            {
                
                for(int x = 0; x < _ctx.Width - 2; x++)
                {
                    Seal s1 = _ctx.SealViews[new Vector2I(x, y)];
                    Seal s2 = _ctx.SealViews[new Vector2I(x + 1, y)];
                    Seal s3 = _ctx.SealViews[new Vector2I(x + 2, y)];

                    if(s1 == null || s2 == null || s3 == null) continue;

                    if(IsSametype(s1.Model, s2.Model) && IsSametype(s2.Model, s3.Model))
                    {
                        temps.Add(s1);
                        temps.Add(s2);
                        temps.Add(s3);
                    }

                    if(temps.Count > 2)
                    {
                        results.Add(temps);
                        temps = [];
                    }
                }
            }

            //  Find by Vertical
            for(int x = 0; x < _ctx.Width; x++)
            {
                for(int y = 0; y < _ctx.Height - 2; y++)
                {
                    Seal s1 = _ctx.SealViews[new Vector2I(x, y)];
                    Seal s2 = _ctx.SealViews[new Vector2I(x, y + 1)];
                    Seal s3 = _ctx.SealViews[new Vector2I(x, y + 2)];

                    if(s1 == null || s2 == null || s3 == null) continue;

                    if(IsSametype(s1.Model, s2.Model) && IsSametype(s2.Model, s3.Model))
                    {
                        temps.Add(s1);
                        temps.Add(s2);
                        temps.Add(s3);
                    }

                    if(temps.Count > 2)
                    {
                        results.Add(temps);
                        temps = [];
                    }
                }
            }

            return results;
        }

        /// <summary>
        /// Helper detect two seal is same type
        /// </summary>
        /// <param name="s1"></param>
        /// <param name="s2"></param>
        /// <returns></returns>
        private bool IsSametype(SealModel s1, SealModel s2)
        {
            if(!AllowSealType.Contains(s1.Type) || !AllowSealType.Contains(s2.Type)) return false;
            return s1.Type == s2.Type;
        }
    }
}

