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
using Gs2Cdk.Gs2SkillTree.Model;

namespace Gs2Cdk.Gs2SkillTree.StampSheet
{
    public class MarkResetByUserId : ConsumeAction {
        private string namespaceName;
        private string userId;
        private string propertyId;
        private long? expectedRevision;
        private string expectedRevisionString;
        private string timeOffsetToken;


        public MarkResetByUserId(
            string namespaceName,
            string propertyId,
            long? expectedRevision = null,
            string timeOffsetToken = null,
            string userId = "#{userId}"
        ){

            this.namespaceName = namespaceName;
            this.propertyId = propertyId;
            this.expectedRevision = expectedRevision;
            this.timeOffsetToken = timeOffsetToken;
            this.userId = userId;
        }


        public MarkResetByUserId(
            string namespaceName,
            string propertyId,
            string expectedRevision = null,
            string timeOffsetToken = null,
            string userId = "#{userId}"
        ){

            this.namespaceName = namespaceName;
            this.propertyId = propertyId;
            this.expectedRevisionString = expectedRevision;
            this.timeOffsetToken = timeOffsetToken;
            this.userId = userId;
        }

        public override Dictionary<string, object> Request(
        ){
            var properties = new Dictionary<string, object>();

            if (this.namespaceName != null) {
                properties["namespaceName"] = this.namespaceName;
            }
            if (this.userId != null) {
                properties["userId"] = this.userId;
            }
            if (this.propertyId != null) {
                properties["propertyId"] = this.propertyId;
            }
            if (this.expectedRevisionString != null) {
                properties["expectedRevision"] = this.expectedRevisionString;
            } else {
                if (this.expectedRevision != null) {
                    properties["expectedRevision"] = this.expectedRevision;
                }
            }
            if (this.timeOffsetToken != null) {
                properties["timeOffsetToken"] = this.timeOffsetToken;
            }

            return properties;
        }

        public static MarkResetByUserId FromProperties(Dictionary<string, object> properties) {
            try {
                return new MarkResetByUserId(
                    (string)properties["namespaceName"],
                    (string)properties["propertyId"],
                    new Func<long?>(() =>
                    {
                        return properties.TryGetValue("expectedRevision", out var expectedRevision) ? expectedRevision switch {
                            long v => (long)v,
                            int v => (long)v,
                            float v => (long)v,
                            double v => (long)v,
                            string v => long.Parse(v),
                            _ => 0
                        } : null;
                    })(),
                    new Func<string>(() =>
                    {
                        return properties.TryGetValue("timeOffsetToken", out var timeOffsetToken) ? timeOffsetToken as string : null;
                    })(),
                    new Func<string>(() =>
                    {
                        return properties.TryGetValue("userId", out var userId) ? userId as string : "#{userId}";
                    })()
                );
            } catch (Exception e) when (e is FormatException || e is OverflowException) {
                return new MarkResetByUserId(
                    properties["namespaceName"].ToString(),
                    properties["propertyId"].ToString(),
                    new Func<string>(() =>
                    {
                        return properties.TryGetValue("expectedRevision", out var expectedRevision) ? expectedRevision.ToString() : null;
                    })(),
                    new Func<string>(() =>
                    {
                        return properties.TryGetValue("timeOffsetToken", out var timeOffsetToken) ? timeOffsetToken.ToString() : null;
                    })(),
                    new Func<string>(() =>
                    {
                        return properties.TryGetValue("userId", out var userId) ? userId as string : "#{userId}";
                    })()
                );
            }
        }

        public override string Action() {
            return "Gs2SkillTree:MarkResetByUserId";
        }

        public static string StaticAction() {
            return "Gs2SkillTree:MarkResetByUserId";
        }
    }
}
