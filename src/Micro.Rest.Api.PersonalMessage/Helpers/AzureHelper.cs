using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Azure.Storage;
using Microsoft.Azure.Storage.Blob;
using NLog;

namespace Micro.Rest.Api.PersonalMessage.Helpers
{
    public class AzureHelper
    {
        #region Properties
        private Logger _notificationLog = LogManager.GetLogger("PersonalMessageLog");
        private readonly string _connectionStringAzureStorage;
        private readonly string _pathBlobContent;
        private readonly string _pathBlobAppContent;
        #endregion

        public AzureHelper(string buCode)
        {
            _connectionStringAzureStorage = ConfigurationManager.ConnectionStrings[buCode + "AzureBlobConnectionString"].ConnectionString;
            _pathBlobContent = ConfigurationManager.AppSettings["AzurePathBlobContent"];
            _pathBlobAppContent = ConfigurationManager.AppSettings["AzurePathBlobAppContent"];
        }


        /// <summary>
        /// Uplaod the Web Content And App Content to Azure Blob storoge
        /// </summary>
        /// <param name="textContent"></param>
        /// <param name="fileName"></param>
        /// <param name="blobContainer"></param>
        /// <returns>Return true or false</returns>
        public async Task<bool> UploadFileToStorage(string textContent, string fileName, string blobContainer)
        {
            try
            {
                if (string.IsNullOrEmpty(textContent) || string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(blobContainer))
                {
                    _notificationLog.Error($"AzureHelper | UploadFileToStorage | textContent : {textContent} or filename {fileName} or blobContainer {blobContainer} is null or empty");
                    throw new Exception($"AzureHelper | UploadFileToStorage | textContent : {textContent} or filename {fileName} or blobContainer {blobContainer} is null or empty");
                }

                // Enable TLS 1.2 before connecting to Azure Storage
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

                // Create the cloud blob client container.
                CloudStorageAccount cloudStorageAccount = CloudStorageAccount.Parse(_connectionStringAzureStorage);
                CloudBlobClient cloudBlobClient = cloudStorageAccount.CreateCloudBlobClient();
                CloudBlobContainer cloudBlobContainer = cloudBlobClient.GetContainerReference(blobContainer);

                //create a container if it is not already exists
                if (!cloudBlobContainer.Exists())
                {
                    _notificationLog.Error("AzureHelper | UploadFileToStorage | Blob Container is missing");
                    throw new Exception($"AzureHelper | UploadFileToStorage | The blob blobContainer '{blobContainer}' is not exists.");
                }

                // Upload the file
                textContent = WebUtility.UrlDecode(textContent);
                byte[] content = System.Text.Encoding.UTF8.GetBytes(textContent);

                using (MemoryStream memoryStream = new MemoryStream(content))
                {
                    CloudBlockBlob cloudBlockBlob = cloudBlobContainer.GetBlockBlobReference(fileName);
                    cloudBlockBlob.UploadFromStream(memoryStream);
                }
                return await Task.FromResult(true);
            }
            catch (Exception ex)
            {
                _notificationLog.Error(string.Format("AzureHelper | UploadFileToStorage | Error : {0}", ex.ToString()));
                throw ex;
            }
        }

        /// <summary>
        /// To get the content and app content from Azure Blob storage
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="blobContainer"></param>
        /// <returns>Return content in string format</returns>
        public async Task<string> DownloadFileFromStorage(string fileName, string blobContainer)
        {
            try
            {
                if (string.IsNullOrEmpty(fileName) && !string.IsNullOrEmpty(blobContainer))
                {
                    _notificationLog.Error(string.Format("AzureHelper | UploadFileToStorage | filename {0} or blobContainer {1} is null or empty", fileName, blobContainer));
                    throw new Exception($"AzureHelper | FileName or blobContainer is Null Or Empty.");
                }
                // Enable TLS 1.2 before connecting to Azure Storage
                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

                // Create the cloud blob client container.
                CloudStorageAccount cloudStorageAccount = CloudStorageAccount.Parse(_connectionStringAzureStorage);
                CloudBlobClient cloudBlobClient = cloudStorageAccount.CreateCloudBlobClient();
                CloudBlobContainer cloudBlobContainer = cloudBlobClient.GetContainerReference(blobContainer);
                CloudBlockBlob blockBlob = cloudBlobContainer.GetBlockBlobReference(fileName);

                if (! blockBlob.Exists())
                {
                    _notificationLog.Error($"AzureHelper | DownloadFileFromStorage | blob is not exists. | Filename : {fileName}");
                    throw new Exception($"AzureHelper | Blob Container : {blobContainer} | The blob '{fileName}' is not exists.");
                }

                string blobText = string.Empty;

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    blockBlob.DownloadToStream(memoryStream);
                    memoryStream.Position = 0;
                    StreamReader streamReader = new StreamReader(memoryStream);
                    blobText = streamReader.ReadToEnd();
                }

                return blobText;
            }
            catch (Exception ex)
            {
                _notificationLog.Error(string.Format("AzureHelper | DownloadFileFromStorage | Error : {0}", ex.ToString()));
                throw ex;
            }
        }

        /// <summary>
        /// Get web content folder path
        /// </summary>
        /// <param name="messageId"></param>
        /// <param name="createdDate"></param>
        /// <returns>Return web content folder path</returns>
        public string GetBlobFolderPathOfContent(int messageId, string createdDate)
        {
            try
            {
                if(messageId > 0)
                    return string.Format(_pathBlobContent, createdDate, messageId);
            }
            catch (Exception ex)
            {
                _notificationLog.Error(string.Format("AzureHelper | GetPathBlobContent | Error : {0}", ex.ToString()));
            }
            return string.Empty;
        }

        /// <summary>
        /// Get App content folder path
        /// </summary>
        /// <param name="messageId"></param>
        /// <param name="createdDate"></param>
        /// <returns>Return app content folder path<</returns>
        public string GetBlobFolderPathOfAppContent(int messageId, string createdDate)
        {
            try
            {
                if (messageId > 0)
                    return string.Format(_pathBlobAppContent, createdDate, messageId);
            }
            catch (Exception ex)
            {
                _notificationLog.Error(string.Format("AzureHelper | GetPathBlobAppContent | Error : {0}", ex.ToString()));
            }
            return string.Empty;
        }
    }
}