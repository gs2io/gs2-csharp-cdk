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


namespace Gs2Cdk.Gs2Exchange.Model.Enums
{
    
    public enum RateModelCancelMode {
        Disabled,
        Fixed,
        Revert
    }

    public static class RateModelCancelModeExt
    {
        public static string Str(this RateModelCancelMode self) {
            switch (self) {
                case RateModelCancelMode.Disabled:
                    return "disabled";
                case RateModelCancelMode.Fixed:
                    return "fixed";
                case RateModelCancelMode.Revert:
                    return "revert";
            }
            return "unknown";
        }

        public static RateModelCancelMode New(string value) {
            switch (value) {
                case "disabled":
                    return RateModelCancelMode.Disabled;
                case "fixed":
                    return RateModelCancelMode.Fixed;
                case "revert":
                    return RateModelCancelMode.Revert;
            }
            return RateModelCancelMode.Disabled;
        }
    }
}
