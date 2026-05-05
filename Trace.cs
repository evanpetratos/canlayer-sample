using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace Infintium_Service.CANLayer
{
    public class Trace
    {
        //Trace data structure
        private static readonly List<string> TRACE_DATA = new();

        //Trace help variables
        private static bool TRACE_ACTIVE { get; set; } = false;
        public static bool TRACE_IS_SAVING { get; set; } = false;
        private static string? TRACE_FILENAME_PATH { get; set; }
        private static string? TRACE_FULLPATH { get; set; }
        private static ulong MESSAGE_COUNTER { get; set; } = 0;
        private static string START_TIME { get; set; } = string.Empty;
        private static DateTime START_DATETIME { get; set; } = DateTime.MinValue;
        private static string MSG_TIME { get; set; } = "0.0";

        /// <summary>
        /// Starts a KVASER trace
        /// </summary>
        public static void StartTrace()
        {
            // flush data from previous trace
            TRACE_DATA.Clear();

            // trace status active
            TRACE_ACTIVE = true;

            // clear start time
            START_TIME = "";
        }

        /// <summary>
        /// Stops recording a trace and writes to files
        /// </summary>
        /// <param name="selected_path">path to save file location</param>
        public static void StopTrace(string? selected_path)
        {
            // Stop recording trace data and reset globals
            TRACE_ACTIVE = false;
            MESSAGE_COUNTER = 0;
            MSG_TIME = "0.0";
            START_DATETIME = DateTime.MinValue;

            //Asynchronously save the trace file
            Task.Run(() =>
            {
                // set save flag to true to prevent another trace from starting, thus affecting the trace data.
                TRACE_IS_SAVING = true;
                
                // Create trace file
                try
                {
                    if (selected_path != null)
                    {
                        // Set trace path
                        TRACE_FILENAME_PATH = selected_path;
                        TRACE_FULLPATH = TRACE_FILENAME_PATH + "\\TEMP_TRACE_FILE.trc";

                        // Read PCAN Trace header format
                        StreamReader sr = new(Path.GetFullPath("Trace_Header.txt"));
                        List<string> lines = new();
                        string? line = sr.ReadLine();
                        while (line != null)
                        {
                            // Replace default with actual filename path
                            if (line.Contains("TRACE_FILENAME_PATH"))
                            {
                                line = line.Replace("TRACE_FILENAME_PATH", TRACE_FULLPATH);
                            }
                            // Replace default with actual trace date and time
                            else if (line.Contains("TRACE_DATETIME"))
                            {
                                line = line.Replace("TRACE_DATETIME", DateTime.Now.Date.ToShortDateString() + " " + DateTime.Now.TimeOfDay.ToString());
                            }
                            // Replace default with name of channel
                            else if (line.Contains("CAN_CHANNEL"))
                            {
                                var can_channel = (CANLayerHelpers.CANDeviceInUse == CANLayerHelpers.ConnectedCANDevice.KVASER) ? "Kvaser_Leaf_v3" : "PCAN_USBBUS1";
                                line = line.Replace("CAN_CHANNEL", can_channel);
                            }
                            lines.Add(line);
                            line = sr.ReadLine();
                        }
                        sr.Close();

                        // Create a trace file with pre-filled header
                        File.Create(TRACE_FULLPATH).Close();
                        File.AppendAllLines(TRACE_FULLPATH, lines);

                        // Fill in Start time in trace file header
                        string text = File.ReadLines(TRACE_FULLPATH).Skip(1).Take(1).First();
                        text = text.Replace("START_TIME", START_TIME);
                        ReplaceTextLine(text, TRACE_FULLPATH, 2);
                    }
                }
                catch
                {
                    MessageBoxResult result = MessageBox.Show("Failed to create trace file.\n\nRetry?", "File Creation Error", MessageBoxButton.YesNo, MessageBoxImage.Error);
                    switch (result)
                    {
                        case MessageBoxResult.No:
                            var dumpfile = MessageBox.Show("Do you want to delete the stored trace data?", "Forget Trace", MessageBoxButton.YesNo, MessageBoxImage.None);
                            switch (dumpfile)
                            {
                                case MessageBoxResult.Yes:
                                    break;
                                case MessageBoxResult.No:
                                    Task.Delay(2000);
                                    StopTrace(selected_path);
                                    break;
                            }
                            break;
                        case MessageBoxResult.Yes:
                            Task.Delay(2000);
                            StopTrace(selected_path);
                            break;
                    }
                }
                
                // Write to trace file
                try
                {
                    if (TRACE_FULLPATH != null)
                    {
                        lock (TRACE_DATA)
                        {
                            File.AppendAllLines(TRACE_FULLPATH, TRACE_DATA);
                        }
                    }

                    if (TRACE_FILENAME_PATH != null)
                    {
                        RenameTraceFile(TRACE_FILENAME_PATH);
                    }
                }
                catch
                {
                    MessageBoxResult result = MessageBox.Show("Failed to write to trace file.\n\nRetry?", "File Write Error", MessageBoxButton.YesNo, MessageBoxImage.Error);
                    switch (result)
                    {
                        case MessageBoxResult.No:
                            if (TRACE_FULLPATH != null)
                            {
                                File.Delete(TRACE_FULLPATH);
                            }
                            break;
                        case MessageBoxResult.Yes:
                            Task.Delay(2000);
                            StopTrace(selected_path);
                            break;
                    }
                }

                // reset save flag after the trace has saved
                TRACE_IS_SAVING = false;
            });
        }

        /// <summary>
        /// Write a line to the trace file
        /// </summary>
        /// <param name="id">ID of the message to add</param>
        /// <param name="data">Data of the message to add</param>
        /// <param name="dlc">Length of the message to add</param>
        /// <param name="type">Type of message (Rx or Tx)</param>
        private static void AddTraceData(int id, string data, int dlc, string type)
        {
            // increment number of messages written in trace file
            MESSAGE_COUNTER = (ulong)TRACE_DATA.Count + 1;

            // create components for a message
            string message_number = MESSAGE_COUNTER.ToString().PadLeft(6, ' ') + ")";
            string time_offset = MSG_TIME.PadLeft(12, ' ');
            type = type.PadLeft(4, ' ');
            string id_hex = Convert.ToString(id, 16);
            string id_format = (id_hex.Length == 3) ? id_hex.PadLeft(4, '0') : id_hex.PadLeft(8, '0');
            string id_final = id_format.ToUpper().PadLeft(13, ' ');
            string data_length = dlc.ToString().PadLeft(3, ' ');

            // Combine components of line
            string formatted_line = message_number + time_offset + type + id_final + data_length + "  " + data;
            TRACE_DATA.Add(formatted_line);

            // Stop tracing if List has more than 15 million elements (~ 1 GB of trace data)
            if (TRACE_DATA.Count > 15000000)
            {
                TRACE_ACTIVE = false;
                MessageBox.Show("Trace recording limit exceeded. Please click \"Stop Trace\" to save the trace file.", "Trace Limit Exceeded", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// Record a line of trace data if the trace is active
        /// </summary>
        /// <param name="id">ID of the message to add</param>
        /// <param name="data">Data of the message to add</param>
        /// <param name="dlc">Length of the message to add</param>
        /// <param name="type">Type of message (Rx or Tx)</param>
        public static void RecordTraceData(int id, string data, int dlc, string type)
        {
            // check if a trace is running
            if (TRACE_ACTIVE)
            {
                // check if the start time hasn't been set
                if (START_TIME == "")
                {
                    // PEAK sets the starttime parameter as total days since December 30, 1899
                    DateTime StartDate = new(1899, 12, 30);
                    double days_since_1900 = Math.Round((DateTime.Now - StartDate).TotalDays, 10);
                    START_TIME = days_since_1900.ToString();
                }

                // check if the start datetime hasn't been set
                START_DATETIME = (START_DATETIME != DateTime.MinValue) ? START_DATETIME : DateTime.Now;

                // set the time offset, now - start, as milliseconds
                TimeSpan time_since_start = DateTime.Now - START_DATETIME;
                double msg_time = Math.Round((double)time_since_start.TotalMilliseconds, 1);
                MSG_TIME = msg_time.ToString();
                if (msg_time % 1 == 0)
                {
                    MSG_TIME += ".0";
                }

                // Check if data is real
                if (id != 0)
                {
                    // Write the data to the trace data structure
                    AddTraceData(id, data, dlc, type);
                }
            }
        }

        private static void RenameTraceFile(string path)
        {
            try
            {
                //get time of file creation
                DateTime dt = DateTime.Now;
                string trace_filename = "infintium_Unit" + CANLib.SerialNumber.ToString() + "_" + dt.ToString("yyyyMMddHHmmss");
                var dest_path = path + "\\" + trace_filename + ".trc";
                File.Move(path + "\\TEMP_TRACE_FILE.trc", dest_path);

                //Replace text in trace file with old filename
                string text = File.ReadLines(dest_path).Skip(3).Take(1).First(); //read first 5 lines
                text = text.Replace("TEMP_TRACE_FILE", Path.GetFileNameWithoutExtension(trace_filename));
                ReplaceTextLine(text, dest_path, 4);
            }
            catch { }
        }

        /// <summary>
        /// Used to edit a specific line in a text file
        /// </summary>
        /// <remarks>
        /// Thanks to Bruce Afruz's Stack Overflow answer at https://stackoverflow.com/a/35496185
        /// </remarks>
        /// <param name="newtext">New text to replace line</param>
        /// <param name="filename">File to be edited</param>
        /// <param name="line_to_edit">index the line to edit</param>
        private static void ReplaceTextLine(string newtext, string filename, int line_to_edit)
        {
            string[] line = File.ReadAllLines(filename);
            line[line_to_edit - 1] = newtext;
            File.WriteAllLines(filename, line);
        }
    }
}
