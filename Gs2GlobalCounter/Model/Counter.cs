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
using Gs2Cdk.Gs2GlobalCounter.Model;
using Gs2Cdk.Gs2GlobalCounter.Model.Options;

namespace Gs2Cdk.Gs2GlobalCounter.Model
{
    public class Counter {
        private string counterName;
        private long? season;
        private string seasonString;
        private long? value;
        private string valueString;
        private int? shardCount;
        private string shardCountString;
        private int? maxShardCount;
        private string maxShardCountString;
        private double? writeRate;
        private string writeRateString;
        private string targetId;
        private long[] seenShardValues;
        private long? aggregatedAt;
        private string aggregatedAtString;
        private long? aggregatingUntil;
        private string aggregatingUntilString;
        private long? revision;
        private string revisionString;

        public Counter(
            string counterName,
            long? season,
            long? value,
            int? shardCount,
            int? maxShardCount,
            double? writeRate,
            CounterOptions options = null
        ){
            this.counterName = counterName;
            this.season = season;
            this.value = value;
            this.shardCount = shardCount;
            this.maxShardCount = maxShardCount;
            this.writeRate = writeRate;
            this.targetId = options?.targetId;
            this.seenShardValues = options?.seenShardValues;
            this.aggregatedAt = options?.aggregatedAt;
            this.aggregatingUntil = options?.aggregatingUntil;
            this.revision = options?.revision;
        }


        public Counter(
            string counterName,
            string season,
            string value,
            string shardCount,
            string maxShardCount,
            string writeRate,
            CounterOptions options = null
        ){
            this.counterName = counterName;
            this.seasonString = season;
            this.valueString = value;
            this.shardCountString = shardCount;
            this.maxShardCountString = maxShardCount;
            this.writeRateString = writeRate;
            this.targetId = options?.targetId;
            this.seenShardValues = options?.seenShardValues;
            this.aggregatedAt = options?.aggregatedAt;
            this.aggregatedAtString = options?.aggregatedAtString;
            this.aggregatingUntil = options?.aggregatingUntil;
            this.aggregatingUntilString = options?.aggregatingUntilString;
            this.revision = options?.revision;
            this.revisionString = options?.revisionString;
        }

        public Dictionary<string, object> Properties(
        ){
            var properties = new Dictionary<string, object>();

            if (this.counterName != null) {
                properties["counterName"] = this.counterName;
            }
            if (this.targetId != null) {
                properties["targetId"] = this.targetId;
            }
            if (this.seasonString != null) {
                properties["season"] = this.seasonString;
            } else {
                if (this.season != null) {
                    properties["season"] = this.season;
                }
            }
            if (this.valueString != null) {
                properties["value"] = this.valueString;
            } else {
                if (this.value != null) {
                    properties["value"] = this.value;
                }
            }
            if (this.shardCountString != null) {
                properties["shardCount"] = this.shardCountString;
            } else {
                if (this.shardCount != null) {
                    properties["shardCount"] = this.shardCount;
                }
            }
            if (this.maxShardCountString != null) {
                properties["maxShardCount"] = this.maxShardCountString;
            } else {
                if (this.maxShardCount != null) {
                    properties["maxShardCount"] = this.maxShardCount;
                }
            }
            if (this.seenShardValues != null) {
                properties["seenShardValues"] = this.seenShardValues;
            }
            if (this.writeRateString != null) {
                properties["writeRate"] = this.writeRateString;
            } else {
                if (this.writeRate != null) {
                    properties["writeRate"] = this.writeRate;
                }
            }
            if (this.aggregatedAtString != null) {
                properties["aggregatedAt"] = this.aggregatedAtString;
            } else {
                if (this.aggregatedAt != null) {
                    properties["aggregatedAt"] = this.aggregatedAt;
                }
            }
            if (this.aggregatingUntilString != null) {
                properties["aggregatingUntil"] = this.aggregatingUntilString;
            } else {
                if (this.aggregatingUntil != null) {
                    properties["aggregatingUntil"] = this.aggregatingUntil;
                }
            }

            return properties;
        }

        public static Counter FromProperties(
            Dictionary<string, object> properties
        ){
            var model = new Counter(
                properties.TryGetValue("counterName", out var counterName) ? new Func<string>(() =>
                {
                    return (string) counterName;
                })() : default,
                properties.TryGetValue("season", out var season) ? new Func<long?>(() =>
                {
                    return season switch {
                        long v => v,
                        string v => long.Parse(v),
                        _ => 0
                    };
                })() : default,
                properties.TryGetValue("value", out var value) ? new Func<long?>(() =>
                {
                    return value switch {
                        long v => v,
                        string v => long.Parse(v),
                        _ => 0
                    };
                })() : default,
                properties.TryGetValue("shardCount", out var shardCount) ? new Func<int?>(() =>
                {
                    return shardCount switch {
                        int v => v,
                        string v => int.Parse(v),
                        _ => 0
                    };
                })() : default,
                properties.TryGetValue("maxShardCount", out var maxShardCount) ? new Func<int?>(() =>
                {
                    return maxShardCount switch {
                        int v => v,
                        string v => int.Parse(v),
                        _ => 0
                    };
                })() : default,
                properties.TryGetValue("writeRate", out var writeRate) ? new Func<double?>(() =>
                {
                    return writeRate switch {
                        double v => v,
                        string v => double.Parse(v),
                        _ => 0
                    };
                })() : default,
                new CounterOptions {
                    targetId = properties.TryGetValue("targetId", out var targetId) ? (string)targetId : null,
                    seenShardValues = properties.TryGetValue("seenShardValues", out var seenShardValues) ? new Func<long[]>(() =>
                    {
                        return seenShardValues switch {
                            long[] v => v.ToArray(),
                            List<long> v => v.ToArray(),
                            _ => null
                        };
                    })() : null,
                    aggregatedAt = new Func<long?>(() =>
                    {
                        return properties.TryGetValue("aggregatedAt", out var aggregatedAt) ? aggregatedAt switch {
                            long v => v,
                            string v => long.Parse(v),
                            _ => null
                        } : null;
                    })(),
                    aggregatingUntil = new Func<long?>(() =>
                    {
                        return properties.TryGetValue("aggregatingUntil", out var aggregatingUntil) ? aggregatingUntil switch {
                            long v => v,
                            string v => long.Parse(v),
                            _ => null
                        } : null;
                    })(),
                    revision = new Func<long?>(() =>
                    {
                        return properties.TryGetValue("revision", out var revision) ? revision switch {
                            long v => v,
                            string v => long.Parse(v),
                            _ => null
                        } : null;
                    })()
                }
            );

            return model;
        }
    }
}
