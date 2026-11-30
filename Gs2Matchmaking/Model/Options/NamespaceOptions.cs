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
using Gs2Cdk.Core.Func;
using Gs2Cdk.Gs2Matchmaking.Model;
using Gs2Cdk.Gs2Matchmaking.Model.Enums;

namespace Gs2Cdk.Gs2Matchmaking.Model.Options
{
    public class NamespaceOptions {
        public string description;
        [System.Obsolete]
        public TransactionSetting transactionSetting;
        public TransactionSettingV2 transactionSettingV2;
        public bool? enableRating;
        public NamespaceEnableDisconnectDetection? enableDisconnectDetection;
        public int? disconnectDetectionTimeoutSeconds;
        public NamespaceCreateGatheringTriggerType? createGatheringTriggerType;
        public string createGatheringTriggerRealtimeNamespaceId;
        public string createGatheringTriggerScriptId;
        public NamespaceCompleteMatchmakingTriggerType? completeMatchmakingTriggerType;
        public string completeMatchmakingTriggerRealtimeNamespaceId;
        public string completeMatchmakingTriggerScriptId;
        public NamespaceEnableCollaborateSeasonRating? enableCollaborateSeasonRating;
        public string collaborateSeasonRatingNamespaceId;
        public int? collaborateSeasonRatingTtl;
        public NamespaceEnableCollaborateChat? enableCollaborateChat;
        public string collaborateChatNamespaceId;
        public ScriptSetting changeRatingScript;
        public NotificationSetting joinNotification;
        public NotificationSetting leaveNotification;
        public NotificationSetting completeNotification;
        public NotificationSetting changeRatingNotification;
        public LogSetting logSetting;
    }
}

