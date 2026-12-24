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


namespace Gs2Cdk.Gs2Ranking2.Model.Enums
{
    
    public enum RankingResetRankingType {
        Global,
        Cluster,
        Subscribe
    }

    public static class RankingResetRankingTypeExt
    {
        public static string Str(this RankingResetRankingType self) {
            switch (self) {
                case RankingResetRankingType.Global:
                    return "global";
                case RankingResetRankingType.Cluster:
                    return "cluster";
                case RankingResetRankingType.Subscribe:
                    return "subscribe";
            }
            return "unknown";
        }

        public static RankingResetRankingType New(string value) {
            switch (value) {
                case "global":
                    return RankingResetRankingType.Global;
                case "cluster":
                    return RankingResetRankingType.Cluster;
                case "subscribe":
                    return RankingResetRankingType.Subscribe;
            }
            return RankingResetRankingType.Global;
        }
    }
}
