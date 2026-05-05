using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Threading;
using log4net;

/// <summary>
/// Inclusion of PEAK PCAN-Basic namespace
/// </summary>
using Peak.Can.Basic;
using TPCANHandle = System.UInt16;
using TPCANTimestampFD = System.UInt64;

/// <summary>
/// Inclusion of Projects
/// </summary>
using static Infintium_Service.CANLayer.CANLib;
using static Infintium_Service.CANLayer.CANLayerHelpers;
using static Infintium_Service.CANLayer.Trace;
using static Infintium_Service.CANLayer.ExtensionMethods;

namespace Infintium_Service.CANLayer
{
    public class PEAKLib
    {
        /// <summary>
        /// Timer for reading incoming PCAN messages
        /// </summary>
        private readonly DispatcherTimer tmrCAN = new();

        /// <summary>
        /// Timer for decoding CAN messages
        /// </summary>
        private readonly DispatcherTimer tmrDecode = new();

        /// <summary>
        /// Saves the handle of a PCAN hardware
        /// </summary>
        public static TPCANHandle PCANHandle { get; private set; } = PCANBasic.PCAN_USBBUS1;

        /// <summary>
        /// Saves the baudrate register for a connection
        /// </summary>
        public static TPCANBaudrate Baudrate { get; private set; } = TPCANBaudrate.PCAN_BAUD_500K;

        /// <summary>
        /// Stores the last value of a received CAN message with a specific ID
        /// </summary>
        private static readonly Dictionary<string, string> CAN_Collection = new();

        /// <summary>
        /// Counter for alternating between sending RQST for CI and SOFT
        /// </summary>
        private static uint simple_counter = 0;

        /// <summary>
        /// Logging interface for PEAKLib
        /// </summary>
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType!);

        /// <summary>
        /// <br>Initializes a PCAN handle</br>
        /// <br>Configures the trace file format</br>
        /// <br>Starts the timer to update CAN values</br>
        /// <br>Starts the timer to decode CAN messages</br>
        /// </summary>
        public void PCANInitialize()
        {
            TPCANStatus stsResult;

            // Connects a selected PCAN-Basic channel
            //
            stsResult = PCANBasic.Initialize(PCANHandle,
                TPCANBaudrate.PCAN_BAUD_500K,
                TPCANType.PCAN_TYPE_ISA,
                0x0100,
                3);

            if (stsResult == TPCANStatus.PCAN_ERROR_OK)
            {
                PCANBasic.Reset(PCANHandle); // Ready for the new session
                Init_tmrCAN();
                Init_tmrDecode();
            }
        }

        /// <summary>
        /// <br>Uninitializes a PCAN handle</br>
        /// <br>Stops the CAN timer</br>
        /// </summary>
        public void PCANUninitialize()
        {
            // 1. Clear hardware queues
            PCANBasic.Reset(PCANHandle);

            // 2. Stop internal processing
            tmrDecode.Stop();
            tmrDecode.Tick -= Tick_tmrDecode;
            tmrCAN.Stop();
            tmrCAN.Tick -= Tick_tmrCAN;

            // 3. The settling time
            System.Threading.Thread.Sleep(300);

            // 4. Release the driver handle
            PCANBasic.Uninitialize(PCANHandle);

            log.Info("PEAK hardware cleanup complete.");
        }

        /// <summary>
        /// Initializes the timer to update CAN messages
        /// </summary>
        private void Init_tmrCAN()
        {
            tmrCAN.Interval = TimeSpan.FromMilliseconds(100);
            tmrCAN.Tick -= Tick_tmrCAN;
            tmrCAN.Tick += Tick_tmrCAN;
            tmrCAN.Start();
        }

        /// <summary>
        /// Timer tick event that updates CAN messages
        /// </summary>
        /// <param name="sender">Tick Event</param>
        /// <param name="e">Event Handler</param>
        private void Tick_tmrCAN(object? sender, EventArgs e)
        {
            if (CANDeviceInUse == ConnectedCANDevice.PEAK)
            {
                ReadMessages();
            }
            else
            {
                tmrCAN.Stop();
            }
        }

        /// <summary>
        /// Waits for messages to process through the receive queue
        /// </summary>
        private static void ReadMessages()
        {
            TPCANStatus stsResult;

            // We read the queue looking for messages at least one time.
            // If a message is found, we look again.
            // If the queue is empty or an error occurs, we exit
            // the do-while loop.
            //
            do
            {
                stsResult = PCANBasic.Read(PCANHandle, out TPCANMsg CANMsg, out TPCANTimestamp CANTimeStamp);
                if (stsResult != TPCANStatus.PCAN_ERROR_QRCVEMPTY)
                {
                    // format id and data
                    int id;
                    try { id = (int)CANMsg.ID; } catch { id = 0; }
                    string datastring = FormatMessageData(CANMsg.DATA);

                    // Record data (if trace is active)
                    RecordTraceData(id, datastring, CANMsg.LEN, "Rx");

                    // We process the received message
                    ProcessMessage(CANMsg, CANTimeStamp);
                }
                if (stsResult == TPCANStatus.PCAN_ERROR_ILLOPERATION)
                {
                    break;
                }
            }
            while (CANDeviceInUse == ConnectedCANDevice.PEAK && !Convert.ToBoolean(stsResult & TPCANStatus.PCAN_ERROR_QRCVEMPTY));
        }

        /// <summary>
        /// Processes a received message into a MessageStatus objectt
        /// </summary>
        /// <param name="theMsg">The received PCAN-Basic message</param>
        /// <param name="itsTimeStamp">The timestamp of the received message</param>
        private static void ProcessMessage(TPCANMsg theMsg, TPCANTimestamp itsTimeStamp)
        {
            TPCANMsgFD newMsg;
            TPCANTimestampFD newTimestamp;

            newMsg = new()
            {
                DATA = new byte[64],
                ID = theMsg.ID,
                DLC = theMsg.LEN
            };
            for (int i = 0; i < ((theMsg.LEN > 8) ? 8 : theMsg.LEN); i++)
            {
                newMsg.DATA[i] = theMsg.DATA[i];
            }

            newMsg.MSGTYPE = theMsg.MSGTYPE;
            newTimestamp = Convert.ToUInt64(itsTimeStamp.micros + 1000 * itsTimeStamp.millis + 0x100000000 * 1000 * itsTimeStamp.millis_overflow);

            // instantiate current message as MessageStatus object
            MessageStatus current_message = new(newMsg, newTimestamp);
            string? id = current_message.IdString;

            // Check for special messages (TPCM, TPDT, DM01, DM02)
            // These messages don't go into the CAN Collection
            // They must be processed and decoded immediately
            if (id == "18ECFF27" || id == "18EBFF27" || id == "18FECA27" || id == "18FECB27")
            {
                SpecialDecode(id, current_message.DataString);
            }

            // Update the Collection
            else
            {
                UpdateCANCollection(current_message);
            }
        }

        /// <summary>
        /// Updates CAN Collection entries for decoding CAN messages
        /// </summary>
        /// <param name="message">The message to be updated</param>
        private static void UpdateCANCollection(MessageStatus message)
        {
            if (message.IdString != null && Message_Dict.ContainsKey(Add_Bits(message.IdString)))
            {
                lock (CAN_Collection)
                {
                    if (message.IdString == "18FDA9F8") // WCM1
                    {
                        Tel_Timeout.Restart();
                    }
                    else // Any other CAN message
                    {
                        Unit_Timeout.Restart();
                    }

                    if (!CAN_Collection.TryAdd(message.IdString, message.DataString))
                    {
                        // Update the message data if it has been seen before
                        CAN_Collection[message.IdString] = message.DataString;
                    }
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
            tmrDecode.Tick -= Tick_tmrDecode;
            tmrDecode.Tick += Tick_tmrDecode;
            tmrDecode.Start();
        }

        /// <summary>
        /// Timer tick event that decodes CAN messages
        /// </summary>
        /// <param name="sender">Tick Event</param>
        /// <param name="e">Event Handler</param>
        private void Tick_tmrDecode(object? sender, EventArgs e)
        {
            if (CANDeviceInUse == ConnectedCANDevice.PEAK)
            {
                // Decode the Collection
                lock (CAN_Collection)
                {
                    DecodeCANMessages(CAN_Collection);
                }

                if (simple_counter % 2 == 0)
                {
                    // Request the Model Number to refresh in case of connecting to a different unit
                    WritePEAKMessage("CI");
                }
                else
                {
                    // Request the Software Version to refresh in case of connecting to a different unit
                    WritePEAKMessage("SOFT");
                }
                simple_counter++;
            }
            else
            {
                tmrDecode.Stop();
            }
        }

        /// <summary>
        /// Writes an Override CAN message
        /// </summary>
        /// <param name="id">ID of the message to be written</param>
        /// <param name="data">Data to be written</param>
        /// <returns>Status of the PCAN handle</returns>
        public static TPCANStatus WriteOverrides(string id, string data)
        {
            // We create a TPCANMsg message structure 
            //
            TPCANMsg PGN = new()
            {
                DATA = new byte[8],
                ID = Convert.ToUInt32(id, 16),
                LEN = 8,
                MSGTYPE = TPCANMessageType.PCAN_MESSAGE_EXTENDED
            };

            string data_debug = "";

            for (int i = 0; i < PGN.LEN; i++)
            {
                PGN.DATA[i] = Convert.ToByte(data.Substring(i * 2, 2), 16);
                data_debug += PGN.DATA[i].ToString("X").PadLeft(2, '0');
            }

            //log.Debug("WriteOverrides - (ID: " + PGN.ID.ToString("X") + " DATA: " + data_debug + ")");

            // Record message to trace, if active
            int traceid;
            try { traceid = (int)PGN.ID; } catch { traceid = 0; }
            string datastring = FormatMessageData(PGN.DATA);
            RecordTraceData(traceid, datastring, PGN.LEN, "Tx");

            // The message is sent to the configured hardware
            //
            return PCANBasic.Write(PCANHandle, ref PGN);
        }

        /// <summary>
        /// Writes a TPCM message
        /// </summary>
        /// <param name="data">Data to be written</param>
        /// <returns>Status of the PCAN handle</returns>
        public static TPCANStatus WriteTPCM(string data)
        {
            TPCANMsg PGN = new()
            {
                DATA = new byte[8],
                ID = 0x98EC27F9,
                LEN = 8,
                MSGTYPE = TPCANMessageType.PCAN_MESSAGE_EXTENDED
            };

            string data_debug = "";

            for (int i = 0; i < PGN.LEN; i++)
            {
                PGN.DATA[i] = Convert.ToByte(data.Substring(i * 2, 2), 16);
                data_debug += PGN.DATA[i].ToString("X").PadLeft(2, '0');
            }

            log.Debug("WriteTPCM - (ID: " + PGN.ID.ToString("X") + " DATA: " + data_debug + ")");

            // Record message to trace, if active
            int traceid;
            try { traceid = (int)PGN.ID; } catch { traceid = 0; }
            string datastring = FormatMessageData(PGN.DATA);
            RecordTraceData(traceid, datastring, PGN.LEN, "Tx");

            return PCANBasic.Write(PCANHandle, ref PGN);
        }

        /// <summary>
        /// Writes a TPDT message
        /// </summary>
        /// <returns>Status of the PCAN handle</returns>
        public static TPCANStatus WriteTPDT(byte[] data)
        {
            // We create a TPCANMsg message structure 
            //
            TPCANMsg PGN = new()
            {
                DATA = data,
                ID = 0x98EB27F9,
                LEN = 8,
                MSGTYPE = TPCANMessageType.PCAN_MESSAGE_EXTENDED
            };

            string data_debug = "";

            for (int i = 0; i < PGN.LEN; i++)
            {
                data_debug += PGN.DATA[i].ToString("X").PadLeft(2, '0');
            }

            log.Debug("WriteTPCM - (ID: " + PGN.ID.ToString("X") + " DATA: " + data_debug + ")");

            // Record message to trace, if active
            int traceid;
            try { traceid = (int)PGN.ID; } catch { traceid = 0; }
            string datastring = FormatMessageData(PGN.DATA);
            RecordTraceData(traceid, datastring, PGN.LEN, "Tx");

            // The message is sent to the configured hardware
            //
            return PCANBasic.Write(PCANHandle, ref PGN);
        }

        /// <summary>
        /// Handles multiple types of messages to write
        /// </summary>
        /// <param name="message">Specifies what message type to write</param>
        public static void WritePEAKMessage(string message, [Optional] string? data)
        {
            switch (message)
            {
                case "DM02":
                    WriteDM02RQST();
                    look_for_faults = true;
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
        }

        /// <summary>
        /// Writes a DM02 request to the RQST message
        /// </summary>
        /// <returns>Status of the PCAN handle</returns>
        private static TPCANStatus WriteDM02RQST()
        {
            TPCANMsg RQST_PGN;

            // We create a TPCANMsg message structure 
            //
            RQST_PGN = new()
            {
                DATA = new byte[8],
                ID = 0x18EA27F9,
                LEN = 3,
                MSGTYPE = TPCANMessageType.PCAN_MESSAGE_EXTENDED
            };

            //PGN for DM02 message
            RQST_PGN.DATA[0] = 0xCB;
            RQST_PGN.DATA[1] = 0xFE;

            string data_debug = RQST_PGN.DATA[0].ToString("X") + RQST_PGN.DATA[1].ToString("X");

            //Bit mask of 0's for the rest of the message
            for (int i = 2; i < RQST_PGN.DATA.Length; i++)
            {
                RQST_PGN.DATA[i] = 0x00;
                data_debug += RQST_PGN.DATA[i].ToString("X").PadLeft(2, '0');
            }

            log.Debug("WriteDM02RQST - (ID: " + RQST_PGN.ID.ToString("X") + " DATA: " + data_debug + ")");

            // Record message to trace, if active
            int traceid;
            try { traceid = (int)RQST_PGN.ID; } catch { traceid = 0; }
            string datastring = FormatMessageData(RQST_PGN.DATA);
            RecordTraceData(traceid, datastring, RQST_PGN.LEN, "Tx");

            // The message is sent to the configured hardware
            //
            return PCANBasic.Write(PCANHandle, ref RQST_PGN);
        }

        /// <summary>
        /// Writes a DM03 request to the RQST message
        /// </summary>
        /// <returns>Status of the PCAN handle</returns>
        private static TPCANStatus WriteDM03RQST()
        {
            TPCANMsg RQST_PGN;

            // We create a TPCANMsg message structure 
            //
            RQST_PGN = new()
            {
                DATA = new byte[8],
                ID = 0x18EA27F9,
                LEN = 3,
                MSGTYPE = TPCANMessageType.PCAN_MESSAGE_EXTENDED
            };

            //PGN for DM03 message
            RQST_PGN.DATA[0] = 0xCC;
            RQST_PGN.DATA[1] = 0xFE;

            string data_debug = RQST_PGN.DATA[0].ToString("X") + RQST_PGN.DATA[1].ToString("X");

            //Bit mask for the rest of the message
            for (int i = 2; i < RQST_PGN.DATA.Length; i++)
            {
                RQST_PGN.DATA[i] = 0x00;
                data_debug += RQST_PGN.DATA[i].ToString("X").PadLeft(2, '0');
            }

            log.Debug("WriteDM03RQST - (ID: " + RQST_PGN.ID.ToString("X") + " DATA: " + data_debug + ")");

            // Record message to trace, if active
            int traceid;
            try { traceid = (int)RQST_PGN.ID; } catch { traceid = 0; }
            string datastring = FormatMessageData(RQST_PGN.DATA);
            RecordTraceData(traceid, datastring, RQST_PGN.LEN, "Tx");

            // The message is sent to the configured hardware
            //
            return PCANBasic.Write(PCANHandle, ref RQST_PGN);
        }

        /// <summary>
        /// Writes a CI request to the RQST message
        /// </summary>
        /// <returns>Status of the PCAN handle</returns>
        private static TPCANStatus WriteCIRQST()
        {
            TPCANMsg RQST_PGN;

            // We create a TPCANMsg message structure 
            //
            RQST_PGN = new()
            {
                DATA = new byte[8],
                ID = 0x18EA27F9,
                LEN = 3,
                MSGTYPE = TPCANMessageType.PCAN_MESSAGE_EXTENDED
            };

            //PGN for CI message
            RQST_PGN.DATA[0] = 0xEB;
            RQST_PGN.DATA[1] = 0xFE;

            string data_debug = RQST_PGN.DATA[0].ToString("X") + RQST_PGN.DATA[1].ToString("X");

            //Bit mask of 0's for the rest of the message
            for (int i = 2; i < RQST_PGN.DATA.Length; i++)
            {
                RQST_PGN.DATA[i] = 0x00;
                data_debug += RQST_PGN.DATA[i].ToString("X").PadLeft(2, '0');
            }

            log.Debug("WriteCIRQST - (ID: " + RQST_PGN.ID.ToString("X") + " DATA: " + data_debug + ")");

            // Record message to trace, if active
            int traceid;
            try { traceid = (int)RQST_PGN.ID; } catch { traceid = 0; }
            string datastring = FormatMessageData(RQST_PGN.DATA);
            RecordTraceData(traceid, datastring, RQST_PGN.LEN, "Tx");

            // The message is sent to the configured hardware
            //
            return PCANBasic.Write(PCANHandle, ref RQST_PGN);
        }

        /// <summary>
        /// Writes a SOFT request to the RQST message
        /// </summary>
        /// <returns>Status of the PCAN handle</returns>
        private static TPCANStatus WriteSOFTRQST()
        {
            TPCANMsg RQST_PGN;

            // We create a TPCANMsg message structure 
            //
            RQST_PGN = new()
            {
                DATA = new byte[8],
                ID = 0x18EA27F9,
                LEN = 3,
                MSGTYPE = TPCANMessageType.PCAN_MESSAGE_EXTENDED
            };

            //PGN for SOFT message
            RQST_PGN.DATA[0] = 0xDA;
            RQST_PGN.DATA[1] = 0xFE;

            string data_debug = RQST_PGN.DATA[0].ToString("X") + RQST_PGN.DATA[1].ToString("X");

            //Bit mask of 0's for the rest of the message
            for (int i = 2; i < RQST_PGN.DATA.Length; i++)
            {
                RQST_PGN.DATA[i] = 0x00;
                data_debug += RQST_PGN.DATA[i].ToString("X").PadLeft(2, '0');
            }

            log.Debug("WriteSOFTRQST - (ID: " + RQST_PGN.ID.ToString("X") + " DATA: " + data_debug + ")");

            // Record message to trace, if active
            int traceid;
            try { traceid = (int)RQST_PGN.ID; } catch { traceid = 0; }
            string datastring = FormatMessageData(RQST_PGN.DATA);
            RecordTraceData(traceid, datastring, RQST_PGN.LEN, "Tx");

            // The message is sent to the configured hardware
            //
            return PCANBasic.Write(PCANHandle, ref RQST_PGN);
        }

        /// <summary>
        /// Writes a Reset CAN message
        /// </summary>
        /// <param name="ServiceComponentId">The Service action to be reset</param>
        /// <returns>Status of the PCAN handle</returns>
        private static TPCANStatus WriteRESET(string ServiceComponentId)
        {
            // We create a TPCANMsg message structure 
            //
            TPCANMsg PGN = new()
            {
                DATA = new byte[8] { 0, 0, 0, 0, 0, 0, 0, 0 },
                ID = 0x9CDE27F9,
                LEN = 8,
                MSGTYPE = TPCANMessageType.PCAN_MESSAGE_EXTENDED
            };

            PGN.DATA[1] = Convert.ToByte(ServiceComponentId, 16);

            string data_debug = "";

            for (int i = 0; i < PGN.DATA.Length; i++)
            {
                data_debug += PGN.DATA[i].ToString("X").PadLeft(2, '0');
            }

            log.Debug("WriteRESET - (ID: " + PGN.ID.ToString("X") + " DATA: " + data_debug + ")");

            // Record message to trace, if active
            int traceid;
            try { traceid = (int)PGN.ID; } catch { traceid = 0; }
            string datastring = FormatMessageData(PGN.DATA);
            RecordTraceData(traceid, datastring, PGN.LEN, "Tx");

            return PCANBasic.Write(PCANHandle, ref PGN);
        }

        /// <summary>
        /// Writes a DM14 memory access request
        /// </summary>
        /// <param name="data">Data to be written</param>
        /// <returns>Status of the PCAN handle</returns>
        private static TPCANStatus WriteDM14(string data)
        {
            // We create a TPCANMsg message structure 
            //
            TPCANMsg PGN = new()
            {
                DATA = new byte[8],
                ID = 0x18D927F9,
                LEN = 8,
                MSGTYPE = TPCANMessageType.PCAN_MESSAGE_EXTENDED
            };

            string data_debug = "";

            for (int i = 0; i < PGN.LEN; i++)
            {
                PGN.DATA[i] = Convert.ToByte(data.Substring(i * 2, 2), 16);
                data_debug += PGN.DATA[i].ToString("X").PadLeft(2, '0');
            }

            log.Debug("WriteDM14 - (ID: " + PGN.ID.ToString("X") + " DATA: " + data_debug + ")");

            // Record message to trace, if active
            int traceid;
            try { traceid = (int)PGN.ID; } catch { traceid = 0; }
            string datastring = FormatMessageData(PGN.DATA);
            RecordTraceData(traceid, datastring, PGN.LEN, "Tx");

            // The message is sent to the configured hardware
            //
            return PCANBasic.Write(PCANHandle, ref PGN);
        }

        /// <summary>
        /// Writes a DM16 message
        /// </summary>
        /// <param name="data">Data to be written</param>
        /// <returns>Status of the PCAN handle</returns>
        private static TPCANStatus WriteDM16(string data)
        {
            // We create a TPCANMsg message structure 
            //
            TPCANMsg PGN = new()
            {
                DATA = new byte[8],
                ID = 0x98D727F9,
                LEN = 7,
                MSGTYPE = TPCANMessageType.PCAN_MESSAGE_EXTENDED
            };

            string data_debug = "";

            for (int i = 0; i < PGN.LEN; i++)
            {
                PGN.DATA[i] = Convert.ToByte(data.Substring(i * 2, 2), 16);
                data_debug += PGN.DATA[i].ToString("X").PadLeft(2, '0');
            }

            log.Debug("WriteDM14 - (ID: " + PGN.ID.ToString("X") + " DATA: " + data_debug + ")");

            // Record message to trace, if active
            int traceid;
            try { traceid = (int)PGN.ID; } catch { traceid = 0; }
            string datastring = FormatMessageData(PGN.DATA);
            RecordTraceData(traceid, datastring, PGN.LEN, "Tx");

            // The message is sent to the configured hardware
            //
            return PCANBasic.Write(PCANHandle, ref PGN);
        }

        /// <summary>
        /// Writes a DM16 message that only contains one byte of data
        /// </summary>
        /// <param name="data">Data to be written</param>
        /// <returns>Status of the PCAN handle</returns>
        private static TPCANStatus WriteDM16SingleByte(string data)
        {
            // We create a TPCANMsg message structure 
            //
            TPCANMsg PGN = new()
            {
                DATA = new byte[8],
                ID = 0x18D727F9,
                LEN = 2,
                MSGTYPE = TPCANMessageType.PCAN_MESSAGE_EXTENDED
            };

            PGN.DATA[0] = 0x01;
            PGN.DATA[1] = Convert.ToByte(data, 16);

            string data_debug = PGN.DATA[0].ToString("X").PadLeft(2, '0') + PGN.DATA[1].ToString("X").PadLeft(2, '0');
            log.Debug("WriteDM16SingleByte - (ID: " + PGN.ID.ToString("X") + " DATA: " + data_debug + ")");

            // Record message to trace, if active
            int traceid;
            try { traceid = (int)PGN.ID; } catch { traceid = 0; }
            string datastring = FormatMessageData(PGN.DATA);
            RecordTraceData(traceid, datastring, PGN.LEN, "Tx");

            // The message is sent to the configured hardware
            //
            return PCANBasic.Write(PCANHandle, ref PGN);
        }

        /// <summary>
        /// Help Function used to get an error as text
        /// </summary>
        /// <param name="error">Error code to be translated</param>
        /// <returns>A text with the translated error</returns>
        public static string GetFormattedError(TPCANStatus error)
        {
            StringBuilder strTemp;

            // Creates a buffer big enough for an error-text
            //
            strTemp = new(256);
            // Gets the text using the GetErrorText API function
            // If the function success, the translated error is returned. If it fails,
            // a text describing the current error is returned.
            //
            if (PCANBasic.GetErrorText(error, 0x09, strTemp) != TPCANStatus.PCAN_ERROR_OK)
            {
                return string.Format("An error occurred. Error-code's text ({0:X}) couldn't be retrieved", error);
            }
            else
            {
                return strTemp.ToString();
            }
        }
    }
}