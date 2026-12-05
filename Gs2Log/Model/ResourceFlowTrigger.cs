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
    public class ResourceFlowTrigger {
        private string key;
        private double count;
        private string countString;

        public ResourceFlowTrigger(
            string key,
            double count,
            ResourceFlowTriggerOptions options = null
        ){
            this.key = key;
            this.count = count;
        }


        public ResourceFlowTrigger(
            string key,
            string count,
            ResourceFlowTriggerOptions options = null
        ){
            this.key = key;
            this.countString = count;
        }

        public Dictionary<string, object> Properties(
        ){
            var properties = new Dictionary<string, object>();

            if (this.key != null) {
                properties["key"] = this.key;
            }
            if (this.countString != null) {
                properties["count"] = this.countString;
            } else {
                if (this.count != null) {
                    properties["count"] = this.count;
                }
            }

            return properties;
        }

        public static ResourceFlowTrigger FromProperties(
            Dictionary<string, object> properties
        ){
            var model = new ResourceFlowTrigger(
                properties.TryGetValue("key", out var key) ? new Func<string>(() =>
                {
                    return (string) key;
                })() : default,
                properties.TryGetValue("count", out var count) ? new Func<double>(() =>
                {
                    return count switch {
                        double v => v,
                        string v => double.Parse(v),
                        _ => 0
                    };
                })() : default,
                new ResourceFlowTriggerOptions {
                }
            );

            return model;
        }
    }
}
