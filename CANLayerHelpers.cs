using System.Diagnostics;

namespace Infintium_Service.CANLayer
{
    internal static class CANLayerHelpers
    {
        /// <summary>
        /// Enumeration describing CAN Adapter
        /// </summary>
        public enum ConnectedCANDevice
        {
            NONE = 0,
            PEAK = 1,
            KVASER = 2
        };

        /// <summary>
        /// Holds the value of the connected CAN Adapter
        /// </summary>
        public static ConnectedCANDevice CANDeviceInUse = 0;

        /// <summary>
        /// global flag to prevent user from retrieving an absurdly large DM02 repeatedly
        /// </summary>
        public static bool clear_to_retrieve = true;

        /// <summary>
        /// global flag to prevent application from constantly looking for previously active faults
        /// </summary>
        public static bool look_for_faults = true;

        public static decimal DM01_SuspectParameterNumber = 0;
        public static byte DM01_FailureModeIdentifier = 0;

        public static Stopwatch Unit_Timeout = new();
        public static bool Unit_Connection_Good = false;

        public static Stopwatch Tel_Timeout = new();
        public static bool Tel_Connection_Good = false;

        public static bool Telemetry_Active_Status;
    }
}