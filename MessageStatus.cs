using System.Runtime.InteropServices;
using Peak.Can.Basic;
using TPCANTimestampFD = System.UInt64;

namespace Infintium_Service.CANLayer
{
    public class MessageStatus
    {
        private TPCANMsgFD m_Msg;
        private TPCANTimestampFD m_TimeStamp;
        private readonly int m_iIndex;
        private int m_Count;
        private bool m_bWasChanged;

        public MessageStatus(TPCANMsgFD canMsg, TPCANTimestampFD canTimestamp, [Optional]int listIndex)
        {
            m_Msg = canMsg;
            m_TimeStamp = canTimestamp;
            m_iIndex = listIndex;
            m_Count = 1;
            m_bWasChanged = false;
        }

        public void Update(TPCANMsgFD canMsg, TPCANTimestampFD canTimestamp)
        {
            m_Msg = canMsg;
            m_TimeStamp = canTimestamp;
            m_bWasChanged = true;
            m_Count += 1;
        }

        public TPCANMsgFD CANMsg
        {
            get { return m_Msg; }
        }

        public TPCANTimestampFD Timestamp
        {
            get { return m_TimeStamp; }
        }

        public int Position
        {
            get { return m_iIndex; }
        }

        public string? TypeString
        {
            get { return GetMsgTypeString(); }
        }

        public string? IdString
        {
            get { return GetIdString(); }
        }

        public string DataString
        {
            get { return GetDataString(); }
        }

        public int Count
        {
            get { return m_Count; }
        }

        public bool MarkedAsUpdated
        {
            get { return m_bWasChanged; }
            set { m_bWasChanged = value; }
        }

        public string? TimeString
        {
            get { return GetTimeString(); }
        }

        public int Length
        {
            get { return GetLength(); }
        }

        private string GetTimeString()
        {
            double fTime;

            fTime = m_TimeStamp / 1000.0;
            return fTime.ToString("F1");
        }

        /// <summary>
        /// Convert a CAN DLC value into the actual data length of the CAN/CAN-FD frame.
        /// </summary>
        /// <param name="dlc">A value between 0 and 15 (CAN and FD DLC range)</param>
        /// <param name="isSTD">A value indicating if the msg is a standard CAN (FD Flag not checked)</param>
        /// <returns>The length represented by the DLC</returns>
        public static int GetLengthFromDLC(int dlc, bool isSTD)
        {
            if (dlc <= 8)
            {
                return dlc;
            }

            if (isSTD)
            {
                return 8;
            }

            return dlc switch
            {
                9 => 12,
                10 => 16,
                11 => 20,
                12 => 24,
                13 => 32,
                14 => 48,
                15 => 64,
                _ => dlc,
            };
        }

        private string GetDataString()
        {
            string strTemp;

            strTemp = "";

            if ((m_Msg.MSGTYPE & TPCANMessageType.PCAN_MESSAGE_RTR) == TPCANMessageType.PCAN_MESSAGE_RTR)
            {
                return "Remote Request";
            }
            else
            {
                for (int i = 0; i < GetLengthFromDLC(m_Msg.DLC, (m_Msg.MSGTYPE & TPCANMessageType.PCAN_MESSAGE_FD) == 0); i++)
                {
                    strTemp += string.Format("{0:X2} ", m_Msg.DATA[i]);
                }
            }

            return strTemp;
        }

        private string GetIdString()
        {
            //format the ID of the message
            if ((m_Msg.MSGTYPE & TPCANMessageType.PCAN_MESSAGE_EXTENDED) == TPCANMessageType.PCAN_MESSAGE_EXTENDED)
            {
                return string.Format("{0:X8}", m_Msg.ID);
            }
            else
            {
                return string.Format("{0:X3}", m_Msg.ID);
            }
        }

        private string GetMsgTypeString()
        {
            string strTemp;

            if ((m_Msg.MSGTYPE & TPCANMessageType.PCAN_MESSAGE_STATUS) == TPCANMessageType.PCAN_MESSAGE_STATUS)
            {
                return "STATUS";
            }

            if ((m_Msg.MSGTYPE & TPCANMessageType.PCAN_MESSAGE_ERRFRAME) == TPCANMessageType.PCAN_MESSAGE_ERRFRAME)
            {
                return "ERROR";
            }

            if ((m_Msg.MSGTYPE & TPCANMessageType.PCAN_MESSAGE_EXTENDED) == TPCANMessageType.PCAN_MESSAGE_EXTENDED)
            {
                strTemp = "EXT";
            }
            else
            {
                strTemp = "STD";
            }

            if ((m_Msg.MSGTYPE & TPCANMessageType.PCAN_MESSAGE_RTR) == TPCANMessageType.PCAN_MESSAGE_RTR)
            {
                strTemp += "/RTR";
            }
            else
            {
                if ((int)m_Msg.MSGTYPE > (int)TPCANMessageType.PCAN_MESSAGE_EXTENDED)
                {
                    strTemp += " [ ";
                    if ((m_Msg.MSGTYPE & TPCANMessageType.PCAN_MESSAGE_FD) == TPCANMessageType.PCAN_MESSAGE_FD)
                    {
                        strTemp += " FD";
                    }
                    if ((m_Msg.MSGTYPE & TPCANMessageType.PCAN_MESSAGE_BRS) == TPCANMessageType.PCAN_MESSAGE_BRS)
                    {
                        strTemp += " BRS";
                    }
                    if ((m_Msg.MSGTYPE & TPCANMessageType.PCAN_MESSAGE_ESI) == TPCANMessageType.PCAN_MESSAGE_ESI)
                    {
                        strTemp += " ESI";
                    }
                    strTemp += " ]";
                }
            }

            return strTemp;
        }

        private int GetLength()
        {
            return GetLengthFromDLC(m_Msg.DLC, (m_Msg.MSGTYPE & TPCANMessageType.PCAN_MESSAGE_FD) == 0);
        }
    }
}
