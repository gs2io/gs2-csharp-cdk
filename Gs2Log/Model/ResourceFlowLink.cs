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
using Gs2Cdk.Gs2Log.Model;
using Gs2Cdk.Gs2Log.Model.Options;

namespace Gs2Cdk.Gs2Log.Model
{
    public class ResourceFlowLink {
        private int source;
        private string sourceString;
        private int target;
        private string targetString;
        private double value;
        private string valueString;
        private long units;
        private string unitsString;
        private double? amount;
        private string amountString;

        public ResourceFlowLink(
            int source,
            int target,
            double value,
            long units,
            ResourceFlowLinkOptions options = null
        ){
            this.source = source;
            this.target = target;
            this.value = value;
            this.units = units;
            this.amount = options?.amount;
        }


        public ResourceFlowLink(
            string source,
            string target,
            string value,
            string units,
            ResourceFlowLinkOptions options = null
        ){
            this.sourceString = source;
            this.targetString = target;
            this.valueString = value;
            this.unitsString = units;
            this.amount = options?.amount;
            this.amountString = options?.amountString;
        }

        public Dictionary<string, object> Properties(
        ){
            var properties = new Dictionary<string, object>();

            if (this.sourceString != null) {
                properties["source"] = this.sourceString;
            } else {
                if (this.source != null) {
                    properties["source"] = this.source;
                }
            }
            if (this.targetString != null) {
                properties["target"] = this.targetString;
            } else {
                if (this.target != null) {
                    properties["target"] = this.target;
                }
            }
            if (this.valueString != null) {
                properties["value"] = this.valueString;
            } else {
                if (this.value != null) {
                    properties["value"] = this.value;
                }
            }
            if (this.unitsString != null) {
                properties["units"] = this.unitsString;
            } else {
                if (this.units != null) {
                    properties["units"] = this.units;
                }
            }
            if (this.amountString != null) {
                properties["amount"] = this.amountString;
            } else {
                if (this.amount != null) {
                    properties["amount"] = this.amount;
                }
            }

            return properties;
        }

        public static ResourceFlowLink FromProperties(
            Dictionary<string, object> properties
        ){
            var model = new ResourceFlowLink(
                properties.TryGetValue("source", out var source) ? new Func<int>(() =>
                {
                    return source switch {
                        int v => v,
                        string v => int.Parse(v),
                        _ => 0
                    };
                })() : default,
                properties.TryGetValue("target", out var target) ? new Func<int>(() =>
                {
                    return target switch {
                        int v => v,
                        string v => int.Parse(v),
                        _ => 0
                    };
                })() : default,
                properties.TryGetValue("value", out var value) ? new Func<double>(() =>
                {
                    return value switch {
                        double v => v,
                        string v => double.Parse(v),
                        _ => 0
                    };
                })() : default,
                properties.TryGetValue("units", out var units) ? new Func<long>(() =>
                {
                    return units switch {
                        long v => v,
                        string v => long.Parse(v),
                        _ => 0
                    };
                })() : default,
                new ResourceFlowLinkOptions {
                    amount = new Func<double?>(() =>
                    {
                        return properties.TryGetValue("amount", out var amount) ? amount switch {
                            double v => v,
                            string v => double.Parse(v),
                            _ => null
                        } : null;
                    })()
                }
            );

            return model;
        }
    }
}
