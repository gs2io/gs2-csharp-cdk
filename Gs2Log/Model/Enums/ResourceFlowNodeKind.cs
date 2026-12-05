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


namespace Gs2Cdk.Gs2Log.Model.Enums
{
    
    public enum ResourceFlowNodeKind {
        Pivot,
        Resource,
        Process,
        ResourceGroup,
        ProcessGroup,
        Other,
        Nothing,
        Balance,
        Context,
        ContextGroup
    }

    public static class ResourceFlowNodeKindExt
    {
        public static string Str(this ResourceFlowNodeKind self) {
            switch (self) {
                case ResourceFlowNodeKind.Pivot:
                    return "pivot";
                case ResourceFlowNodeKind.Resource:
                    return "resource";
                case ResourceFlowNodeKind.Process:
                    return "process";
                case ResourceFlowNodeKind.ResourceGroup:
                    return "resourceGroup";
                case ResourceFlowNodeKind.ProcessGroup:
                    return "processGroup";
                case ResourceFlowNodeKind.Other:
                    return "other";
                case ResourceFlowNodeKind.Nothing:
                    return "nothing";
                case ResourceFlowNodeKind.Balance:
                    return "balance";
                case ResourceFlowNodeKind.Context:
                    return "context";
                case ResourceFlowNodeKind.ContextGroup:
                    return "contextGroup";
            }
            return "unknown";
        }

        public static ResourceFlowNodeKind New(string value) {
            switch (value) {
                case "pivot":
                    return ResourceFlowNodeKind.Pivot;
                case "resource":
                    return ResourceFlowNodeKind.Resource;
                case "process":
                    return ResourceFlowNodeKind.Process;
                case "resourceGroup":
                    return ResourceFlowNodeKind.ResourceGroup;
                case "processGroup":
                    return ResourceFlowNodeKind.ProcessGroup;
                case "other":
                    return ResourceFlowNodeKind.Other;
                case "nothing":
                    return ResourceFlowNodeKind.Nothing;
                case "balance":
                    return ResourceFlowNodeKind.Balance;
                case "context":
                    return ResourceFlowNodeKind.Context;
                case "contextGroup":
                    return ResourceFlowNodeKind.ContextGroup;
            }
            return ResourceFlowNodeKind.Pivot;
        }
    }
}
