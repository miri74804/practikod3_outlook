using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace OutlookBridge
{
    public class ApiServer
    {
        private readonly HttpListener _listener;
        private readonly OutlookService _outlookService;

        public ApiServer()
        {
            _listener = new HttpListener();
            _listener.Prefixes.Add("http://localhost:5000/");
            _outlookService = new OutlookService();
        }

        public async Task Start()
        {
            _listener.Start();

            while (true)
            {
                try
                {
                    var context = await _listener.GetContextAsync();
                    _ = Task.Run(() => HandleRequest(context));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Error: {ex.Message}");
                }
            }
        }

        private async Task HandleRequest(HttpListenerContext context)
        {
            // CORS Headers
            context.Response.AddHeader("Access-Control-Allow-Origin", "*");
            context.Response.AddHeader("Access-Control-Allow-Methods", "POST, OPTIONS");
            context.Response.AddHeader("Access-Control-Allow-Headers", "Content-Type");

            // Handle OPTIONS (preflight)
            if (context.Request.HttpMethod == "OPTIONS")
            {
                context.Response.StatusCode = 200;
                context.Response.Close();
                return;
            }

            // Handle POST
            if (context.Request.HttpMethod == "POST" &&
                context.Request.Url.AbsolutePath == "/create-drafts")
            {
                await HandleCreateDrafts(context);
            }
            else
            {
                context.Response.StatusCode = 404;
                context.Response.Close();
            }
        }

        private async Task HandleCreateDrafts(HttpListenerContext context)
        {
            try
            {
                // Read request body
                using var reader = new StreamReader(context.Request.InputStream);
                string json = await reader.ReadToEndAsync();

                var request = JsonConvert.DeserializeObject<DraftRequest>(json);

                Console.WriteLine($"📧 Creating drafts for {request.Recipients.Length} recipient(s)");

                // Create drafts
                _outlookService.CreateDrafts(request);

                // Send success response
                var response = new { success = true, message = "Drafts created successfully" };
                await SendJsonResponse(context, response);

                Console.WriteLine("✅ Drafts created successfully\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                var response = new { success = false, error = ex.Message };
                await SendJsonResponse(context, response, 500);
            }
        }

        private async Task SendJsonResponse(HttpListenerContext context, object data, int statusCode = 200)
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            string json = JsonConvert.SerializeObject(data);
            byte[] buffer = Encoding.UTF8.GetBytes(json);

            await context.Response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
            context.Response.Close();
        }
    }

    // Request model
    public class DraftRequest
    {
        public string Subject { get; set; }
        public string[] Recipients { get; set; }
        public string Body { get; set; }
        public AttachmentData Attachment { get; set; }
    }

    public class AttachmentData
    {
        public string Name { get; set; }
        public string Content { get; set; } // Base64
    }
}