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
using Gs2Cdk.Gs2Log.Model.Enums;
using Gs2Cdk.Gs2Log.Model.Options;

namespace Gs2Cdk.Gs2Log.Model
{
    public class ResourceFlowPivot {
        private ResourceFlowPivotPivotType? pivotType;
        private string key;
        private long units;
        private string unitsString;

        public ResourceFlowPivot(
            ResourceFlowPivotPivotType pivotType,
            string key,
            long units,
            ResourceFlowPivotOptions options = null
        ){
            this.pivotType = pivotType;
            this.key = key;
            this.units = units;
        }


        public ResourceFlowPivot(
            ResourceFlowPivotPivotType pivotType,
            string key,
            string units,
            ResourceFlowPivotOptions options = null
        ){
            this.pivotType = pivotType;
            this.key = key;
            this.unitsString = units;
        }

        public Dictionary<string, object> Properties(
        ){
            var properties = new Dictionary<string, object>();

            if (this.pivotType != null) {
                properties["pivotType"] = this.pivotType.Value.Str(
                );
            }
            if (this.key != null) {
                properties["key"] = this.key;
            }
            if (this.unitsString != null) {
                properties["units"] = this.unitsString;
            } else {
                if (this.units != null) {
                    properties["units"] = this.units;
                }
            }

            return properties;
        }

        public static ResourceFlowPivot FromProperties(
            Dictionary<string, object> properties
        ){
            var model = new ResourceFlowPivot(
                properties.TryGetValue("pivotType", out var pivotType) ? new Func<ResourceFlowPivotPivotType>(() =>
                {
                    return pivotType switch {
                        ResourceFlowPivotPivotType e => e,
                        string s => ResourceFlowPivotPivotTypeExt.New(s),
                        _ => ResourceFlowPivotPivotType.Resource
                    };
                })() : default,
                properties.TryGetValue("key", out var key) ? new Func<string>(() =>
                {
                    return (string) key;
                })() : default,
                properties.TryGetValue("units", out var units) ? new Func<long>(() =>
                {
                    return units switch {
                        long v => v,
                        string v => long.Parse(v),
                        _ => 0
                    };
                })() : default,
                new ResourceFlowPivotOptions {
                }
            );

            return model;
        }
    }
}
