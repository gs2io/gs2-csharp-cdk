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
    public class CounterReward {
        private long threshold;
        private string thresholdString;
        private long? minimumContribution;
        private string minimumContributionString;
        private AcquireAction[] acquireActions;

        public CounterReward(
            long threshold,
            long? minimumContribution,
            CounterRewardOptions options = null
        ){
            this.threshold = threshold;
            this.minimumContribution = minimumContribution;
            this.acquireActions = options?.acquireActions;
        }


        public CounterReward(
            string threshold,
            string minimumContribution,
            CounterRewardOptions options = null
        ){
            this.thresholdString = threshold;
            this.minimumContributionString = minimumContribution;
            this.acquireActions = options?.acquireActions;
        }

        public Dictionary<string, object> Properties(
        ){
            var properties = new Dictionary<string, object>();

            if (this.thresholdString != null) {
                properties["threshold"] = this.thresholdString;
            } else {
                if (this.threshold != null) {
                    properties["threshold"] = this.threshold;
                }
            }
            if (this.acquireActions != null) {
                properties["acquireActions"] = this.acquireActions.Select(v => v?.Properties(
                        )).ToList();
            }
            if (this.minimumContributionString != null) {
                properties["minimumContribution"] = this.minimumContributionString;
            } else {
                if (this.minimumContribution != null) {
                    properties["minimumContribution"] = this.minimumContribution;
                }
            }

            return properties;
        }

        public static CounterReward FromProperties(
            Dictionary<string, object> properties
        ){
            var model = new CounterReward(
                properties.TryGetValue("threshold", out var threshold) ? new Func<long>(() =>
                {
                    return threshold switch {
                        long v => v,
                        string v => long.Parse(v),
                        _ => 0
                    };
                })() : default,
                properties.TryGetValue("minimumContribution", out var minimumContribution) ? new Func<long?>(() =>
                {
                    return minimumContribution switch {
                        long v => v,
                        string v => long.Parse(v),
                        _ => 0
                    };
                })() : default,
                new CounterRewardOptions {
                    acquireActions = properties.TryGetValue("acquireActions", out var acquireActions) ? new Func<AcquireAction[]>(() =>
                    {
                        return acquireActions switch {
                            AcquireAction[] v => v,
                            List<AcquireAction> v => v.ToArray(),
                            Dictionary<string, object>[] v => v.Select(AcquireAction.FromProperties).ToArray(),
                            List<Dictionary<string, object>> v => v.Select(AcquireAction.FromProperties).ToArray(),
                            _ => null
                        };
                    })() : null
                }
            );

            return model;
        }
    }
}
