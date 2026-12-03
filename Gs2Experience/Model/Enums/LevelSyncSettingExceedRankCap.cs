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


namespace Gs2Cdk.Gs2Experience.Model.Enums
{
    
    public enum LevelSyncSettingExceedRankCap {
        Enable,
        Disable
    }

    public static class LevelSyncSettingExceedRankCapExt
    {
        public static string Str(this LevelSyncSettingExceedRankCap self) {
            switch (self) {
                case LevelSyncSettingExceedRankCap.Enable:
                    return "enable";
                case LevelSyncSettingExceedRankCap.Disable:
                    return "disable";
            }
            return "unknown";
        }

        public static LevelSyncSettingExceedRankCap New(string value) {
            switch (value) {
                case "enable":
                    return LevelSyncSettingExceedRankCap.Enable;
                case "disable":
                    return LevelSyncSettingExceedRankCap.Disable;
            }
            return LevelSyncSettingExceedRankCap.Enable;
        }
    }
}
