using System;
using System.Collections.Generic;
using System.Text;

namespace SmartHomeController
{
    public class DeviceStorage
    {
        // private fields
        private string filePath;

        // public properties
        public string FilePath
        {
            get { return filePath; }
            set { filePath = value; }
        }

        // constructor
        public DeviceStorage(string csv_filepath)
        {
            this.FilePath = csv_filepath;
        }

        // methods

        public bool FileExists()
        {
            return File.Exists(filePath);
        }






    }
}
