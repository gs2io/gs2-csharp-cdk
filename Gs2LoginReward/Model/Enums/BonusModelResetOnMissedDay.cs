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


namespace Gs2Cdk.Gs2LoginReward.Model.Enums
{
    
    public enum BonusModelResetOnMissedDay {
        Enabled,
        Disabled
    }

    public static class BonusModelResetOnMissedDayExt
    {
        public static string Str(this BonusModelResetOnMissedDay self) {
            switch (self) {
                case BonusModelResetOnMissedDay.Enabled:
                    return "enabled";
                case BonusModelResetOnMissedDay.Disabled:
                    return "disabled";
            }
            return "unknown";
        }

        public static BonusModelResetOnMissedDay New(string value) {
            switch (value) {
                case "enabled":
                    return BonusModelResetOnMissedDay.Enabled;
                case "disabled":
                    return BonusModelResetOnMissedDay.Disabled;
            }
            return BonusModelResetOnMissedDay.Enabled;
        }
    }
}
