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
using Gs2Cdk.Gs2Inventory.Model;

namespace Gs2Cdk.Gs2Inventory.StampSheet
{
    public class AcquireSimpleItemsByUserId : AcquireAction {
        private string namespaceName;
        private string inventoryName;
        private string userId;
        private AcquireCount[] acquireCounts;
        private bool? ignoreBuff;
        private string ignoreBuffString;
        private string timeOffsetToken;


        public AcquireSimpleItemsByUserId(
            string namespaceName,
            string inventoryName,
            AcquireCount[] acquireCounts,
            bool? ignoreBuff = null,
            string timeOffsetToken = null,
            string userId = "#{userId}"
        ){

            this.namespaceName = namespaceName;
            this.inventoryName = inventoryName;
            this.acquireCounts = acquireCounts;
            this.ignoreBuff = ignoreBuff;
            this.timeOffsetToken = timeOffsetToken;
            this.userId = userId;
        }


        public AcquireSimpleItemsByUserId(
            string namespaceName,
            string inventoryName,
            AcquireCount[] acquireCounts,
            string ignoreBuff = null,
            string timeOffsetToken = null,
            string userId = "#{userId}"
        ){

            this.namespaceName = namespaceName;
            this.inventoryName = inventoryName;
            this.acquireCounts = acquireCounts;
            this.ignoreBuffString = ignoreBuff;
            this.timeOffsetToken = timeOffsetToken;
            this.userId = userId;
        }

        public override Dictionary<string, object> Request(
        ){
            var properties = new Dictionary<string, object>();

            if (this.namespaceName != null) {
                properties["namespaceName"] = this.namespaceName;
            }
            if (this.inventoryName != null) {
                properties["inventoryName"] = this.inventoryName;
            }
            if (this.userId != null) {
                properties["userId"] = this.userId;
            }
            if (this.acquireCounts != null) {
                properties["acquireCounts"] = this.acquireCounts.Select(v => v?.Properties(
                        )).ToList();
            }
            if (this.ignoreBuffString != null) {
                properties["ignoreBuff"] = this.ignoreBuffString;
            } else {
                if (this.ignoreBuff != null) {
                    properties["ignoreBuff"] = this.ignoreBuff;
                }
            }
            if (this.timeOffsetToken != null) {
                properties["timeOffsetToken"] = this.timeOffsetToken;
            }

            return properties;
        }

        public static AcquireSimpleItemsByUserId FromProperties(Dictionary<string, object> properties) {
            try {
                return new AcquireSimpleItemsByUserId(
                    (string)properties["namespaceName"],
                    (string)properties["inventoryName"],
                    new Func<AcquireCount[]>(() =>
                    {
                        return properties["acquireCounts"] switch {
                            Dictionary<string, object>[] v => v.Select(AcquireCount.FromProperties).ToArray(),
                            Dictionary<string, object> v => new []{ AcquireCount.FromProperties(v) },
                            List<Dictionary<string, object>> v => v.Select(AcquireCount.FromProperties).ToArray(),
                            object[] v => v.Select(v2 => v2 as AcquireCount).ToArray(),
                            { } v => new []{ v as AcquireCount },
                            _ => null
                        };
                    })(),
                    new Func<bool?>(() =>
                    {
                        return properties.TryGetValue("ignoreBuff", out var ignoreBuff) ? ignoreBuff switch {
                            bool v => v,
                            string v => bool.Parse(v),
                            _ => false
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
                return new AcquireSimpleItemsByUserId(
                    properties["namespaceName"].ToString(),
                    properties["inventoryName"].ToString(),
                    new Func<AcquireCount[]>(() =>
                    {
                        return properties["acquireCounts"] switch {
                            Dictionary<string, object>[] v => v.Select(AcquireCount.FromProperties).ToArray(),
                            Dictionary<string, object> v => new []{ AcquireCount.FromProperties(v) },
                            List<Dictionary<string, object>> v => v.Select(AcquireCount.FromProperties).ToArray(),
                            object[] v => v.Select(v2 => v2 as AcquireCount).ToArray(),
                            { } v => new []{ v as AcquireCount },
                            _ => null
                        };
                    })(),
                    new Func<string>(() =>
                    {
                        return properties.TryGetValue("ignoreBuff", out var ignoreBuff) ? ignoreBuff.ToString() : null;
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
            return "Gs2Inventory:AcquireSimpleItemsByUserId";
        }

        public static string StaticAction() {
            return "Gs2Inventory:AcquireSimpleItemsByUserId";
        }
    }
}
