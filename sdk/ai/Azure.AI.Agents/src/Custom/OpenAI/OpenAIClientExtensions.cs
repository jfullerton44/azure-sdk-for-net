// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using OpenAI;
using OpenAI.Conversations;
using OpenAI.Responses;

#pragma warning disable CS0618

namespace Azure.AI.Projects.OpenAI;

public static partial class OpenAIClientExtensions
{
    extension(OpenAIClient client)
    {
        public ConversationClient Conversations
            => (client as ProjectOpenAIClient)?.Conversations
                ?? client.GetConversationClient();

        public OpenAIResponseClient Responses
            => (client as ProjectOpenAIClient)?.Responses
                ?? client.GetOpenAIResponseClient(model: "undefined_by_sdk");
    }
}
