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
using Gs2Cdk.Gs2Money.Model;

namespace Gs2Cdk.Gs2Money.StampSheet
{
    public class DepositByUserId : AcquireAction {
        private string namespaceName;
        private string userId;
        private int slot;
        private string slotString;
        private float price;
        private string priceString;
        private int count;
        private string countString;
        private bool? ignoreBuff;
        private string ignoreBuffString;
        private string timeOffsetToken;


        public DepositByUserId(
            string namespaceName,
            int slot,
            float price,
            int count,
            bool? ignoreBuff = null,
            string timeOffsetToken = null,
            string userId = "#{userId}"
        ){

            this.namespaceName = namespaceName;
            this.slot = slot;
            this.price = price;
            this.count = count;
            this.ignoreBuff = ignoreBuff;
            this.timeOffsetToken = timeOffsetToken;
            this.userId = userId;
        }


        public DepositByUserId(
            string namespaceName,
            string slot,
            string price,
            string count,
            string ignoreBuff = null,
            string timeOffsetToken = null,
            string userId = "#{userId}"
        ){

            this.namespaceName = namespaceName;
            this.slotString = slot;
            this.priceString = price;
            this.countString = count;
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
            if (this.userId != null) {
                properties["userId"] = this.userId;
            }
            if (this.slotString != null) {
                properties["slot"] = this.slotString;
            } else {
                if (this.slot != null) {
                    properties["slot"] = this.slot;
                }
            }
            if (this.priceString != null) {
                properties["price"] = this.priceString;
            } else {
                if (this.price != null) {
                    properties["price"] = this.price;
                }
            }
            if (this.countString != null) {
                properties["count"] = this.countString;
            } else {
                if (this.count != null) {
                    properties["count"] = this.count;
                }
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

        public static DepositByUserId FromProperties(Dictionary<string, object> properties) {
            try {
                return new DepositByUserId(
                    (string)properties["namespaceName"],
                    new Func<int>(() =>
                    {
                        return properties["slot"] switch {
                            long v => (int)v,
                            int v => (int)v,
                            float v => (int)v,
                            double v => (int)v,
                            string v => int.Parse(v),
                            _ => 0
                        };
                    })(),
                    new Func<float>(() =>
                    {
                        return properties["price"] switch {
                            long v => (float)v,
                            int v => (float)v,
                            float v => (float)v,
                            double v => (float)v,
                            string v => float.Parse(v),
                            _ => 0
                        };
                    })(),
                    new Func<int>(() =>
                    {
                        return properties["count"] switch {
                            long v => (int)v,
                            int v => (int)v,
                            float v => (int)v,
                            double v => (int)v,
                            string v => int.Parse(v),
                            _ => 0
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
                return new DepositByUserId(
                    properties["namespaceName"].ToString(),
                    properties["slot"].ToString(),
                    properties["price"].ToString(),
                    properties["count"].ToString(),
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
            return "Gs2Money:DepositByUserId";
        }

        public static string StaticAction() {
            return "Gs2Money:DepositByUserId";
        }
    }
}
