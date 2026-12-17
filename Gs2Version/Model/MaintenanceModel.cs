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
    public class MaintenanceModel {
        private string name;
        private string scheduleEventId;
        private string metadata;
        private string denySecurityPolicyId;
        private string[] allowUserIds;

        public MaintenanceModel(
            string name,
            string scheduleEventId,
            MaintenanceModelOptions options = null
        ){
            this.name = name;
            this.scheduleEventId = scheduleEventId;
            this.metadata = options?.metadata;
            this.denySecurityPolicyId = options?.denySecurityPolicyId;
            this.allowUserIds = options?.allowUserIds;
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
            if (this.scheduleEventId != null) {
                properties["scheduleEventId"] = this.scheduleEventId;
            }
            if (this.denySecurityPolicyId != null) {
                properties["denySecurityPolicyId"] = this.denySecurityPolicyId;
            }
            if (this.allowUserIds != null) {
                properties["allowUserIds"] = this.allowUserIds;
            }

            return properties;
        }

        public static MaintenanceModel FromProperties(
            Dictionary<string, object> properties
        ){
            var model = new MaintenanceModel(
                properties.TryGetValue("name", out var name) ? new Func<string>(() =>
                {
                    return (string) name;
                })() : default,
                properties.TryGetValue("scheduleEventId", out var scheduleEventId) ? new Func<string>(() =>
                {
                    return (string) scheduleEventId;
                })() : default,
                new MaintenanceModelOptions {
                    metadata = properties.TryGetValue("metadata", out var metadata) ? (string)metadata : null,
                    denySecurityPolicyId = properties.TryGetValue("denySecurityPolicyId", out var denySecurityPolicyId) ? (string)denySecurityPolicyId : null,
                    allowUserIds = properties.TryGetValue("allowUserIds", out var allowUserIds) ? new Func<string[]>(() =>
                    {
                        return allowUserIds switch {
                            string[] v => v.ToArray(),
                            List<string> v => v.ToArray(),
                            _ => null
                        };
                    })() : null
                }
            );

            return model;
        }
    }
}
