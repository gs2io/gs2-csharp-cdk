/*
 * Copyright 2016- Game Server Services, Inc. or its affiliates. All Rights
 * Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License").
 * You may not use this file except in compliance with the License.
 * A copy of the License is located at
 *
 *  http://www.apache.org/licenses/LICENSE-2.0
 *
 * or in the "license" file accompanying this file. This file is distributed
 * on an "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either
 * express or implied. See the License for the specific language governing
 * permissions and limitations under the License.
 */
using System;
using System.Collections.Generic;
using System.Linq;

using Gs2Cdk.Core.Model;
using Gs2Cdk.Gs2Ranking2.Model;
using Gs2Cdk.Gs2Ranking2.Model.Enums;
using Gs2Cdk.Gs2Ranking2.Model.Options;

namespace Gs2Cdk.Gs2Ranking2.Model
{
    public class RankingReset {
        private RankingResetRankingType? rankingType;
        private string rankingName;
        private long season;
        private string seasonString;
        private long resetAt;
        private string resetAtString;
        private int generation;
        private string generationString;
        private int cleanedGeneration;
        private string cleanedGenerationString;

        public RankingReset(
            RankingResetRankingType rankingType,
            string rankingName,
            long season,
            long resetAt,
            int generation,
            int cleanedGeneration,
            RankingResetOptions options = null
        ){
            this.rankingType = rankingType;
            this.rankingName = rankingName;
            this.season = season;
            this.resetAt = resetAt;
            this.generation = generation;
            this.cleanedGeneration = cleanedGeneration;
        }


        public RankingReset(
            RankingResetRankingType rankingType,
            string rankingName,
            string season,
            string resetAt,
            string generation,
            string cleanedGeneration,
            RankingResetOptions options = null
        ){
            this.rankingType = rankingType;
            this.rankingName = rankingName;
            this.seasonString = season;
            this.resetAtString = resetAt;
            this.generationString = generation;
            this.cleanedGenerationString = cleanedGeneration;
        }

        public Dictionary<string, object> Properties(
        ){
            var properties = new Dictionary<string, object>();

            if (this.rankingType != null) {
                properties["rankingType"] = this.rankingType.Value.Str(
                );
            }
            if (this.rankingName != null) {
                properties["rankingName"] = this.rankingName;
            }
            if (this.seasonString != null) {
                properties["season"] = this.seasonString;
            } else {
                if (this.season != null) {
                    properties["season"] = this.season;
                }
            }
            if (this.resetAtString != null) {
                properties["resetAt"] = this.resetAtString;
            } else {
                if (this.resetAt != null) {
                    properties["resetAt"] = this.resetAt;
                }
            }
            if (this.generationString != null) {
                properties["generation"] = this.generationString;
            } else {
                if (this.generation != null) {
                    properties["generation"] = this.generation;
                }
            }
            if (this.cleanedGenerationString != null) {
                properties["cleanedGeneration"] = this.cleanedGenerationString;
            } else {
                if (this.cleanedGeneration != null) {
                    properties["cleanedGeneration"] = this.cleanedGeneration;
                }
            }

            return properties;
        }

        public static RankingReset FromProperties(
            Dictionary<string, object> properties
        ){
            var model = new RankingReset(
                properties.TryGetValue("rankingType", out var rankingType) ? new Func<RankingResetRankingType>(() =>
                {
                    return rankingType switch {
                        RankingResetRankingType e => e,
                        string s => RankingResetRankingTypeExt.New(s),
                        _ => RankingResetRankingType.Global
                    };
                })() : default,
                properties.TryGetValue("rankingName", out var rankingName) ? new Func<string>(() =>
                {
                    return (string) rankingName;
                })() : default,
                properties.TryGetValue("season", out var season) ? new Func<long>(() =>
                {
                    return season switch {
                        long v => v,
                        string v => long.Parse(v),
                        _ => 0
                    };
                })() : default,
                properties.TryGetValue("resetAt", out var resetAt) ? new Func<long>(() =>
                {
                    return resetAt switch {
                        long v => v,
                        string v => long.Parse(v),
                        _ => 0
                    };
                })() : default,
                properties.TryGetValue("generation", out var generation) ? new Func<int>(() =>
                {
                    return generation switch {
                        int v => v,
                        string v => int.Parse(v),
                        _ => 0
                    };
                })() : default,
                properties.TryGetValue("cleanedGeneration", out var cleanedGeneration) ? new Func<int>(() =>
                {
                    return cleanedGeneration switch {
                        int v => v,
                        string v => int.Parse(v),
                        _ => 0
                    };
                })() : default,
                new RankingResetOptions {
                }
            );

            return model;
        }
    }
}
