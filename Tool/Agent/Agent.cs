using AIBridger.Tool.Agent.BeamRequest.ColumnPierRequest;
using AIBridger.Tool.Agent.BeamRequest.TbeamRequest;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using Newtonsoft.Json;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.IO;
using System.Reflection;
using Application = Autodesk.AutoCAD.ApplicationServices.Application;

namespace AIBridger.Tool.Agent
{
    public class Agent
    {
        private readonly ChatClient _chatClient;

        private readonly ChatCompletionOptions _chatCompletionOptions;

        public Agent()
        {

            string apiKey = "you-api-key";
            string model = "deepseek-flash";
            string url = "https://api.deepseek.com";

            _chatClient = new ChatClient(
                model,
                new ApiKeyCredential(apiKey),
                new OpenAIClientOptions { Endpoint = new Uri(url) }
                );

            _chatCompletionOptions = new()
            {
                Tools = 
                { 
                    TbeamRequestTool.AddTbeamRequestChatTool(),
                    ColumnPierRequestTool.AddColumnPierRequestChatTool(),
                }
            };
        }

        public async Task Chat(Document document, string message)
        {
            Editor editor = document.Editor;
            if (string.IsNullOrEmpty(message))
            {
                return;
            }

            List<ChatMessage> messages = [new SystemChatMessage("你是一个CAD绘图助手"), new UserChatMessage(message)];

            ChatCompletion chatCompletion = await _chatClient.CompleteChatAsync(messages, _chatCompletionOptions);

            if (chatCompletion.FinishReason == ChatFinishReason.ToolCalls)
            {
                foreach (ChatToolCall toolCall in chatCompletion.ToolCalls)
                {
                    switch (toolCall.FunctionName)
                    {
                        case "add_tbeam":
                        string argument = toolCall.FunctionArguments.ToString();
                        await TbeamRequestTool.AddTbeamRequestHandler(document, argument);
                        break;
                        case "add_column_pier":
                        string argument1 = toolCall.FunctionArguments.ToString();
                        await ColumnPierRequestTool.AddColumnPierRequestHandler(document, argument1);
                        break;
                    }
                }
            }
            else
            {
                editor.WriteMessage($"{chatCompletion.Content[0].Text}\n");
            }
            string? cost = chatCompletion.Usage.TotalTokenCount.ToString();
            editor.WriteMessage($"本次对话消耗{cost}token\n");
        }
    }
}