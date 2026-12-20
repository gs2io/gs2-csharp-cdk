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
    public class CounterModel {
        private string name;
        private int? minimumShardCount;
        private string minimumShardCountString;
        private string metadata;
        private long? perUserLimit;
        private string perUserLimitString;
        private string scheduleEventId;
        private CounterReward[] rewards;

        public CounterModel(
            string name,
            int? minimumShardCount,
            CounterModelOptions options = null
        ){
            this.name = name;
            this.minimumShardCount = minimumShardCount;
            this.metadata = options?.metadata;
            this.perUserLimit = options?.perUserLimit;
            this.scheduleEventId = options?.scheduleEventId;
            this.rewards = options?.rewards;
        }


        public CounterModel(
            string name,
            string minimumShardCount,
            CounterModelOptions options = null
        ){
            this.name = name;
            this.minimumShardCountString = minimumShardCount;
            this.metadata = options?.metadata;
            this.perUserLimit = options?.perUserLimit;
            this.perUserLimitString = options?.perUserLimitString;
            this.scheduleEventId = options?.scheduleEventId;
            this.rewards = options?.rewards;
        }

        public Dictionary<string, object> Properties(
        ){
            var properties = new Dictionary<string, object>();

            if (this.name != null) {
                properties["name"] = this.name;
            }
            if (this.metadata != null) {
                properties["metadata"] = this.metadata;
            }
            if (this.perUserLimitString != null) {
                properties["perUserLimit"] = this.perUserLimitString;
            } else {
                if (this.perUserLimit != null) {
                    properties["perUserLimit"] = this.perUserLimit;
                }
            }
            if (this.scheduleEventId != null) {
                properties["scheduleEventId"] = this.scheduleEventId;
            }
            if (this.minimumShardCountString != null) {
                properties["minimumShardCount"] = this.minimumShardCountString;
            } else {
                if (this.minimumShardCount != null) {
                    properties["minimumShardCount"] = this.minimumShardCount;
                }
            }
            if (this.rewards != null) {
                properties["rewards"] = this.rewards.Select(v => v?.Properties(
                        )).ToList();
            }

            return properties;
        }

        public static CounterModel FromProperties(
            Dictionary<string, object> properties
        ){
            var model = new CounterModel(
                properties.TryGetValue("name", out var name) ? new Func<string>(() =>
                {
                    return (string) name;
                })() : default,
                properties.TryGetValue("minimumShardCount", out var minimumShardCount) ? new Func<int?>(() =>
                {
                    return minimumShardCount switch {
                        int v => v,
                        string v => int.Parse(v),
                        _ => 0
                    };
                })() : default,
                new CounterModelOptions {
                    metadata = properties.TryGetValue("metadata", out var metadata) ? (string)metadata : null,
                    perUserLimit = new Func<long?>(() =>
                    {
                        return properties.TryGetValue("perUserLimit", out var perUserLimit) ? perUserLimit switch {
                            long v => v,
                            string v => long.Parse(v),
                            _ => null
                        } : null;
                    })(),
                    scheduleEventId = properties.TryGetValue("scheduleEventId", out var scheduleEventId) ? (string)scheduleEventId : null,
                    rewards = properties.TryGetValue("rewards", out var rewards) ? new Func<CounterReward[]>(() =>
                    {
                        return rewards switch {
                            CounterReward[] v => v,
                            List<CounterReward> v => v.ToArray(),
                            Dictionary<string, object>[] v => v.Select(CounterReward.FromProperties).ToArray(),
                            List<Dictionary<string, object>> v => v.Select(CounterReward.FromProperties).ToArray(),
                            _ => null
                        };
                    })() : null
                }
            );

            return model;
        }
    }
}
