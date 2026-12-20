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
 * deny overwrite
 */
using System.Collections.Generic;
using System.Linq;

using Gs2Cdk.Core.Func;
using Gs2Cdk.Core.Model;
using Gs2Cdk.Gs2GlobalCounter.Model;

namespace Gs2Cdk.Gs2GlobalCounter.Ref
{
    public class CounterShardRef {
        private string namespaceName;
        private string counterName;
        private string targetId;
        private long season;
        private long generation;
        private int shardIndex;

        public CounterShardRef(
            string namespaceName,
            string counterName,
            string targetId,
            long season,
            long generation,
            int shardIndex
        ){
            this.namespaceName = namespaceName;
            this.counterName = counterName;
            this.targetId = targetId;
            this.season = season;
            this.generation = generation;
            this.shardIndex = shardIndex;
        }

        public string Grn(
        ){
            return (new Join(
                ":",
                new []
                {
                    "grn",
                    "gs2",
                    GetAttr.Region(
                    ).Str(
                    ),
                    GetAttr.OwnerId(
                    ).Str(
                    ),
                    "globalCounter",
                    this.namespaceName,
                    "counter",
                    this.counterName,
                    this.targetId,
                    this.season.ToString(),
                    "shard",
                    this.generation.ToString(),
                    this.shardIndex.ToString()
                }
            )).Str(
            );
        }
    }
}
