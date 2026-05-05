using System;
using System.Text;

namespace Infintium_Service.CANLayer
{
    public static class ExtensionMethods
    {
        ///https://stackoverflow.com/a/457501
        public static T[] RemoveAt<T>(this T[] source, int index)
        {
            T[] dest = new T[source.Length - 1];
            if (index > 0)
            {
                Array.Copy(source, 0, dest, 0, index);
            }

            if (index < source.Length - 1)
            {
                Array.Copy(source, index + 1, dest, index, source.Length - index - 1);
            }

            return dest;
        }

        public static byte[] AddByteToArray(byte[] bArray, byte newByte)
        {
            byte[] newArray = new byte[bArray.Length + 1];
            bArray.CopyTo(newArray, 1);
            newArray[0] = newByte;
            return newArray;
        }

        public static bool IsUnitFaultActive()
        {
            return CANLayerHelpers.DM01_SuspectParameterNumber != 0;
        }

        public static bool IsUnitConnected()
        {
            return CANLayerHelpers.Unit_Connection_Good;
        }

        /// <summary>
        /// reverses bytes of a CAN message data string
        /// </summary>
        /// <param name="a">incoming message data</param>
        /// <returns>data with its bytes in reverse order</returns>
        public static ulong REV_BYTES(ulong a)
        {
            return (a & 0xFF00000000000000) >> 56 | (a & 0x00000000000000FF) << 56
                   | (a & 0x00FF000000000000) >> 40 | (a & 0x000000000000FF00) << 40
                   | (a & 0x0000FF0000000000) >> 24 | (a & 0x0000000000FF0000) << 24
                   | (a & 0x000000FF00000000) >> 8 | (a & 0x00000000FF000000) << 8;
        }

        /// <summary>
        /// creates a mask of bits of length x
        /// </summary>
        /// <param name="x">number of bits in mask</param>
        /// <returns>mask of bits</returns>
        public static ulong BIT_MASK(int x) => (ulong)Math.Pow(2, x) - 1;

        /// <summary>
        /// creates a mask of a range of bits (i.e., all bits from startBit to endBit are all 1's)
        /// </summary>
        /// <param name="startBit">starting bit</param>
        /// <param name="endBit">ending bit</param>
        /// <returns>mask of bits from startBit to endBit</returns>
        public static int BIT_MASK_FIELD(int startBit, int endBit) => (-1 >> (31 - endBit)) & ~((1 << startBit) - 1);

        /// <summary>
        /// Big-endian shift
        /// </summary>
        /// <param name="startBit">starting bit</param>
        /// <param name="length">number of bits</param>
        /// <returns>number of bits to shift</returns>
        public static int BE_SHIFT(int startBit, int length) => 64 - (startBit + length);

        /// <summary>
        /// Little-endian shift
        /// </summary>
        /// <param name="startBit">starting bit</param>
        /// <param name="length">number of bits</param>
        /// <returns>number of bits to shift</returns>
        public static int LE_SHIFT(int startBit) => startBit;

        /// <summary>
        /// adds the 3 extra bits to EXT CAN IDs
        /// </summary>
        /// <param name="id">CAN ID</param>
        /// <returns>CAN ID with 3 bits added</returns>
        public static string Add_Bits(string id)
        {
            long add_bits = Convert.ToInt64(id, 16) + 2147483648;
            return "0x" + Convert.ToString(Convert.ToInt64(add_bits), 16).ToUpper();
        }

        /// <summary>
        /// reverses the bits in a byte
        /// </summary>
        /// <param name="v">byte to have its bits reversed</param>
        /// <returns>byte with its bits reversed</returns>
        public static byte ReverseBits(byte v)
        {
            byte r = v; // r will be reversed bits of v; first get LSB of v
            int s = 7; // extra shift needed at end
            for (v >>= 1; v != 0; v >>= 1)
            {
                r <<= 1;
                r |= (byte)(v & 1);
                s--;
            }
            r <<= s; // shift when v's highest bits are zero
            return r;
        }

        /// <summary>
        /// Converts an unsigned long integer to a binary string (includes padding for 64 bits)
        /// </summary>
        /// <param name="value">ulong to be converted to binary string</param>
        /// <returns>binary string</returns>
        public static string ULongToBinaryString(ulong value)
        {
            int ulongsize = sizeof(ulong) * 8;
            StringBuilder ret = new(ulongsize);

            for (int i = 0; i < ulongsize; i++)
            {
                ret.Insert(0, value & 0x1);
                value >>= 1;
            }

            return ret.ToString();
        }

        /// <summary>
        /// Converts an unsigned long integer to a hexadecimal string
        /// </summary>
        /// <param name="input">user-defined meter to set override</param>
        /// <param name="numbytes">number of bytes specified for the data</param>
        /// <returns>DM16 data as a hexadecimal string</returns>
        public static string DM16ULongToHexString(ulong input, int numbytes)
        {
            // Convert input to hexadecimal string
            string inputHex = input.ToString("X");

            // Ensure the hexadecimal string is padded to the required length
            inputHex = inputHex.PadLeft(numbytes * 2, '0');

            // Reverse bytes in pairs
            var reversedHex = "";
            for (int i = 0; i < inputHex.Length; i += 2)
            {
                reversedHex = inputHex[inputHex.Length - i - 2].ToString() + inputHex[inputHex.Length - i - 1].ToString() + reversedHex;
            }

            // Pad with 'F' to a specific length (assuming 14)
            reversedHex = reversedHex.PadLeft(14, 'F');

            // Append byte length information
            reversedHex += numbytes.ToString().PadLeft(2, '0');

            // Reverse the entire string
            var finalHex = "";
            for (int i = 0; i < reversedHex.Length; i += 2)
            {
                finalHex = reversedHex[i].ToString() + reversedHex[i + 1].ToString() + finalHex;
            }

            return finalHex;
        }

        /// <summary>
        /// Formats the incoming or outgoing raw data
        /// </summary>
        /// <param name="data">data to format</param>
        /// <returns>data as a formatted string</returns>
        public static string FormatMessageData(byte[] data)
        {
            // Convert bytes to strings
            string[] hexes = new string[8];
            for (int i = 0; i < 8; i++)
            {
                hexes[i] = data[i].ToString("X").PadLeft(2, '0');
            }

            // Return data formatted as a string with spaces between bytes
            return string.Join(" ", hexes);
        }
    }
}
