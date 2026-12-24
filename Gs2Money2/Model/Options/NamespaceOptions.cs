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
using Gs2Cdk.Gs2Money2.Model;
using Gs2Cdk.Gs2Money2.Model.Enums;

namespace Gs2Cdk.Gs2Money2.Model.Options
{
    public class NamespaceOptions {
        public string description;
        [System.Obsolete]
        public TransactionSetting transactionSetting;
        public TransactionSettingV2 transactionSettingV2;
        public ScriptSetting depositBalanceScript;
        public ScriptSetting withdrawBalanceScript;
        public ScriptSetting verifyReceiptScript;
        public string subscribeScript;
        public string renewScript;
        public string unsubscribeScript;
        public ScriptSetting takeOverScript;
        public string refundScript;
        public NotificationSetting changeSubscriptionStatusNotification;
        public LogSetting logSetting;
    }
}

