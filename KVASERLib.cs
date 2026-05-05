/// <summary>
/// Standard usings
/// </summary>
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;
using log4net;

/// <summary>
/// Inclusion of KVASER Libraries
/// </summary>
using Kvaser.CanLib;

/// <summary>
/// Inclusion of Projects
/// </summary>
using static Infintium_Service.CANLayer.CANLib;
using static Infintium_Service.CANLayer.CANLayerHelpers;
using static Infintium_Service.CANLayer.Trace;
using static Infintium_Service.CANLayer.ExtensionMethods;

namespace Infintium_Service.CANLayer
{
    public class KVASERLib
    {
        /// <summary>
        /// Saves the handle of a KVASER hardware
        /// </summary>
        public static int KVASERHandle { get; private set; }

        /// <summary>
        /// Decoding timer that sends updated CAN data to CANLib
        /// </summary>
        private readonly DispatcherTimer tmrDecode = new();

        /// <summary>
        /// Collection of CAN data
        /// </summary>
        private static readonly Dictionary<string, string> CAN_Collection = new();

        /// <summary>
        /// Counter for alternating between sending RQST for CI and SOFT
        /// </summary>
        private static uint simple_counter = 0;

        /// <summary>
        /// Logging interface for KVASERLib
        /// </summary>
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType!);

        /// <summary>
        /// <br>Initializes a KVASER handle</br>
        /// <br>Starts the timer to update CAN values</br>
        /// <br>Starts the timer to decode CAN messages</br>
        /// </summary>
        public void KVASERInitialize()
        {
            // Canlib channel number
            int channelNumber = 0;

            // Reset library
            if (KVASERHandle != 0)
            {
                Canlib.canUnloadLibrary();
            }

            // Initialize the Canlib library
            Canlib.canInitializeLibrary();

            // Open channel for CAN handle
            KVASERHandle = Canlib.canOpenChannel(channelNumber, 0);

            // Set parameters for CAN bus
            Canlib.canSetBusParams(KVASERHandle, Canlib.canBITRATE_500K, 11, 4, 4, 1);

            // Turn CAN bus on
            Canlib.canBusOn(KVASERHandle);

            //Get channel name (to check whether it is virtual)
            Canlib.canGetChannelData(KVASERHandle, Canlib.canCHANNELDATA_CHANNEL_NAME, out object buffer);

            string? channel_name = null;
            if (buffer != null)
            {
                channel_name = buffer.ToString();
            }
            if (channel_name != null)
            {
                //Start Read Thread
                ReadKVASERMessagesCallback();

                //Start Decoding Timer
                Init_tmrDecode();

                return;
            }

            // If the channel cannot be initialized, unload the connection
            KVASERUninitialize();
        }

        /// <summary>
        /// <br>Uninitializes a KVASER handle</br>
        /// <br>Stops the CAN timer</br>
        /// </summary>
        public void KVASERUninitialize()
        {
            // Once we are done using the channel, we go off bus using the
            // canBusOff method. It take the handle as the only argument.
            Canlib.canBusOff(KVASERHandle);

            // We also close the channel using the canCloseChannel method,
            // which take the handle as the only argument.
            Canlib.canClose(KVASERHandle);

            tmrDecode.Stop();
        }

        /// <summary>
        /// Calls the asynchronous task that reads CAN messages
        /// </summary>
        private static async void ReadKVASERMessagesCallback()
        {
            CancellationTokenSource source = new();
            CancellationToken token = source.Token;
            token.ThrowIfCancellationRequested();

            await Task.Run(() => ReadMessagesAsync(KVASERHandle, token), token);

            source.Cancel();
        }

        /// <summary>
        /// Waits for a message on the channel and reads it
        /// </summary>
        /// <param name="handle">The channel number of the KVASER handle</param>
        /// <param name="token">Cancellation token for stopping read task</param>
        private static void ReadMessagesAsync(int handle, CancellationToken token)
        {
            Canlib.canStatus status;
            bool finished = false;
            // Declare some variables for holding the incoming messages. The
            // incoming messages consist of the same parameters as an outgoing
            // message, i.e. identifier (id), body (data), length (dlc), and
            // flags), as well as a timestamp.
            byte[] data = new byte[8];

            if (CAN_Collection != null)
            {
                // Start a loop that loops until a key is pressed or an unexpected
                // error occur.
                while (!finished)
                {
                    // Call the canReadWait method to wait for a message on the
                    // channel. This method has a timeout parameter which in this
                    // case is set to 100 ms. If a message is received during this
                    // time, it will return the status code canOK and the message
                    // will be written to the output parameters. If no message is
                    // received, it will return canERR_NOMSG.
                    status = Canlib.canReadWait(handle, out int id, data, out int dlc, out int flags, out long time, 1000);
                    
                    // If a message was received, display it
                    if (status == Canlib.canStatus.canOK)
                    {
                        // Format the data so it can be added to the trace or just processed for display
                        string datastring = FormatMessageData(data);

                        // Record data (if trace is active)
                        RecordTraceData(id, datastring, dlc, "Rx");

                        // Process the message for display
                        ProcessMessage(id, datastring, flags);
                    }
                    // Call DisplayError and exit in case an actual error occurs
                    else if (status != Canlib.canStatus.canERR_NOMSG)
                    {
                        finished = true;
                        token.ThrowIfCancellationRequested();
                    }

                    // End the loop if the user presses the Escape key
                    if (CANDeviceInUse != ConnectedCANDevice.KVASER)
                    {
                        finished = true;
                        token.ThrowIfCancellationRequested();
                    }
                }
            }
        }

        /// <summary>
        /// Processes a received message to pass along to CAN Collection
        /// </summary>
        /// <param name="id">The ID of the message</param>
        /// <param name="datastring">The formatted data of the message</param>
        /// <param name="flags">Error flags from the KVASER handle</param>
        private static void ProcessMessage(int id, string datastring, int flags)
        {
            // Check for special messages (TPCM, TPDT, DM01, DM02)
            // These messages don't go into the CAN Collection
            // They must be processed and decoded immediately
            if (id == 0x18ECFF27 || id == 0x18EBFF27 || id == 0x18FECA27 || id == 0x18FECB27)
            {
                SpecialDecode(id.ToString("X"), datastring.ToUpper());
            }

            // Update the Collection
            if ((flags & Canlib.canMSG_ERROR_FRAME) == 0)
            {
                UpdateCANCollection(id.ToString("X"), datastring.ToUpper());
            }
        }

        /// <summary>
        /// Updates CAN Collection entries for decoding CAN messages
        /// </summary>
        /// <param name="id">The ID of the message to be decoded</param>
        /// <param name="data">The data of the message to be decoded</param>
        private static void UpdateCANCollection(string id, string data)
        {
            if (id != null && Message_Dict.ContainsKey(Add_Bits(id)))
            {
                if (id == "18FDA9F8") // WCM1
                {
                    Tel_Timeout.Restart();
                }
                else // Any other CAN message
                {
                    Unit_Timeout.Restart();
                }

                if (!CAN_Collection.TryAdd(id, data))
                {
                    // Update the message data if it has been seen before
                    CAN_Collection[id] = data;
                }
            }

            CheckUnitConnection();
            CheckTelConnection();
        }

        /// <summary>
        /// Initializes the timer to decode CAN messages
        /// </summary>
        private void Init_tmrDecode()
        {
            tmrDecode.Interval = TimeSpan.FromMilliseconds(1000);
            tmrDecode.Tick += new EventHandler(Tick_tmrDecode);
            tmrDecode.Start();
        }

        /// <summary>
        /// Timer tick event that decodes CAN messages
        /// </summary>
        /// <param name="sender">Tick Event</param>
        /// <param name="e">Event Handler</param>
        private void Tick_tmrDecode(object? sender, EventArgs e)
        {
            if (CANDeviceInUse == ConnectedCANDevice.KVASER)
            {
                // Decode the Collection
                lock (CAN_Collection)
                {
                    DecodeCANMessages(CAN_Collection);
                }

                if (simple_counter % 2 == 0)
                {
                    // Request the Model Number to refresh in case of connecting to a different unit
                    WriteKVASERMessageCallback("CI");
                }
                else
                {
                    // Request the Software Version to refresh in case of connecting to a different unit
                    WriteKVASERMessageCallback("SOFT");
                }
                simple_counter++;
            }
            else
            {
                tmrDecode.Stop();
            }
        }

        public static async void WriteKVASEROverridesCallback(string id, string data)
        {
            CancellationTokenSource source = new();
            CancellationToken token = source.Token;
            token.ThrowIfCancellationRequested();

            await Task.Run(() => WriteOverridesAsync(id, data, token), token);

            source.Cancel();
        }

        public static async void WriteKVASERTPCMCallback(string data)
        {
            CancellationTokenSource source = new();
            CancellationToken token = source.Token;
            token.ThrowIfCancellationRequested();

            await Task.Run(() => WriteTPCMAsync(data, token), token);

            source.Cancel();
        }

        public static async void WriteKVASERTPDTCallback(byte[] data)
        {
            CancellationTokenSource source = new();
            CancellationToken token = source.Token;
            token.ThrowIfCancellationRequested();

            await Task.Run(() => WriteTPDTAsync(data, token), token);

            source.Cancel();
        }

        public static async void WriteKVASERMessageCallback(string message, [Optional] string? data, [Optional] string? data2)
        {
            CancellationTokenSource source = new();
            CancellationToken token = source.Token;
            token.ThrowIfCancellationRequested();

            await Task.Run(() => WriteKVASERMessageAsync(message, data, token), token);
            source.Cancel();
        }

        private static void WriteOverridesAsync(string id, string data, CancellationToken token)
        {
            WriteOverrides(id, data);
            token.ThrowIfCancellationRequested();
        }

        private static void WriteTPCMAsync(string data, CancellationToken token)
        {
            WriteTPCM(data);
            token.ThrowIfCancellationRequested();
        }

        private static void WriteTPDTAsync(byte[] data, CancellationToken token)
        {
            WriteTPDT(data);
            token.ThrowIfCancellationRequested();
        }

        /// <summary>
        /// Writes an Override CAN message
        /// </summary>
        /// <param name="id">ID of the message to be written</param>
        /// <param name="data">Data to be written</param>
        /// <returns>Status of the KVASER handle</returns>
        private static Canlib.canStatus WriteOverrides(string id, string data)
        {
            Canlib.canStatus status;

            byte[] DATA = new byte[8];
            int ID = Convert.ToInt32(id, 16);
            int DLC = 8;
            int FLAG = 4;
            long TIMEOUT = 1000;

            string data_debug = "";

            for (int i = 0; i < DLC; i++)
            {
                DATA[i] = Convert.ToByte(data.Substring(i * 2, 2), 16);
                data_debug += DATA[i].ToString("X").PadLeft(2, '0');
            }

            status = Canlib.canWriteWait(KVASERHandle, ID, DATA, DLC, FLAG, TIMEOUT);
            //log.Debug("WriteOverrides - (ID: " + ID.ToString("X") + " DATA: " + data_debug + ")");

            // Record message to trace, if active
            long id_removebits = ID - 2147483648;
            int id_as_int = (int)id_removebits;
            string datastring = FormatMessageData(DATA);
            RecordTraceData(id_as_int, datastring, DLC, "Tx");

            return status;
        }

        /// <summary>
        /// Writes a TPCM message
        /// </summary>
        /// <param name="data">Data to be written</param>
        /// <returns>Status of the KVASER handle</returns>
        private static Canlib.canStatus WriteTPCM(string data)
        {
            Canlib.canStatus status;

            byte[] DATA = new byte[8];
            int ID = 0x18EC27F9;
            int DLC = 8;
            int FLAG = 4;
            long TIMEOUT = 1000;

            string data_debug = "";

            for (int i = 0; i < DATA.Length; i++)
            {
                DATA[i] = Convert.ToByte(data.Substring(i * 2, 2), 16);
                data_debug += DATA[i].ToString("X").PadLeft(2, '0');
            }

            status = Canlib.canWriteWait(KVASERHandle, ID, DATA, DLC, FLAG, TIMEOUT);
            log.Debug("WriteTPCM - (ID: " + ID.ToString("X") + " DATA: " + data_debug + ")");

            // Record message to trace, if active
            string datastring = FormatMessageData(DATA);
            RecordTraceData(ID, datastring, DLC, "Tx");

            return status;
        }

        /// <summary>
        /// Writes a TPDT message
        /// </summary>
        /// <param name="data">Data to be written</param>
        /// <returns>Status of the KVASER handle</returns>
        private static Canlib.canStatus WriteTPDT(byte[] data)
        {
            Canlib.canStatus status;

            byte[] DATA = data;
            int ID = 0x18EB27F9;
            int DLC = 8;
            int FLAG = 4;
            long TIMEOUT = 1000;

            string data_debug = "";

            for (int i = 0; i < DLC; i++)
            {
                data_debug += DATA[i].ToString("X").PadLeft(2, '0');
            }

            status = Canlib.canWriteWait(KVASERHandle, ID, DATA, DLC, FLAG, TIMEOUT);
            log.Debug("WriteTPDT - (ID: " + ID.ToString("X") + " DATA: " + data_debug + ")");

            // Record message to trace, if active
            string datastring = FormatMessageData(DATA);
            RecordTraceData(ID, datastring, DLC, "Tx");

            return status;
        }

        /// <summary>
        /// Handles multiple types of messages to write
        /// </summary>
        /// <param name="message">Specifies what message type to write</param>
        private static void WriteKVASERMessageAsync(string message, [Optional] string? data, CancellationToken token)
        {
            switch (message)
            {
                case "DM02":
                    WriteDM02RQST();
                    break;
                case "DM03":
                    WriteDM03RQST();
                    clear_to_retrieve = true;
                    break;
                case "CI":
                    WriteCIRQST();
                    break;
                case "SOFT":
                    WriteSOFTRQST();
                    break;
                case "RESET":
                    if (data != null && data != "")
                    {
                        WriteRESET(data);
                    }
                    break;
                case "DM14":
                    if (data != null && data != "")
                    {
                        WriteDM14(data);
                    }
                    break;
                case "DM16":
                    if (data != null && data != "")
                    {
                        WriteDM16(data);
                    }
                    break;
                case "SingleByte":
                    if (data != null && data != "")
                    {
                        WriteDM16SingleByte(data);
                    }
                    break;
                default:
                    break;
            }
            token.ThrowIfCancellationRequested();
        }

        /// <summary>
        /// Writes a DM02 request using the RQST message
        /// </summary>
        /// <returns>Status of the KVASER handle</returns>
        private static Canlib.canStatus WriteDM02RQST()
        {
            Canlib.canStatus status;

            byte[] DATA = new byte[8];
            int ID = 0x18EA27F9;
            int DLC = 3;
            int FLAG = 4;
            long TIMEOUT = 1000;

            //PGN for DM02 message
            DATA[0] = 0xCB;
            DATA[1] = 0xFE;

            string data_debug = DATA[0].ToString("X") + DATA[1].ToString("X");

            for (int i = 2; i < DLC; i++)
            {
                DATA[i] = 0x00;
                data_debug += DATA[i].ToString("X").PadLeft(2, '0');
            }

            status = Canlib.canWriteWait(KVASERHandle, ID, DATA, DLC, FLAG, TIMEOUT);
            log.Debug("WriteDM02RQST - (ID: " + ID.ToString("X") + " DATA: " + data_debug + ")");
            look_for_faults = true;

            // Record message to trace, if active
            string datastring = FormatMessageData(DATA);
            RecordTraceData(ID, datastring, DLC, "Tx");

            return status;
        }

        /// <summary>
        /// Writes a DM03 request using the RQST message
        /// </summary>
        /// <returns>Status of the KVASER handle</returns>
        private static Canlib.canStatus WriteDM03RQST()
        {
            Canlib.canStatus status;

            byte[] DATA = new byte[8];
            int ID = 0x18EA27F9;
            int DLC = 3;
            int FLAG = 4;
            long TIMEOUT = 1000;

            //PGN for DM03 message
            DATA[0] = 0xCC;
            DATA[1] = 0xFE;

            string data_debug = DATA[0].ToString("X") + DATA[1].ToString("X");

            for (int i = 2; i < DATA.Length; i++)
            {
                DATA[i] = 0x00;
                data_debug += DATA[i].ToString("X").PadLeft(2, '0');
            }

            status = Canlib.canWriteWait(KVASERHandle, ID, DATA, DLC, FLAG, TIMEOUT);
            log.Debug("WriteDM03RQST - (ID: " + ID.ToString("X") + " DATA: " + data_debug + ")");

            // Record message to trace, if active
            string datastring = FormatMessageData(DATA);
            RecordTraceData(ID, datastring, DLC, "Tx");

            return status;
        }

        /// <summary>
        /// Writes a CI request using the RQST message
        /// </summary>
        /// <returns>Status of the KVASER handle</returns>
        private static Canlib.canStatus WriteCIRQST()
        {
            Canlib.canStatus status;

            byte[] DATA = new byte[8];
            int ID = 0x18EA27F9;
            int DLC = 3;
            int FLAG = 4;
            long TIMEOUT = 1000;

            //PGN for DM02 message
            DATA[0] = 0xEB;
            DATA[1] = 0xFE;

            string data_debug = DATA[0].ToString("X") + DATA[1].ToString("X");

            for (int i = 2; i < DATA.Length; i++)
            {
                DATA[i] = 0x00;
                data_debug += DATA[i].ToString("X").PadLeft(2, '0');
            }

            status = Canlib.canWriteWait(KVASERHandle, ID, DATA, DLC, FLAG, TIMEOUT);
            log.Debug("WriteCIRQST - (ID: " + ID.ToString("X") + " DATA: " + data_debug + ")");

            // Record message to trace, if active
            string datastring = FormatMessageData(DATA);
            RecordTraceData(ID, datastring, DLC, "Tx");

            return status;
        }

        /// <summary>
        /// Writes a SOFT request using the RQST message
        /// </summary>
        /// <returns>Status of the KVASER handle</returns>
        private static Canlib.canStatus WriteSOFTRQST()
        {
            Canlib.canStatus status;

            byte[] DATA = new byte[8];
            int ID = 0x18EA27F9;
            int DLC = 3;
            int FLAG = 4;
            long TIMEOUT = 1000;

            //PGN for SOFT message
            DATA[0] = 0xDA;
            DATA[1] = 0xFE;

            string data_debug = DATA[0].ToString("X") + DATA[1].ToString("X");

            for (int i = 2; i < DATA.Length; i++)
            {
                DATA[i] = 0x00;
                data_debug += DATA[i].ToString("X").PadLeft(2, '0');
            }

            status = Canlib.canWriteWait(KVASERHandle, ID, DATA, DLC, FLAG, TIMEOUT);
            log.Debug("WriteSOFTRQST - (ID: " + ID.ToString("X") + " DATA: " + data_debug + ")");

            // Record message to trace, if active
            string datastring = FormatMessageData(DATA);
            RecordTraceData(ID, datastring, DLC, "Tx");

            return status;
        }

        /// <summary>
        /// Writes a Reset CAN message
        /// </summary>
        /// <param name="ServiceComponentId">The Service action to be reset</param>
        /// <returns>Status of the KVASER handle</returns>
        private static Canlib.canStatus WriteRESET(string ServiceComponentId)
        {
            Canlib.canStatus status;

            byte[] DATA = new byte[8] { 0, 0, 0, 0, 0, 0, 0, 0 };
            int ID = 0x1CDE27F9;
            int DLC = 3;
            int FLAG = 4;
            long TIMEOUT = 1000;

            DATA[1] = Convert.ToByte(ServiceComponentId, 16);

            string data_debug = "";

            for (int i = 0; i < DATA.Length; i++)
            {
                data_debug += DATA[i].ToString("X").PadLeft(2, '0');
            }

            status = Canlib.canWriteWait(KVASERHandle, ID, DATA, DLC, FLAG, TIMEOUT);
            log.Debug("WriteRESET - (ID: " + ID.ToString("X") + " DATA: " + data_debug + ")");

            // Record message to trace, if active
            string datastring = FormatMessageData(DATA);
            RecordTraceData(ID, datastring, DLC, "Tx");

            return status;
        }

        /// <summary>
        /// Writes a DM14 memory access request
        /// </summary>
        /// <param name="data">Data to be written</param>
        /// <returns>Status of the KVASER handle</returns>
        private static Canlib.canStatus WriteDM14(string data)
        {
            Canlib.canStatus status;

            byte[] DATA = new byte[8];
            int ID = 0x18D927F9;
            int DLC = 8;
            int FLAG = 4;
            long TIMEOUT = 1000;

            string data_debug = "";

            for (int i = 0; i < DLC; i++)
            {
                DATA[i] = Convert.ToByte(data.Substring(i * 2, 2), 16);
                data_debug += DATA[i].ToString("X").PadLeft(2, '0');
            }

            status = Canlib.canWriteWait(KVASERHandle, ID, DATA, DLC, FLAG, TIMEOUT);
            log.Debug("WriteDM14 - (ID: " + ID.ToString("X") + " DATA: " + data_debug + ")");

            // Record message to trace, if active
            string datastring = FormatMessageData(DATA);
            RecordTraceData(ID, datastring, DLC, "Tx");

            return status;
        }

        /// <summary>
        /// Writes a DM16 message
        /// </summary>
        /// <param name="data">Data to be written</param>
        /// <returns>Status of the KVASER handle</returns>
        private static Canlib.canStatus WriteDM16(string data)
        {
            Canlib.canStatus status;

            byte[] DATA = new byte[8];
            int ID = 0x18D727F9;
            int DLC = 7;
            int FLAG = 4;
            long TIMEOUT = 1000;

            string data_debug = "";

            for (int i = 0; i < DLC; i++)
            {
                DATA[i] = Convert.ToByte(data.Substring(i * 2, 2), 16);
                data_debug += DATA[i].ToString("X").PadLeft(2, '0');
            }

            status = Canlib.canWriteWait(KVASERHandle, ID, DATA, DLC, FLAG, TIMEOUT);
            log.Debug("WriteDM16 - (ID: " + ID.ToString("X") + " DATA: " + data_debug + ")");

            // Record message to trace, if active
            string datastring = FormatMessageData(DATA);
            RecordTraceData(ID, datastring, DLC, "Tx");

            return status;
        }

        /// <summary>
        /// Writes a DM16 message that only contains one byte of data
        /// </summary>
        /// <param name="data">Data to be written</param>
        /// <returns>Status of the KVASER handle</returns>
        private static Canlib.canStatus WriteDM16SingleByte(string data)
        {
            Canlib.canStatus status;

            byte[] DATA = new byte[8];
            int ID = 0x18D727F9;
            int DLC = 2;
            int FLAG = 4;
            long TIMEOUT = 1000;

            DATA[0] = 0x01;
            DATA[1] = Convert.ToByte(data, 16);

            string data_debug = DATA[0].ToString("X").PadLeft(2, '0') + DATA[1].ToString("X").PadLeft(2, '0');

            status = Canlib.canWriteWait(KVASERHandle, ID, DATA, DLC, FLAG, TIMEOUT);
            log.Debug("WriteDM16SingleByte - (ID: " + ID.ToString("X") + " DATA: " + data_debug + ")");

            // Record message to trace, if active
            string datastring = FormatMessageData(DATA);
            RecordTraceData(ID, datastring, DLC, "Tx");

            return status;
        }
    }
}
