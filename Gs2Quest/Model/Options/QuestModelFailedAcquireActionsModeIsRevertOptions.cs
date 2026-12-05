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

using Gs2Cdk.Core.Model;
using Gs2Cdk.Gs2Quest.Model;
using Gs2Cdk.Gs2Quest.Model.Enums;

namespace Gs2Cdk.Gs2Quest.Model.Options
{
    public class QuestModelFailedAcquireActionsModeIsRevertOptions {
        public string metadata;
        public string challengePeriodEventId;
        public AcquireAction[] firstCompleteAcquireActions;
        public VerifyAction[] verifyActions;
        public ConsumeAction[] consumeActions;
        public AcquireAction[] failedAcquireActions;
        public string[] premiseQuestNames;
    }
}
