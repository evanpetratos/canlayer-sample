using log4net;
﻿using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using static Infintium_Service.CANLayer.CANLayerHelpers;

namespace Infintium_Service.CANLayer
{
    public class CANLib
    {
        /// <summary>
        /// Values-Refreshed event handler
        /// </summary>
        public static event EventHandler? CANLib_ValuesRefreshed;

        /// <summary>
        /// Logging interface for CANLib
        /// </summary>
        private static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod()?.DeclaringType!);

        /// <summary>
        /// Message Dictionary for DBC
        /// </summary>
        public static Dictionary<string, List<List<string>>> Message_Dict = new();

        // DM01
        public string? Active_SPN { get; private set; }
        public string? Active_FMI { get; private set; }
        public static ObservableCollection<KeyValuePair<int, DTC>>? ActiveFaults { get; private set; }

        // DM02
        public static ObservableCollection<KeyValuePair<int, DTC>>? PrevActiveFaults { get; private set; }

        // AF1
        public static decimal TankPressure_kPa
        {
            get { return _TankPressure_kPa; }
            private set { _TankPressure_kPa = value; }
        }
        private static decimal _TankPressure_kPa = 0;

        // CI
        public static string ModelNumber
        {
            get { return _ModelNumber; }
            private set { _ModelNumber = value; }
        }
        private static string _ModelNumber = "";

        // DCDC1VC
        public static decimal StackVoltage_V
        {
            get { return _StackVoltage_V; }
            private set { _StackVoltage_V = value; }
        }
        private static decimal _StackVoltage_V = 0;
        public static decimal StackCurrent_A
        {
            get { return _StackCurrent_A; }
            private set { _StackCurrent_A = value; }
        }
        private static decimal _StackCurrent_A = 0;

        // DCDC1S2
        public static decimal StackPower_W
        {
            get { return _StackPower_W; }
            private set { _StackPower_W = value; }
        }
        private static decimal _StackPower_W = 0;

        // DCDC1T
        public static decimal DCDCTemperature_C
        {
            get { return _DCDCTemperature_C; }
            private set { _DCDCTemperature_C = value; }
        }
        private static decimal _DCDCTemperature_C = 0;

        // DCDC1LD
        public static decimal TotalStackEnergy
        {
            get { return _TotalStackEnergy; }
            private set { _TotalStackEnergy = value; }
        }
        private static decimal _TotalStackEnergy = 0;

        // DCDC1LL
        public static decimal TargetStackCurrent_A
        {
            get { return _TargetStackCurrent_A; }
            private set { _TargetStackCurrent_A = value; }
        }
        private static decimal _TargetStackCurrent_A = 0;

        // DCDCIC
        public static byte EnableForward
        {
            get { return _EnableForward; }
            private set { _EnableForward = value; }
        }
        private static byte _EnableForward = 0;
        public static byte EnableDebug
        {
            get { return _EnableDebug; }
            private set { _EnableDebug = value; }
        }
        private static byte _EnableDebug = 0;

        // DD1
        public static decimal FuelLevel_pct
        {
            get { return _FuelLevel_pct; }
            private set { _FuelLevel_pct = value; }
        }
        private static decimal _FuelLevel_pct = 0;
        public static decimal StateOfCharge_pct
        {
            get { return _StateOfCharge_pct; }
            private set { _StateOfCharge_pct = value; }
        }
        private static decimal _StateOfCharge_pct = 0;

        // DM01
        public static bool AmberWarningLamp
        {
            get { return DM01_AmberWarningLamp; }
            private set { DM01_AmberWarningLamp = value; }
        }
        private static bool DM01_AmberWarningLamp = false;
        public static bool RedStopLamp
        {
            get { return DM01_RedStopLamp; }
            private set { DM01_RedStopLamp = value; }
        }
        private static bool DM01_RedStopLamp = false;
        public static bool MalfunctionIndicatorLamp
        {
            get { return DM01_MalfunctionIndicatorLamp; }
            private set { DM01_MalfunctionIndicatorLamp = value; }
        }
        private static bool DM01_MalfunctionIndicatorLamp = false;

        private static int DM01_OccurrenceCount = 0;
        private static decimal DM01_SuspectParameterNumber2 = 0;
        private static byte DM01_FailureModeIdentifier2 = 0;
        private static int DM01_OccurrenceCount2 = 0;
        private static decimal DM01_SuspectParameterNumber3 = 0;
        private static byte DM01_FailureModeIdentifier3 = 0;
        private static int DM01_OccurrenceCount3 = 0;
        private static decimal DM01_SuspectParameterNumber4 = 0;
        private static byte DM01_FailureModeIdentifier4 = 0;
        private static int DM01_OccurrenceCount4 = 0;
        private static decimal DM01_SuspectParameterNumber5 = 0;
        private static byte DM01_FailureModeIdentifier5 = 0;
        private static int DM01_OccurrenceCount5 = 0;
        private static decimal DM01_SuspectParameterNumber6 = 0;
        private static byte DM01_FailureModeIdentifier6 = 0;
        private static int DM01_OccurrenceCount6 = 0;
        private static decimal DM01_SuspectParameterNumber7 = 0;
        private static byte DM01_FailureModeIdentifier7 = 0;
        private static int DM01_OccurrenceCount7 = 0;
        private static decimal DM01_SuspectParameterNumber8 = 0;
        private static byte DM01_FailureModeIdentifier8 = 0;
        private static int DM01_OccurrenceCount8 = 0;
        private static decimal DM01_SuspectParameterNumber9 = 0;
        private static byte DM01_FailureModeIdentifier9 = 0;
        private static int DM01_OccurrenceCount9 = 0;
        private static decimal DM01_SuspectParameterNumber10 = 0;
        private static byte DM01_FailureModeIdentifier10 = 0;
        private static int DM01_OccurrenceCount10 = 0;
        private static decimal DM01_SuspectParameterNumber11 = 0;
        private static byte DM01_FailureModeIdentifier11 = 0;
        private static int DM01_OccurrenceCount11 = 0;
        private static decimal DM01_SuspectParameterNumber12 = 0;
        private static byte DM01_FailureModeIdentifier12 = 0;
        private static int DM01_OccurrenceCount12 = 0;

        // DM02
        private static decimal DM02_SuspectParameterNumber = 0;
        private static byte DM02_FailureModeIdentifier = 0;
        private static int DM02_OccurrenceCount = 0;
        private static decimal DM02_SuspectParameterNumber2 = 0;
        private static byte DM02_FailureModeIdentifier2 = 0;
        private static int DM02_OccurrenceCount2 = 0;
        private static decimal DM02_SuspectParameterNumber3 = 0;
        private static byte DM02_FailureModeIdentifier3 = 0;
        private static int DM02_OccurrenceCount3 = 0;
        private static decimal DM02_SuspectParameterNumber4 = 0;
        private static byte DM02_FailureModeIdentifier4 = 0;
        private static int DM02_OccurrenceCount4 = 0;
        private static decimal DM02_SuspectParameterNumber5 = 0;
        private static byte DM02_FailureModeIdentifier5 = 0;
        private static int DM02_OccurrenceCount5 = 0;
        private static decimal DM02_SuspectParameterNumber6 = 0;
        private static byte DM02_FailureModeIdentifier6 = 0;
        private static int DM02_OccurrenceCount6 = 0;
        private static decimal DM02_SuspectParameterNumber7 = 0;
        private static byte DM02_FailureModeIdentifier7 = 0;
        private static int DM02_OccurrenceCount7 = 0;
        private static decimal DM02_SuspectParameterNumber8 = 0;
        private static byte DM02_FailureModeIdentifier8 = 0;
        private static int DM02_OccurrenceCount8 = 0;
        private static decimal DM02_SuspectParameterNumber9 = 0;
        private static byte DM02_FailureModeIdentifier9 = 0;
        private static int DM02_OccurrenceCount9 = 0;
        private static decimal DM02_SuspectParameterNumber10 = 0;
        private static byte DM02_FailureModeIdentifier10 = 0;
        private static int DM02_OccurrenceCount10 = 0;
        private static decimal DM02_SuspectParameterNumber11 = 0;
        private static byte DM02_FailureModeIdentifier11 = 0;
        private static int DM02_OccurrenceCount11 = 0;
        private static decimal DM02_SuspectParameterNumber12 = 0;
        private static byte DM02_FailureModeIdentifier12 = 0;
        private static int DM02_OccurrenceCount12 = 0;

        // DM16_OST
        public static decimal? BinaryData_OST
        {
            get { return _BinaryData_OST; }
            set { _BinaryData_OST = value; }
        }
        private static decimal? _BinaryData_OST;

        // DM16_MSC
        public static decimal? BinaryData_MSC
        {
            get { return _BinaryData_MSC; }
            set { _BinaryData_MSC = value; }
        }
        private static decimal? _BinaryData_MSC;

        // E1NET1
        public static byte MACAddressOctet6
        {
            get { return _MACAddressOctet6; }
            private set { _MACAddressOctet6 = value; }
        }
        private static byte _MACAddressOctet6 = 0;
        public static byte MACAddressOctet5
        {
            get { return _MACAddressOctet5; }
            private set { _MACAddressOctet5 = value; }
        }
        private static byte _MACAddressOctet5 = 0;
        public static byte MACAddressOctet4
        {
            get { return _MACAddressOctet4; }
            private set { _MACAddressOctet4 = value; }
        }
        private static byte _MACAddressOctet4 = 0;
        public static byte MACAddressOctet3
        {
            get { return _MACAddressOctet3; }
            private set { _MACAddressOctet3 = value; }
        }
        private static byte _MACAddressOctet3 = 0;
        public static byte MACAddressOctet2
        {
            get { return _MacAddressOctet2; }
            private set { _MacAddressOctet2 = value; }
        }
        private static byte _MacAddressOctet2 = 0;
        public static byte MACAddressOctet1
        {
            get { return _MacAddressOctet1; }
            private set { _MacAddressOctet1 = value; }
        }
        private static byte _MacAddressOctet1 = 0;
        public static byte DefaultGatewayOctet4
        {
            get { return _DefaultGatewayOctet4; }
            private set { _DefaultGatewayOctet4 = value; }
        }
        private static byte _DefaultGatewayOctet4 = 0;
        public static byte DefaultGatewayOctet3
        {
            get { return _DefaultGatewayOctet3; }
            private set { _DefaultGatewayOctet3 = value; }
        }
        private static byte _DefaultGatewayOctet3 = 0;
        public static byte DefaultGatewayOctet2
        {
            get { return _DefaultGatewayOctet2; }
            private set { _DefaultGatewayOctet2 = value; }
        }
        private static byte _DefaultGatewayOctet2 = 0;
        public static byte DefaultGatewayOctet1
        {
            get { return _DefaultGatewayOctet1; }
            private set { _DefaultGatewayOctet1 = value; }
        }
        private static byte _DefaultGatewayOctet1 = 0;
        public static byte SubnetMaskOctet4
        {
            get { return _SubnetMaskOctet4; }
            private set { _SubnetMaskOctet4 = value; }
        }
        private static byte _SubnetMaskOctet4 = 0;
        public static byte SubnetMaskOctet3
        {
            get { return _SubnetMaskOctet3; }
            private set { _SubnetMaskOctet3 = value; }
        }
        private static byte _SubnetMaskOctet3 = 0;
        public static byte SubnetMaskOctet2
        {
            get { return _SubnetMaskOctet2; }
            private set { _SubnetMaskOctet2 = value; }
        }
        private static byte _SubnetMaskOctet2 = 0;
        public static byte SubnetMaskOctet1
        {
            get { return _SubnetMaskOctet1; }
            private set { _SubnetMaskOctet1 = value; }
        }
        private static byte _SubnetMaskOctet1 = 0;
        public static byte IPv4AddressOctet4
        {
            get { return _IPv4AddressOctet4; }
            private set { _IPv4AddressOctet4 = value; }
        }
        private static byte _IPv4AddressOctet4 = 0;
        public static byte IPv4AddressOctet3
        {
            get { return _IPv4AddressOctet3; }
            private set { _IPv4AddressOctet3 = value; }
        }
        private static byte _IPv4AddressOctet3 = 0;
        public static byte IPv4AddressOctet2
        {
            get { return _IPv4AddressOctet2; }
            private set { _IPv4AddressOctet2 = value; }
        }
        private static byte _IPv4AddressOctet2 = 0;
        public static byte IPv4AddressOctet1
        {
            get { return _IPv4AddressOctet1; }
            private set { _IPv4AddressOctet1 = value; }
        }
        private static byte _IPv4AddressOctet1 = 0;
        public static byte EthernetLinkStatus
        {
            get { return _EthernetLinkStatus; }
            private set { _EthernetLinkStatus = value; }
        }
        private static byte _EthernetLinkStatus = 0;
        public static byte DHCPStatus
        {
            get { return _DHCPStatus; }
            private set { _DHCPStatus = value; }
        }
        private static byte _DHCPStatus = 0;

        // EAMC
        public static decimal CompressorSpeed_pct
        {
            get { return _CompressorSpeed_pct; }
            private set { _CompressorSpeed_pct = value; }
        }
        private static decimal _CompressorSpeed_pct = 0;

        // EAC
        public static decimal CoolantPressure_kPa
        {
            get { return _CoolantPressure_kPa; }
            private set { _CoolantPressure_kPa = value; }
        }
        private static decimal _CoolantPressure_kPa = 0;

        // EAPECF1C
        public static decimal PrimaryFanSpeed_pct
        {
            get { return _PrimaryFanSpeed_pct; }
            private set { _PrimaryFanSpeed_pct = value; }
        }
        private static decimal _PrimaryFanSpeed_pct = 0;

        // EAPECPC
        public static decimal CoolantPumpSpeed_pct
        {
            get { return _CoolantPumpSpeed_pct; }
            private set { _CoolantPumpSpeed_pct = value; }
        }
        private static decimal _CoolantPumpSpeed_pct = 0;

        // EES
        public static bool? SafetyWireStatus
        {
            get { return _SafetyWireStatus; }
            private set { _SafetyWireStatus = value; }
        }
        private static bool? _SafetyWireStatus = null;

        // EGLI
        public static decimal StackHydrogenSensor_pct
        {
            get { return _StackHydrogenSensor_pct; }
            private set { _StackHydrogenSensor_pct = value; }
        }
        private static decimal _StackHydrogenSensor_pct = 0;
        public static decimal TankHydrogenSensor_pct
        {
            get { return _TankHydrogenSensor_pct; }
            private set { _TankHydrogenSensor_pct = value; }
        }
        private static decimal _TankHydrogenSensor_pct = 0;

        // EH
        public static decimal TotalECURunTime
        {
            get { return _TotalECURunTime; }
            private set { _TotalECURunTime = value; }
        }
        private static decimal _TotalECURunTime = 0;

        // EOI
        public static decimal TimeRemainingInState
        {
            get { return _TimeRemainingInState; }
            private set { _TimeRemainingInState = value; }
        }
        private static decimal _TimeRemainingInState = 0;
        public static bool? EmergencyShutdownIndication
        {
            get { return _EmergencyShutdownIndication; }
            private set { _EmergencyShutdownIndication = value; }
        }
        private static bool? _EmergencyShutdownIndication = null;
        public static byte CoolantPumpControl
        {
            get { return _CoolantPumpControl; }
            private set { _CoolantPumpControl = value; }
        }
        private static byte _CoolantPumpControl = 0;
        public static decimal StackDerateRequest_pct
        {
            get { return _StackDerateRequest_pct; }
            private set { _StackDerateRequest_pct = value; }
        }
        private static decimal _StackDerateRequest_pct = 0;

        // ET4
        public static decimal CoolantOutletTemperature_C
        {
            get { return _CoolantOutletTemperature_C; }
            private set { _CoolantOutletTemperature_C = value; }
        }
        private static decimal _CoolantOutletTemperature_C = 0;

        // GFC
        public static decimal TotalFuelUsed
        {
            get { return _TotalFuelUsed; }
            private set { _TotalFuelUsed = value; }
        }
        private static decimal _TotalFuelUsed = 0;

        // GFI7
        public static decimal FuelTemperature
        {
            get { return _FuelTemperature; }
            private set { _FuelTemperature = value; }
        }
        private static decimal _FuelTemperature = 0;
        public static bool? DataConnector
        {
            get { return _DataConnector; }
            private set { _DataConnector = value; }
        }
        private static bool? _DataConnector = null;
        public static bool? FillCap
        {
            get { return _FillCap; }
            private set { _FillCap = value; }
        }
        private static bool? _FillCap = null;

        // GFP2
        public static decimal TargetAnodeInletPressure_kPa
        {
            get { return _TargetAnodeInletPressure_kPa; }
            private set { _TargetAnodeInletPressure_kPa = value; }
        }
        private static decimal _TargetAnodeInletPressure_kPa = 0;
        public static decimal AnodeInletPressure_kPa
        {
            get { return _AnodeInletPressure_kPa; }
            private set { _AnodeInletPressure_kPa = value; }
        }
        private static decimal _AnodeInletPressure_kPa = 0;

        // HOURS
        public static decimal EngineTotalHoursOfOperation
        {
            get { return _EngineTotalHoursOfOperation; }
            private set { _EngineTotalHoursOfOperation = value; }
        }
        private static decimal _EngineTotalHoursOfOperation = 0;

        // HVES1D1
        public static decimal BatteryVoltage_V
        {
            get { return _BatteryVoltage_V; }
            private set { _BatteryVoltage_V = value; }
        }
        private static decimal _BatteryVoltage_V = 0;
        public static decimal BatteryCurrent_A
        {
            get { return _BatteryCurrent_A; }
            private set { _BatteryCurrent_A = value; }
        }
        private static decimal _BatteryCurrent_A = 0;

        // HVES1D2
        public static decimal MaximumCellVoltage_V
        {
            get { return _MaximumCellVoltage_V; }
            private set { _MaximumCellVoltage_V = value; }
        }
        private static decimal _MaximumCellVoltage_V = 0;
        public static decimal MinimumCellVoltage_V
        {
            get { return _MinimumCellVoltage_V; }
            private set { _MinimumCellVoltage_V = value; }
        }
        private static decimal _MinimumCellVoltage_V = 0;

        // HVES1D3
        public static decimal BatteryMaximumTemperature_C
        {
            get { return _BatteryMaximumTemperature_C; }
            private set { _BatteryMaximumTemperature_C = value; }
        }
        private static decimal _BatteryMaximumTemperature_C = 0;

        // IC1
        public static decimal AirInletPressure_kPa
        {
            get { return _AirInletPressure_kPa; }
            private set { _AirInletPressure_kPa = value; }
        }
        private static decimal _AirInletPressure_kPa;
        public static decimal StackTemperature_C
        {
            get { return _StackTemperature_C; }
            private set { _StackTemperature_C = value; }
        }
        private static decimal _StackTemperature_C = 0;
        public static decimal ExhaustTemperature_C
        {
            get { return _ExhaustTemperature_C; }
            private set { _ExhaustTemperature_C = value; }
        }
        private static decimal _ExhaustTemperature_C = 0;

        // SERV
        public static string? ServiceComponentIdentification
        {
            get { return _ServiceComponentIdentification; }
            private set { _ServiceComponentIdentification = value; }
        }
        private static string? _ServiceComponentIdentification = "";
        public static decimal ServiceDelayOperationalTimedBased
        {
            get { return _ServiceDelayOperationalTimeBased; }
            private set { _ServiceDelayOperationalTimeBased = value; }
        }
        private static decimal _ServiceDelayOperationalTimeBased = 0;

        // SPOS
        public static byte HeaterRelay
        {
            get { return SPOS_HeaterRelay; }
            private set { SPOS_HeaterRelay = value; }
        }
        private static byte SPOS_HeaterRelay = 0;
        public static byte DCDCIgnition
        {
            get { return SPOS_DCDCIgnition; }
            private set { SPOS_DCDCIgnition = value; }
        }
        private static byte SPOS_DCDCIgnition = 0;
        public static byte TruckContactor
        {
            get { return SPOS_TruckContactor; }
            private set { SPOS_TruckContactor = value; }
        }
        private static byte SPOS_TruckContactor = 0;
        public static byte SWSRelay
        {
            get { return SPOS_SWSRelay; }
            private set { SPOS_SWSRelay = value; }
        }
        private static byte SPOS_SWSRelay = 0;
        public static byte BMSIgnition
        {
            get { return SPOS_BMSIgnition; }
            private set { SPOS_BMSIgnition = value; }
        }
        private static byte SPOS_BMSIgnition = 0;
        public static byte VBridge
        {
            get { return SPOS_VBridge; }
            private set { SPOS_VBridge = value; }
        }
        private static byte SPOS_VBridge = 0;
        public static byte TankValve
        {
            get { return SPOS_TankValve; }
            private set { SPOS_TankValve = value; }
        }
        private static byte SPOS_TankValve = 0;
        public static byte StartButtonLED
        {
            get { return SPOS_StartButtonLED; }
            private set { SPOS_StartButtonLED = value; }
        }
        private static byte SPOS_StartButtonLED = 0;
        public static byte PrechargeRelay
        {
            get { return SPOS_PrechargeRelay; }
            private set { SPOS_PrechargeRelay = value; }
        }
        private static byte SPOS_PrechargeRelay = 0;
        public static byte BatteryContactor
        {
            get { return SPOS_BatteryContactor; }
            private set { SPOS_BatteryContactor = value; }
        }
        private static byte SPOS_BatteryContactor = 0;
        public static byte Fan2Enable
        {
            get { return SPOS_Fan2Enable; }
            private set { SPOS_Fan2Enable = value; }
        }
        private static byte SPOS_Fan2Enable = 0;
        public static byte Fan1Enable
        {
            get { return SPOS_Fan1Enable; }
            private set { SPOS_Fan1Enable = value; }
        }
        private static byte SPOS_Fan1Enable = 0;
        public static byte PurgeValve
        {
            get { return SPOS_PurgeValve; }
            private set { SPOS_PurgeValve = value; }
        }
        private static byte SPOS_PurgeValve = 0;
        public static byte SupplyValve
        {
            get { return SPOS_SupplyValve; }
            private set { SPOS_SupplyValve = value; }
        }
        private static byte SPOS_SupplyValve = 0;
        public static byte StackContactor
        {
            get { return SPOS_StackContactor; }
            private set { SPOS_StackContactor = value; }
        }
        private static byte SPOS_StackContactor = 0;
        public static byte DCDCContactor
        {
            get { return SPOS_DCDCContactor; }
            private set { SPOS_DCDCContactor = value; }
        }
        private static byte SPOS_DCDCContactor = 0;

        // SOFT
        public static string SoftwareVersionNumber
        {
            get { return _SoftwareVersionNumber; }
            private set { _SoftwareVersionNumber = value; }
        }
        private static string _SoftwareVersionNumber = "";

        // TDCI
        public static byte CANBusStatus
        {
            get { return _CANBusStatus; }
            private set { _CANBusStatus = value; }
        }
        private static byte _CANBusStatus = 0;
        public static decimal CANBusRxCount
        {
            get { return _CANBusRxCount; }
            private set { _CANBusRxCount = value; }
        }
        private static decimal _CANBusRxCount = 0;

        // TDMI
        public static byte MQTTClientStatus
        {
            get { return _MQTTClientStatus; }
            private set { _MQTTClientStatus = value; }
        }
        private static byte _MQTTClientStatus = 0;
        public static decimal MQTTClientTxBytes
        {
            get { return _MQTTClientTxBytes; }
            private set { _MQTTClientTxBytes = value; }
        }
        private static decimal _MQTTClientTxBytes = 0;

        // TDSI1
        public static decimal OSUptime_s
        {
            get { return _OSUptime_s; }
            private set { _OSUptime_s = value; }
        }
        private static decimal _OSUptime_s = 0;
        public static decimal AppUptime_s
        {
            get { return _AppUptime_s; }
            private set { _AppUptime_s = value; }
        }
        private static decimal _AppUptime_s = 0;

        // TDSI2
        public static decimal CPUFrequency_Hz
        {
            get { return _CPUFrequency_Hz; }
            private set { _CPUFrequency_Hz = value; }
        }
        private static decimal _CPUFrequency_Hz = 0;
        public static decimal MemoryUsage_pct
        {
            get { return _MemoryUsage_pct; }
            private set { _MemoryUsage_pct = value; }
        }
        private static decimal _MemoryUsage_pct = 0;
        public static decimal CPUUsage_pct
        {
            get { return _CPUUsage_pct; }
            private set { _CPUUsage_pct = value; }
        }
        private static decimal _CPUUsage_pct = 0;
        public static decimal CPUTemperature_C
        {
            get { return _CPUTemperature_C; }
            private set { _CPUTemperature_C = value; }
        }
        private static decimal _CPUTemperature_C = 0;

        // TPCM
        private static decimal TPCM_Mux = 0;
        private static decimal TPCM_PGNOfThePacketedMessage16 = 0;
        private static decimal TPCM_PGNOfThePacketedMessage17 = 0;
        private static decimal TPCM_PGNOfThePacketedMessage19 = 0;
        private static decimal TPCM_PGNOfThePacketedMessage32 = 0;
        private static decimal TPCM_ParameterGrpNoOfPacketedMessage = 0;

        // UI
        public static string? UnitState
        {
            get { return _UnitState; }
            private set { _UnitState = value; }
        }
        private static string? _UnitState = "";
        public static string? ChargerState
        {
            get { return _ChargerState; }
            private set { _ChargerState = value; }
        }
        private static string? _ChargerState = "";
        public static bool? BatteryDerateActive
        {
            get { return _BatteryDerateActive; }
            private set { _BatteryDerateActive = value; }
        }
        private static bool? _BatteryDerateActive = null;
        public static bool? StackDerateActive
        {
            get { return _StackDerateActive; }
            private set { _StackDerateActive = value; }
        }
        private static bool? _StackDerateActive = null;

        // UP
        public static bool? TruckIdle
        {
            get { return _TruckIdle; }
            private set { _TruckIdle = value; }
        }
        private static bool? _TruckIdle = null;
        public static decimal TruckPower_W
        {
            get { return _TruckPower_W; }
            private set { _TruckPower_W = value; }
        }
        private static decimal _TruckPower_W = 0;

        // UP2
        public static decimal AncillaryLoad_W
        {
            get { return _AncillaryLoad_W; }
            private set { _AncillaryLoad_W = value; }
        }
        private static decimal _AncillaryLoad_W = 0;

        // US
        public static decimal CustomerCode
        {
            get { return _CustomerCode; }
            private set { _CustomerCode = value; }
        }
        private static decimal _CustomerCode = 0;
        public static decimal SerialNumber
        {
            get { return _SerialNumber; }
            private set { _SerialNumber = value; }
        }
        private static decimal _SerialNumber;

        // USC
        public static byte MainSystemBattery
        {
            get { return _MainSystemBattery; }
            private set { _MainSystemBattery = value; }
        }
        private static byte _MainSystemBattery = 0;

        // USI
        public static decimal TargetStackPower_W
        {
            get { return _TargetStackPower_W; }
            private set { _TargetStackPower_W = value; }
        }
        private static decimal _TargetStackPower_W = 0;
        public static decimal TargetStackVoltage_V
        {
            get { return _TargetStackVoltage_V; }
            private set { _TargetStackVoltage_V = value; }
        }
        private static decimal _TargetStackVoltage_V = 0;
        public static decimal TargetStackTemperature_C
        {
            get { return _TargetStackTemperature_C; }
            private set { _TargetStackTemperature_C = value; }
        }
        private static decimal _TargetStackTemperature_C = 0;
        public static decimal MinimumStackTemperature_C
        {
            get { return _MinimumStackTemperature_C; }
            private set { _MinimumStackTemperature_C = value; }
        }
        private static decimal _MinimumStackTemperature_C = 0;
        public static decimal MaximumStackTemperature_C
        {
            get { return _MaximumStackTemperature_C; }
            private set { _MaximumStackTemperature_C = value; }
        }
        private static decimal _MaximumStackTemperature_C = 0;

        // USI2
        public static decimal TargetAirInletPressure_kPa
        {
            get { return _TargetAirInletPressure_kPa; }
            private set { _TargetAirInletPressure_kPa = value; }
        }
        private static decimal _TargetAirInletPressure_kPa = 0;

        // VEP1
        public static decimal Group1SupplyVoltage_V
        {
            get { return _Group1SupplyVoltage_V; }
            private set { _Group1SupplyVoltage_V = value; }
        }
        private static decimal _Group1SupplyVoltage_V = 0;
        public static decimal MainSupplyVoltage_V
        {
            get { return _MainSupplyVoltage_V; }
            private set { _MainSupplyVoltage_V = value; }
        }
        private static decimal _MainSupplyVoltage_V = 0;

        // VEP2
        public static decimal Group2SupplyVoltage_V
        {
            get { return _Group2SupplyVoltage_V; }
            private set { _Group2SupplyVoltage_V = value; }
        }
        private static decimal _Group2SupplyVoltage_V = 0;

        // VEP6
        public static decimal Group3SupplyVoltage_V
        {
            get { return _Group3SupplyVoltage_V; }
            private set { _Group3SupplyVoltage_V = value; }
        }
        private static decimal _Group3SupplyVoltage_V = 0;
        public static decimal Group4SupplyVoltage_V
        {
            get { return _Group4SupplyVoltage_V; }
            private set { _Group4SupplyVoltage_V = value; }
        }
        private static decimal _Group4SupplyVoltage_V = 0;

        // WCM1
        public static byte NetworkTransceiverStatus1
        {
            get { return _NetworkTransceiverStatus1; }
            private set { _NetworkTransceiverStatus1 = value; }
        }
        private static byte _NetworkTransceiverStatus1 = 0;
        public static byte NetworkServiceStatus1
        {
            get { return _NetworkServiceStatus1; }
            private set { _NetworkServiceStatus1 = value; }
        }
        private static byte _NetworkServiceStatus1 = 0;
        public static byte NetworkAntennaStatus1
        {
            get { return _NetworkAntennaStatus1; }
            private set { _NetworkAntennaStatus1 = value; }
        }
        private static byte _NetworkAntennaStatus1 = 0;
        public static byte NetworkSignalStrength1_pct
        {
            get { return _NetworkSignalStrength1_pct; }
            private set { _NetworkSignalStrength1_pct = value; }
        }
        private static byte _NetworkSignalStrength1_pct = 0;
        public static byte WirelessCommNetworkType1
        {
            get { return _WirelessCommNetworkType1; }
            private set { _WirelessCommNetworkType1 = value; }
        }
        private static byte _WirelessCommNetworkType1 = 0;

        /// <summary>
        /// Resets all data shown on the UI
        /// </summary>
        public static void ResetData()
        {
            // AF1
            TankPressure_kPa = 0;

            // DCDCIC
            EnableForward = 0;
            EnableDebug = 0;

            // EAMC
            CompressorSpeed_pct = 0;

            // EAPECF1C
            PrimaryFanSpeed_pct = 0;

            // EAPECPC
            CoolantPumpSpeed_pct = 0;

            // DCDC1VC
            StackVoltage_V = 0;
            StackCurrent_A = 0;

            // DCDC1S2
            StackPower_W = 0;

            // DCDC1T
            DCDCTemperature_C = 0;

            // DCDC1LL
            TargetStackCurrent_A = 0;

            // EOI
            EmergencyShutdownIndication = null;

            // GFI7
            DataConnector = null;
            FillCap = null;

            // EGLI
            StackHydrogenSensor_pct = 0;
            TankHydrogenSensor_pct = 0;

            // SPOS
            HeaterRelay = 0;
            DCDCIgnition = 0;
            TruckContactor = 0;
            SWSRelay = 0;
            BMSIgnition = 0;
            VBridge = 0;
            TankValve = 0;
            StartButtonLED = 0;
            PrechargeRelay = 0;
            BatteryContactor = 0;
            Fan2Enable = 0;
            Fan1Enable = 0;
            PurgeValve = 0;
            SupplyValve = 0;
            StackContactor = 0;
            DCDCContactor = 0;

            // EES
            SafetyWireStatus = null;

            // IC1
            AirInletPressure_kPa = 0;
            StackTemperature_C = 0;
            ExhaustTemperature_C = 0;

            // DD1
            FuelLevel_pct = 0;
            StateOfCharge_pct = 0;

            // UI
            UnitState = "";
            ChargerState = "";

            // USI
            TargetStackPower_W = 0;
            TargetStackVoltage_V = 0;
            TargetStackTemperature_C = 0;
            MinimumStackTemperature_C = 0;
            MaximumStackTemperature_C = 0;

            // USI2
            TargetAirInletPressure_kPa = 0;

            // ET4
            CoolantOutletTemperature_C = 0;

            // EAC
            CoolantPressure_kPa = 0;

            // UP
            TruckIdle = null;
            TruckPower_W = 0;

            // GFP2
            TargetAnodeInletPressure_kPa = 0;
            AnodeInletPressure_kPa = 0;

            // HVES
            BatteryVoltage_V = 0;
            BatteryCurrent_A = 0;
            MaximumCellVoltage_V = 0;
            MinimumCellVoltage_V = 0;
            BatteryMaximumTemperature_C = 0;

            // VEP1
            Group1SupplyVoltage_V = 0;
            MainSupplyVoltage_V = 0;

            // VEP2
            Group2SupplyVoltage_V = 0;

            // VEP6
            Group3SupplyVoltage_V = 0;
            Group4SupplyVoltage_V = 0;

            // Clear DM01 and DM02 Data
            ResetFaultData();
        }

        /// <summary>
        /// Clears faults from the UI
        /// </summary>
        public static void ResetFaultData()
        {
            // DM01
            AmberWarningLamp = false;
            RedStopLamp = false;
            MalfunctionIndicatorLamp = false;

            DM01_SuspectParameterNumber = 0;
            DM01_FailureModeIdentifier = 0;
            DM01_OccurrenceCount = 0;
            DM01_SuspectParameterNumber2 = 0;
            DM01_FailureModeIdentifier2 = 0;
            DM01_OccurrenceCount2 = 0;
            DM01_SuspectParameterNumber3 = 0;
            DM01_FailureModeIdentifier3 = 0;
            DM01_OccurrenceCount3 = 0;
            DM01_SuspectParameterNumber4 = 0;
            DM01_FailureModeIdentifier4 = 0;
            DM01_OccurrenceCount4 = 0;
            DM01_SuspectParameterNumber5 = 0;
            DM01_FailureModeIdentifier5 = 0;
            DM01_OccurrenceCount5 = 0;
            DM01_SuspectParameterNumber6 = 0;
            DM01_FailureModeIdentifier6 = 0;
            DM01_OccurrenceCount6 = 0;
            DM01_SuspectParameterNumber7 = 0;
            DM01_FailureModeIdentifier7 = 0;
            DM01_OccurrenceCount7 = 0;
            DM01_SuspectParameterNumber8 = 0;
            DM01_FailureModeIdentifier8 = 0;
            DM01_OccurrenceCount8 = 0;
            DM01_SuspectParameterNumber9 = 0;
            DM01_FailureModeIdentifier9 = 0;
            DM01_OccurrenceCount9 = 0;
            DM01_SuspectParameterNumber10 = 0;
            DM01_FailureModeIdentifier10 = 0;
            DM01_OccurrenceCount10 = 0;
            DM01_SuspectParameterNumber11 = 0;
            DM01_FailureModeIdentifier11 = 0;
            DM01_OccurrenceCount11 = 0;
            DM01_SuspectParameterNumber12 = 0;
            DM01_FailureModeIdentifier12 = 0;
            DM01_OccurrenceCount12 = 0;

            // DM02
            DM02_SuspectParameterNumber = 0;
            DM02_FailureModeIdentifier = 0;
            DM02_OccurrenceCount = 0;
            DM02_SuspectParameterNumber2 = 0;
            DM02_FailureModeIdentifier2 = 0;
            DM02_OccurrenceCount2 = 0;
            DM02_SuspectParameterNumber3 = 0;
            DM02_FailureModeIdentifier3 = 0;
            DM02_OccurrenceCount3 = 0;
            DM02_SuspectParameterNumber4 = 0;
            DM02_FailureModeIdentifier4 = 0;
            DM02_OccurrenceCount4 = 0;
            DM02_SuspectParameterNumber5 = 0;
            DM02_FailureModeIdentifier5 = 0;
            DM02_OccurrenceCount5 = 0;
            DM02_SuspectParameterNumber6 = 0;
            DM02_FailureModeIdentifier6 = 0;
            DM02_OccurrenceCount6 = 0;
            DM02_SuspectParameterNumber7 = 0;
            DM02_FailureModeIdentifier7 = 0;
            DM02_OccurrenceCount7 = 0;
            DM02_SuspectParameterNumber8 = 0;
            DM02_FailureModeIdentifier8 = 0;
            DM02_OccurrenceCount8 = 0;
            DM02_SuspectParameterNumber9 = 0;
            DM02_FailureModeIdentifier9 = 0;
            DM02_OccurrenceCount9 = 0;
            DM02_SuspectParameterNumber10 = 0;
            DM02_FailureModeIdentifier10 = 0;
            DM02_OccurrenceCount10 = 0;
            DM02_SuspectParameterNumber11 = 0;
            DM02_FailureModeIdentifier11 = 0;
            DM02_OccurrenceCount11 = 0;
            DM02_SuspectParameterNumber12 = 0;
            DM02_FailureModeIdentifier12 = 0;
            DM02_OccurrenceCount12 = 0;
        }

        /// <summary>
        /// Observable Collection for Active Faults
        /// </summary>
        public static readonly ObservableCollection<KeyValuePair<int, DTC>> ObservableFaults = new()
        {
            new KeyValuePair<int, DTC>( 1, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 2, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 3, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 4, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 5, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 6, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 7, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 8, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 9, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 10, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 11, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 12, new DTC("", "", "") )
        };

        /// <summary>
        /// Observable Collection for Previously Active Faults
        /// </summary>
        public static readonly ObservableCollection<KeyValuePair<int, DTC>> ObservablePrevFaults = new()
        {
            new KeyValuePair<int, DTC>( 1, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 2, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 3, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 4, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 5, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 6, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 7, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 8, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 9, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 10, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 11, new DTC("", "", "") ),
            new KeyValuePair<int, DTC>( 12, new DTC("", "", "") )
        };

        /// <summary>
        /// Dictionary for TPCM data
        /// </summary>
        private static readonly Dictionary<ulong, string> TPCM_datastrings = new();

        /// <summary>
        /// Dictionary for TPDT data for DM01
        /// </summary>
        private static readonly Dictionary<string, string> TPDT_DM01_datastrings = new();

        /// <summary>
        /// Dictionary for TPDT data for DM02
        /// </summary>
        private static readonly Dictionary<string, string> TPDT_DM02_datastrings = new();

        /// <summary>
        /// Dictionary for TPDT data for CI
        /// </summary>
        private static readonly Dictionary<string, string> TPDT_CI_datastrings = new();

        /// <summary>
        /// Dictionary for TPDT data for SOFT
        /// </summary>
        private static readonly Dictionary<string, string> TPDT_SOFT_datastrings = new();

        /// <summary>
        /// Dictionary for TPDT data for E1NET1
        /// </summary>
        private static readonly Dictionary<string, string> TPDT_E1NET1_datastrings = new();

        /// <summary>
        /// Dictionary for TPDT data for non-DMs (usage TBD)
        /// </summary>
        private static readonly Dictionary<string, string> TPDT_datastrings = new();

        /// <summary>
        /// Dictionary for requested memory access through DM14
        /// </summary>
        public static Dictionary<string, int> DM14_Request { get; private set; } = new()
        {
            { "LengthRequested", 0 },
            { "PointerType", 1 },
            { "Command", 0 },
            { "Reserved", 1 },
            { "Pointer", 0 },
            { "PointerExtension", 255 },
            { "UserLevel", 65535 }
        };

        /// <summary>
        /// Unit State Values
        /// </summary>
        private static readonly Dictionary<int, string> Operating_State_Values = new()
        {
            { 0x0, "Sleep" },
            { 0x1, "Startup - BMS Ignition" },
            { 0x2, "Startup - 12V Switched Power" },
            { 0x3, "Startup - Check LFL Sensors" },
            { 0x4, "Startup - Check DIO Network" },
            { 0x5, "Startup - Close Truck Contactor" },
            { 0x6, "Startup - Precharge" },
            { 0x7, "Startup - Close Battery Contactor" },
            { 0x8, "Idle" },
            { 0x9, "Run" },
            { 0xA, "Run - Protect" },
            { 0xB, "Run - Spin Down" },
            { 0xC, "Run - Close Truck Contactor" },
            { 0xD, "Run - Precharge" },
            { 0xE, "Run - Close Battery Contactor" },
            { 0xF, "Shutdown Delay" },
            { 0x10, "Emergency Stop" },
            { 0x11, "Off" },
            { 0x12, "Startup - Close 24V Relay" },
            { 0x13, "Startup - Battery Precharge" },
            { 0x14, "Idle - Protect" },
            { 0x15, "Idle - Precharge" },
            { 0x16, "Idle - Close Truck Contactor" },
            { 0x17, "Shutdown - Open Battery Contactor" },
            { 0x18, "Startup - Check 12V Switched Power" },
            { 0x19, "Load Shed - Open Battery Contactor" },
            { 0x20, "Shutdown - Open Truck Contactor" },
            { 0x21, "Shutdown - Open 12V Switched Power" },
            { 0x22, "Load Shed - Open 12V Switched Power" }
        };

        /// <summary>
        /// Charger State Values
        /// </summary>
        private static readonly Dictionary<int, string> Charger_State_Values = new()
        {
            { 0x0, "Sleep" },
            { 0x1, "DCDC Initialization" },
            { 0x2, "Open Supply Valve" },
            { 0x3, "Open Tank Valve" },
            { 0x4, "Startup Purge - Spool Up" },
            { 0x5, "Startup Purge - Purge" },
            { 0x6, "Startup Purge - Spin Down" },
            { 0x7, "Not Ready" },
            { 0x8, "Idle" },
            { 0x9, "Run" },
            { 0xA, "Run Startup" },
            { 0xB, "Run Purge - Spool Up" },
            { 0xC, "Run Purge - Purge" },
            { 0xD, "Run Purge - Spin Down" },
            { 0xE, "Air Starve" },
            { 0xF, "Cooldown" },
            { 0x10, "Shutdown" },
            { 0x11, "Fault" },
            { 0x12, "Off" },
            { 0x13, "Startup - Exhaust" },
            { 0x14, "Startup - Compressor" },
            { 0x15, "Startup Purge - Radiator Fan" }
        };

        private static readonly Dictionary<byte, string> Service_Components = new()
        {
            { 0x0, "Vehicle Service Check" },
            { 0x1E, "Engine Coolant Change" },
            { 0x1F, "Engine Coolant Filter Change" },
            { 0x31, "Engine Air Filter" },
            { 0x35, "High Pressure Fuel Storage Tank" },
            { 0xF0, "Fuel Cell Stack" },
            { 0xF1, "Air Compressor" },
            { 0xF2, "System Fans" },
            { 0xF3, "Recirculation Pump" },
            { 0xF4, "Ion Filter" },
            { 0xFD, "No Action to be Taken" }
        };

        /// <summary>
        /// Indicator Lamp States
        /// </summary>
        private static readonly Dictionary<int, bool> Indicator_Lamps = new()
        {
            { 0x0, false },
            { 0x1, true },
            { 0x2, false },
            { 0x3, false }
        };

        /// <summary>
        /// Fill Cap and SWS Statuses
        /// </summary>
        private static readonly Dictionary<byte, bool?> Fill_Cap_and_SWS_Statuses = new()
        {
            { 0x0, true },  //Detached/Not Activated ... Yellow
            { 0x1, null },  //Attached/Activated ....... Gray
            { 0x2, false }, //Fault .................... Red
            { 0x3, null }   //Not Available ............ Gray
        };

        /// <summary>
        /// Data Connector Status
        /// </summary>
        private static readonly Dictionary<byte, bool?> Data_Connector_Status = new()
        {
            { 0x0, null },  //Detached ........ Gray
            { 0x1, true },  //Attached ........ Yellow
            { 0x2, false }, //Fault ........... Red
            { 0x3, null }   //Not Available ... Gray
        };

        /// <summary>
        /// Emergency Stop Status
        /// </summary>
        private static readonly Dictionary<byte, bool?> Emergency_Stop_Status = new()
        {
            { 0x0, null },  //Not Active ...... Gray
            { 0x1, false }, //Active .......... Red
            { 0x2, null },  //Reserved ........ Gray
            { 0x3, null }   //Not Available ... Gray
        };

        /// <summary>
        /// Truck Idle Status
        /// </summary>
        private static readonly Dictionary<byte, bool?> Truck_Idle_Status = new()
        {
            { 0x0, null }, //Not Idle ........ Gray
            { 0x1, true }, //Idle ............ Yellow
            { 0x2, null }, //Reserved ........ Gray
            { 0x3, null }  //Not Available ... Gray
        };

        /// <summary>
        /// Static memory map for the STW controller
        /// </summary>
        public static readonly Dictionary<string, Dictionary<string, int>> MetersMemoryMap = new()
        {
            //Unit Information
            { "Emergency Stop Actuation Count", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 84 } } },
            { "Total Key-On Time", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 88 } } },
            { "Total Key-On Count", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 92 } } },
            { "Total Truck-On Time", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 96 } } },
            { "Total Unit Energy", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 100 } } },
            { "Average Unit Power", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 104 } } },
            { "Total Idle Time", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 108 } } },
            { "Total Idle Shutdown Count", new Dictionary<string, int> { { "Size", 2 }, { "Byte", 112 } } },
            { "Total Unit Charge Current", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 114 } } },
            { "Total Unit Discharge Current", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 118 } } },
            { "Time Since Fault History Clear", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 122 } } },

            //Compressor Information
            { "Total Air Compressor Hours", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 234 } } },
            { "Time Since Air Filter Service", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 238 } } },
            { "Time Since Air Compressor Service", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 242 } } },

            //Coolant Pump Information
            { "Total Coolant Pump Hours", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 306 } } },
            { "Time Since Ion Filter Service", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 310 } } },
            { "Time Since Coolant Service", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 314 } } },
            { "Time Since Coolant Filter Service", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 318 } } },

            //DCDC Information
            { "Total DCDC Operational Hours", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 382 } } },
            { "Total DCDC Charge", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 386 } } },
            { "Total DCDC Energy", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 390 } } },
            
            //Stack Information
            { "Total Stack Hours", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 454 } } },
            { "Total Stack Charge", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 458 } } },
            { "Total Stack Energy", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 462 } } },
            { "Total Air to Air Stack Starts", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 466 } } },
            { "Time Since Stack Service", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 470 } } },
            
            //Battery Information
            { "Total Battery Operational Hours", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 530 } } },
            { "Total Battery Charge", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 534 } } },
            { "Total Battery Energy", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 538 } } },
            
            //Recirculation Pump Memory
            { "Total Recirculation Pump Hours", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 602 } } },
            { "Time Since Recirculation Pump Service", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 606 } } },
            
            //Fan Memory
            { "Total Fan 1 On Time", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 650 } } },
            { "Total Fan 2 On Time", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 654 } } },
            { "Total Fan 3 On Time", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 658 } } },
            { "Total Fan 4 On Time", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 662 } } },
            { "Total Fan 5 On Time", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 666 } } },
            { "Total Fan 6 On Time", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 670 } } },
            { "Time Since Fan Service", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 674 } } },
            { "Total Air Recirculation Flap Actuation Count", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 678 } } },
            
            //Fuel Memory
            { "Total Fuel Refill Count", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 742 } } },
            { "Total Fuel Consumption", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 746 } } },
            { "Average Fuel Economy", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 750 } } },
            { "Average Fuel Consumption", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 754 } } },
            { "Trip Fuel Consumption", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 758 } } },
            { "Trip Drive Fuel Consumption", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 762 } } },
            { "Trip Idle Fuel Consumption", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 766 } } },
            { "Time Since Fuel System Service", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 770 } } },
            
            //Discrete Memory
            { "Battery Contactor Actuation Count", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 814 } } },
            { "Truck Contactor Actuation Count", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 818 } } },
            { "DCDC Contactor Actuation Count", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 822 } } },
            { "Stack Contactor Actuation Count", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 826 } } },
            { "Tank Valve Actuation Count", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 830 } } },
            { "Supply Valve Actuation Count", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 834 } } },
            { "Stack 2 Supply Valve Actuation Count", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 838 } } },
            { "Purge Valve Actuation Count", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 842 } } },
            { "Stack 2 Purge Valve Actuation Count", new Dictionary<string, int> { { "Size", 4 }, { "Byte", 846 } } }
        };

        /// <summary>
        /// Function used to decode encoded CAN IDs
        /// </summary>
        /// <param name="base64EncodedData">encoded CAN ID</param>
        /// <returns>Decoded CAN ID</returns>
        private static string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = Convert.FromBase64String(base64EncodedData);
            return Encoding.UTF8.GetString(base64EncodedBytes);
        }

        /// <summary>
        /// Worker function for parsing the proprietary DBC text file
        /// </summary>
        /// <returns></returns>
        private static Dictionary<string, List<List<string>>> ParseDBC()
        {
            Dictionary<string, List<List<string>>> msgdict = new();

            StreamReader reader = File.OpenText("ServiceToolDBCParser.txt");
            string? line;
            string last_line = "";
            while ((line = reader.ReadLine()) != null)
            {
                if (line.StartsWith("MH"))
                {
                    line = Base64Decode(line);
                    msgdict.Add(line, []);
                }
                else
                {
                    string[] sigs = line.Split(";");
                    List<List<string>> list_of_components_and_signals = new();
                    for (int i = 0; i < sigs.Length; i++)
                    {
                        string[] sig_comps = sigs[i].Split(",");
                        List<string> list_of_signal_components = new(sig_comps);
                        list_of_components_and_signals.Add(list_of_signal_components);
                    }
                    msgdict[last_line] = list_of_components_and_signals;
                }
                last_line = line;
            }

            return msgdict;
        }

        /// <summary>
        /// Initializes the message dictionary by parsing the DBC
        /// </summary>
        public static void InitializeMessages()
        {
            Message_Dict = ParseDBC();
        }
        
        // statics used for decoding special CAN messages
        public const string TPCM_id = "0x98ECFF27";//"0x98ECFE27";
        public const string TPDT_id = "0x98EBFF27";//"0x98EBFE27";
        public const string CI_id = "0x98FEEB27";
        public const string SOFT_id = "0x98FEDA27";
        public const string E1NET1_id = "0x98FBEAF8";
        public const string DM01_id = "0x98FECA27";
        public const string DM02_id = "0x98FECB27";
        private static readonly ulong CI_pgn = Convert.ToUInt64(CI_id.Substring(4, 4), 16);
        private static readonly ulong SOFT_pgn = Convert.ToUInt64(SOFT_id.Substring(4, 4), 16);
        private static readonly ulong E1NET1_pgn = Convert.ToUInt64(E1NET1_id.Substring(4, 4), 16);
        private static readonly ulong DM01_pgn = Convert.ToUInt64(DM01_id.Substring(4, 4), 16);
        private static readonly ulong DM02_pgn = Convert.ToUInt64(DM02_id.Substring(4, 4), 16);

        /// <summary>
        /// Check whether the Tool is receiving new CAN messages
        /// </summary>
        public static void CheckUnitConnection()
        {
            // 5 seconds or the timer hasn't started
            if (Unit_Timeout.ElapsedMilliseconds > 5000 || !Unit_Timeout.IsRunning)
            {
                Unit_Connection_Good = false;
            }
            else
            {
                Unit_Connection_Good = true;
            }
        }

        /// <summary>
        /// Check whether the Tool is receiving new CAN messages
        /// </summary>
        public static void CheckTelConnection()
        {
            // 5 seconds or the timer hasn't started
            if (Tel_Timeout.ElapsedMilliseconds > 5000 || !Tel_Timeout.IsRunning)
            {
                Tel_Connection_Good = false;
            }
            else
            {
                Tel_Connection_Good = true;
            }
        }

        /// <summary>
        /// Decodes a collection of incoming messages
        /// </summary>
        /// <param name="raw_can">The collection of messages to decode</param>
        public static void DecodeCANMessages(Dictionary<string, string> raw_can)
        {
            // Check for good CAN connection
            CheckUnitConnection();
            CheckTelConnection();

            foreach (var msg in raw_can.ToList())
            {
                //check CAN ID
                string id_hex = "0x" + msg.Key; //adds 0x to CAN message id
                string data = msg.Value.Replace(" ", ""); //CAN message datastring

                //add extra bits to EXT CAN IDs
                id_hex = ExtensionMethods.Add_Bits(id_hex);

                //Decode
                SimpleDecoding(id_hex, data);
            }
        }

        /// <summary>
        /// Decodes a message that is not typical
        /// </summary>
        /// <param name="id">CAN Message ID</param>
        /// <param name="data">data string</param>
        public static void SpecialDecode(string id, string data)
        {
            //check CAN ID
            string id_hex = "0x" + id; //adds 0x to CAN message id
            string datastring = data.Replace(" ", ""); //CAN message datastring

            //add extra bits to EXT CAN IDs
            id_hex = ExtensionMethods.Add_Bits(id_hex);

            switch (id_hex)
            {
                case TPCM_id:
                    DecodedMessageIsTPCM(id_hex, datastring);
                    break;
                case TPDT_id:
                    DecodedMessageIsTPDT(datastring);
                    break;
                case DM01_id or DM02_id:
                    //DM is being broadcast directly with standard 8-bytes
                    var PGN = id_hex.Substring(4, 4);
                    DecodeDM(datastring, PGN);
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Decodes a message that is a TPCM
        /// </summary>
        /// <param name="id">CAN Message ID</param>
        /// <param name="data">data string</param>
        private static void DecodedMessageIsTPCM(string id, string data)
        {
            //Decode the message like any other
            SimpleDecoding(id, data);

            //Get PGN from TPCM Message
            ulong PGN;
            switch (TPCM_Mux)
            {
                case 16:
                    PGN = (ulong)TPCM_PGNOfThePacketedMessage16;
                    break;
                case 17:
                    PGN = (ulong)TPCM_PGNOfThePacketedMessage17;
                    break;
                case 19:
                    PGN = (ulong)TPCM_PGNOfThePacketedMessage19;
                    break;
                case 32:
                    PGN = (ulong)TPCM_PGNOfThePacketedMessage32;
                    break;
                case 255:
                    PGN = (ulong)TPCM_ParameterGrpNoOfPacketedMessage;
                    break;
                default:
                    return;
            }

            //PGN for TPCM is not new
            if (TPCM_datastrings.TryGetValue(PGN, out string? value))
            {
                //but TPCM[PGN] data is new
                if (value != data)//check the raw data so we don't need to rely on the static variables
                {
                    //update data for PGN entry in TPCM dict
                    TPCM_datastrings[PGN] = data;

                    //clear TPDT dict
                    if (PGN == DM01_pgn)
                    {
                        TPDT_DM01_datastrings.Clear();
                    }
                    else if (PGN == DM02_pgn)
                    {
                        TPDT_DM02_datastrings.Clear();
                    }
                    else if (PGN == CI_pgn)
                    {
                        TPDT_CI_datastrings.Clear();
                    }
                    else if (PGN == SOFT_pgn)
                    {
                        TPDT_SOFT_datastrings.Clear();
                    }
                    else if (PGN == E1NET1_pgn)
                    {
                        TPDT_E1NET1_datastrings.Clear();
                    }
                }
                //if TPCM[PGN] has same data, no action needed
            }
            else
            {
                //TPCM data is new
                TPCM_datastrings.Add(PGN, data);
            }
        }

        /// <summary>
        /// Decodes a message that is a TPDT
        /// </summary>
        /// <param name="data">data string</param>
        private static void DecodedMessageIsTPDT(string data)
        {
            //Get PGN from TPCM Message
            ulong PGN;
            switch (TPCM_Mux) //if we have a TPDT message, we should have received the TPCM message
            {
                case 16:
                    PGN = (ulong)TPCM_PGNOfThePacketedMessage16;
                    break;
                case 17:
                    PGN = (ulong)TPCM_PGNOfThePacketedMessage17;
                    break;
                case 19:
                    PGN = (ulong)TPCM_PGNOfThePacketedMessage19;
                    break;
                case 32:
                    PGN = (ulong)TPCM_PGNOfThePacketedMessage32;
                    break;
                case 255:
                    PGN = (ulong)TPCM_ParameterGrpNoOfPacketedMessage;
                    break;
                default:
                    return;
            }

            var sequence_number = data[..2];
            var just_data = data[2..];

            //Add TPDT messages to dict
            //Check if the dict contains the sequence number
            //if it does, see if the data has changed and update the entry
            if (PGN == DM01_pgn) //TPDT is for DM01
            {
                if (!TPDT_DM01_datastrings.TryGetValue(sequence_number, out string? value))
                {
                    TPDT_DM01_datastrings.Add(sequence_number, just_data);
                }
                else if (value != just_data)
                {
                    TPDT_DM01_datastrings[sequence_number] = just_data;
                }
                CombineTPDT(TPDT_DM01_datastrings, PGN);
            }
            else if (PGN == DM02_pgn) //TPDT is for DM02
            {
                if (!TPDT_DM02_datastrings.TryGetValue(sequence_number, out string? value))
                {
                    TPDT_DM02_datastrings.Add(sequence_number, just_data);
                }
                else if (value != just_data)
                {
                    TPDT_DM02_datastrings[sequence_number] = just_data;
                }
                CombineTPDT(TPDT_DM02_datastrings, PGN);
            }
            else if (PGN == CI_pgn) //TPDT is for CI
            {
                if (!TPDT_CI_datastrings.TryGetValue(sequence_number, out string? value))
                {
                    TPDT_CI_datastrings.Add(sequence_number, just_data);
                }
                else if (value != just_data)
                {
                    TPDT_CI_datastrings[sequence_number] = just_data;
                }
                CombineTPDT(TPDT_CI_datastrings, PGN);
            }
            else if (PGN == SOFT_pgn) //TPDT is for SOFT
            {
                if (!TPDT_SOFT_datastrings.TryGetValue(sequence_number, out string? value))
                {
                    TPDT_SOFT_datastrings.Add(sequence_number, just_data);
                }
                else if (value != just_data)
                {
                    TPDT_SOFT_datastrings[sequence_number] = just_data;
                }
                CombineTPDT(TPDT_SOFT_datastrings, PGN);
            }
            else if (PGN == E1NET1_pgn) //TPDT is for E1NET1
            {
                if (!TPDT_E1NET1_datastrings.TryGetValue(sequence_number, out string? value))
                {
                    TPDT_E1NET1_datastrings.Add(sequence_number, just_data);
                }
                else if (value != just_data)
                {
                    TPDT_E1NET1_datastrings[sequence_number] = just_data;
                }
                CombineTPDT(TPDT_E1NET1_datastrings, PGN);
            }
            else //TPDT is for another PGN TBD
            {
                if (!TPDT_datastrings.TryGetValue(sequence_number, out string? value))
                {
                    TPDT_datastrings.Add(sequence_number, just_data);
                }
                else if (value != just_data)
                {
                    TPDT_datastrings[sequence_number] = just_data;
                }
                CombineTPDT(TPDT_datastrings, PGN);
            }
        }

        /// <summary>
        /// Contains the logic for decoding a CAN message by parsing through the DBC file
        /// </summary>
        /// <param name="id_hex">CAN Message ID</param>
        /// <param name="data">data string</param>
        private static void SimpleDecoding(string id_hex, string data)
        {
            //decode the message
            List<decimal> decoded_signals = new(); //List to hold each decoded signal of the message
            for (int i = 0; i < Message_Dict[id_hex].Count; i++)
            {
                ulong temp, revbytes, raw;
                decimal physical_value;
                int startBit = int.Parse(Message_Dict[id_hex][i][0]);
                int length = int.Parse(Message_Dict[id_hex][i][1]);
                string descriptor = Message_Dict[id_hex][i][2];
                string byteOrder = Message_Dict[id_hex][i][3];
                decimal offset = decimal.Parse(Message_Dict[id_hex][i][4]);
                decimal factor = decimal.Parse(Message_Dict[id_hex][i][5]);

                //bit shifts and bit masking to get signal bits
                if (byteOrder == "Motorola")
                {
                    int whole_bytes = length - (length % 8);

                    revbytes = ExtensionMethods.REV_BYTES(Convert.ToUInt64(data, 16));
                    temp = revbytes >> (ExtensionMethods.LE_SHIFT(startBit - 7));
                    ulong revbits = ExtensionMethods.ReverseBits((byte)(temp >> whole_bytes)); //go to offending byte and reverse the bits
                    ulong rollover_bits = revbits << whole_bytes; //get the bit mask for selected bits of the reversed offending byte
                    ulong bit_mask = ExtensionMethods.BIT_MASK(whole_bytes);
                    bit_mask |= rollover_bits;
                    raw = temp & bit_mask;
                }
                else
                {
                    revbytes = ExtensionMethods.REV_BYTES(Convert.ToUInt64(data, 16));
                    temp = revbytes >> ExtensionMethods.LE_SHIFT(startBit);
                    raw = temp & ExtensionMethods.BIT_MASK(length);
                }

                //scale the extracted bits
                physical_value = (raw * factor) + offset;

                // convert from unsigned to signed
                if (descriptor == "Signed")
                {
                    double BIT_MASK_plus1 = ExtensionMethods.BIT_MASK(length) + 1; // 1111... --> 10000...

                    //two's complement
                    if (length == 8)
                    {
                        physical_value -= (byte)BIT_MASK_plus1;
                    }
                    else if (length == 12 || length == 16)
                    {
                        physical_value -= (ushort)BIT_MASK_plus1;
                    }
                    else if (length == 32)
                    {
                        physical_value -= (uint)BIT_MASK_plus1;
                    }
                    else if (length == 64)
                    {
                        physical_value -= (ulong)BIT_MASK_plus1;
                    }
                }

                //add all of the decoded signals for this message to the list
                decimal decoded_val = physical_value;
                decoded_signals.Add(decoded_val);
            }

            //handle the decoded signals of this message
            HandleDecodedMessage(id_hex, decoded_signals);
        }

        /// <summary>
        /// Combines data strings from TPDT messages
        /// </summary>
        /// <param name="TPDT_data_dict">Dictionary of TPDT data to combine</param>
        private static void CombineTPDT(Dictionary<string, string> TPDT_data_dict, ulong PGN)
        {
            //Get largest seq_num
            ulong max_seq_num = 0;
            foreach (var seq_num in TPDT_data_dict.Keys)
            {
                max_seq_num = (Convert.ToUInt64(seq_num, 16) > max_seq_num) ? Convert.ToUInt64(seq_num, 16) : max_seq_num;
            }

            //concatenate data
            var combined_datastring = "";
            for (int i = 1; i <= (int)max_seq_num; i++)
            {
                try
                {
                    combined_datastring += TPDT_data_dict[i.ToString().PadLeft(2, '0')];
                }
                catch
                {
                    combined_datastring += "FFFFFFFFFFFFFF";
                }
            }

            //PGN back to string as hex
            string pgn = PGN.ToString("X");
            if (pgn == "FECA" || pgn == "FECB")
            {
                DecodeDM(combined_datastring, pgn);
            }
            else if (pgn == "FEEB")
            {
                DecodeCI(combined_datastring);
            }
            else if (pgn == "FEDA")
            {
                DecodeSOFT(combined_datastring);
            }
            else if (pgn == "FBEA")
            {
                DecodeE1NET1(combined_datastring);
            }
        }

        /// <summary>
        /// Decoding helper function specifically for CI
        /// </summary>
        /// <param name="data">data string of CI message</param>
        private static void DecodeCI(string data)
        {
            try
            {
                string model = data.Substring(10, 32);
                string make = data[..8];
                string serial = data.Substring(44, 16);

                byte[] model_to_bytearr = new byte[16];
                byte[] make_to_bytearr = new byte[4];
                byte[] serial_to_bytearr = new byte[8];
                Dictionary<byte[], string> bytearrs = new()
                {
                    { model_to_bytearr, model },
                    { make_to_bytearr, make },
                    { serial_to_bytearr, serial }
                };

                foreach (var bytearr in bytearrs)
                {
                    int pointer = 0;
                    for (int i = 0; i < bytearr.Key.Length; i++)
                    {
                        char half1 = bytearr.Value[pointer];//first nybble of byte
                        char half2 = bytearr.Value[pointer + 1];//second nybble of byte
                        char[] whole = new char[2] { half1, half2 };
                        string whole_byte = new(whole);//combined byte
                        bytearr.Key[i] = Convert.ToByte(whole_byte, 16);
                        pointer += 2;
                    }
                }

                ModelNumber = Encoding.ASCII.GetString(model_to_bytearr);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        /// <summary>
        /// Decoding helper function specifically for SOFT
        /// </summary>
        /// <param name="data">data string of SOFT message</param>
        private static void DecodeSOFT(string data)
        {
            try
            {
                string soft = data[2..];

                byte[] soft_to_bytearr = new byte[14];

                int pointer = 0;
                for (int i = 0; i < soft_to_bytearr.Length; i++)
                {
                    char half1 = soft[pointer];//first nybble of byte
                    char half2 = soft[pointer + 1];//second nybble of byte
                    char[] whole = new char[2] { half1, half2 };
                    string whole_byte = new(whole);//combined byte
                    soft_to_bytearr[i] = Convert.ToByte(whole_byte, 16);
                    pointer += 2;
                }

                SoftwareVersionNumber = Encoding.ASCII.GetString(soft_to_bytearr);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        /// <summary>
        /// Decoding helper function specifically for E1NET1
        /// </summary>
        /// <param name="data">data string of E1NET1 message</param>
        private static void DecodeE1NET1(string data)
        {
            try
            {
                // TODO
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        /// <summary>
        /// Decoding helper function specifically for DMs
        /// </summary>
        /// <param name="data">data string of fault information</param>
        /// <param name="pgn">PGN of the DM</param>
        private static void DecodeDM(string data, string pgn)
        {
            //Do not attempt to decode an absurdly large DM (>50 bytes; >100 nybbles)
            if (data.Length > 100 && pgn == "FECB" && clear_to_retrieve)
            {
                System.Windows.Forms.MessageBox.Show(
                    " There are too many faults to display. ",
                    " Error ",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
                clear_to_retrieve = false;
                return;
            }

            //get max number of 8-byte data strings in the combined data string (param data)
            int data_length = (int)Math.Ceiling(Convert.ToDecimal(data.Length) / 16);

            //Declare data structure for the decombined data strings
            string[] decombined_data = new string[data_length];

            //Insert 8-byte-sized data strings into decombined_data
            int start = 0, len = 16; //each hex char is a nybble; 16 nybbles = 8 bytes
            for (int i = 0; i < data_length; i++)
            {
                if (data[start..].Length >= len)
                {
                    decombined_data[i] = data.Substring(start, len);
                }
                else
                {
                    decombined_data[i] = data[start..].PadRight(len, 'F'); // mask the remaining nybbles of the last data string
                }
                start += len;
            }

            string id = "0x98" + pgn + "27";

            // Large DMs don't get recorded in traces
            // The following formats and records the data before decoding
            // format id
            string id_remove_bits = id.Replace('9', '1');
            int traceid = Convert.ToInt32(id_remove_bits, 16);

            // format data
            List<string> datastring_list = new();
            for (int i = 0; i < data.Length; i += 2)
            {
                string bytestring = data[i].ToString() + data[i + 1].ToString();
                datastring_list.Add(bytestring);
            }
            string tracedata = string.Join(" ", datastring_list);

            // get data length
            int dlc = datastring_list.Count;

            // Record data to the trace, if active
            Trace.RecordTraceData(traceid, tracedata, dlc, "Rx");

            int simple_counter = 0; //counts number of 8-byte data strings in decombined_data
            int rollover_startbit; //adjusted startbit for parsing signals in data strings (0-63)
            bool end_of_datastring = false; //tells the decoding algorithm to bit-mask the empty signals
            List<decimal> decoded_signals = new();
            for (int i = 0; i < Message_Dict[id].Count; i++)
            {
                ulong temp, revbytes, raw;
                decimal physical_value;
                int startBit = int.Parse(Message_Dict[id][i][0]);
                int length = int.Parse(Message_Dict[id][i][1]);
                string byteOrder = Message_Dict[id][i][3];
                decimal offset = decimal.Parse(Message_Dict[id][i][4]);
                decimal factor = decimal.Parse(Message_Dict[id][i][5]);

                //rollover the startbit to 0 when the data surpasses 64 bits (8 bytes)
                rollover_startbit = startBit % 64;

                //keep track of the data string
                if (startBit % 64 == 0 && startBit > 0)
                {
                    simple_counter++;
                }

                //we reached the end of decombined_data
                if (simple_counter >= decombined_data.Length)
                {
                    end_of_datastring = true;
                }

                //index of decombined_data
                int index = simple_counter;

                //bit shifts and bit masking to get signal bits
                if (byteOrder == "Motorola")
                {
                    int whole_bytes = length - (length % 8);

                    if (!end_of_datastring) //no more data in decombined_data
                    {
                        revbytes = ExtensionMethods.REV_BYTES(Convert.ToUInt64(decombined_data[index], 16));
                        temp = revbytes >> (ExtensionMethods.LE_SHIFT(rollover_startbit - 7));
                        ulong revbits = ExtensionMethods.ReverseBits((byte)(temp >> whole_bytes)); //go to offending byte and reverse the bits
                        ulong rollover_bits = revbits << whole_bytes; //get the bit mask for selected bits of the reversed offending byte
                        temp &= ExtensionMethods.BIT_MASK(whole_bytes); //bit mask first whole bytes
                        temp += rollover_bits; //add the last byte
                        raw = temp & ExtensionMethods.BIT_MASK(length); //only use first three bits of that last byte
                    }
                    else //remaining data is masked
                    {
                        raw = ExtensionMethods.BIT_MASK(length);
                    }
                }
                else
                {
                    if (!end_of_datastring) //no more data in decombined_data
                    {
                        revbytes = ExtensionMethods.REV_BYTES(Convert.ToUInt64(decombined_data[index], 16));
                        temp = revbytes >> (ExtensionMethods.LE_SHIFT(rollover_startbit));
                        raw = temp & ExtensionMethods.BIT_MASK(length);
                    }
                    else //remaining data is masked
                    {
                        raw = ExtensionMethods.BIT_MASK(length);
                    }
                }

                //scale the extracted bits
                physical_value = (raw * factor) + offset;

                //add all of the decoded signals for this message to the list
                decimal decoded_val = physical_value;
                decoded_signals.Add(decoded_val);
            }

            //handle the decoded signals of this message
            HandleDecodedMessage(id, decoded_signals);
        }
        
        /// <summary>
        /// Sets the decoded message data to its appropriate metric variable.
        /// </summary>
        /// <param name="msgID">Message id of the decoded CAN message</param>
        /// <param name="sig_vals">Decoded values of the CAN message</param>
        private static void HandleDecodedMessage(string msgID, List<decimal> sig_vals)
        {
            //sets values from CAN
            switch (msgID)
            {
                // HVES1D1
                case "0x8CF090F3":
                    BatteryVoltage_V = sig_vals[2];
                    BatteryCurrent_A = sig_vals[3];
                    break;

                // HVES1D2
                case "0x8CF091F3":
                    MaximumCellVoltage_V = sig_vals[1];
                    MinimumCellVoltage_V = sig_vals[2];
                    break;

                // HVES1D3
                case "0x8CF092F3":
                    BatteryMaximumTemperature_C = sig_vals[0];
                    break;

                // DCDCIC
                case "0x98EF5B00":
                    EnableForward = (byte)sig_vals[4];
                    EnableDebug = (byte)sig_vals[6];
                    break;

                // AF1
                case "0x98FEFD27":
                    TankPressure_kPa = sig_vals[0];
                    break;

                // DM16_OST
                case "0x98D727F9":
                    BinaryData_OST = sig_vals[3];
                    break;

                // DM16_MSC
                case "0x98D7F927":
                    BinaryData_MSC = sig_vals[3];
                    break;

                // EAMC
                case "0x987D3027":
                    CompressorSpeed_pct = sig_vals[1];
                    break;

                // EAPECF1C
                case "0x9878FF27":
                    PrimaryFanSpeed_pct = sig_vals[1];
                    break;

                // EAPECPC
                case "0x987B8A00":
                    CoolantPumpSpeed_pct = sig_vals[1];
                    break;

                // TPCM
                case "0x98ECFF27"://"0x98ECFE27":
                    TPCM_Mux = sig_vals[0];
                    TPCM_PGNOfThePacketedMessage16 = sig_vals[4];
                    TPCM_PGNOfThePacketedMessage17 = sig_vals[7];
                    TPCM_PGNOfThePacketedMessage19 = sig_vals[10];
                    TPCM_PGNOfThePacketedMessage32 = sig_vals[13];
                    TPCM_ParameterGrpNoOfPacketedMessage = sig_vals[15];
                    break;

                // DCDC1VC
                case "0x8CF11427":
                    StackVoltage_V = sig_vals[0];
                    StackCurrent_A = sig_vals[1];
                    break;

                // DCDC1S2
                case "0x8CF11727":
                    StackPower_W = sig_vals[0];
                    break;

                // DCDC1T
                case "0x8CFBD827":
                    DCDCTemperature_C = sig_vals[0];
                    break;

                // DCDC1LL
                case "0x8CFBD927":
                    TargetStackCurrent_A = sig_vals[2];
                    break;

                // EGLI
                case "0x98FC5327":
                    StackHydrogenSensor_pct = sig_vals[0];
                    TankHydrogenSensor_pct = sig_vals[1];
                    break;

                // EH
                case "0x98FEB127":
                    TotalECURunTime = sig_vals[0];
                    break;

                // EOI
                case "0x8CFD9227":
                    TimeRemainingInState = sig_vals[0];
                    CoolantPumpControl = (byte)sig_vals[4];
                    try
                    {
                        EmergencyShutdownIndication = Emergency_Stop_Status[(byte)sig_vals[6]];
                    }
                    catch
                    {
                        EmergencyShutdownIndication = null;
                    }
                    StackDerateRequest_pct = sig_vals[8];
                    break;

                // GFC
                case "0x98FEAF27":
                    TotalFuelUsed = sig_vals[1];
                    break;

                // GFI7
                case "0x98FBE427":
                    FuelTemperature = sig_vals[0];
                    try
                    {
                        DataConnector = Data_Connector_Status[(byte)sig_vals[1]];
                    }
                    catch
                    {
                        DataConnector = null;
                    }
                    try
                    {
                        FillCap = Fill_Cap_and_SWS_Statuses[(byte)sig_vals[2]];
                    }
                    catch
                    {
                        FillCap = null;
                    }
                    break;

                // HOURS
                case "0x98FEE527":
                    EngineTotalHoursOfOperation = sig_vals[0];
                    break;

                // SERV
                case "0x98FEC027":
                    try
                    {
                        ServiceComponentIdentification = Service_Components[(byte)sig_vals[0]];
                    }
                    catch
                    {
                        ServiceComponentIdentification = "Unknown - " + ((byte)sig_vals[0]).ToString("X");
                    }
                    ServiceDelayOperationalTimedBased = sig_vals[1];
                    break;

                // SPOS
                case "0x98FCB427":
                    HeaterRelay = (byte)sig_vals[0];
                    DCDCIgnition = (byte)sig_vals[1];
                    TruckContactor = (byte)sig_vals[2];
                    SWSRelay = (byte)sig_vals[3];
                    BMSIgnition = (byte)sig_vals[4];
                    VBridge = (byte)sig_vals[5];
                    TankValve = (byte)sig_vals[6];
                    StartButtonLED = (byte)sig_vals[7];
                    PrechargeRelay = (byte)sig_vals[8];
                    BatteryContactor = (byte)sig_vals[9];
                    Fan2Enable = (byte)sig_vals[10];
                    Fan1Enable = (byte)sig_vals[11];
                    PurgeValve = (byte)sig_vals[12];
                    SupplyValve = (byte)sig_vals[13];
                    StackContactor = (byte)sig_vals[14];
                    DCDCContactor = (byte)sig_vals[15];
                    break;

                // EES
                case "0x9CFE9327":
                    try
                    {
                        SafetyWireStatus = Fill_Cap_and_SWS_Statuses[(byte)sig_vals[1]];
                    }
                    catch
                    {
                        SafetyWireStatus = null;
                    }
                    break;

                // DM01
                case "0x98FECA27":
                    // Amber Warning Lamp
                    try
                    {
                        AmberWarningLamp = Indicator_Lamps[(byte)sig_vals[1]];
                    }
                    catch
                    {
                        AmberWarningLamp = false;
                    }

                    // Red Stop Lamp
                    try
                    {
                        RedStopLamp = Indicator_Lamps[(byte)sig_vals[2]];
                    }
                    catch
                    {
                        RedStopLamp = false;
                    }

                    // Malfunction Indicator Lamp
                    try
                    {
                        MalfunctionIndicatorLamp = Indicator_Lamps[(byte)sig_vals[3]];
                    }
                    catch
                    {
                        MalfunctionIndicatorLamp = false;
                    }

                    DM01_SuspectParameterNumber = sig_vals[8];
                    DM01_FailureModeIdentifier = (byte)sig_vals[9];
                    DM01_OccurrenceCount = (int)sig_vals[10];
                    DM01_SuspectParameterNumber2 = sig_vals[12];
                    DM01_FailureModeIdentifier2 = (byte)sig_vals[13];
                    DM01_OccurrenceCount2 = (int)sig_vals[14];
                    DM01_SuspectParameterNumber3 = sig_vals[16];
                    DM01_FailureModeIdentifier3 = (byte)sig_vals[17];
                    DM01_OccurrenceCount3 = (int)sig_vals[18];
                    DM01_SuspectParameterNumber4 = sig_vals[20];
                    DM01_FailureModeIdentifier4 = (byte)sig_vals[21];
                    DM01_OccurrenceCount4 = (int)sig_vals[22];
                    DM01_SuspectParameterNumber5 = sig_vals[24];
                    DM01_FailureModeIdentifier5 = (byte)sig_vals[25];
                    DM01_OccurrenceCount5 = (int)sig_vals[26];
                    DM01_SuspectParameterNumber6 = sig_vals[28];
                    DM01_FailureModeIdentifier6 = (byte)sig_vals[29];
                    DM01_OccurrenceCount6 = (int)sig_vals[30];
                    DM01_SuspectParameterNumber7 = sig_vals[32];
                    DM01_FailureModeIdentifier7 = (byte)sig_vals[33];
                    DM01_OccurrenceCount7 = (int)sig_vals[34];
                    DM01_SuspectParameterNumber8 = sig_vals[36];
                    DM01_FailureModeIdentifier8 = (byte)sig_vals[37];
                    DM01_OccurrenceCount8 = (int)sig_vals[38];
                    DM01_SuspectParameterNumber9 = sig_vals[40];
                    DM01_FailureModeIdentifier9 = (byte)sig_vals[41];
                    DM01_OccurrenceCount9 = (int)sig_vals[42];
                    DM01_SuspectParameterNumber10 = sig_vals[44];
                    DM01_FailureModeIdentifier10 = (byte)sig_vals[45];
                    DM01_OccurrenceCount10 = (int)sig_vals[46];
                    DM01_SuspectParameterNumber11 = sig_vals[48];
                    DM01_FailureModeIdentifier11 = (byte)sig_vals[49];
                    DM01_OccurrenceCount11 = (int)sig_vals[50];
                    DM01_SuspectParameterNumber12 = sig_vals[52];
                    DM01_FailureModeIdentifier12 = (byte)sig_vals[53];
                    DM01_OccurrenceCount12 = (int)sig_vals[54];
                    break;

                // DM02
                case "0x98FECB27":
                    DM02_SuspectParameterNumber = sig_vals[8];
                    DM02_FailureModeIdentifier = (byte)sig_vals[9];
                    DM02_OccurrenceCount = (int)sig_vals[10];
                    DM02_SuspectParameterNumber2 = sig_vals[12];
                    DM02_FailureModeIdentifier2 = (byte)sig_vals[13];
                    DM02_OccurrenceCount2 = (int)sig_vals[14];
                    DM02_SuspectParameterNumber3 = sig_vals[16];
                    DM02_FailureModeIdentifier3 = (byte)sig_vals[17];
                    DM02_OccurrenceCount3 = (int)sig_vals[18];
                    DM02_SuspectParameterNumber4 = sig_vals[20];
                    DM02_FailureModeIdentifier4 = (byte)sig_vals[21];
                    DM02_OccurrenceCount4 = (int)sig_vals[22];
                    DM02_SuspectParameterNumber5 = sig_vals[24];
                    DM02_FailureModeIdentifier5 = (byte)sig_vals[25];
                    DM02_OccurrenceCount5 = (int)sig_vals[26];
                    DM02_SuspectParameterNumber6 = sig_vals[28];
                    DM02_FailureModeIdentifier6 = (byte)sig_vals[29];
                    DM02_OccurrenceCount6 = (int)sig_vals[30];
                    DM02_SuspectParameterNumber7 = sig_vals[32];
                    DM02_FailureModeIdentifier7 = (byte)sig_vals[33];
                    DM02_OccurrenceCount7 = (int)sig_vals[34];
                    DM02_SuspectParameterNumber8 = sig_vals[36];
                    DM02_FailureModeIdentifier8 = (byte)sig_vals[37];
                    DM02_OccurrenceCount8 = (int)sig_vals[38];
                    DM02_SuspectParameterNumber9 = sig_vals[40];
                    DM02_FailureModeIdentifier9 = (byte)sig_vals[41];
                    DM02_OccurrenceCount9 = (int)sig_vals[42];
                    DM02_SuspectParameterNumber10 = sig_vals[44];
                    DM02_FailureModeIdentifier10 = (byte)sig_vals[45];
                    DM02_OccurrenceCount10 = (int)sig_vals[46];
                    DM02_SuspectParameterNumber11 = sig_vals[48];
                    DM02_FailureModeIdentifier11 = (byte)sig_vals[49];
                    DM02_OccurrenceCount11 = (int)sig_vals[50];
                    DM02_SuspectParameterNumber12 = sig_vals[52];
                    DM02_FailureModeIdentifier12 = (byte)sig_vals[53];
                    DM02_OccurrenceCount12 = (int)sig_vals[54];
                    if (DM02_SuspectParameterNumber == 0 && look_for_faults)
                    {
                        look_for_faults = false;
                        System.Windows.Forms.MessageBox.Show(
                            " No previously active faults exist. ",
                            " No Faults ",
                            System.Windows.Forms.MessageBoxButtons.OK,
                            System.Windows.Forms.MessageBoxIcon.Information);
                    }
                    break;

                // IC1
                case "0x98FEF627":
                    AirInletPressure_kPa = sig_vals[0];
                    StackTemperature_C = sig_vals[1];
                    ExhaustTemperature_C = sig_vals[2];
                    break;

                // DD1
                case "0x98FEFC27":
                    FuelLevel_pct = sig_vals[1];
                    StateOfCharge_pct = sig_vals[2];
                    break;

                // UI
                case "0x98FFC027":
                    try
                    {
                        ChargerState = Charger_State_Values[(int)sig_vals[7]];
                    }
                    catch
                    {
                        ChargerState = "Unknown State";
                    }

                    try
                    {
                        UnitState = Operating_State_Values[(int)sig_vals[8]];
                    }
                    catch
                    {
                        UnitState = "Unknown State";
                    }
                    break;

                // USC
                case "0x98FFB227":
                    MainSystemBattery = (byte)sig_vals[1];
                    break;

                // USI
                case "0x98FFB027":
                    MaximumStackTemperature_C = sig_vals[3];
                    MinimumStackTemperature_C = sig_vals[4];
                    TargetStackTemperature_C = sig_vals[5];
                    TargetStackVoltage_V = sig_vals[6];
                    TargetStackPower_W = sig_vals[7];
                    break;

                // USI2
                case "0x98FFB127":
                    TargetAirInletPressure_kPa = sig_vals[1];
                    break;

                // ET4
                case "0x98FD6627":
                    CoolantOutletTemperature_C = sig_vals[0];
                    break;

                // EAC
                case "0x98FE9427":
                    CoolantPressure_kPa = sig_vals[0];
                    break;

                // UP
                case "0x98FFC127":
                    try
                    {
                        TruckIdle = Truck_Idle_Status[(byte)sig_vals[1]];
                    }
                    catch
                    {
                        TruckIdle = null;
                    }

                    TruckPower_W = sig_vals[3];
                    break;

                // UP2
                case "0x98FFC327":
                    AncillaryLoad_W = sig_vals[1];
                    break;

                // US
                case "0x98FFC227":
                    CustomerCode = sig_vals[0];
                    SerialNumber = sig_vals[1];
                    break;

                // GFP2
                case "0x98FC9327":
                    TargetAnodeInletPressure_kPa = sig_vals[0];
                    AnodeInletPressure_kPa = sig_vals[1];
                    break;

                // WCM1
                case "0x98FDA9F8":
                    NetworkTransceiverStatus1 = (byte)sig_vals[0];
                    NetworkServiceStatus1 = (byte)sig_vals[1];
                    NetworkAntennaStatus1 = (byte)sig_vals[2];
                    NetworkSignalStrength1_pct = (byte)sig_vals[3];
                    WirelessCommNetworkType1 = (byte)sig_vals[4];
                    break;

                // E1NET1
                
                // Might not need this.
                case "0x98FBEAF8":
                    DHCPStatus = (byte)sig_vals[0];
                    EthernetLinkStatus = (byte)sig_vals[1];
                    IPv4AddressOctet1 = (byte)sig_vals[2];
                    IPv4AddressOctet2 = (byte)sig_vals[3];
                    IPv4AddressOctet3 = (byte)sig_vals[4];
                    IPv4AddressOctet4 = (byte)sig_vals[5];
                    SubnetMaskOctet1 = (byte)sig_vals[6];
                    SubnetMaskOctet2 = (byte)sig_vals[7];
                    SubnetMaskOctet3 = (byte)sig_vals[8];
                    SubnetMaskOctet4 = (byte)sig_vals[9];
                    DefaultGatewayOctet1 = (byte)sig_vals[10];
                    DefaultGatewayOctet2 = (byte)sig_vals[11];
                    DefaultGatewayOctet3 = (byte)sig_vals[12];
                    DefaultGatewayOctet4 = (byte)sig_vals[13];
                    MACAddressOctet1 = (byte)sig_vals[14];
                    MACAddressOctet2 = (byte)sig_vals[15];
                    MACAddressOctet3 = (byte)sig_vals[16];
                    MACAddressOctet4 = (byte)sig_vals[17];
                    MACAddressOctet5 = (byte)sig_vals[18];
                    MACAddressOctet6 = (byte)sig_vals[19];
                    break;

                // TDCI
                case "0x98FFD2F8":
                    CANBusStatus = (byte)sig_vals[0];
                    CANBusRxCount = sig_vals[1];
                    break;

                // TDMI
                case "0x98FFD3F8":
                    MQTTClientStatus = (byte)sig_vals[0];
                    MQTTClientTxBytes = sig_vals[1];
                    break;

                // TDSI1
                case "0x98FFD0F8":
                    OSUptime_s = sig_vals[0];
                    AppUptime_s = sig_vals[1];
                    break;

                // TDSI2
                case "0x98FFD1F8":
                    CPUFrequency_Hz = sig_vals[0];
                    MemoryUsage_pct = sig_vals[1];
                    CPUUsage_pct = sig_vals[2];
                    CPUTemperature_C = decimal.Round(sig_vals[3]);
                    break;

                // VEP1
                case "0x98FEF727":
                    Group1SupplyVoltage_V = sig_vals[3];
                    MainSupplyVoltage_V = sig_vals[4];
                    break;

                // VEP2
                case "0x98FE8D27":
                    Group2SupplyVoltage_V = sig_vals[0];
                    break;

                // VEP6
                case "0x98FC1527":
                    Group3SupplyVoltage_V = sig_vals[0];
                    Group4SupplyVoltage_V = sig_vals[1];
                    break;
            }
        }

        /// <summary>
        /// Encodes UC, UC2, and SPOC messages to send to the Unit
        /// </summary>
        /// <param name="overrides">Dictionary of messages and the data of its signals</param>
        /// <returns>List of messages and their encoded data</returns>
        public static List<KeyValuePair<string, string>> EncodeOverrides(Dictionary<string, List<string?>> overrides)
        {
            List<KeyValuePair<string, string>> Encoded_Overrides = new();

            var UC_id = "0x98FFA0F9";
            var SPOC_id = "0x988627F9";
            
            try
            {
                var UC = Message_Dict[UC_id];
                var SPOC = Message_Dict[SPOC_id];

                var UC_sig_vals = new List<string?>();
                var SPOC_sig_vals = new List<string?>();

                foreach (var sig in overrides["UC"])
                {
                    UC_sig_vals.Add(sig);
                }

                foreach (var sig in overrides["SPOC"])
                {
                    SPOC_sig_vals.Add(sig);
                }

                var UC_kvp = new KeyValuePair<List<List<string>>, List<string?>>(UC, UC_sig_vals);
                var SPOC_kvp = new KeyValuePair<List<List<string>>, List<string?>>(SPOC, SPOC_sig_vals);

                var msgs = new Dictionary<string, KeyValuePair<List<List<string>>, List<string?>>>()
                {
                    { UC_id, UC_kvp },
                    { SPOC_id, SPOC_kvp }
                };

                string encoded_signals = string.Empty; //string to represent each encoded signal of the message

                foreach (var msg in msgs)
                {
                    var dbc_ins = msg.Value.Key;
                    var phys_vals = msg.Value.Value;
                    var this_byte = "";
                    var sum_of_full_bytes = 0;

                    //encode the message
                    for (int i = 0; i < dbc_ins.Count; i++)
                    {
                        int startBit = int.Parse(dbc_ins[i][0]);
                        int length = int.Parse(dbc_ins[i][1]);
                        decimal offset = decimal.Parse(dbc_ins[i][4]);
                        decimal factor = decimal.Parse(dbc_ins[i][5]);
                        sum_of_full_bytes += length;

                        if (startBit % 8 == 0 && startBit != 0)
                        {
                            this_byte = this_byte.PadLeft(8, '1');
                            encoded_signals += this_byte;
                            this_byte = "";
                        }

                        if (phys_vals[i] == "" || phys_vals[i] == null)
                        {
                            this_byte = "".PadLeft(length, '1') + this_byte;
                        }

                        else if (phys_vals[i] == "ON")
                        {
                            this_byte = "01" + this_byte;
                        }
                        else if (phys_vals[i] == "OFF")
                        {
                            this_byte = "00" + this_byte;
                        }
                        else
                        {
                            ulong raw;
                            decimal physical_value = Convert.ToDecimal(phys_vals[i]);

                            //scale the extracted bits
                            raw = (ulong)((physical_value / factor) - offset);

                            //add the encoded signals for msg to the list
                            string encoded_val = Convert.ToString((long)raw, 2);
                            encoded_val = encoded_val.PadLeft(length, '0');
                            this_byte = encoded_val + this_byte;
                        }

                        if (this_byte.Length > 8)
                        {
                            string byte1 = this_byte[..8];
                            string byte2 = this_byte[8..].PadLeft(8, '1');
                            this_byte = byte2 + byte1;
                        }

                    }
                    encoded_signals += this_byte;
                    if (this_byte.Length < 8)
                    {
                        this_byte = this_byte.PadLeft(8, '0');
                    }

                    var binary = encoded_signals;
                    var hex = string.Join("",
                                Enumerable.Range(0, binary.Length / 8)
                                .Select(i => Convert.ToByte(binary.Substring(i * 8, 8), 2).ToString("X2")));

                    var data_as_hex = hex.PadRight(encoded_signals.Length / 4, 'F');
                    data_as_hex = data_as_hex.PadRight(16, 'F');

                    KeyValuePair<string, string> encoded_override = new(msg.Key, data_as_hex);
                    Encoded_Overrides.Add(encoded_override);
                    encoded_signals = "";
                }
            }
            catch
            {
                List<KeyValuePair<string, string>> masked_data = new()
                {
                    new KeyValuePair<string, string>(UC_id, "FFFFFFFFFFFFFFFF"),
                    new KeyValuePair < string, string >(SPOC_id, "FFFFFFFFFFFFFFFF")
                };

                return masked_data;
            }

            return Encoded_Overrides;
        }
         
        /// <summary>
        /// Transforms bytes array to list of TPDT datastrings
        /// </summary>
        /// <param name="bytes">byte array of serial number data</param>
        /// <returns>list of datastrings for TPDT message</returns>
        private static List<byte[]> CleanTPDTData(byte[] bytes)
        {
            List<byte[]> data = new();
            for (int byte_count = 1; byte_count <= (bytes.Length / 7) + 1; byte_count++)
            {
                //var tpdt = byte_count.ToString("X").PadLeft(2, '0');
                byte[] tpdt = new byte[8];
                tpdt[0] = (byte)byte_count;
                for (int i = 1; i <= 7; i++)
                {
                    try
                    {
                        var bytes_index = i + ((byte_count - 1) * 7) - 1;
                        tpdt[i] = bytes[bytes_index];
                    }
                    catch
                    {
                        tpdt[i] = 255;
                    }
                }
                data.Add(tpdt);
            }
            return data;
        }

        /// <summary>
        /// Sends a formatted TPCM message
        /// </summary>
        /// <param name="Mux">Specified mux</param>
        /// <param name="message_size">Size of the message (numher of bytes)</param>
        /// <param name="num_packets">Number of packets (8-byte packets)</param>
        /// <param name="next_packet"></param>
        /// <param name="pgn">PGN of message to format</param>
        public static void SendTPConfiguration(int Mux, string message_size, string num_packets, [Optional] string next_packet, string pgn)
        {
            var mux = Mux.ToString("X"); //mux to hex
            var data = mux + message_size + num_packets + next_packet + pgn;
            data = data.PadRight(16, 'F');
            switch (CANDeviceInUse)
            {
                case ConnectedCANDevice.PEAK:
                    PEAKLib.WriteTPCM(data);
                    break;
                case ConnectedCANDevice.KVASER:
                    KVASERLib.WriteKVASERTPCMCallback(data);
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Sends a formatted TPDT message
        /// </summary>
        /// <param name="data">data to format and send</param>
        /// <param name="encode">specify whether to encode data</param>
        public static void SendTPDTData(string data, bool encode)
        {
            //encode data if specified; otherwise create new byte array
            byte[] bytes = encode ? Encoding.Unicode.GetBytes(data) : new byte[20];

            //remove extra empty bytes from byte array
            var i = 0;
            while (i < bytes.Length)
            {
                if (bytes[i] == 0)
                {
                    bytes = ExtensionMethods.RemoveAt(bytes, i);
                }
                i++;
            }

            //insert 20 to byte 0 if encoding; 1 otherwise
            bytes = encode ? ExtensionMethods.AddByteToArray(bytes, 20) : ExtensionMethods.AddByteToArray(bytes, 1);

            //clean data
            List<byte[]> TPDT_DataArrs = CleanTPDTData(bytes);
            foreach (var tpdt in TPDT_DataArrs)
            {
                switch (CANDeviceInUse)
                {
                    case ConnectedCANDevice.PEAK:
                        PEAKLib.WriteTPDT(tpdt);
                        break;
                    case ConnectedCANDevice.KVASER:
                        KVASERLib.WriteKVASERTPDTCallback(tpdt);
                        break;
                    default:
                        break;
                }
            }
        }

        /// <summary>
        /// Formats DM14 data
        /// </summary>
        /// <param name="signals">DM14 signals to format</param>
        /// <returns>hexadecimal data formatted for DM14</returns>
        public static string CleanDM14(Dictionary<string, int> signals)
        {
            string length_requested = Convert.ToString(signals["LengthRequested"], 2).PadLeft(11, '0');
            string pointer_type = Convert.ToString(signals["PointerType"], 2);
            string command = Convert.ToString(signals["Command"], 2).PadLeft(3, '0');
            string reserved = Convert.ToString(signals["Reserved"], 2);
            string pointer = Convert.ToString(signals["Pointer"], 2).PadLeft(24, '0');
            string pointer_extension = Convert.ToString(signals["PointerExtension"], 2).PadLeft(8, '0');
            string user_level = Convert.ToString(signals["UserLevel"], 2).PadLeft(16, '0');
            string reversed_pointer = string.Concat(pointer.Substring(16, 8), pointer.Substring(8, 8), pointer[..8]).PadLeft(24, '0'); //unclear why pointer needs to be reversed
            string binary_data = length_requested + pointer_type + command + reserved + reversed_pointer + pointer_extension + user_level;
            string hex_data = Convert.ToUInt64(binary_data, 2).ToString("X").PadLeft(16, '0');
            return hex_data;
        }

        /// <summary>
        /// Invoke event when CAN values are refreshed
        /// </summary>
        public void CANLib_OnValuesRefreshed()
        {
            CANLib_ValuesRefreshed?.Invoke(this, new EventArgs());
        }

        /// <summary>
        /// Update binding properties to CAN values
        /// </summary>
        public void RefreshFaults()
        {
            try
            {
                // 1. Handle Multiple Faults Case
                if (DTC.SPN.ContainsKey(DM01_SuspectParameterNumber2) &&
                    DTC.SPN[DM01_SuspectParameterNumber2] != "Not Available/Take No Action" &&
                    DTC.SPN[DM01_SuspectParameterNumber2] != "")
                {
                    Active_SPN = "Multiple Faults Detected";
                    Active_FMI = "See Faults List";
                }
                // 2. Handle No Faults Case
                else if (DM01_SuspectParameterNumber == 0)
                {
                    Active_SPN = "";
                    Active_FMI = "";
                }
                // 3. Handle Single Fault Lookup
                else
                {
                    // Safely get SPN Description or default to Hex string
                    if (!DTC.SPN.TryGetValue((long)DM01_SuspectParameterNumber, out string? valid_spn))
                    {
                        valid_spn = ((long)DM01_SuspectParameterNumber).ToString("X");
                        log.Warn($"Unknown SPN detected: {valid_spn}");
                    }
                    Active_SPN = valid_spn;

                    // Safely get FMI Description or default to Hex string
                    if (!DTC.FMI.TryGetValue((long)DM01_FailureModeIdentifier, out string? valid_fmi))
                    {
                        valid_fmi = "FMI: " + ((long)DM01_FailureModeIdentifier).ToString("X");
                        log.Warn($"Unknown FMI detected for SPN {Active_SPN}: {((long)DM01_FailureModeIdentifier).ToString("X")}");
                    }
                    Active_FMI = valid_fmi;
                }
            }
            catch (Exception ex)
            {
                // This block is now a true "Safety Net"
                log.Error("Error in RefreshFaults", ex);

                Active_SPN = "Fault Not Recognized";

                // Use explicit casts to 'long' here to prevent the FormatException 
                // that was causing your app to crash previously.
                Active_FMI = "DTC: " + ((long)DM01_SuspectParameterNumber).ToString("X") +
                                "-" + ((long)DM01_FailureModeIdentifier).ToString("X");
            }

            ActiveFaults = GetActiveFaults();
            PrevActiveFaults = GetPrevActiveFaults();
        }

        /// <summary>
        /// Function for reading CAN messages on normal CAN devices
        /// </summary>
        /// <returns>A TPCANStatus error code</returns>
        private static ObservableCollection<KeyValuePair<int, DTC>> GetActiveFaults()
        {
            if (DM01_SuspectParameterNumber == 0)
            {
                for (int i = 0; i <= 11; i++)
                {
                    ObservableFaults[i] = new(i + 1, new DTC("", "", ""));
                }
            }
            else
            {
                // DTC - 1
                try
                {
                    if (DTC.SPN[DM01_SuspectParameterNumber] == "Not Available/Take No Action")
                    {
                        ObservableFaults[0] = new(1, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservableFaults[0] = new(1, new DTC(DTC.SPN[DM01_SuspectParameterNumber], DTC.FMI[DM01_FailureModeIdentifier], DM01_OccurrenceCount.ToString()));
                    }
                }
                catch
                {
                    ObservableFaults[0] = new(1, new DTC("", "", ""));
                }

                // DTC - 2
                try
                {
                    if (DTC.SPN[DM01_SuspectParameterNumber2] == "Not Available/Take No Action")
                    {
                        ObservableFaults[1] = new(2, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservableFaults[1] = new(2, new DTC(DTC.SPN[DM01_SuspectParameterNumber2], DTC.FMI[DM01_FailureModeIdentifier2], DM01_OccurrenceCount2.ToString()));
                    }
                }
                catch
                {
                    ObservableFaults[1] = new(2, new DTC("", "", ""));
                }

                // DTC - 3 
                try
                {
                    if (DTC.SPN[DM01_SuspectParameterNumber3] == "Not Available/Take No Action")
                    {
                        ObservableFaults[2] = new(3, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservableFaults[2] = new(3, new DTC(DTC.SPN[DM01_SuspectParameterNumber3], DTC.FMI[DM01_FailureModeIdentifier3], DM01_OccurrenceCount3.ToString()));
                    }
                }
                catch
                {
                    ObservableFaults[2] = new(3, new DTC("", "", ""));
                }

                // DTC - 4
                try
                {
                    if (DTC.SPN[DM01_SuspectParameterNumber4] == "Not Available/Take No Action")
                    {
                        ObservableFaults[3] = new(4, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservableFaults[3] = new(4, new DTC(DTC.SPN[DM01_SuspectParameterNumber4], DTC.FMI[DM01_FailureModeIdentifier4], DM01_OccurrenceCount4.ToString()));
                    }
                }
                catch
                {
                    ObservableFaults[3] = new(4, new DTC("", "", ""));
                }

                // DTC - 5
                try
                {
                    if (DTC.SPN[DM01_SuspectParameterNumber5] == "Not Available/Take No Action")
                    {
                        ObservableFaults[4] = new(5, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservableFaults[4] = new(5, new DTC(DTC.SPN[DM01_SuspectParameterNumber5], DTC.FMI[DM01_FailureModeIdentifier5], DM01_OccurrenceCount5.ToString()));
                    }
                }
                catch
                {
                    ObservableFaults[4] = new(5, new DTC("", "", ""));
                }

                // DTC - 6
                try
                {
                    if (DTC.SPN[DM01_SuspectParameterNumber6] == "Not Available/Take No Action")
                    {
                        ObservableFaults[5] = new(6, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservableFaults[5] = new(6, new DTC(DTC.SPN[DM01_SuspectParameterNumber6], DTC.FMI[DM01_FailureModeIdentifier6], DM01_OccurrenceCount6.ToString()));
                    }
                }
                catch
                {
                    ObservableFaults[5] = new(6, new DTC("", "", ""));
                }

                // DTC - 7
                try
                {
                    if (DTC.SPN[DM01_SuspectParameterNumber7] == "Not Available/Take No Action")
                    {
                        ObservableFaults[6] = new(7, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservableFaults[6] = new(7, new DTC(DTC.SPN[DM01_SuspectParameterNumber7], DTC.FMI[DM01_FailureModeIdentifier7], DM01_OccurrenceCount7.ToString()));
                    }
                }
                catch
                {
                    ObservableFaults[6] = new(7, new DTC("", "", ""));
                }

                // DTC - 8
                try
                {
                    if (DTC.SPN[DM01_SuspectParameterNumber8] == "Not Available/Take No Action")
                    {
                        ObservableFaults[7] = new(8, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservableFaults[7] = new(8, new DTC(DTC.SPN[DM01_SuspectParameterNumber8], DTC.FMI[DM01_FailureModeIdentifier8], DM01_OccurrenceCount8.ToString()));
                    }
                }
                catch
                {
                    ObservableFaults[7] = new(8, new DTC("", "", ""));
                }

                // DTC - 9
                try
                {
                    if (DTC.SPN[DM01_SuspectParameterNumber9] == "Not Available/Take No Action")
                    {
                        ObservableFaults[8] = new(9, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservableFaults[8] = new(9, new DTC(DTC.SPN[DM01_SuspectParameterNumber9], DTC.FMI[DM01_FailureModeIdentifier9], DM01_OccurrenceCount9.ToString()));
                    }
                }
                catch
                {
                    ObservableFaults[8] = new(9, new DTC("", "", ""));
                }

                // DTC - 10
                try
                {
                    if (DTC.SPN[DM01_SuspectParameterNumber10] == "Not Available/Take No Action")
                    {
                        ObservableFaults[9] = new(10, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservableFaults[9] = new(10, new DTC(DTC.SPN[DM01_SuspectParameterNumber10], DTC.FMI[DM01_FailureModeIdentifier10], DM01_OccurrenceCount10.ToString()));
                    }
                }
                catch
                {
                    ObservableFaults[9] = new(10, new DTC("", "", ""));
                }

                // DTC - 11
                try
                {
                    if (DTC.SPN[DM01_SuspectParameterNumber11] == "Not Available/Take No Action")
                    {
                        ObservableFaults[10] = new(11, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservableFaults[10] = new(11, new DTC(DTC.SPN[DM01_SuspectParameterNumber11], DTC.FMI[DM01_FailureModeIdentifier11], DM01_OccurrenceCount11.ToString()));
                    }
                }
                catch
                {
                    ObservableFaults[10] = new(11, new DTC("", "", ""));
                }

                // DTC - 12
                try
                {
                    if (DTC.SPN[DM01_SuspectParameterNumber12] == "Not Available/Take No Action")
                    {
                        ObservableFaults[11] = new(12, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservableFaults[11] = new(12, new DTC(DTC.SPN[DM01_SuspectParameterNumber12], DTC.FMI[DM01_FailureModeIdentifier12], DM01_OccurrenceCount12.ToString()));
                    }
                }
                catch
                {
                    ObservableFaults[11] = new(12, new DTC("", "", ""));
                }
            }

            return ObservableFaults;
        }

        /// <summary>
        /// Function for reading CAN messages on normal CAN devices
        /// </summary>
        /// <returns>A TPCANStatus error code</returns>
        private static ObservableCollection<KeyValuePair<int, DTC>> GetPrevActiveFaults()
        {
            if (DM02_SuspectParameterNumber == 0)
            {
                for (int i = 0; i <= 11; i++)
                {
                    ObservablePrevFaults[i] = new(i + 1, new DTC("", "", ""));
                }
            }
            else
            {
                // DTC - 1
                try
                {
                    if (DTC.SPN[DM02_SuspectParameterNumber] == "Not Available/Take No Action")
                    {
                        ObservablePrevFaults[0] = new(1, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservablePrevFaults[0] = new(1, new DTC(DTC.SPN[DM02_SuspectParameterNumber], DTC.FMI[DM02_FailureModeIdentifier], DM02_OccurrenceCount.ToString()));
                    }
                }
                catch
                {
                    ObservablePrevFaults[0] = new(1, new DTC("", "", ""));
                }

                // DTC - 2
                try
                {
                    if (DTC.SPN[DM02_SuspectParameterNumber2] == "Not Available/Take No Action")
                    {
                        ObservablePrevFaults[1] = new(2, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservablePrevFaults[1] = new(2, new DTC(DTC.SPN[DM02_SuspectParameterNumber2], DTC.FMI[DM02_FailureModeIdentifier2], DM02_OccurrenceCount2.ToString()));
                    }
                }
                catch
                {
                    ObservablePrevFaults[1] = new(2, new DTC("", "", ""));
                }

                // DTC - 3
                try
                {
                    if (DTC.SPN[DM02_SuspectParameterNumber3] == "Not Available/Take No Action")
                    {
                        ObservablePrevFaults[2] = new(3, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservablePrevFaults[2] = new(3, new DTC(DTC.SPN[DM02_SuspectParameterNumber3], DTC.FMI[DM02_FailureModeIdentifier3], DM02_OccurrenceCount3.ToString()));
                    }
                }
                catch
                {
                    ObservablePrevFaults[2] = new(3, new DTC("", "", ""));
                }

                // DTC - 4
                try
                {
                    if (DTC.SPN[DM02_SuspectParameterNumber4] == "Not Available/Take No Action")
                    {
                        ObservablePrevFaults[3] = new(4, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservablePrevFaults[3] = new(4, new DTC(DTC.SPN[DM02_SuspectParameterNumber4], DTC.FMI[DM02_FailureModeIdentifier4], DM02_OccurrenceCount4.ToString()));
                    }
                }
                catch
                {
                    ObservablePrevFaults[3] = new(4, new DTC("", "", ""));
                }

                // DTC - 5
                try
                {
                    if (DTC.SPN[DM02_SuspectParameterNumber5] == "Not Available/Take No Action")
                    {
                        ObservablePrevFaults[4] = new(5, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservablePrevFaults[4] = new(5, new DTC(DTC.SPN[DM02_SuspectParameterNumber5], DTC.FMI[DM02_FailureModeIdentifier5], DM02_OccurrenceCount5.ToString()));
                    }
                }
                catch
                {
                    ObservablePrevFaults[4] = new(5, new DTC("", "", ""));
                }

                // DTC - 6
                try
                {
                    if (DTC.SPN[DM02_SuspectParameterNumber6] == "Not Available/Take No Action")
                    {
                        ObservablePrevFaults[5] = new(6, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservablePrevFaults[5] = new(6, new DTC(DTC.SPN[DM02_SuspectParameterNumber6], DTC.FMI[DM02_FailureModeIdentifier6], DM02_OccurrenceCount6.ToString()));
                    }
                }
                catch
                {
                    ObservablePrevFaults[5] = new(6, new DTC("", "", ""));
                }

                // DTC - 7
                try
                {
                    if (DTC.SPN[DM02_SuspectParameterNumber7] == "Not Available/Take No Action")
                    {
                        ObservablePrevFaults[6] = new(7, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservablePrevFaults[6] = new(7, new DTC(DTC.SPN[DM02_SuspectParameterNumber7], DTC.FMI[DM02_FailureModeIdentifier7], DM02_OccurrenceCount7.ToString()));
                    }
                }
                catch
                {
                    ObservablePrevFaults[6] = new(7, new DTC("", "", ""));
                }

                // DTC - 8
                try
                {
                    if (DTC.SPN[DM02_SuspectParameterNumber8] == "Not Available/Take No Action")
                    {
                        ObservablePrevFaults[7] = new(8, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservablePrevFaults[7] = new(8, new DTC(DTC.SPN[DM02_SuspectParameterNumber8], DTC.FMI[DM02_FailureModeIdentifier8], DM02_OccurrenceCount8.ToString()));
                    }
                }
                catch
                {
                    ObservablePrevFaults[7] = new(8, new DTC("", "", ""));
                }

                // DTC - 9
                try
                {
                    if (DTC.SPN[DM02_SuspectParameterNumber9] == "Not Available/Take No Action")
                    {
                        ObservablePrevFaults[8] = new(9, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservablePrevFaults[8] = new(9, new DTC(DTC.SPN[DM02_SuspectParameterNumber9], DTC.FMI[DM02_FailureModeIdentifier9], DM02_OccurrenceCount9.ToString()));
                    }
                }
                catch
                {
                    ObservablePrevFaults[8] = new(9, new DTC("", "", ""));
                }

                // DTC - 10
                try
                {
                    if (DTC.SPN[DM02_SuspectParameterNumber10] == "Not Available/Take No Action")
                    {
                        ObservablePrevFaults[9] = new(10, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservablePrevFaults[9] = new(10, new DTC(DTC.SPN[DM02_SuspectParameterNumber10], DTC.FMI[DM02_FailureModeIdentifier10], DM02_OccurrenceCount10.ToString()));
                    }
                }
                catch
                {
                    ObservablePrevFaults[9] = new(10, new DTC("", "", ""));
                }

                // DTC - 11
                try
                {
                    if (DTC.SPN[DM02_SuspectParameterNumber11] == "Not Available/Take No Action")
                    {
                        ObservablePrevFaults[10] = new(11, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservablePrevFaults[10] = new(11, new DTC(DTC.SPN[DM02_SuspectParameterNumber11], DTC.FMI[DM02_FailureModeIdentifier11], DM02_OccurrenceCount11.ToString()));
                    }
                }
                catch
                {
                    ObservablePrevFaults[10] = new(11, new DTC("", "", ""));
                }

                // DTC - 12
                try
                {
                    if (DTC.SPN[DM02_SuspectParameterNumber12] == "Not Available/Take No Action")
                    {
                        ObservablePrevFaults[11] = new(12, new DTC("", "", ""));
                    }
                    else
                    {
                        ObservablePrevFaults[11] = new(12, new DTC(DTC.SPN[DM02_SuspectParameterNumber12], DTC.FMI[DM02_FailureModeIdentifier12], DM02_OccurrenceCount12.ToString()));
                    }
                }
                catch
                {
                    ObservablePrevFaults[11] = new(12, new DTC("", "", ""));
                }
            }

            return ObservablePrevFaults;
        }
    }
}