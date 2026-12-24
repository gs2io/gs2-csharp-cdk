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
using Gs2Cdk.Gs2Account.Model.Enums;
using Gs2Cdk.Gs2Account.Model.Options;

namespace Gs2Cdk.Gs2Account.Model
{
    public class RevocationResult {
        private string scheduleKey;
        private string userId;
        private int type;
        private string typeString;
        private RevocationResultTrigger? trigger;
        private RevocationResultStatus? status;
        private int? attempts;
        private string attemptsString;
        private long requestedAt;
        private string requestedAtString;
        private string reason;
        private long? revision;
        private string revisionString;

        public RevocationResult(
            string scheduleKey,
            string userId,
            int type,
            RevocationResultTrigger trigger,
            RevocationResultStatus status,
            int? attempts,
            long requestedAt,
            RevocationResultOptions options = null
        ){
            this.scheduleKey = scheduleKey;
            this.userId = userId;
            this.type = type;
            this.trigger = trigger;
            this.status = status;
            this.attempts = attempts;
            this.requestedAt = requestedAt;
            this.reason = options?.reason;
            this.revision = options?.revision;
        }


        public RevocationResult(
            string scheduleKey,
            string userId,
            string type,
            RevocationResultTrigger trigger,
            RevocationResultStatus status,
            string attempts,
            string requestedAt,
            RevocationResultOptions options = null
        ){
            this.scheduleKey = scheduleKey;
            this.userId = userId;
            this.typeString = type;
            this.trigger = trigger;
            this.status = status;
            this.attemptsString = attempts;
            this.requestedAtString = requestedAt;
            this.reason = options?.reason;
            this.revision = options?.revision;
            this.revisionString = options?.revisionString;
        }

        public Dictionary<string, object> Properties(
        ){
            var properties = new Dictionary<string, object>();

            if (this.scheduleKey != null) {
                properties["scheduleKey"] = this.scheduleKey;
            }
            if (this.userId != null) {
                properties["userId"] = this.userId;
            }
            if (this.typeString != null) {
                properties["type"] = this.typeString;
            } else {
                if (this.type != null) {
                    properties["type"] = this.type;
                }
            }
            if (this.trigger != null) {
                properties["trigger"] = this.trigger.Value.Str(
                );
            }
            if (this.status != null) {
                properties["status"] = this.status.Value.Str(
                );
            }
            if (this.reason != null) {
                properties["reason"] = this.reason;
            }
            if (this.attemptsString != null) {
                properties["attempts"] = this.attemptsString;
            } else {
                if (this.attempts != null) {
                    properties["attempts"] = this.attempts;
                }
            }
            if (this.requestedAtString != null) {
                properties["requestedAt"] = this.requestedAtString;
            } else {
                if (this.requestedAt != null) {
                    properties["requestedAt"] = this.requestedAt;
                }
            }

            return properties;
        }

        public static RevocationResult FromProperties(
            Dictionary<string, object> properties
        ){
            var model = new RevocationResult(
                properties.TryGetValue("scheduleKey", out var scheduleKey) ? new Func<string>(() =>
                {
                    return (string) scheduleKey;
                })() : default,
                properties.TryGetValue("userId", out var userId) ? new Func<string>(() =>
                {
                    return (string) userId;
                })() : default,
                properties.TryGetValue("type", out var type) ? new Func<int>(() =>
                {
                    return type switch {
                        int v => v,
                        string v => int.Parse(v),
                        _ => 0
                    };
                })() : default,
                properties.TryGetValue("trigger", out var trigger) ? new Func<RevocationResultTrigger>(() =>
                {
                    return trigger switch {
                        RevocationResultTrigger e => e,
                        string s => RevocationResultTriggerExt.New(s),
                        _ => RevocationResultTrigger.DeleteTakeOver
                    };
                })() : default,
                properties.TryGetValue("status", out var status) ? new Func<RevocationResultStatus>(() =>
                {
                    return status switch {
                        RevocationResultStatus e => e,
                        string s => RevocationResultStatusExt.New(s),
                        _ => RevocationResultStatus.Revoked
                    };
                })() : default,
                properties.TryGetValue("attempts", out var attempts) ? new Func<int?>(() =>
                {
                    return attempts switch {
                        int v => v,
                        string v => int.Parse(v),
                        _ => 0
                    };
                })() : default,
                properties.TryGetValue("requestedAt", out var requestedAt) ? new Func<long>(() =>
                {
                    return requestedAt switch {
                        long v => v,
                        string v => long.Parse(v),
                        _ => 0
                    };
                })() : default,
                new RevocationResultOptions {
                    reason = properties.TryGetValue("reason", out var reason) ? (string)reason : null,
                    revision = new Func<long?>(() =>
                    {
                        return properties.TryGetValue("revision", out var revision) ? revision switch {
                            long v => v,
                            string v => long.Parse(v),
                            _ => null
                        } : null;
                    })()
                }
            );

            return model;
        }
    }
}
