using System;
using System.IO;
using System.Diagnostics;
using System.Text;

namespace OutlookBridge
{
    public class OutlookService
    {
        public void CreateDrafts(DraftRequest request)
        {
            try
            {
                Console.WriteLine($"📧 Creating {request.Recipients.Length} draft file(s)...");

                // Create output folder on Desktop
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string outputFolder = Path.Combine(desktopPath, "OutlookDrafts_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
                Directory.CreateDirectory(outputFolder);

                Console.WriteLine($"📁 Output folder: {outputFolder}");

                // Save attachment temporarily if exists
                string tempFilePath = null;
                if (request.Attachment != null && !string.IsNullOrEmpty(request.Attachment.Content))
                {
                    Console.WriteLine($"📎 Processing attachment: {request.Attachment.Name}");
                    tempFilePath = SaveAttachmentToOutput(request.Attachment, outputFolder);
                }

                // Create draft for each recipient
                int draftCount = 0;
                foreach (var recipient in request.Recipients)
                {
                    draftCount++;
                    Console.WriteLine($"✉️  Creating draft {draftCount}/{request.Recipients.Length} for: {recipient}");
                    CreateMsgDraft(request, recipient, tempFilePath, outputFolder, draftCount);
                }

                Console.WriteLine($"\n✅ SUCCESS! {draftCount} draft file(s) created!");
                Console.WriteLine($"📂 Location: {outputFolder}");
                Console.WriteLine($"💡 Double-click any file to open in Outlook\n");

                // Open folder automatically
                try
                {
                    Process.Start("explorer.exe", outputFolder);
                    Console.WriteLine("📂 Folder opened automatically");
                }
                catch
                {
                    Console.WriteLine("⚠️  Could not open folder automatically");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                throw;
            }
        }

        private void CreateMsgDraft(DraftRequest request, string recipient, string attachmentPath, string outputFolder, int index)
        {
            try
            {
                // Create comprehensive .eml file with proper headers
                StringBuilder emlContent = new StringBuilder();

                // Headers
                emlContent.AppendLine($"To: {recipient}");
                emlContent.AppendLine($"Subject: {request.Subject}");
                emlContent.AppendLine("MIME-Version: 1.0");

                if (!string.IsNullOrEmpty(attachmentPath))
                {
                    // Multipart with attachment
                    string boundary = "----=_NextPart_" + Guid.NewGuid().ToString("N");
                    emlContent.AppendLine($"Content-Type: multipart/mixed; boundary=\"{boundary}\"");
                    emlContent.AppendLine();
                    emlContent.AppendLine($"--{boundary}");
                    emlContent.AppendLine("Content-Type: text/plain; charset=\"utf-8\"");
                    emlContent.AppendLine("Content-Transfer-Encoding: 8bit");
                    emlContent.AppendLine();
                    emlContent.AppendLine(request.Body);
                    emlContent.AppendLine();
                    emlContent.AppendLine($"--{boundary}");
                    emlContent.AppendLine($"Content-Type: application/octet-stream; name=\"{Path.GetFileName(attachmentPath)}\"");
                    emlContent.AppendLine("Content-Transfer-Encoding: base64");
                    emlContent.AppendLine($"Content-Disposition: attachment; filename=\"{Path.GetFileName(attachmentPath)}\"");
                    emlContent.AppendLine();

                    // Add attachment as base64
                    byte[] attachmentBytes = File.ReadAllBytes(attachmentPath);
                    string base64 = Convert.ToBase64String(attachmentBytes);
                    // Split into 76-character lines as per RFC
                    for (int i = 0; i < base64.Length; i += 76)
                    {
                        int length = Math.Min(76, base64.Length - i);
                        emlContent.AppendLine(base64.Substring(i, length));
                    }

                    emlContent.AppendLine($"--{boundary}--");
                }
                else
                {
                    // Simple text email
                    emlContent.AppendLine("Content-Type: text/plain; charset=\"utf-8\"");
                    emlContent.AppendLine("Content-Transfer-Encoding: 8bit");
                    emlContent.AppendLine();
                    emlContent.AppendLine(request.Body);
                }

                // Save .eml file
                string safeRecipient = recipient.Replace("@", "_at_").Replace(".", "_");
                string fileName = $"Draft_{index:D2}_{safeRecipient}.eml";
                string filePath = Path.Combine(outputFolder, fileName);

                File.WriteAllText(filePath, emlContent.ToString(), Encoding.UTF8);

                Console.WriteLine($"   ✅ Saved: {fileName}");

                // Create a helpful README file
                if (index == 1)
                {
                    CreateReadmeFile(outputFolder);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ❌ Error creating draft for {recipient}: {ex.Message}");
                throw;
            }
        }

        private string SaveAttachmentToOutput(AttachmentData attachment, string outputFolder)
        {
            try
            {
                // Save attachment to output folder
                string fileName = attachment.Name;
                string filePath = Path.Combine(outputFolder, fileName);

                byte[] fileBytes = Convert.FromBase64String(attachment.Content);
                File.WriteAllBytes(filePath, fileBytes);

                Console.WriteLine($"   ✅ Attachment saved: {fileName}");
                return filePath;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error saving attachment: {ex.Message}");
                throw;
            }
        }

        private void CreateReadmeFile(string outputFolder)
        {
            string readmeContent = @"📧 Outlook Draft Files
=====================

HOW TO USE:
-----------
1. Double-click any .eml file
2. It will open in your default email application (Outlook, Gmail, etc.)
3. The email draft will be ready with:
   ✅ Subject
   ✅ Recipient
   ✅ Message body
   ✅ Attachment (if included)

4. Review the email and click 'Send' when ready!

NOTES:
------
- Each .eml file is a separate draft for a different recipient
- The attachment file is also included in this folder
- You can forward these files to others if needed

Generated by Outlook Bridge Application
";

            string readmePath = Path.Combine(outputFolder, "README.txt");
            File.WriteAllText(readmePath, readmeContent);
        }
    }
}