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

namespace Gs2Cdk.Gs2GlobalCounter.StampSheet
{
    public class MarkReceivedByUserId : ConsumeAction {
        private string namespaceName;
        private string userId;
        private string counterName;
        private long threshold;
        private string thresholdString;
        private string targetId;
        private long? season;
        private string seasonString;
        private string timeOffsetToken;


        public MarkReceivedByUserId(
            string namespaceName,
            string counterName,
            long threshold,
            string targetId = null,
            long? season = null,
            string timeOffsetToken = null,
            string userId = "#{userId}"
        ){

            this.namespaceName = namespaceName;
            this.counterName = counterName;
            this.threshold = threshold;
            this.targetId = targetId;
            this.season = season;
            this.timeOffsetToken = timeOffsetToken;
            this.userId = userId;
        }


        public MarkReceivedByUserId(
            string namespaceName,
            string counterName,
            string threshold,
            string targetId = null,
            string season = null,
            string timeOffsetToken = null,
            string userId = "#{userId}"
        ){

            this.namespaceName = namespaceName;
            this.counterName = counterName;
            this.thresholdString = threshold;
            this.targetId = targetId;
            this.seasonString = season;
            this.timeOffsetToken = timeOffsetToken;
            this.userId = userId;
        }

        public override Dictionary<string, object> Request(
        ){
            var properties = new Dictionary<string, object>();

            if (this.namespaceName != null) {
                properties["namespaceName"] = this.namespaceName;
            }
            if (this.userId != null) {
                properties["userId"] = this.userId;
            }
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
            if (this.thresholdString != null) {
                properties["threshold"] = this.thresholdString;
            } else {
                if (this.threshold != null) {
                    properties["threshold"] = this.threshold;
                }
            }
            if (this.timeOffsetToken != null) {
                properties["timeOffsetToken"] = this.timeOffsetToken;
            }

            return properties;
        }

        public static MarkReceivedByUserId FromProperties(Dictionary<string, object> properties) {
            try {
                return new MarkReceivedByUserId(
                    (string)properties["namespaceName"],
                    (string)properties["counterName"],
                    new Func<long>(() =>
                    {
                        return properties["threshold"] switch {
                            long v => (long)v,
                            int v => (long)v,
                            float v => (long)v,
                            double v => (long)v,
                            string v => long.Parse(v),
                            _ => 0
                        };
                    })(),
                    new Func<string>(() =>
                    {
                        return properties.TryGetValue("targetId", out var targetId) ? targetId as string : null;
                    })(),
                    new Func<long?>(() =>
                    {
                        return properties.TryGetValue("season", out var season) ? season switch {
                            long v => (long)v,
                            int v => (long)v,
                            float v => (long)v,
                            double v => (long)v,
                            string v => long.Parse(v),
                            _ => 0
                        } : null;
                    })(),
                    new Func<string>(() =>
                    {
                        return properties.TryGetValue("timeOffsetToken", out var timeOffsetToken) ? timeOffsetToken as string : null;
                    })(),
                    new Func<string>(() =>
                    {
                        return properties.TryGetValue("userId", out var userId) ? userId as string : "#{userId}";
                    })()
                );
            } catch (Exception e) when (e is FormatException || e is OverflowException) {
                return new MarkReceivedByUserId(
                    properties["namespaceName"].ToString(),
                    properties["counterName"].ToString(),
                    properties["threshold"].ToString(),
                    new Func<string>(() =>
                    {
                        return properties.TryGetValue("targetId", out var targetId) ? targetId.ToString() : null;
                    })(),
                    new Func<string>(() =>
                    {
                        return properties.TryGetValue("season", out var season) ? season.ToString() : null;
                    })(),
                    new Func<string>(() =>
                    {
                        return properties.TryGetValue("timeOffsetToken", out var timeOffsetToken) ? timeOffsetToken.ToString() : null;
                    })(),
                    new Func<string>(() =>
                    {
                        return properties.TryGetValue("userId", out var userId) ? userId as string : "#{userId}";
                    })()
                );
            }
        }

        public override string Action() {
            return "Gs2GlobalCounter:MarkReceivedByUserId";
        }

        public static string StaticAction() {
            return "Gs2GlobalCounter:MarkReceivedByUserId";
        }
    }
}
