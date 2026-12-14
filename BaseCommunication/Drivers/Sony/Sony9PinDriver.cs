using System;
using System.Runtime.Serialization;
using System.Text;
using HelpUtility;

namespace BaseCommunication.Drivers.Sony
{

    #region Enumerations and FullStatus class

    /// <summary>
    /// Specifies constants that define type of readed position.
    /// </summary>
    public enum PositionType : byte
    {
        LtcTime = 0x1,
        VitcTime = 0x2,
        LtcVitcTime = 0x3,
        Timer1 = 0x4,
        Timer2 = 0x8,
        LtcUb = 0x10,
        VitcUb = 0x20
    } ;

    /// <summary>
    /// Specifies constants that define type of returned position.
    /// </summary>
    public enum PositionReturnedType : byte
    {
        LtcTime = 0x4,
        LtcCorrectedTime = 0x14,
        VitcTime = 0x6,
        HoldVtcTime = 0x16,
        Timer1 = 0x0,
        Timer2 = 0x1,
        LtcUb = 0x5,
        HoldLtcUb = 0x15,
        VitcUb = 0x7,
        HoldVitcUb = 0x17
    } ;

    /// <summary>
    /// Class which encapsulates status data. Includes readonly properties for access to this data.
    /// </summary>
    public sealed class FullStatus
    {
        private byte[] data;

        public FullStatus()
        {
            data = new byte[DataLength];
        }

        private bool IsSet(int byteNo, int bitNo)
        {
            return (data[byteNo] & (1 << bitNo)) != 0;
        }

        internal void Read(byte[] data)
        {
            if (data.Length != DataLength)
            {
                //**throw new ArgumentException("Data has to be 10 bytes long.");
                throw new ArgumentException("Data has to be 10 bytes long.");
            }

            Array.Copy(data, this.data, this.data.Length);
        }

        public const int DataLength = 10;

        #region Public readonly properties

        /// <summary>Gets if the tape is out.</summary>
        public bool TapeOut
        {
            get { return IsSet(0, 5); }
        }

        /// <summary>Gets if the servo reference is missing.</summary>
        public bool ServoRefMissing
        {
            get { return IsSet(0, 4); }
        }

        /// <summary>Gets if the device is local.</summary>
        public bool Local
        {
            get { return IsSet(0, 0); }
        }

        /// <summary>Gets if the tape is in stand by mode.</summary>
        public bool StandBy
        {
            get { return IsSet(1, 7); }
        }

        /// <summary>Gets if the tape is stoped.</summary>
        public bool Stop
        {
            get { return IsSet(1, 5); }
        }

        /// <summary>Gets if the tape is ejected.</summary>
        public bool Eject
        {
            get { return IsSet(1, 4); }
        }

        /// <summary>Gets if the tape is rewinding.</summary>
        public bool Rewind
        {
            get { return IsSet(1, 3); }
        }

        /// <summary>Gets if the tape is fast forwarding.</summary>
        public bool FastFwd
        {
            get { return IsSet(1, 2); }
        }

        /// <summary>Gets if the tape is recording.</summary>
        public bool Record
        {
            get { return IsSet(1, 1); }
        }

        /// <summary>Gets if the tape is played.</summary>
        public bool Play
        {
            get { return IsSet(1, 0); }
        }

        /// <summary>Gets if the servo lock is set.</summary>
        public bool ServoLock
        {
            get { return IsSet(2, 7); }
        }

        /// <summary>Gets if the TSO mode is set.</summary>
        public bool TSOMode
        {
            get { return IsSet(2, 6); }
        }

        /// <summary>Gets if the tape is shuttling.</summary>
        public bool Shuttle
        {
            get { return IsSet(2, 5); }
        }

        /// <summary>Gets if the tape is jogging.</summary>
        public bool Jog
        {
            get { return IsSet(2, 4); }
        }

        /// <summary>Gets if the var is set.</summary>
        public bool Var
        {
            get { return IsSet(2, 3); }
        }

        /// <summary>Gets if the tape dir is set.</summary>
        public bool TypeDir
        {
            get { return IsSet(2, 2); }
        }

        /// <summary>Gets if the tape is still.</summary>
        public bool Still
        {
            get { return IsSet(2, 1); }
        }

        /// <summary>Gets if the tape cued up.</summary>
        public bool CueUp
        {
            get { return IsSet(2, 0); }
        }

        /// <summary>Gets if auto mode is set.</summary>
        public bool AutoMode
        {
            get { return IsSet(3, 7); }
        }

        /// <summary>Gets if the freez on is set.</summary>
        public bool FreezeOn
        {
            get { return IsSet(3, 6); }
        }

        /// <summary>Gets if the CF mode is set.</summary>
        public bool CFMode
        {
            get { return IsSet(3, 4); }
        }

        /// <summary>Gets if the AOUT is set.</summary>
        public bool AOut
        {
            get { return IsSet(3, 3); }
        }

        /// <summary>Gets if the AIN is set.</summary>
        public bool AIn
        {
            get { return IsSet(3, 2); }
        }

        /// <summary>Gets if the OUT is set.</summary>
        public bool Out
        {
            get { return IsSet(3, 1); }
        }

        /// <summary>Gets if the IN is set.</summary>
        public bool In
        {
            get { return IsSet(3, 1); }
        }

        /// <summary>Gets if the SellectEE is set.</summary>
        public bool SellectEE
        {
            get { return IsSet(4, 7); }
        }

        /// <summary>Gets if the FullEE is set.</summary>
        public bool FullEE
        {
            get { return IsSet(4, 6); }
        }

        /// <summary>Gets if the tape is editing.</summary>
        public bool Edit
        {
            get { return IsSet(4, 4); }
        }

        /// <summary>Gets if the tape is rewinding.</summary>
        public bool Review
        {
            get { return IsSet(4, 3); }
        }

        /// <summary>Gets if auto edit mode is set.</summary>
        public bool AutoEdit
        {
            get { return IsSet(4, 2); }
        }

        /// <summary>Gets if the preview is set.</summary>
        public bool Preview
        {
            get { return IsSet(4, 1); }
        }

        /// <summary>Gets if the tape is prerolling.</summary>
        public bool Preroll
        {
            get { return IsSet(4, 0); }
        }

        /// <summary>Gets if the tape is inserting.</summary>
        public bool Insert
        {
            get { return IsSet(5, 6); }
        }

        /// <summary>Gets if the tape is assebled.</summary>
        public bool Assemble
        {
            get { return IsSet(5, 5); }
        }

        /// <summary>Gets if the video is set.</summary>
        public bool Video
        {
            get { return IsSet(5, 4); }
        }

        /// <summary>Gets if the A4 is set.</summary>
        public bool A4
        {
            get { return IsSet(5, 3); }
        }

        /// <summary>Gets if the A3 is set.</summary>
        public bool A3
        {
            get { return IsSet(5, 2); }
        }

        /// <summary>Gets if the A2 is set.</summary>
        public bool A2
        {
            get { return IsSet(5, 1); }
        }

        /// <summary>Gets if the A1 is set.</summary>
        public bool A1
        {
            get { return IsSet(5, 0); }
        }

        /// <summary>Gets if the LampStill is set.</summary>
        public bool LampStill
        {
            get { return IsSet(6, 6); }
        }

        /// <summary>Gets if the LampFwd is set.</summary>
        public bool LampFwd
        {
            get { return IsSet(6, 5); }
        }

        /// <summary>Gets if the LampRew is set.</summary>
        public bool LampRew
        {
            get { return IsSet(6, 4); }
        }

        /// <summary>Gets if the SrchLED8 is set.</summary>
        public bool SrchLED8
        {
            get { return IsSet(6, 3); }
        }

        /// <summary>Gets if the SrchLED4 is set.</summary>
        public bool SrchLED4
        {
            get { return IsSet(6, 2); }
        }

        /// <summary>Gets if the SrchLED2 is set.</summary>
        public bool SrchLED2
        {
            get { return IsSet(6, 1); }
        }

        /// <summary>Gets if the SrchLED1 is set.</summary>
        public bool SrchLED1
        {
            get { return IsSet(6, 0); }
        }

        /// <summary>Gets if the Audio split is set.</summary>
        public bool AudioSplit
        {
            get { return IsSet(7, 5); }
        }

        /// <summary>Gets if the Sync act is set.</summary>
        public bool SyncAct
        {
            get { return IsSet(7, 4); }
        }

        /// <summary>Gets if the spot is erasing.</summary>
        public bool SpotErase
        {
            get { return IsSet(7, 2); }
        }

        /// <summary>Gets if the InOut is set.</summary>
        public bool InOut
        {
            get { return IsSet(7, 0); }
        }

        /// <summary>Gets if the Buzzer is set.</summary>
        public bool Buzzer
        {
            get { return IsSet(8, 7); }
        }

        /// <summary>Gets if the lock was lost.</summary>
        public bool LostLock
        {
            get { return IsSet(8, 6); }
        }

        /// <summary>Gets if the type is the near of end.</summary>
        public bool NearEOT
        {
            get { return IsSet(8, 5); }
        }

        /// <summary>Gets if the type is on the end.</summary>
        public bool EOT
        {
            get { return IsSet(8, 4); }
        }

        /// <summary>Gets if the CF lock is set.</summary>
        public bool CFLock
        {
            get { return IsSet(8, 3); }
        }

        /// <summary>Gets if the Svo alarm is set.</summary>
        public bool SvoAlarm
        {
            get { return IsSet(8, 2); }
        }

        /// <summary>Gets if the Sys alarm is set.</summary>
        public bool SysAlarm
        {
            get { return IsSet(8, 1); }
        }

        /// <summary>Gets if the RecInhib is set.</summary>
        public bool RecInhib
        {
            get { return IsSet(8, 0); }
        }

        /// <summary>Gets if the function was aborted.</summary>
        public bool FunctionAbort
        {
            get { return IsSet(9, 7); }
        }

        #endregion
    }

    #endregion

    #region Exceptions

    /// <summary>
    /// The exception that is thrown by the Sony9PinDriver class.
    /// </summary>
    /// <remarks>
    /// It is called in the cases when the device doesn't answer correctly.
    /// </remarks>
    [Serializable]
    public class DriverException : ApplicationException
    {
        /// <summary>
        /// Create exception with given message.
        /// </summary>
        public DriverException(string message) : base(message)
        {}

        /// <summary>
        /// Create exception with message formated from given message and arguments.
        /// </summary>
        public DriverException(string message, params object[] args) : base(String.Format(message, args))
        {}

        public DriverException(SerializationInfo info, StreamingContext context) : base(info, context)
        {}
    }

    #endregion

    /// <summary>
    /// This class is for controlling video type recorders which support SONY 9pin protocol.
    /// </summary>
    public sealed class Sony9PinDriver
    {
        private ICommunicator communicator;

        /// <summary>
        /// Creates a new instance of the driver.
        /// </summary>
        /// <param name="communicator">Communicator used for the communication.</param>
        public Sony9PinDriver(ICommunicator communicator)
        {
            this.communicator = communicator;
        }

        #region Private Methods

        private void CopyToBegin(byte[] source, byte[] dest)
        {
            Array.Copy(source, 0, dest, 0, source.Length);
        }

        /// <summary>
        /// Sends command and read data by count included in acknoweledge answer.
        /// </summary>
        /// <param name="command">Command to send.</param>
        /// <param name="data">Data which could be readed in case that there are data to read.</param>
        /// <param name="ack">Ackonoweledge for this command.</param>
        private void SendCommand(byte[] command, out byte[] data, out byte[] ack)
        {
            if (!Active)
            {
                Console.WriteLine("Sony9PinDriver_DriverNotActive");
                //throw new DriverException("Sony9PinDriver_DriverNotActive");
            }

            lock (communicator.SyncRoot)
            {
                ack = communicator.SendAndReceiveBytes(command, 2);

                if (ack.Length != 2)
                {
                    Active = false;
                    throw new DriverException("Sony9PinDriver_VTRDeviceNotConnected");
                }

                int byteToReceive = ack[0] & 0xF;
                if (byteToReceive != 0)
                {
                    data = communicator.ReceiveBytes(byteToReceive);
                }
                else
                {
                    data = new byte[0];
                }
            }
        }

        /// <summary>
        /// Sends commands and checks the answer.
        /// </summary>
        /// <param name="command">Commands to send.</param>
        /// <exception cref="DriverException">Is thrown when the acknoweledge is not correct.</exception>
        private void SendDefaultCommand(byte[] command)
        {
            byte[] data;
            byte[] ack;
            SendCommand(command, out data, out ack);
            if ((ack[0] != Commands.Successful[0]) || (ack[1] != Commands.Successful[1]))
            {
                //**throw new DriverException("Operation failed with error code {0:X}{1:X}", ack[0], ack[1]);
                Console.WriteLine(string.Format("Operation failed with error code {0:X}{1:X}", ack[0], ack[1]));
                //throw new DriverException("Operation failed with error code {0:X}{1:X}", ack[0], ack[1]);
            }
        }

        #endregion

        #region Public Properties

        /// <summary>
        /// Gets or sets if the driver is connected to the device.
        /// </summary>
        public bool Active
        {
            get { return communicator.Active; }
            set { communicator.Active = value; }
        }

        #endregion

        #region Driver Methods

        /// <summary>
        /// Starts playing.
        /// </summary>
        public void Play()
        {
            SendDefaultCommand(Commands.Play);
        }

        /// <summary>
        /// Stops tape.
        /// </summary>
        public void Stop()
        {
            SendDefaultCommand(Commands.Stop);
        }

        /// <summary>
        /// Starts recording.
        /// </summary>
        public void Record()
        {
            SendDefaultCommand(Commands.Record);
        }

        /// <summary>
        /// Ejects tape.
        /// </summary>
        public void Eject()
        {
            SendDefaultCommand(Commands.Eject);
        }

        /// <summary>
        /// Rewinds tape.
        /// </summary>
        public void Rewind()
        {
            SendDefaultCommand(Commands.Rewind);
        }

        /// <summary>
        /// Move tape fast forward.
        /// </summary>
        public void FastFwd()
        {
            SendDefaultCommand(Commands.FastFwd);
        }

        /// <summary>
        /// Preroll tape.
        /// </summary>
        public void Preroll()
        {
            SendDefaultCommand(Commands.Preroll);
        }

        /// <summary>
        /// Jogs tape.
        /// </summary>
        /// <remarks>
        /// If the fields parameter is negative the device will jog 
        /// backward. If it is positive the device will jog forward.
        /// </remarks>
        /// <param name="fields">Number of fields of step.</param>
        public void Jog(int fields)
        {
            byte[] cmd = new byte[3];

            if (fields > 0)
            {
                CopyToBegin(Commands.JogFwd, cmd);
            }
            else
            {
                CopyToBegin(Commands.JogRew, cmd);
            }

            cmd[2] = Convert.ToByte(Math.Abs(fields) & 0xff);

            SendDefaultCommand(cmd);
        }

        private byte GetSpeedValue(double speed)
        {
            speed = Math.Abs(speed);

            if (speed > 0.01)
            {
                speed = Math.Round((Math.Log10(speed) + 2)*32);
            }
            else
            {
                speed = 0;
            }

            return Convert.ToByte(speed);
        }

        /// <summary>
        /// Starts playing with given speed.
        /// </summary>
        /// <remarks>
        /// If the speed is negative the device will shuttle backward. 
        /// If the speed is positive the device will shuttle forward.
        /// </remarks>
        /// <param name="speed">Speed of playing.</param>
        public void Shuttle(double speed)
        {
            byte[] cmd = new byte[3];

            if (speed > 0)
            {
                CopyToBegin(Commands.ShuttleFwd, cmd);
            }
            else
            {
                CopyToBegin(Commands.ShuttleRew, cmd);
            }

            cmd[2] = GetSpeedValue(speed);

            SendDefaultCommand(cmd);
        }

        /// <summary>
        /// Gets or sets position of the tape.
        /// </summary>
        public int Position
        {
            get
            {
                int pos;
                GetPosition(PositionType.LtcVitcTime, out pos);
                return pos;
            }
            set
            {
                byte[] cmd = new byte[6];
                CopyToBegin(Commands.CueUpWithData, cmd);
                byte[] timeCode = VideoUtils.VideoUtils25.FramesToTimeCode(value);
                Array.Copy(timeCode, 0, cmd, 2, 4);
                SendDefaultCommand(cmd);
            }
        }

        /// <summary>
        /// Returns position of given type.
        /// </summary>
        /// <param name="positionType">Type of position to return.</param>
        /// <param name="position">Returned position.</param>
        /// <returns>Type which was realy returned.</returns>
        public PositionReturnedType GetPosition(PositionType positionType, out int position)
        {
            byte[] data;
            byte[] ack;
            byte[] cmd = new byte[3];
            CopyToBegin(Commands.CurrentTimeSence, cmd);
            cmd[2] = (byte) positionType;

            SendCommand(cmd, out data, out ack);

            if ((ack[0] != 0x74) || (data.Length != 4))
            {
                //**throw new DriverException("Can not read position. Error {0:X}{1:X}", ack[0], ack[1]);
                throw new DriverException("Can not read position. Error {0:X}{1:X}", ack[0], ack[1]);
            }

            position = VideoUtils.VideoUtils25.TimeCodeToFrames(data);
            return (PositionReturnedType) ack[0];
        }

        public void EvsSetClip(int page, int bank, int clip, string camera = "A", string network = "/00")
        {
            byte[] cmd = new byte[10];

            CopyToBegin(Commands.EvsSetClip, cmd);

            string s = string.Format("{0}{1}{2}{3}{4}", page, bank, clip, camera, network);


            byte[] nameData = Encoding.ASCII.GetBytes(s);
            Array.Copy(nameData, 0, cmd, 2, nameData.Length);

            int checkSum = 0;
            for (int i = 0; i < cmd.Length - 1; i++)
            {
                checkSum += cmd[i];
            }

            // the last byte is check sum
            cmd[cmd.Length - 1] = (byte)(checkSum & 0xFF);

            SendDefaultCommand(cmd);
        }

        /// <summary>
        /// Read status of device.
        /// </summary>
        /// <param name="fullStatus">To the parameter is status loaded.</param>
        public void ReadStatus(ref FullStatus fullStatus)
        {
            byte[] data;
            byte[] ack;
            SendCommand(Commands.StatusSenceGetAll, out data, out ack);

            if (data.Length != FullStatus.DataLength)
            {
                //**throw new DriverException("Can not read status.");
                throw new DriverException("Can not read status.");
            }

            fullStatus.Read(data);
        }

        #endregion

        #region Inner Classes

        private class Commands
        {
            public static readonly byte[] Stop = new byte[] {0x20, 0x00};
            public static readonly byte[] Play = new byte[] {0x20, 0x01};
            public static readonly byte[] Record = new byte[] {0x20, 0x02};
            public static readonly byte[] Eject = new byte[] {0x20, 0x0F};
            public static readonly byte[] ShuttleFwd = new byte[] {0x21, 0x13};
            public static readonly byte[] ShuttleRew = new byte[] {0x21, 0x23};
            public static readonly byte[] JogFwd = new byte[] {0x21, 0x11};
            public static readonly byte[] JogRew = new byte[] {0x21, 0x21};
            public static readonly byte[] Rewind = new byte[] {0x20, 0x20};
            public static readonly byte[] FastFwd = new byte[] {0x20, 0x10};
            public static readonly byte[] Preroll = new byte[] {0x20, 0x30};
            public static readonly byte[] CurrentTimeSence = new byte[] {0x61, 0x0C};
            public static readonly byte[] StatusSence = new byte[] {0x61, 0x20};
            public static readonly byte[] StatusSenceGetAll = new byte[] {0x61, 0x20, 0x0A};
            public static readonly byte[] CueUpWithData = new byte[] {0x24, 0x31};
            public static readonly byte[] EvsSetClip = new byte[] { 0x28, 0x82 };

            public static readonly byte[] Successful = new byte[] {0x10, 0x01};
        }

        #endregion
    }
}