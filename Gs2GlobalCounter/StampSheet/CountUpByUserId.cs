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
    public class CountUpByUserId : ConsumeAction {
        private string namespaceName;
        private string userId;
        private string counterName;
        private string targetId;
        private long? countUpValue;
        private string countUpValueString;
        private string timeOffsetToken;


        public CountUpByUserId(
            string namespaceName,
            string counterName,
            string targetId = null,
            long? countUpValue = null,
            string timeOffsetToken = null,
            string userId = "#{userId}"
        ){

            this.namespaceName = namespaceName;
            this.counterName = counterName;
            this.targetId = targetId;
            this.countUpValue = countUpValue;
            this.timeOffsetToken = timeOffsetToken;
            this.userId = userId;
        }


        public CountUpByUserId(
            string namespaceName,
            string counterName,
            string targetId = null,
            string countUpValue = null,
            string timeOffsetToken = null,
            string userId = "#{userId}"
        ){

            this.namespaceName = namespaceName;
            this.counterName = counterName;
            this.targetId = targetId;
            this.countUpValueString = countUpValue;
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
            if (this.countUpValueString != null) {
                properties["countUpValue"] = this.countUpValueString;
            } else {
                if (this.countUpValue != null) {
                    properties["countUpValue"] = this.countUpValue;
                }
            }
            if (this.timeOffsetToken != null) {
                properties["timeOffsetToken"] = this.timeOffsetToken;
            }

            return properties;
        }

        public static CountUpByUserId FromProperties(Dictionary<string, object> properties) {
            try {
                return new CountUpByUserId(
                    (string)properties["namespaceName"],
                    (string)properties["counterName"],
                    new Func<string>(() =>
                    {
                        return properties.TryGetValue("targetId", out var targetId) ? targetId as string : null;
                    })(),
                    new Func<long?>(() =>
                    {
                        return properties.TryGetValue("countUpValue", out var countUpValue) ? countUpValue switch {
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
                return new CountUpByUserId(
                    properties["namespaceName"].ToString(),
                    properties["counterName"].ToString(),
                    new Func<string>(() =>
                    {
                        return properties.TryGetValue("targetId", out var targetId) ? targetId.ToString() : null;
                    })(),
                    new Func<string>(() =>
                    {
                        return properties.TryGetValue("countUpValue", out var countUpValue) ? countUpValue.ToString() : null;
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
            return "Gs2GlobalCounter:CountUpByUserId";
        }

        public static string StaticAction() {
            return "Gs2GlobalCounter:CountUpByUserId";
        }
    }
}
