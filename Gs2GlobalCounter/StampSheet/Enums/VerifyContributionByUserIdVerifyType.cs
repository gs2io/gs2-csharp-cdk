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


namespace Gs2Cdk.Gs2GlobalCounter.StampSheet.Enums
{
    
    public enum VerifyContributionByUserIdVerifyType {
        Less,
        LessEqual,
        Greater,
        GreaterEqual,
        Equal,
        NotEqual
    }

    public static class VerifyContributionByUserIdVerifyTypeExt
    {
        public static string Str(this VerifyContributionByUserIdVerifyType self) {
            switch (self) {
                case VerifyContributionByUserIdVerifyType.Less:
                    return "less";
                case VerifyContributionByUserIdVerifyType.LessEqual:
                    return "lessEqual";
                case VerifyContributionByUserIdVerifyType.Greater:
                    return "greater";
                case VerifyContributionByUserIdVerifyType.GreaterEqual:
                    return "greaterEqual";
                case VerifyContributionByUserIdVerifyType.Equal:
                    return "equal";
                case VerifyContributionByUserIdVerifyType.NotEqual:
                    return "notEqual";
            }
            return "unknown";
        }

        public static VerifyContributionByUserIdVerifyType New(string value) {
            switch (value) {
                case "less":
                    return VerifyContributionByUserIdVerifyType.Less;
                case "lessEqual":
                    return VerifyContributionByUserIdVerifyType.LessEqual;
                case "greater":
                    return VerifyContributionByUserIdVerifyType.Greater;
                case "greaterEqual":
                    return VerifyContributionByUserIdVerifyType.GreaterEqual;
                case "equal":
                    return VerifyContributionByUserIdVerifyType.Equal;
                case "notEqual":
                    return VerifyContributionByUserIdVerifyType.NotEqual;
            }
            return VerifyContributionByUserIdVerifyType.Less;
        }
    }
}
