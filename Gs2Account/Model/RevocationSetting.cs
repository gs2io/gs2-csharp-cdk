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
using Gs2Cdk.Gs2Account.Model;
using Gs2Cdk.Gs2Account.Model.Options;

namespace Gs2Cdk.Gs2Account.Model
{
    public class RevocationSetting {
        private bool? revokeOnDeleteTakeOver;
        private string revokeOnDeleteTakeOverString;
        private bool? revokeOnDeleteAccount;
        private string revokeOnDeleteAccountString;

        public RevocationSetting(
            bool? revokeOnDeleteTakeOver,
            bool? revokeOnDeleteAccount,
            RevocationSettingOptions options = null
        ){
            this.revokeOnDeleteTakeOver = revokeOnDeleteTakeOver;
            this.revokeOnDeleteAccount = revokeOnDeleteAccount;
        }


        public RevocationSetting(
            string revokeOnDeleteTakeOver,
            string revokeOnDeleteAccount,
            RevocationSettingOptions options = null
        ){
            this.revokeOnDeleteTakeOverString = revokeOnDeleteTakeOver;
            this.revokeOnDeleteAccountString = revokeOnDeleteAccount;
        }

        public Dictionary<string, object> Properties(
        ){
            var properties = new Dictionary<string, object>();

            if (this.revokeOnDeleteTakeOverString != null) {
                properties["revokeOnDeleteTakeOver"] = this.revokeOnDeleteTakeOverString;
            } else {
                if (this.revokeOnDeleteTakeOver != null) {
                    properties["revokeOnDeleteTakeOver"] = this.revokeOnDeleteTakeOver;
                }
            }
            if (this.revokeOnDeleteAccountString != null) {
                properties["revokeOnDeleteAccount"] = this.revokeOnDeleteAccountString;
            } else {
                if (this.revokeOnDeleteAccount != null) {
                    properties["revokeOnDeleteAccount"] = this.revokeOnDeleteAccount;
                }
            }

            return properties;
        }

        public static RevocationSetting FromProperties(
            Dictionary<string, object> properties
        ){
            var model = new RevocationSetting(
                properties.TryGetValue("revokeOnDeleteTakeOver", out var revokeOnDeleteTakeOver) ? new Func<bool?>(() =>
                {
                    return revokeOnDeleteTakeOver switch {
                        bool v => v,
                        string v => bool.Parse(v),
                        _ => false
                    };
                })() : default,
                properties.TryGetValue("revokeOnDeleteAccount", out var revokeOnDeleteAccount) ? new Func<bool?>(() =>
                {
                    return revokeOnDeleteAccount switch {
                        bool v => v,
                        string v => bool.Parse(v),
                        _ => false
                    };
                })() : default,
                new RevocationSettingOptions {
                }
            );

            return model;
        }
    }
}
