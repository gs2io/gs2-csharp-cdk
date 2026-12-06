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
using Gs2Cdk.Gs2Mission.Model;
using Gs2Cdk.Gs2Mission.Model.Options;

namespace Gs2Cdk.Gs2Mission.Model
{
    public class CompletedMissionTask {
        private string missionGroupName;
        private string missionTaskName;

        public CompletedMissionTask(
            string missionGroupName,
            string missionTaskName,
            CompletedMissionTaskOptions options = null
        ){
            this.missionGroupName = missionGroupName;
            this.missionTaskName = missionTaskName;
        }

        public Dictionary<string, object> Properties(
        ){
            var properties = new Dictionary<string, object>();

            if (this.missionGroupName != null) {
                properties["missionGroupName"] = this.missionGroupName;
            }
            if (this.missionTaskName != null) {
                properties["missionTaskName"] = this.missionTaskName;
            }

            return properties;
        }

        public static CompletedMissionTask FromProperties(
            Dictionary<string, object> properties
        ){
            var model = new CompletedMissionTask(
                properties.TryGetValue("missionGroupName", out var missionGroupName) ? new Func<string>(() =>
                {
                    return (string) missionGroupName;
                })() : default,
                properties.TryGetValue("missionTaskName", out var missionTaskName) ? new Func<string>(() =>
                {
                    return (string) missionTaskName;
                })() : default,
                new CompletedMissionTaskOptions {
                }
            );

            return model;
        }
    }
}
