// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.AI.Agents;

namespace Azure.AI.Projects.OpenAI;

[CodeGenType("UpdateConversationRequest")]
public partial class AgentConversationUpdateOptions
{
    /// <summary> Initializes a new instance of <see cref="AgentConversationUpdateOptions"/>. </summary>
    public AgentConversationUpdateOptions()
    {
        Metadata = new ChangeTrackingDictionary<string, string>();
    }
}
