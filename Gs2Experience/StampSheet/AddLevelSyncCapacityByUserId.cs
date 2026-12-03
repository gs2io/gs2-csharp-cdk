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
using Gs2Cdk.Gs2Experience.Model;

namespace Gs2Cdk.Gs2Experience.StampSheet
{
    public class AddLevelSyncCapacityByUserId : AcquireAction {
        private string namespaceName;
        private string userId;
        private string experienceName;
        private int capacity;
        private string capacityString;
        private string timeOffsetToken;


        public AddLevelSyncCapacityByUserId(
            string namespaceName,
            string experienceName,
            int capacity,
            string timeOffsetToken = null,
            string userId = "#{userId}"
        ){

            this.namespaceName = namespaceName;
            this.experienceName = experienceName;
            this.capacity = capacity;
            this.timeOffsetToken = timeOffsetToken;
            this.userId = userId;
        }


        public AddLevelSyncCapacityByUserId(
            string namespaceName,
            string experienceName,
            string capacity,
            string timeOffsetToken = null,
            string userId = "#{userId}"
        ){

            this.namespaceName = namespaceName;
            this.experienceName = experienceName;
            this.capacityString = capacity;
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
            if (this.experienceName != null) {
                properties["experienceName"] = this.experienceName;
            }
            if (this.capacityString != null) {
                properties["capacity"] = this.capacityString;
            } else {
                if (this.capacity != null) {
                    properties["capacity"] = this.capacity;
                }
            }
            if (this.timeOffsetToken != null) {
                properties["timeOffsetToken"] = this.timeOffsetToken;
            }

            return properties;
        }

        public static AddLevelSyncCapacityByUserId FromProperties(Dictionary<string, object> properties) {
            try {
                return new AddLevelSyncCapacityByUserId(
                    (string)properties["namespaceName"],
                    (string)properties["experienceName"],
                    new Func<int>(() =>
                    {
                        return properties["capacity"] switch {
                            long v => (int)v,
                            int v => (int)v,
                            float v => (int)v,
                            double v => (int)v,
                            string v => int.Parse(v),
                            _ => 0
                        };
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
                return new AddLevelSyncCapacityByUserId(
                    properties["namespaceName"].ToString(),
                    properties["experienceName"].ToString(),
                    properties["capacity"].ToString(),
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
            return "Gs2Experience:AddLevelSyncCapacityByUserId";
        }

        public static string StaticAction() {
            return "Gs2Experience:AddLevelSyncCapacityByUserId";
        }
    }
}
