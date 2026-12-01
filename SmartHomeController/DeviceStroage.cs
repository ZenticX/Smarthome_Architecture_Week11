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
            this.filePath = csv_filepath;
        }

        // methods

        public bool FileExists()
        {
            return File.Exists(filePath);
        }

        public List<SmartDevice> Load()
        {
            List<SmartDevice> devices = new List<SmartDevice>();
            string [] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                devices.Add(FromCVS(line));
             
            }
            return devices;

        }

        private SmartDevice FromCVS (string line)
        {
            string [] parts = line.Split(',');

            //split the line by comma into relveant variables
            string type  = parts[0];
            int id = int.Parse(parts[1]);
            string name = parts[2];
            bool  status = bool.Parse(parts[3]);
            //var extra1 = parts[4];
            //var extra2 = parts[5];

            switch (type)
            {
                case "Light":
                    double brightness = double.Parse(parts[4]);
                    string colour = parts[5];
                    return new SmartLight(brightness, colour, id, name, status);
                case "Spaeker":
                    int volume = int.Parse(parts[4]);
                    bool isPlaying = bool.Parse(parts[5]);
                    return new SmartSpeaker(volume, isPlaying, id, name, status);
                case "Thermostat":
                    double currentTemperature = double.Parse(parts[4]);
                    double targetTemperature = double.Parse(parts[5]);
                    return new SmartThermostat(id, name, status, currentTemperature, targetTemperature);
                case "Camera":
                    string resolution = parts[4];
                    bool recordingStatus = bool.Parse(parts[5]);
                    return new SmartSecurityCamera(id, name, status, resolution, recordingStatus);
                default:
                    throw new ArgumentException("Unknown device type: " + type);
            }
        }





    }
}
