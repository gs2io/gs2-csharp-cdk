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
using System.Collections.Generic;
using System.Linq;

using Gs2Cdk.Core.Func;
using Gs2Cdk.Core.Model;
using Gs2Cdk.Gs2GlobalCounter.Model;
using Gs2Cdk.Gs2GlobalCounter.StampSheet;
using Gs2Cdk.Gs2GlobalCounter.StampSheet.Enums;

namespace Gs2Cdk.Gs2GlobalCounter.Ref
{
    public class NamespaceRef {
        private string namespaceName;

        public NamespaceRef(
            string namespaceName
        ){
            this.namespaceName = namespaceName;
        }

        public CounterModelRef CounterModel(
            string counterName
        ){
            return (new CounterModelRef(
                this.namespaceName,
                counterName
            ));
        }

        public IncreaseByUserId Increase(
            string counterName,
            long value,
            string targetId = null,
            string userId = "#{userId}"
        ){
            return (new IncreaseByUserId(
                this.namespaceName,
                counterName,
                value,
                targetId,
                userId
            ));
        }

        public CountUpByUserId CountUp(
            string counterName,
            string targetId = null,
            long? countUpValue = null,
            string userId = "#{userId}"
        ){
            return (new CountUpByUserId(
                this.namespaceName,
                counterName,
                targetId,
                countUpValue,
                userId
            ));
        }

        public DecreaseByUserId Decrease(
            string counterName,
            long value,
            string targetId = null,
            string userId = "#{userId}"
        ){
            return (new DecreaseByUserId(
                this.namespaceName,
                counterName,
                value,
                targetId,
                userId
            ));
        }

        public MarkReceivedByUserId MarkReceived(
            string counterName,
            long threshold,
            string targetId = null,
            long? season = null,
            string userId = "#{userId}"
        ){
            return (new MarkReceivedByUserId(
                this.namespaceName,
                counterName,
                threshold,
                targetId,
                season,
                userId
            ));
        }

        public VerifyCounterValueByUserId VerifyCounterValue(
            string counterName,
            VerifyCounterValueByUserIdVerifyType verifyType,
            string targetId = null,
            long? value = null,
            bool? multiplyValueSpecifyingQuantity = null,
            string userId = "#{userId}"
        ){
            return (new VerifyCounterValueByUserId(
                this.namespaceName,
                counterName,
                verifyType,
                targetId,
                value,
                multiplyValueSpecifyingQuantity,
                userId
            ));
        }

        public VerifyContributionByUserId VerifyContribution(
            string counterName,
            VerifyContributionByUserIdVerifyType verifyType,
            string targetId = null,
            long? value = null,
            bool? multiplyValueSpecifyingQuantity = null,
            string userId = "#{userId}"
        ){
            return (new VerifyContributionByUserId(
                this.namespaceName,
                counterName,
                verifyType,
                targetId,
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
                    this.namespaceName
                }
            )).Str(
            );
        }
    }
}
