using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using TheDragonsPuzzleSeals.Core.Data;
using TheDragonsPuzzleSeals.Core.Events;
using TheDragonsPuzzleSeals.Core.Managers;
using TheDragonsPuzzleSeals.Core.Utils;
using TheDragonsPuzzleSeals.Features.Seals;

namespace TheDragonsPuzzleSeals.Features.Map
{
    public class ResolveSpecialMatchSystem(MapContextModel ctx, List<HashSet<Seal>> specialMatches)
    {
        private readonly MapContextModel _ctx                 = ctx;
        private readonly List<HashSet<Seal>> _specialMatches  = specialMatches;

        public SpecialSealsData Process()
        {
            SpecialSealsData data = new();

            foreach(HashSet<Seal> sealMatches in _specialMatches)
            {
                Seal specialSeal = EvaluateSpecialSeal(sealMatches);
                if(GDObject.Check(specialSeal))
                {
                    data.specialSeals.Add(specialSeal);
                    data.sealToMergeList.UnionWith(CollectMergeSeals(sealMatches, specialSeal));
                }
            }

            return data;
        }

        private Seal EvaluateSpecialSeal(HashSet<Seal> sealMatches)
        {
            SealType typeSpecialSeal = SealType.match_4_H;

            if(sealMatches.Count <= 4)
            {
                if(IsMatchFourHorizantal(sealMatches))
                {
                    typeSpecialSeal = SealType.match_4_H;
                } else
                {
                    typeSpecialSeal = SealType.match_4_V;
                }
            } else
            {
                if(HasFiveSeals(sealMatches))
                {
                    typeSpecialSeal = SealType.match_5;
                } else
                {
                    typeSpecialSeal = SealType.match_TL;
                }
            }

            Seal specialSeal = InitializeSpecialSeal(sealMatches, typeSpecialSeal);

            return GDObject.Check(specialSeal) ? specialSeal : null;
        }

        private static bool IsMatchFourHorizantal(HashSet<Seal> sealMatches)
        {
            var sealList = sealMatches.ToList();
            for(int i = 0; i < sealList.Count - 2; i++)
            {
                Seal s1 = sealList[i];
                Seal s2 = sealList[i + 1];

                if(!GDObject.Check(s1, s2)) return false;
                
                if(s1.Model.Y != s2.Model.Y) return false;
            }

            return true;
        }

        private bool HasFiveSeals(HashSet<Seal> sealMatches)
        {
            var intersect = AnalyzeIntersect(sealMatches);
            if(intersect.HasValue)
            {
                var (sealsMatchByX, sealsMatchByY) = intersect.Value;
                return sealsMatchByX.Count >= 5 || sealsMatchByY.Count >= 5;
            }
            
            return false;
        }

        private (HashSet<Seal> MatchX, HashSet<Seal> MatchY)? AnalyzeIntersect(HashSet<Seal> sealMatches)
        {
            Seal maxSealByX = sealMatches.MaxBy(s => s.Model.X);
            Seal maxSealByY = sealMatches.MaxBy(s => s.Model.Y);

            Seal minSealByX = sealMatches.MinBy(s => s.Model.X);
            Seal minSealByY = sealMatches.MinBy(s => s.Model.Y);

            int minX = minSealByX.Model.X;
            int minY = minSealByY.Model.Y;
            int maxX = maxSealByX.Model.X;
            int maxY = maxSealByY.Model.Y;

            HashSet<Seal> sealsMatchByX = [];
            HashSet<Seal> sealsMatchByY = [];

            foreach(Seal seal in sealMatches)
            {
                if(!GDObject.Check(seal)) return null;

                int x = seal.Model.X;
                int y = seal.Model.Y;

                HashSet<Seal> matchXTemp = [];
                HashSet<Seal> matchYTemp = [];

                if(x == maxX)
                {
                    matchXTemp = FindByDiectionX(seal, minX, maxX);
                    if(matchXTemp.Count > sealsMatchByX.Count)
                    {
                        sealsMatchByX = matchXTemp;
                    }
                }

                if(y == maxY)
                {
                    matchYTemp = FindByDiectionY(seal, minY, maxY);
                    if(matchYTemp.Count > sealsMatchByY.Count)
                    {
                        sealsMatchByY = matchYTemp;
                    }
                }          
            }
            return (sealsMatchByX ?? [], sealsMatchByY ?? []);
        }

        private Seal GetIntersectSeal(HashSet<Seal> sealMatches)
        {
            var intersect = AnalyzeIntersect(sealMatches);
            if(intersect.HasValue)
            {
                var (sealsMatchByX, sealsMatchByY) = intersect.Value;
                
                // Get intersect seal
                return sealsMatchByX.Intersect(sealsMatchByY).FirstOrDefault();
            }
            
            return null;
        }

        private HashSet<Seal> FindByDiectionX( Seal seal, int minX, int maxX)
        {
            HashSet<Seal> sealsMatchByX = [];
            int x = seal.Model.X;
            int y = seal.Model.Y;

            for(int offsetX = 1; ; offsetX++)
            {
                int left  = x - offsetX;
                if(left > 0 && left >= minX)
                {
                    Seal sLeft1 = _ctx.SealViews[new Vector2I(left, y)];
                    Seal sLeft2 = _ctx.SealViews[new Vector2I(left - 1, y)];
                    if(!GDObject.Check(seal, sLeft1, sLeft2)) break;
                    if(seal.Model.Type == sLeft1.Model.Type && 
                                        sLeft1.Model.Type  == sLeft2.Model.Type)
                    {
                        sealsMatchByX.Add(seal);
                        sealsMatchByX.Add(sLeft1);
                        sealsMatchByX.Add(sLeft2);
                    }
                }
                if(left < minX)
                {
                    break;
                }
            }

            return sealsMatchByX;
        }

        private HashSet<Seal> FindByDiectionY(Seal seal, int minY, int maxY)
        {
            HashSet<Seal> sealsMatchByY = [];
            int x = seal.Model.X;
            int y = seal.Model.Y;

            for(int offsetY = 1; ; offsetY++)
            {
                int top = y - offsetY;

                if(top > 0 && top >= minY)
                {
                    Seal sTop1 = _ctx.SealViews[new Vector2I(x, top)];
                    Seal sTop2 = _ctx.SealViews[new Vector2I(x, top - 1)];
                    if(!GDObject.Check(seal, sTop1, sTop2)) break;

                    if(seal.Model.Type == sTop1.Model.Type &&
                                        sTop1.Model.Type == sTop2.Model.Type)
                    {
                        sealsMatchByY.Add(seal);
                        sealsMatchByY.Add(sTop1);
                        sealsMatchByY.Add(sTop2);
                    }
                }

                if(top < minY)
                {
                    break;
                }
            }

            return sealsMatchByY;
        }

        private Seal InitializeSpecialSeal(HashSet<Seal> sealMatches,
                                           SealType type)
        {

            // Initialize by mark SealAction.Swap
            foreach(var seal in sealMatches)
            {
                if(seal.Model.Action == SealAction.Swap)
                {
                    seal.Model.Type = type;
                    return seal;
                }
            }

            // Initialize by intersect
            Seal specialSeal = GetIntersectSeal(sealMatches);

            if(GDObject.Check(specialSeal))
            {
                specialSeal.Model.Type = type;
                return specialSeal;
            }

            // Initialize by default
            Seal defaultSeal = sealMatches.FirstOrDefault();
            defaultSeal.Model.Type = type;

            return defaultSeal;
        }

        private HashSet<Seal> CollectMergeSeals(HashSet<Seal> sealMatches, Seal specialSeal)
        {
            HashSet<Seal> result = [];
            if(GodotObject.IsInstanceValid(specialSeal))
            {
                foreach(Seal seal in sealMatches)
                {
                    if(seal != specialSeal)
                    {
                        seal.Model.MoveTo = _ctx.ConvertPosition(specialSeal.Model.X, specialSeal.Model.Y);
                        result.Add(seal);
                    }
                }
            }

            return result;
        }
    }
}