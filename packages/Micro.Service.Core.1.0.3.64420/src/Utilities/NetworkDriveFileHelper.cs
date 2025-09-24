using System;
using System.IO;
using System.Text;

namespace Micro.Service.Core.Utilities
{
    public class NetworkDriveFileHelper
    {
        public Encoding FileEncoding { get; set; }
        public string _consumer { get; private set; }
        public string _fileDirectory { get; private set; }
        public string DirectoryLocation
        {
            get
            {
                return string.Format("{0}\\{1}", _fileDirectory, _consumer);
            }
        }

        public NetworkDriveFileHelper(string consumer)
        {
            _consumer = consumer;
            _fileDirectory = Constant.NETWORK_DRIVE_FILE_DIRECTORY;
            FileEncoding = Encoding.UTF8;
        }

        /// <summary>
        /// Save file with random generated file name
        /// </summary>
        /// <param name="fileContent"></param>
        /// <returns></returns>
        public string SaveAsText(string fileContent)
        {
            string newFilename = string.Concat(DateTime.Now.ToString("yyyyMMddHHmmssfffffff"),
                Guid.NewGuid()).Replace("-", string.Empty);
            return SaveAsText(newFilename, fileContent);
        }

        /// <summary>
        /// Save file with file name and content, may result in file overwrite
        /// </summary>
        /// <param name="fileName">file name</param>
        /// <param name="fileContent">file content in string format</param>
        /// <returns></returns>
        public string SaveAsText(string fileName, string fileContent)
        {
            string pathWithFile = ConstructDirectory() + @"\" + fileName + ".txt";
            File.WriteAllText(pathWithFile, fileContent, FileEncoding);
            if (!File.Exists(pathWithFile))
                throw new FileNotFoundException();
            return fileName;
        }

        /// <summary>
        /// Open file with fileName Example "12301234986", without extension
        /// </summary>
        /// <param name="fileName">file name</param>
        /// <returns>file content in string</returns>
        public string OpenTxt(string fileName)
        {
            string pathWithFile = ConstructDirectory() + @"\" + fileName + ".txt";

            if (!File.Exists(pathWithFile))
                return string.Empty;

            return File.ReadAllText(pathWithFile, FileEncoding);
        }

        /// <summary>
        /// Save file with fileName Example "12301234986.docx, E112b.pdf", with extension
        /// </summary>
        /// <param name="fileNameWithExtension">file name</param>
        /// <param name="fileStream">file stream</param>
        /// <param name="isDateTimeNeeded">is date time needed</param>
        /// <returns>new file name in string</returns>
        public string SaveAs(string fileNameWithExtension, Stream fileStream, bool isDateTimeNeeded = true)
        {
            string newFilename = string.Empty;
            if (isDateTimeNeeded)
                newFilename = string.Format("{0}_{1}", DateTime.Now.ToString("yyyyMMddHHmmssfffffff"), fileNameWithExtension);
            else
                newFilename = fileNameWithExtension;
            string pathWithFile = ConstructDirectory() + @"\" + newFilename;

            byte[] fileContent;
            using (var streamReader = new MemoryStream())
            {
                fileStream.CopyTo(streamReader);
                fileContent = streamReader.ToArray();
            }

            File.WriteAllBytes(pathWithFile, fileContent);

            return File.Exists(pathWithFile) ? newFilename : null;
        }

        /// <summary>
        /// Open file with fileName Example "12301234986.docx, E112b.pdf", with extension
        /// </summary>
        /// <param name="fileNameWithExtension">file name</param>
        /// <returns>file in file stream</returns>
        //public FileStream OpenFile(string fileNameWithExtension)
        //{
        //	string pathWithFile = ConstructDirectory() + @"\" + fileNameWithExtension;
        //	return File.Open(pathWithFile, FileMode.Open, FileAccess.Read);
        //}

        /// <summary>
        /// Delete file with fileName Example "12301234986.docx, E112b.pdf", with extension
        /// </summary>
        /// <param name="fileNameWithExtension">file name</param>
        /// <returns>true: success; false: file not found</returns>
        public bool DeleteFile(string fileNameWithExtension)
        {
            try
            {
                string pathWithFile = ConstructDirectory() + @"\" + fileNameWithExtension;
                File.Delete(pathWithFile);

                return true;
            }
            catch
            {
                // File not found
                return false;
            }
        }

        /// <summary>
        /// Get file path with fileName Example "12301234986.docx, E112b.pdf", with extension
        /// </summary>
        /// <param name="fileNameWithExtension">file name</param>
        /// <returns>file complete directory path</returns>
        public string GetFileDirectoryPath(string fileNameWithExtension)
        {
            if (string.IsNullOrEmpty(fileNameWithExtension))
                return string.Empty;

            return ConstructDirectory() + @"\" + fileNameWithExtension;
        }

        public string ConstructDirectory()
        {
            string path = _fileDirectory + @"\" + _consumer;
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);
            return path;
        }
    }
}
