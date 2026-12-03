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
using Gs2Cdk.Gs2Experience.Model.Enums;
using Gs2Cdk.Gs2Experience.Model.Options;

namespace Gs2Cdk.Gs2Experience.Model
{
    public class LevelSyncSetting {
        private int sourceCount;
        private string sourceCountString;
        private int initialCapacity;
        private string initialCapacityString;
        private int maxCapacity;
        private string maxCapacityString;
        private LevelSyncSettingExceedRankCap? exceedRankCap;

        public LevelSyncSetting(
            int sourceCount,
            int initialCapacity,
            int maxCapacity,
            LevelSyncSettingExceedRankCap exceedRankCap,
            LevelSyncSettingOptions options = null
        ){
            this.sourceCount = sourceCount;
            this.initialCapacity = initialCapacity;
            this.maxCapacity = maxCapacity;
            this.exceedRankCap = exceedRankCap;
        }


        public LevelSyncSetting(
            string sourceCount,
            string initialCapacity,
            string maxCapacity,
            LevelSyncSettingExceedRankCap exceedRankCap,
            LevelSyncSettingOptions options = null
        ){
            this.sourceCountString = sourceCount;
            this.initialCapacityString = initialCapacity;
            this.maxCapacityString = maxCapacity;
            this.exceedRankCap = exceedRankCap;
        }

        public Dictionary<string, object> Properties(
        ){
            var properties = new Dictionary<string, object>();

            if (this.sourceCountString != null) {
                properties["sourceCount"] = this.sourceCountString;
            } else {
                if (this.sourceCount != null) {
                    properties["sourceCount"] = this.sourceCount;
                }
            }
            if (this.initialCapacityString != null) {
                properties["initialCapacity"] = this.initialCapacityString;
            } else {
                if (this.initialCapacity != null) {
                    properties["initialCapacity"] = this.initialCapacity;
                }
            }
            if (this.maxCapacityString != null) {
                properties["maxCapacity"] = this.maxCapacityString;
            } else {
                if (this.maxCapacity != null) {
                    properties["maxCapacity"] = this.maxCapacity;
                }
            }
            if (this.exceedRankCap != null) {
                properties["exceedRankCap"] = this.exceedRankCap.Value.Str(
                );
            }

            return properties;
        }

        public static LevelSyncSetting FromProperties(
            Dictionary<string, object> properties
        ){
            var model = new LevelSyncSetting(
                properties.TryGetValue("sourceCount", out var sourceCount) ? new Func<int>(() =>
                {
                    return sourceCount switch {
                        int v => v,
                        string v => int.Parse(v),
                        _ => 0
                    };
                })() : default,
                properties.TryGetValue("initialCapacity", out var initialCapacity) ? new Func<int>(() =>
                {
                    return initialCapacity switch {
                        int v => v,
                        string v => int.Parse(v),
                        _ => 0
                    };
                })() : default,
                properties.TryGetValue("maxCapacity", out var maxCapacity) ? new Func<int>(() =>
                {
                    return maxCapacity switch {
                        int v => v,
                        string v => int.Parse(v),
                        _ => 0
                    };
                })() : default,
                properties.TryGetValue("exceedRankCap", out var exceedRankCap) ? new Func<LevelSyncSettingExceedRankCap>(() =>
                {
                    return exceedRankCap switch {
                        LevelSyncSettingExceedRankCap e => e,
                        string s => LevelSyncSettingExceedRankCapExt.New(s),
                        _ => LevelSyncSettingExceedRankCap.Enable
                    };
                })() : default,
                new LevelSyncSettingOptions {
                }
            );

            return model;
        }
    }
}
