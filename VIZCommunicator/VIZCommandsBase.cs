using System;
using System.Globalization;
using System.IO;
using System.Text;
using BaseCommunication.TCP;

namespace VIZCommunicator
{
    public class VizCommandsBase:IDisposable
    {
        private TcpChannel _socket;
        private int _defaultTimeOut = 10000;
        private int _counter;

        private bool _usebuffer;
        private string _cmdbuffer="";

        #region Command Templates

        private const string CmdTemplateLoadScene = "RENDERER*{0} SET_OBJECT SCENE*{1}";
        private const string CmdTemplateCAmeraSetPos = "RENDERER*{4}*CAMERA{3}*POSITION SET {0} {1} {2}";
        private const string CmdTemplateCameraSetProp = "RENDERER*{3}*CAMERA{2}*{0} SET {1}";

        #endregion

        #region Properties
        public string RemoteMachine
        {
            get { return _socket.RemoteMachine; }
            set { _socket.RemoteMachine = value; }
        }
        public int RemotePort
        {
            get { return _socket.RemotePort; }
            set { _socket.RemotePort = value; }
        }
        public int DefaultTimeOut
        {
            get { return _defaultTimeOut; }
            set { _defaultTimeOut = value; }
        }
        public bool Active
        {
            get { return _socket != null && _socket.Active; }
            set
            {
                if (_socket != null)
                {
                    _socket.Active = value;
                }
            }
        }

        public bool Usebuffer
        {
            get { return _usebuffer; }
            set
            {
                _usebuffer = value;
                if(!value)
                    Commit();
            }
        }
       

        #endregion
        #region Constructor
        public VizCommandsBase()
        {
            _socket = new TcpChannel(2000000, Encoding.UTF8) {RemotePort = 6100, RemoteMachine = "127.0.0.1"};
        }
        ~VizCommandsBase()
        {
            Dispose();
        }

        public void Dispose()
        {
            if (_socket != null)
            {
                _socket.Dispose();
                _socket = null;
            }
        }

        #endregion
        #region Private Functions
        private static string CutLeadingNumber(string protocol, int expectedNumber)
        {
            if (protocol == null)
            {
                return null;
            }

            string[] s = protocol.Split(' ');

            if (s.Length == 0)
            {
                return null;
            }

            int i;
            try
            {
                i = Convert.ToInt32(s[0]);
            }
            catch
            {
                i = -1;
            }

            if (i == expectedNumber)
            {
                int countToRemove = s[0].Length + 1;
                if (countToRemove > protocol.Length)
                {
                    countToRemove = protocol.Length;
                }
                return protocol.Remove(0, countToRemove);
            }
            return null;
        }
        private string SendVizProtocol(string command, bool synchronize)
        {
            if (_socket.Active)
            {
                // increment internal counter
                _counter++;
                if (_counter > 0x7fffFFFE)
                {
                    _counter = 0;
                }
                // command send and reply
                _socket.ClearReceiveBuffer();
                _socket.SendString(String.Format("{0} {1}\0", _counter, command));
                if (synchronize)
                {
                    DateTime timeOut = DateTime.Now.AddSeconds(10);
                    string s = CutLeadingNumber(_socket.ReadStringEx(_defaultTimeOut, 0), _counter);
                    while ((s == null) && (DateTime.Now < timeOut))
                    {
                        s = CutLeadingNumber(_socket.ReadStringEx(_defaultTimeOut, 0), _counter);
                    }
                    return s;
                }
                return CutLeadingNumber(_socket.ReadStringEx(_defaultTimeOut, 0), _counter);
            }
            return null;
        }

        #endregion
        #region Public Functions
        public string SendCommand2Viz(string command)
        {
            lock (this)
            {
                return SendVizProtocol(command, false);
            }
        }
        public string SendCommand2Viz(string command,params object[] args)
        {
            lock (this)
            {
                return SendVizProtocol(string.Format(command,args), false);
            }
        }
        public string SendCommand2Viz(string command,bool sync)
        {
            lock (this)
            {
                return SendVizProtocol(command, sync);
            }
        }
        public bool SendDefCommand(string command)
        {
            string answer = SendCommand2Viz(command);
            if (answer != null)
            {
                int i = answer.IndexOf("ERROR", StringComparison.Ordinal);
                return (i < 0);
            }

            return false;
        }
        public void SendCommandNa(string command)
        {
            if(_usebuffer)
            {
                _cmdbuffer = _cmdbuffer + String.Format("{0} {1}\0", -1, command);
            }
            else
            {
                lock (this)
                {
                    if (_socket.Active)
                    {
                        _socket.ClearReceiveBuffer();
                        _socket.SendString(String.Format("{0} {1}\0", -1, command));
                    }
                }
            }
            
        }

        public void SendCommandNa(string command, params object[] args)
        {
            SendCommandNa(string.Format(command,args));
        }



        public void Commit()
        {
            if(_cmdbuffer!="")
            {
                lock (this)
                {
                    if (_socket.Active)
                    {
                        _socket.ClearReceiveBuffer();
                        _socket.SendString(_cmdbuffer);
                    }
                }
                _cmdbuffer = "";
            }
        }

        protected string CheckIdorName(string container)
        {
            if (container.StartsWith("#"))
                return container;
            else
                return "$" + container;
        }

        public void TakeScreenshot(string path,string filename)
        {
            SendCommand2Viz("IMAGE SNAPSHOT \"/Default/vizout\" RGB 1920 1080", true);
            SendCommand2Viz(string.Format("IMAGE EXPORT \"/Default/vizout\" \"{0}\" png", Path.Combine(path, filename)));
        }
        #endregion

        #region DefaultCommands
        
        public void DirectorShow(string directorname, double time,VIZLayer layer=VIZLayer.MAIN_LAYER)
        {
            SendCommandNa(String.Format(CultureInfo.InvariantCulture, "RENDERER*{2}*STAGE*DIRECTOR*${0} SHOW {1}", directorname, time,layer));
        }
        public void DirectorShow(string directorname, string keyframe, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa(string.Format(CultureInfo.InvariantCulture, "RENDERER*{2}*STAGE*DIRECTOR*${0} SHOW ${1}", directorname, keyframe,layer));
        }
        public void DirectorShow0(string directorname, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            DirectorShow(directorname, 0.0,layer);
        }
        [Obsolete("DirectorShow0 without Directorname is deprecated, please use StageShow0 instead.")]
        public void DirectorShow0(VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa(string.Format("RENDERER*{0}*STAGE SHOW 0.0",layer));
        }
        public void StageShow0(VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa(String.Format("RENDERER*{0}*STAGE SHOW 0.0", layer));
        }
        /*public void DirectorStart(string directorname)
        {
            SendCommandNa(String.Format("RENDERER*STAGE*DIRECTOR*${0} START", directorname));
        }*/
        public void DirectorStart(string directorname,VIZLayer layer=VIZLayer.MAIN_LAYER)
        {
            SendCommandNa(String.Format("RENDERER*{1}*STAGE*DIRECTOR*${0} START", directorname,layer));
        }
        /*public void DirectorContinue(string directorname)
        {
            SendCommandNa(String.Format("RENDERER*STAGE*DIRECTOR*${0} CONTINUE", directorname));
        }*/
        public void DirectorContinue(string directorname, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa(String.Format("RENDERER*{1}*STAGE*DIRECTOR*${0} CONTINUE", directorname,layer));
        }
        public void DirectorContinueReverse(string directorname, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa(String.Format("RENDERER*{1}*STAGE*DIRECTOR*${0} CONTINUE REVERSE", directorname,layer));
        }
        public void DirectorDoEffect(string directorname, VIZAnimCommand command, string para="", VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa(String.Format("RENDERER*{3}*STAGE*DIRECTOR*${0} {1} {2}", directorname,command,para,layer));
        }

        public double[] ContainerGetRotation(string container, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            double[] r = new double[3];
            string[] split = new string[1];
            split[0] = " ";
            string answer = SendCommand2Viz(String.Format(CultureInfo.InvariantCulture, "RENDERER*{1}*TREE*{0}*TRANSFORMATION*ROTATION GET", CheckIdorName(container), layer));
            try
            {
                //answer = answer.Replace(".", ",");
                string[] temp = answer.Split(split, StringSplitOptions.RemoveEmptyEntries);

                r[0] = Double.Parse(temp[0], CultureInfo.InvariantCulture);
                r[1] = Double.Parse(temp[1], CultureInfo.InvariantCulture);
                r[2] = Double.Parse(temp[2], CultureInfo.InvariantCulture);
            }
            catch (Exception)
            {
                r[0] = r[1] = r[2] = 0;
            }
            return r;
        }
        public void ContainerSetRotation(string container, double x, double y, double z, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa(String.Format(CultureInfo.InvariantCulture,"RENDERER*{4}*TREE*{0}*TRANSFORMATION*ROTATION SET {1} {2} {3}", CheckIdorName(container), x ,y ,z,layer));
        }

        public double[] ContainerGetScaling(string container, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            double[] r = new double[3];
            string[] split = new string[1];
            split[0] = " ";
            string answer = SendCommand2Viz(String.Format(CultureInfo.InvariantCulture, "RENDERER*{1}*TREE*{0}*TRANSFORMATION*SCALING GET", CheckIdorName(container), layer));
            try
            {
                //answer = answer.Replace(".", ",");
                string[] temp = answer.Split(split, StringSplitOptions.RemoveEmptyEntries);

                r[0] = Double.Parse(temp[0], CultureInfo.InvariantCulture);
                r[1] = Double.Parse(temp[1], CultureInfo.InvariantCulture);
                r[2] = Double.Parse(temp[2], CultureInfo.InvariantCulture);
            }
            catch (Exception)
            {
                r[0] = r[1] = r[2] = 0;
            }
            return r;
        }
        public void ContainerSetScaling(string container, double x, double y, double z, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa(String.Format(CultureInfo.InvariantCulture, "RENDERER*{4}*TREE*{0}*TRANSFORMATION*SCALING SET {1} {2} {3}", CheckIdorName(container), x, y, z, layer));
        }

        public double[] ContainerGetPosition(string container, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {

            double[] r = new double[3];
            string[] split = new string[1];
            split[0] = " ";
            string answer = SendCommand2Viz(String.Format(CultureInfo.InvariantCulture, "RENDERER*{1}*TREE*{0}*TRANSFORMATION*POSITION GET", CheckIdorName(container), layer));
            try
            {
                //answer = answer.Replace(".", ",");
                string[] temp = answer.Split(split, StringSplitOptions.RemoveEmptyEntries);

                r[0] = Double.Parse(temp[0], CultureInfo.InvariantCulture);
                r[1] = Double.Parse(temp[1], CultureInfo.InvariantCulture);
                r[2] = Double.Parse(temp[2], CultureInfo.InvariantCulture);
            }
            catch (Exception)
            {
                r[0] = r[1] = r[2] = 0;
            }
            return r;
        }
        public void ContainerSetPosition(string container, double x, double y, double z, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa(String.Format(CultureInfo.InvariantCulture, "RENDERER*{4}*TREE*{0}*TRANSFORMATION*POSITION SET {1} {2} {3}", CheckIdorName(container), x, y, z,layer));
        }



        public bool LoadScene(VIZLayer layer, string scenepath)
        {
            if (scenepath == "")
            {
                SendDefCommand(String.Format("RENDERER*{0} SET_OBJECT", layer));
                return true;
            }
            bool result = SendDefCommand(String.Format(CmdTemplateLoadScene, layer, scenepath));
            
            string currScene = SendCommand2Viz("RENDERER*" + layer + " GET_OBJECT", true);

            if (currScene != null && currScene.IndexOf("SCENE*", StringComparison.Ordinal) == 0 && currScene.Length >= 6)
            {
                currScene = currScene.Substring(6);
            }

            if (!result)
            {
                return scenepath == currScene;
            }

            return true;
        }

        public void CameraSet(double z, double x, int h, double pan, double tilt, int zoom, int camera=1, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa(String.Format(CultureInfo.InvariantCulture, CmdTemplateCAmeraSetPos, x, h, z,camera,layer));
            SendCommandNa(String.Format(CultureInfo.InvariantCulture, CmdTemplateCameraSetProp, VIZCameraSettingTyp.PAN, pan, camera, layer));
            SendCommandNa(String.Format(CultureInfo.InvariantCulture, CmdTemplateCameraSetProp, VIZCameraSettingTyp.TILT, tilt, camera, layer));
            SendCommandNa(String.Format(CultureInfo.InvariantCulture, CmdTemplateCameraSetProp, VIZCameraSettingTyp.ZOOM, zoom, camera, layer));
        }

        public void SetOnAir(bool onair)
        {
            SendCommandNa(onair ? "MAIN SWITCH_EXTERNAL" : "MAIN SWITCH_EDIT");
        }

        public void SetSync(VIZSync sync)
        {
            SendCommandNa("MAIN*CONFIGURATION*VIDEO_OUTPUT*GENLOCK SET " + sync);
        }

        public string[] GetImages(string path)
        {
            path = path.Replace("\\", "/");
            string a = SendCommand2Viz("IMAGE  GET " + path);
            a=a.Replace("IMAGE*" + path+"/","");
            return a.Split(new[] {" "}, StringSplitOptions.RemoveEmptyEntries);
        }


        public void SetActive(string container, bool active, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa(String.Format("RENDERER*{2}*TREE*{0}*ACTIVE SET {1}",CheckIdorName(container), (active?1:0),layer));
        }

        public bool GetActive(string container, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            return SendCommand2Viz(String.Format("RENDERER*{1}*TREE*{0}*ACTIVE GET", CheckIdorName(container),
                layer)) == "1";
        }

        public void SetFunction(string container, string plugin, string function, string value, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa(String.Format("RENDERER*{4}*TREE*{0}*FUNCTION*{1}*{2} SET {3}", CheckIdorName(container), plugin,function,value,layer));
        }

        public void SetOmo(string container, int value)
        {
            SetFunction(container,"Omo","vis_con",value.ToString(CultureInfo.InvariantCulture));
        }
 
        /*public void SetVizData(string id, string value)
        {
            SetVizData(id,value,VIZLayer.MAIN_LAYER);    
        }*/

        public void SetVizData(string id, string value, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa("RENDERER*" + layer + "*TREE*$object*FUNCTION*ControlObject*in SET ON " + id + " SET " + value);
        }

        public void ClockSetTime(int id, int time)
        {
            SendCommandNa("CLOCK" + id + "*TIME SET " + time);
        }

        public void SetRenderUpdate(bool onoff=true)
        {
            SendCommandNa("RENDERER*UPDATE SET "+(onoff?1:0));
        }

        public void CallScriptFunction(string container, string function, string parameter="", VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa(String.Format(CultureInfo.InvariantCulture, "RENDERER*{3}*TREE*{0}*SCRIPT INVOKE {1} {2}", CheckIdorName(container), function, parameter,layer));
        }

        public void SetScriptParameterDouble(string container, string para, double value, VIZLayer layer = VIZLayer.MAIN_LAYER)
        {
            SendCommandNa(String.Format(CultureInfo.InvariantCulture,"RENDERER*{3}*TREE*{0}*SCRIPT*INSTANCE*{1} SET {2}", container, para, value,layer));
        }
        #endregion
    }
}
