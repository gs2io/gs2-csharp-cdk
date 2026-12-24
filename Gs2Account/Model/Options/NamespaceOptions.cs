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
using Gs2Cdk.Gs2Account.Model;

namespace Gs2Cdk.Gs2Account.Model.Options
{
    public class NamespaceOptions {
        public string description;
        [System.Obsolete]
        public TransactionSetting transactionSetting;
        public TransactionSettingV2 transactionSettingV2;
        public bool? changePasswordIfTakeOver;
        public bool? differentUserIdForLoginAndDataRetention;
        public ScriptSetting createAccountScript;
        public ScriptSetting authenticationScript;
        public ScriptSetting createTakeOverScript;
        public ScriptSetting doTakeOverScript;
        public ScriptSetting banScript;
        public ScriptSetting unBanScript;
        public AccountDeletionSetting accountDeletionSetting;
        public ScriptSetting requestDeletionScript;
        public ScriptSetting cancelDeletionScript;
        public ScriptSetting executeDeletionScript;
        public RevocationSetting revocationSetting;
        public LogSetting logSetting;
    }
}

