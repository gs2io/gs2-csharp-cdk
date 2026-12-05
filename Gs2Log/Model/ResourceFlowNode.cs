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
using Gs2Cdk.Gs2Log.Model;
using Gs2Cdk.Gs2Log.Model.Enums;
using Gs2Cdk.Gs2Log.Model.Options;

namespace Gs2Cdk.Gs2Log.Model
{
    public class ResourceFlowNode {
        private int column;
        private string columnString;
        private ResourceFlowNodeKind? kind;
        private string key;

        public ResourceFlowNode(
            int column,
            ResourceFlowNodeKind kind,
            ResourceFlowNodeOptions options = null
        ){
            this.column = column;
            this.kind = kind;
            this.key = options?.key;
        }


        public ResourceFlowNode(
            string column,
            ResourceFlowNodeKind kind,
            ResourceFlowNodeOptions options = null
        ){
            this.columnString = column;
            this.kind = kind;
            this.key = options?.key;
        }

        public Dictionary<string, object> Properties(
        ){
            var properties = new Dictionary<string, object>();

            if (this.columnString != null) {
                properties["column"] = this.columnString;
            } else {
                if (this.column != null) {
                    properties["column"] = this.column;
                }
            }
            if (this.kind != null) {
                properties["kind"] = this.kind.Value.Str(
                );
            }
            if (this.key != null) {
                properties["key"] = this.key;
            }

            return properties;
        }

        public static ResourceFlowNode FromProperties(
            Dictionary<string, object> properties
        ){
            var model = new ResourceFlowNode(
                properties.TryGetValue("column", out var column) ? new Func<int>(() =>
                {
                    return column switch {
                        int v => v,
                        string v => int.Parse(v),
                        _ => 0
                    };
                })() : default,
                properties.TryGetValue("kind", out var kind) ? new Func<ResourceFlowNodeKind>(() =>
                {
                    return kind switch {
                        ResourceFlowNodeKind e => e,
                        string s => ResourceFlowNodeKindExt.New(s),
                        _ => ResourceFlowNodeKind.Pivot
                    };
                })() : default,
                new ResourceFlowNodeOptions {
                    key = properties.TryGetValue("key", out var key) ? (string)key : null
                }
            );

            return model;
        }
    }
}
