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
using Gs2Cdk.Gs2Formation.Model;
using Gs2Cdk.Gs2Formation.Model.Enums;
using Gs2Cdk.Gs2Formation.Model.Options;

namespace Gs2Cdk.Gs2Formation.Model
{
    public class FormModel {
        private string name;
        private SlotModel[] slots;
        private FormModelEnableUniquePropertyId? enableUniquePropertyId;
        private string metadata;
        private string uniquePropertyIdRegex;

        public FormModel(
            string name,
            SlotModel[] slots,
            FormModelEnableUniquePropertyId enableUniquePropertyId,
            FormModelOptions options = null
        ){
            this.name = name;
            this.slots = slots;
            this.enableUniquePropertyId = enableUniquePropertyId;
            this.metadata = options?.metadata;
            this.uniquePropertyIdRegex = options?.uniquePropertyIdRegex;
        }

        public static FormModel EnableUniquePropertyIdIsEnable(
            string name,
            SlotModel[] slots,
            FormModelEnableUniquePropertyIdIsEnableOptions options = null
        ){
            return (new FormModel(
                name,
                slots,
                FormModelEnableUniquePropertyId.Enable,
                new FormModelOptions {
                    metadata = options?.metadata,
                    uniquePropertyIdRegex = options?.uniquePropertyIdRegex,
                }
            ));
        }

        public static FormModel EnableUniquePropertyIdIsDisable(
            string name,
            SlotModel[] slots,
            FormModelEnableUniquePropertyIdIsDisableOptions options = null
        ){
            return (new FormModel(
                name,
                slots,
                FormModelEnableUniquePropertyId.Disable,
                new FormModelOptions {
                    metadata = options?.metadata,
                    uniquePropertyIdRegex = options?.uniquePropertyIdRegex,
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
            if (this.slots != null) {
                properties["slots"] = this.slots.Select(v => v?.Properties(
                        )).ToList();
            }
            if (this.enableUniquePropertyId != null) {
                properties["enableUniquePropertyId"] = this.enableUniquePropertyId.Value.Str(
                );
            }
            if (this.uniquePropertyIdRegex != null) {
                properties["uniquePropertyIdRegex"] = this.uniquePropertyIdRegex;
            }

            return properties;
        }

        public static FormModel FromProperties(
            Dictionary<string, object> properties
        ){
            var model = new FormModel(
                properties.TryGetValue("name", out var name) ? new Func<string>(() =>
                {
                    return (string) name;
                })() : default,
                properties.TryGetValue("slots", out var slots) ? new Func<SlotModel[]>(() =>
                {
                    return slots switch {
                        Dictionary<string, object>[] v => v.Select(SlotModel.FromProperties).ToArray(),
                        Dictionary<string, object> v => new []{ SlotModel.FromProperties(v) },
                        List<Dictionary<string, object>> v => v.Select(SlotModel.FromProperties).ToArray(),
                        object[] v => v.Select(v2 => v2 as SlotModel).ToArray(),
                        { } v => new []{ v as SlotModel },
                        _ => null
                    };
                })() : null,
                properties.TryGetValue("enableUniquePropertyId", out var enableUniquePropertyId) ? new Func<FormModelEnableUniquePropertyId>(() =>
                {
                    return enableUniquePropertyId switch {
                        FormModelEnableUniquePropertyId e => e,
                        string s => FormModelEnableUniquePropertyIdExt.New(s),
                        _ => FormModelEnableUniquePropertyId.Enable
                    };
                })() : default,
                new FormModelOptions {
                    metadata = properties.TryGetValue("metadata", out var metadata) ? (string)metadata : null,
                    uniquePropertyIdRegex = properties.TryGetValue("uniquePropertyIdRegex", out var uniquePropertyIdRegex) ? (string)uniquePropertyIdRegex : null
                }
            );

            return model;
        }
    }
}
