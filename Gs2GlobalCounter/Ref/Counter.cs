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
 * deny overwrite
 */
using System.Collections.Generic;
using System.Linq;

using Gs2Cdk.Core.Func;
using Gs2Cdk.Core.Model;
using Gs2Cdk.Gs2GlobalCounter.Model;
using Gs2Cdk.Gs2GlobalCounter.StampSheet;
using Gs2Cdk.Gs2GlobalCounter.StampSheet.Enums;

namespace Gs2Cdk.Gs2GlobalCounter.Ref
{
    public class CounterRef {
        private string namespaceName;
        private string counterName;
        private string targetId;
        private long season;

        public CounterRef(
            string namespaceName,
            string counterName,
            string targetId,
            long season
        ){
            this.namespaceName = namespaceName;
            this.counterName = counterName;
            this.targetId = targetId;
            this.season = season;
        }

        public VerifyCounterValueByUserId VerifyCounterValue(
            VerifyCounterValueByUserIdVerifyType verifyType,
            long? value = null,
            bool? multiplyValueSpecifyingQuantity = null,
            string userId = "#{userId}"
        ){
            return (new VerifyCounterValueByUserId(
                this.namespaceName,
                this.counterName,
                verifyType,
                this.targetId,
                value,
                multiplyValueSpecifyingQuantity,
                userId
            ));
        }

        public string Grn(
        ){
            return (new Join(
                ":",
                new []
                {
                    "grn",
                    "gs2",
                    GetAttr.Region(
                    ).Str(
                    ),
                    GetAttr.OwnerId(
                    ).Str(
                    ),
                    "globalCounter",
                    this.namespaceName,
                    "counter",
                    this.counterName,
                    this.targetId,
                    this.season.ToString()
                }
            )).Str(
            );
        }
    }
}
