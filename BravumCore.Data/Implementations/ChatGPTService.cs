using System;
using System.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;
using BravumCore.Data.Interfaces;
using OpenAI_API;
using OpenAI_API.Completions;

namespace BravumCore.Data.Implementations
{
    public class ChatGPTService : IChatGPTService
    {
        private static ChatGPTService instance;
        private ChatGPTService()
        {
        }
        public static ChatGPTService Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new ChatGPTService();
                }
                return instance;
            }
        }

        public async Task<string> Execute(string text)
        {
            try
            {
                string apiKey = ConfigurationManager.AppSettings["OpenAIKey"];
                var client = new OpenAIAPI(apiKey);

                // Mensaje de sistema
                var mensajeSistema = "You will be provided with a block of text about food, and your task is to extract a list of keywords related to food from it.";

                // Texto para extraer palabras clave
                var texto = mensajeSistema + Environment.NewLine + text;

                // Configurar solicitud
                var request = new CompletionRequest
                {
                    Model = "gpt-4o",
                    Prompt = texto,
                    Temperature = 0.5,
                    MaxTokens = 64,
                    TopP = 1
                };

                // Enviar solicitud
                var completions = await client.Completions.CreateCompletionAsync(request);

                // Obtener palabras clave de la respuesta
                var keywords = completions.Completions[0].Text.Split(',');

                // Imprimir palabras clave
                Console.WriteLine("Palabras clave:");
                foreach (var keyword in keywords)
                {
                    Console.WriteLine(keyword);
                }

                return "Lo siento, algo salió mal.";
            }catch(Exception ex)
            {
                return "Lo siento, algo salió mal.";
            }
        }

    }
}

