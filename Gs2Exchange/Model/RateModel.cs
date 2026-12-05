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
using Gs2Cdk.Gs2Exchange.Model;
using Gs2Cdk.Gs2Exchange.Model.Enums;
using Gs2Cdk.Gs2Exchange.Model.Options;

namespace Gs2Cdk.Gs2Exchange.Model
{
    public class RateModel {
        private string name;
        private RateModelTimingType? timingType;
        private string metadata;
        private VerifyAction[] verifyActions;
        private ConsumeAction[] consumeActions;
        private int? lockTime;
        private string lockTimeString;
        private AcquireAction[] acquireActions;
        private RateModelCancelMode? cancelMode;
        private AcquireAction[] cancelAcquireActions;

        public RateModel(
            string name,
            RateModelTimingType timingType,
            RateModelOptions options = null
        ){
            this.name = name;
            this.timingType = timingType;
            this.metadata = options?.metadata;
            this.verifyActions = options?.verifyActions;
            this.consumeActions = options?.consumeActions;
            this.lockTime = options?.lockTime;
            this.acquireActions = options?.acquireActions;
            this.cancelMode = options?.cancelMode;
            this.cancelAcquireActions = options?.cancelAcquireActions;
        }

        public static RateModel TimingTypeIsImmediate(
            string name,
            RateModelTimingTypeIsImmediateOptions options = null
        ){
            return (new RateModel(
                name,
                RateModelTimingType.Immediate,
                new RateModelOptions {
                    metadata = options?.metadata,
                    verifyActions = options?.verifyActions,
                    consumeActions = options?.consumeActions,
                    acquireActions = options?.acquireActions,
                    cancelAcquireActions = options?.cancelAcquireActions,
                }
            ));
        }

        public static RateModel TimingTypeIsAwait(
            string name,
            int? lockTime,
            RateModelCancelMode cancelMode,
            RateModelTimingTypeIsAwaitOptions options = null
        ){
            return (new RateModel(
                name,
                RateModelTimingType.Await,
                new RateModelOptions {
                    lockTime = lockTime,
                    cancelMode = cancelMode,
                    metadata = options?.metadata,
                    verifyActions = options?.verifyActions,
                    consumeActions = options?.consumeActions,
                    acquireActions = options?.acquireActions,
                    cancelAcquireActions = options?.cancelAcquireActions,
                }
            ));
        }

        public static RateModel CancelModeIsDisabled(
            string name,
            RateModelTimingType timingType,
            RateModelCancelModeIsDisabledOptions options = null
        ){
            return (new RateModel(
                name,
                timingType,
                new RateModelOptions {
                    metadata = options?.metadata,
                    verifyActions = options?.verifyActions,
                    consumeActions = options?.consumeActions,
                    acquireActions = options?.acquireActions,
                    cancelAcquireActions = options?.cancelAcquireActions,
                }
            ));
        }

        public static RateModel CancelModeIsFixed(
            string name,
            RateModelTimingType timingType,
            RateModelCancelModeIsFixedOptions options = null
        ){
            return (new RateModel(
                name,
                timingType,
                new RateModelOptions {
                    metadata = options?.metadata,
                    verifyActions = options?.verifyActions,
                    consumeActions = options?.consumeActions,
                    acquireActions = options?.acquireActions,
                    cancelAcquireActions = options?.cancelAcquireActions,
                }
            ));
        }

        public static RateModel CancelModeIsRevert(
            string name,
            RateModelTimingType timingType,
            RateModelCancelModeIsRevertOptions options = null
        ){
            return (new RateModel(
                name,
                timingType,
                new RateModelOptions {
                    metadata = options?.metadata,
                    verifyActions = options?.verifyActions,
                    consumeActions = options?.consumeActions,
                    acquireActions = options?.acquireActions,
                    cancelAcquireActions = options?.cancelAcquireActions,
                }
            ));
        }

        public Dictionary<string, object> Properties(
        ){
            var properties = new Dictionary<string, object>();

            if (this.name != null) {
                properties["name"] = this.name;
            }
            if (this.metadata != null) {
                properties["metadata"] = this.metadata;
            }
            if (this.verifyActions != null) {
                properties["verifyActions"] = this.verifyActions.Select(v => v?.Properties(
                        )).ToList();
            }
            if (this.consumeActions != null) {
                properties["consumeActions"] = this.consumeActions.Select(v => v?.Properties(
                        )).ToList();
            }
            if (this.timingType != null) {
                properties["timingType"] = this.timingType.Value.Str(
                );
            }
            if (this.lockTimeString != null) {
                properties["lockTime"] = this.lockTimeString;
            } else {
                if (this.lockTime != null) {
                    properties["lockTime"] = this.lockTime;
                }
            }
            if (this.acquireActions != null) {
                properties["acquireActions"] = this.acquireActions.Select(v => v?.Properties(
                        )).ToList();
            }
            if (this.cancelMode != null) {
                properties["cancelMode"] = this.cancelMode.Value.Str(
                );
            }
            if (this.cancelAcquireActions != null) {
                properties["cancelAcquireActions"] = this.cancelAcquireActions.Select(v => v?.Properties(
                        )).ToList();
            }

            return properties;
        }

        public static RateModel FromProperties(
            Dictionary<string, object> properties
        ){
            var model = new RateModel(
                properties.TryGetValue("name", out var name) ? new Func<string>(() =>
                {
                    return (string) name;
                })() : default,
                properties.TryGetValue("timingType", out var timingType) ? new Func<RateModelTimingType>(() =>
                {
                    return timingType switch {
                        RateModelTimingType e => e,
                        string s => RateModelTimingTypeExt.New(s),
                        _ => RateModelTimingType.Immediate
                    };
                })() : default,
                new RateModelOptions {
                    metadata = properties.TryGetValue("metadata", out var metadata) ? (string)metadata : null,
                    verifyActions = properties.TryGetValue("verifyActions", out var verifyActions) ? new Func<VerifyAction[]>(() =>
                    {
                        return verifyActions switch {
                            VerifyAction[] v => v,
                            List<VerifyAction> v => v.ToArray(),
                            Dictionary<string, object>[] v => v.Select(VerifyAction.FromProperties).ToArray(),
                            List<Dictionary<string, object>> v => v.Select(VerifyAction.FromProperties).ToArray(),
                            _ => null
                        };
                    })() : null,
                    consumeActions = properties.TryGetValue("consumeActions", out var consumeActions) ? new Func<ConsumeAction[]>(() =>
                    {
                        return consumeActions switch {
                            ConsumeAction[] v => v,
                            List<ConsumeAction> v => v.ToArray(),
                            Dictionary<string, object>[] v => v.Select(ConsumeAction.FromProperties).ToArray(),
                            List<Dictionary<string, object>> v => v.Select(ConsumeAction.FromProperties).ToArray(),
                            _ => null
                        };
                    })() : null,
                    lockTime = new Func<int?>(() =>
                    {
                        return properties.TryGetValue("lockTime", out var lockTime) ? lockTime switch {
                            int v => v,
                            string v => int.Parse(v),
                            _ => null
                        } : null;
                    })(),
                    acquireActions = properties.TryGetValue("acquireActions", out var acquireActions) ? new Func<AcquireAction[]>(() =>
                    {
                        return acquireActions switch {
                            AcquireAction[] v => v,
                            List<AcquireAction> v => v.ToArray(),
                            Dictionary<string, object>[] v => v.Select(AcquireAction.FromProperties).ToArray(),
                            List<Dictionary<string, object>> v => v.Select(AcquireAction.FromProperties).ToArray(),
                            _ => null
                        };
                    })() : null,
                    cancelMode = properties.TryGetValue("cancelMode", out var cancelMode) ? RateModelCancelModeExt.New(cancelMode as string) : null,
                    cancelAcquireActions = properties.TryGetValue("cancelAcquireActions", out var cancelAcquireActions) ? new Func<AcquireAction[]>(() =>
                    {
                        return cancelAcquireActions switch {
                            AcquireAction[] v => v,
                            List<AcquireAction> v => v.ToArray(),
                            Dictionary<string, object>[] v => v.Select(AcquireAction.FromProperties).ToArray(),
                            List<Dictionary<string, object>> v => v.Select(AcquireAction.FromProperties).ToArray(),
                            _ => null
                        };
                    })() : null
                }
            );

            return model;
        }
    }
}
