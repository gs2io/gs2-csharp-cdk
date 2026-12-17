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
using Gs2Cdk.Gs2Version.Model;
using Gs2Cdk.Gs2Version.Model.Options;

namespace Gs2Cdk.Gs2Version.Model
{
    public class Maintenance {
        private string name;
        private bool stopsAllApis;
        private string stopsAllApisString;
        private string metadata;
        private long? endAt;
        private string endAtString;

        public Maintenance(
            string name,
            bool stopsAllApis,
            MaintenanceOptions options = null
        ){
            this.name = name;
            this.stopsAllApis = stopsAllApis;
            this.metadata = options?.metadata;
            this.endAt = options?.endAt;
        }


        public Maintenance(
            string name,
            string stopsAllApis,
            MaintenanceOptions options = null
        ){
            this.name = name;
            this.stopsAllApisString = stopsAllApis;
            this.metadata = options?.metadata;
            this.endAt = options?.endAt;
            this.endAtString = options?.endAtString;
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
            if (this.stopsAllApisString != null) {
                properties["stopsAllApis"] = this.stopsAllApisString;
            } else {
                if (this.stopsAllApis != null) {
                    properties["stopsAllApis"] = this.stopsAllApis;
                }
            }
            if (this.endAtString != null) {
                properties["endAt"] = this.endAtString;
            } else {
                if (this.endAt != null) {
                    properties["endAt"] = this.endAt;
                }
            }

            return properties;
        }

        public static Maintenance FromProperties(
            Dictionary<string, object> properties
        ){
            var model = new Maintenance(
                properties.TryGetValue("name", out var name) ? new Func<string>(() =>
                {
                    return (string) name;
                })() : default,
                properties.TryGetValue("stopsAllApis", out var stopsAllApis) ? new Func<bool>(() =>
                {
                    return stopsAllApis switch {
                        bool v => v,
                        string v => bool.Parse(v),
                        _ => false
                    };
                })() : default,
                new MaintenanceOptions {
                    metadata = properties.TryGetValue("metadata", out var metadata) ? (string)metadata : null,
                    endAt = new Func<long?>(() =>
                    {
                        return properties.TryGetValue("endAt", out var endAt) ? endAt switch {
                            long v => v,
                            string v => long.Parse(v),
                            _ => null
                        } : null;
                    })()
                }
            );

            return model;
        }
    }
}
