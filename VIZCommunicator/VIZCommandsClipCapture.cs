using System;
using System.Collections.Generic;
using System.Linq;


namespace VIZCommunicator
{
    public class VizCommandsClipCapture:VizCommandsBase
    {
        
        #region Command Templates

        private const string CmdTemplateBasicCmd = "RENDERER*VIDEO*CLIPOUT*{0}*{1}";
        private const string CmdTemplateCreateFile = "CREATE {0} {1}";
        private const string CmdTemplateGetResolution = "RESOLUTION VIDEO_GET";
        private const string CmdTemplateSetResolution = "RESOLUTION VIDEO_SET {0} {1}";
        private const string CmdTemplateGetContainer = "CONTAINER {0}";
        private const string CmdTemplateSetContainer = "CONTAINER {0} {1}";
        private const string CmdTemplateGetCodec = "CODEC {0}";
        private const string CmdTemplateSetCodec = "CODEC {0} {1}";
        private const string CmdTemplateGetOption = "OPTION {0} {1}";
        private const string CmdTemplateSetOption = "OPTION {0} {1} {2}";


        #endregion
        public VizCommandsClipCapture() :base()
        {
            
        }
        ~VizCommandsClipCapture()
        {
            Dispose();
        }

        #region Public Function


        public bool SetCreate(int channel,VIZVCGetSet filetyp,bool onoff)
        {
            string ret = SendCommand2Viz(string.Format(CmdTemplateBasicCmd, channel, string.Format(CmdTemplateCreateFile, filetyp, onoff ? 1 : 0)));
            return !ret.Contains("ERROR");
        }

        public bool SetResolution(int channel, int w,int h)
        {
            string ret = SendCommand2Viz(string.Format(CmdTemplateBasicCmd, channel, string.Format(CmdTemplateSetResolution, w, h)));
            return !ret.Contains("ERROR");
        }
        public int[] GetResolution(int channel)
        {
            int[] ret = new int[2];
            string vret = SendCommand2Viz(string.Format(CmdTemplateBasicCmd, channel, CmdTemplateGetResolution));
            if (vret.Contains("ERROR"))
                return null;
            string[] s = vret.Split(new[] {" "}, StringSplitOptions.RemoveEmptyEntries);
            ret[0] = ret[1] = 0;
            try
            {
                ret[0] = Int32.Parse(s[0]);
                ret[1] = Int32.Parse(s[1]);
            }
            catch (Exception)
            {            }
            return ret;
        }

        public List<string> GetVideoContainer(int channel)
        {
            string vret = SendCommand2Viz(string.Format(CmdTemplateBasicCmd, channel,
                                                  string.Format(CmdTemplateGetContainer, VIZVCGetSet.VIDEO_ENUMERATE)));
            if(vret.Contains("ERROR"))
                return new List<string>();
            string[] s = vret.Split(new[] { "\n" }, StringSplitOptions.RemoveEmptyEntries);
            return s.ToList();
        }
        
        #endregion

        
    }
}
