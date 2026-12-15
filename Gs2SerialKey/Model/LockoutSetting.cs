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
using Gs2Cdk.Gs2SerialKey.Model;
using Gs2Cdk.Gs2SerialKey.Model.Options;

namespace Gs2Cdk.Gs2SerialKey.Model
{
    public class LockoutSetting {
        private int maxFailedAttempts;
        private string maxFailedAttemptsString;
        private int countingPeriodMinutes;
        private string countingPeriodMinutesString;
        private int lockoutMinutes;
        private string lockoutMinutesString;

        public LockoutSetting(
            int maxFailedAttempts,
            int countingPeriodMinutes,
            int lockoutMinutes,
            LockoutSettingOptions options = null
        ){
            this.maxFailedAttempts = maxFailedAttempts;
            this.countingPeriodMinutes = countingPeriodMinutes;
            this.lockoutMinutes = lockoutMinutes;
        }


        public LockoutSetting(
            string maxFailedAttempts,
            string countingPeriodMinutes,
            string lockoutMinutes,
            LockoutSettingOptions options = null
        ){
            this.maxFailedAttemptsString = maxFailedAttempts;
            this.countingPeriodMinutesString = countingPeriodMinutes;
            this.lockoutMinutesString = lockoutMinutes;
        }

        public Dictionary<string, object> Properties(
        ){
            var properties = new Dictionary<string, object>();

            if (this.maxFailedAttemptsString != null) {
                properties["maxFailedAttempts"] = this.maxFailedAttemptsString;
            } else {
                if (this.maxFailedAttempts != null) {
                    properties["maxFailedAttempts"] = this.maxFailedAttempts;
                }
            }
            if (this.countingPeriodMinutesString != null) {
                properties["countingPeriodMinutes"] = this.countingPeriodMinutesString;
            } else {
                if (this.countingPeriodMinutes != null) {
                    properties["countingPeriodMinutes"] = this.countingPeriodMinutes;
                }
            }
            if (this.lockoutMinutesString != null) {
                properties["lockoutMinutes"] = this.lockoutMinutesString;
            } else {
                if (this.lockoutMinutes != null) {
                    properties["lockoutMinutes"] = this.lockoutMinutes;
                }
            }

            return properties;
        }

        public static LockoutSetting FromProperties(
            Dictionary<string, object> properties
        ){
            var model = new LockoutSetting(
                properties.TryGetValue("maxFailedAttempts", out var maxFailedAttempts) ? new Func<int>(() =>
                {
                    return maxFailedAttempts switch {
                        int v => v,
                        string v => int.Parse(v),
                        _ => 0
                    };
                })() : default,
                properties.TryGetValue("countingPeriodMinutes", out var countingPeriodMinutes) ? new Func<int>(() =>
                {
                    return countingPeriodMinutes switch {
                        int v => v,
                        string v => int.Parse(v),
                        _ => 0
                    };
                })() : default,
                properties.TryGetValue("lockoutMinutes", out var lockoutMinutes) ? new Func<int>(() =>
                {
                    return lockoutMinutes switch {
                        int v => v,
                        string v => int.Parse(v),
                        _ => 0
                    };
                })() : default,
                new LockoutSettingOptions {
                }
            );

            return model;
        }
    }
}
