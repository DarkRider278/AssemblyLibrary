// --------------------------------------------------------------------------------------------------------------------
// <copyright file="OxtelClientCommands.cs" company="">
//   
// </copyright>
// <summary>
//   Oxtel protocol class commnds.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

using System;

namespace ProtocolOxtel
{
    /// <summary>
    /// Oxtel protocol class.
    /// </summary>
    public partial class OxtelClient
    {
        /// <summary>
        /// AB mixer change.
        /// </summary>
        /// <param name="change">
        /// Change command.
        /// </param>
        /// <param name="duration">
        /// Duration.
        /// </param>
        public void ABMixerChange(MixerChange change, int duration)
        {
            if (duration < 0)
                duration = 0;
            if (duration > 999)
                duration = 999;
            int c = (int)change;
            string t = string.Format("U{0}", c);
            if (c == 2 || c == 3 || c == 5)
            {
                t = string.Format("{0}{1:X03}", t, duration);
            }

            SendMessage(t);
        }

        /// <summary>
        /// AB mixer set transition.
        /// </summary>
        /// <param name="type">
        /// Transition type.
        /// </param>
        public void ABMixerSetTransition(MixerTransitionType type)
        {
            int c = (int)type;
            string t = string.Format("U6{0:X02}", c);
            SendMessage(t);
        }

        /// <summary>
        /// Restart animation.
        /// </summary>
        /// <param name="layer">
        /// Layer.
        /// </param>
        public void AnimationReStart(int layer)
        {
            string t = string.Format("S4{0:X01}", layer);
            SendMessage(t);
        }

        /// <summary>
        /// Animation select frame.
        /// </summary>
        /// <param name="layer">
        /// Layer.
        /// </param>
        /// <param name="frame">
        /// Frame.
        /// </param>
        public void AnimationSelectFrame(int layer, int frame)
        {
            string t = string.Format("S2{0:X01}{1:X04}", layer, frame);
            SendMessage(t);
        }

        /// <summary>
        /// Start animation.
        /// </summary>
        /// <param name="layer">
        /// Layer.
        /// </param>
        public void AnimationStart(int layer)
        {
            string t = string.Format("S0{0:X01}", layer);
            SendMessage(t);
        }

        /// <summary>
        /// Stop animation.
        /// </summary>
        /// <param name="layer">
        /// Layer.
        /// </param>
        /// <param name="flag">
        /// Stop flag.
        /// </param>
        public void AnimationStop(int layer, StopFlag flag = StopFlag.CompleteCycle)
        {
            int f = (int)flag;
            string t = string.Format("S1{0:X01}{1:X01}", layer, f);
            SendMessage(t);
        }

        /// <summary>
        /// Enable video tally.
        /// </summary>
        /// <param name="onoff">
        /// Onoff.
        /// </param>
        public void EnableVideoTally(bool onoff = true)
        {
            string t = string.Format("Y6{0}", onoff ? 1 : 0);
            SendMessage(t);
        }

        /// <summary>
        /// Enquire file info.
        /// </summary>
        /// <param name="file">
        /// File.
        /// </param>
        /// <returns>
        /// Is available.
        /// </returns>
        public bool EnquireFileInfo(string file)
        {
            string c = string.Format("R3{0}", file);
            string r = SendMessageEx(c);
            return r[2] == '1';
        }

        /// <summary>
        /// Enquire layer status.
        /// </summary>
        /// <param name="layer">
        /// Layer.
        /// </param>
        /// <returns>
        /// Layer status.
        /// </returns>
        public int EnquireLayerStatus(int layer)
        {
            string c = string.Format("N{0:X01}", layer);
            string r = SendMessageEx(c);
            r = r.Substring(1, 3);
            try
            {
                return int.Parse(r);
            }
            catch (Exception)
            {
                return -1;
            }
        }

        /// <summary>
        /// Enquire loaded image.
        /// </summary>
        /// <param name="layer">
        /// Layer.
        /// </param>
        /// <returns>
        /// Loaded item or Empty.
        /// </returns>
        public string EnquireLoadImage(int layer)
        {
            string c = string.Format("R0{0:X01}", layer);
            string r = SendMessageEx(c);
            r = r.Remove(0, 3);
            return r.Equals(">Empty<", StringComparison.InvariantCultureIgnoreCase) ? string.Empty : r;
        }

        /// <summary>
        /// Enquire preloaded image.
        /// </summary>
        /// <param name="layer">
        /// Layer.
        /// </param>
        /// <returns>
        /// Preloaded item or Empty.
        /// </returns>
        public string EnquirePreLoadImage(int layer)
        {
            string c = string.Format("R7{0:X01}", layer);
            string r = SendMessageEx(c);
            r = r.Remove(0, 3);
            return r.Equals(">Empty<", StringComparison.InvariantCultureIgnoreCase) ? string.Empty : r;
        }

        /// <summary>
        /// Load item.
        /// </summary>
        /// <param name="layer">
        /// Layer.
        /// </param>
        /// <param name="file">
        /// Item file.
        /// </param>
        /// <returns>
        /// True if command send.
        /// </returns>
        public bool ImageLoad(int layer, string file)
        {
            string t = string.Format("R0{0:X01}{1}", layer, file);
            return SendMessage(t);
        }

        /// <summary>
        /// Preload item.
        /// </summary>
        /// <param name="layer">
        /// Layer.
        /// </param>
        /// <param name="file">
        /// Item file.
        /// </param>
        /// <returns>
        /// True if command send.
        /// </returns>
        public bool ImagePreLoad(int layer, string file)
        {
            string t = string.Format("R7{0:X01}{1}", layer, file);
            return SendMessage(t);
        }

        /// <summary>
        /// Set position of layer.
        /// </summary>
        /// <param name="layer">
        /// Layer.
        /// </param>
        /// <param name="x">
        /// x.
        /// </param>
        /// <param name="y">
        /// y.
        /// </param>
        public void ImageSetPosition(int layer, int x, int y)
        {
            string c = string.Format("G{0:X01} {1:X04} {2:X04}", layer, x, y);
            SendMessage(c);
        }

        /// <summary>
        /// Unload item.
        /// </summary>
        /// <param name="layer">
        /// Layer.
        /// </param>
        public void ImageUnLoad(int layer)
        {
            string t = string.Format("A{0:X01}", layer);
            SendMessage(t);
        }

        /// <summary>
        /// Cut keyer.
        /// </summary>
        /// <param name="layer">
        /// Layer.
        /// </param>
        /// <param name="flag">
        /// Keyer flag.
        /// </param>
        public void KeyerCut(int layer, KeyerFlag flag = KeyerFlag.Up)
        {
            int f = (int)flag;
            string t = string.Format("3{0:X01} {1:X01}", layer, f);
            SendMessage(t);
        }

        /// <summary>
        /// Fade keyer.
        /// </summary>
        /// <param name="layer">
        /// Layer.
        /// </param>
        /// <param name="flag">
        /// Keyer flag.
        /// </param>
        /// <param name="duration">
        /// Duration.
        /// </param>
        public void KeyerFade(int layer, KeyerFlag flag = KeyerFlag.Up, int duration = -1)
        {
            int f = (int)flag;
            if (duration > 999)
                duration = 999;
            string t = duration > -1
                           ? string.Format("1{0:X01} {1:X01} {2:X03}", layer, f, duration)
                           : string.Format("1{0:X01} {1:X01}", layer, f);
            SendMessage(t);
        }

        /// <summary>
        /// Paused text field animation.
        /// </summary>
        /// <param name="layer">
        /// Layer.
        /// </param>
        /// <param name="textfield">
        /// Textfield.
        /// </param>
        public void TextFieldAnimationPause(int layer, int textfield)
        {
            string t = string.Format("Zg{0:X01}{1:X02}{2:X01}", layer, textfield, 1);
            SendMessage(t);
        }

        /// <summary>
        /// Restart text field animation .
        /// </summary>
        /// <param name="layer">
        /// Layer.
        /// </param>
        /// <param name="textfield">
        /// Textfield.
        /// </param>
        public void TextFieldAnimationRestart(int layer, int textfield)
        {
            string t = string.Format("Zg{0:X01}{1:X02}{2:X01}", layer, textfield, 0);
            SendMessage(t);
        }

        /// <summary>
        /// Stop text field animation.
        /// </summary>
        /// <param name="layer">
        /// Layer.
        /// </param>
        /// <param name="textfield">
        /// Textfield.
        /// </param>
        /// <param name="flag">
        /// Stop flag.
        /// </param>
        public void TextFieldAnimationStop(int layer, int textfield, StopFlag flag = StopFlag.CompleteCycle)
        {
            int f = (int)flag;
            string t = string.Format("Zf{0:X01}{1:X02}{2:X01}", layer, textfield, f);
            SendMessage(t);
        }

        /// <summary>
        /// Change text field image.
        /// </summary>
        /// <param name="layer">
        /// Layer.
        /// </param>
        /// <param name="textfield">
        /// Textfield.
        /// </param>
        /// <param name="file">
        /// Item file.
        /// </param>
        public void TextFieldImageChange(int layer, int textfield, string file)
        {
            string t = string.Format("Z4{0:X01}{1:X02}{2}", layer, textfield, file);
            SendMessage(t);
        }

        /// <summary>
        /// Render text field.
        /// </summary>
        /// <param name="layer">
        /// Layer.
        /// </param>
        /// <param name="textfield">
        /// Textfield.
        /// </param>
        public void TextFieldRenderBox(int layer, int textfield = 255)
        {
            string t = string.Format("Z3{0:X01}{1:X02}", layer, textfield);
            SendMessage(t);
        }

        /// <summary>
        /// Update text field.
        /// </summary>
        /// <param name="layer">
        /// Layer.
        /// </param>
        /// <param name="textfield">
        /// Textfield.
        /// </param>
        /// <param name="text">
        /// Text.
        /// </param>
        /// <param name="flag">
        /// Text update flag.
        /// </param>
        /// <returns>
        /// True if command send.
        /// </returns>
        public bool TextFieldUpdate(int layer, int textfield, string text, TextUpdateFlag flag = TextUpdateFlag.Render)
        {
            int f = (int)flag;
            string t = string.Format("Z0{0:X01}{1:X02}{2:X01}{3}", layer, textfield, f, text);
            t = ReplaceSpecial(t);
            return SendMessage(t);
        }

        /// <summary>
        /// Update text field if preloaded.
        /// </summary>
        /// <param name="layer">
        /// Layer.
        /// </param>
        /// <param name="textfield">
        /// Textfield.
        /// </param>
        /// <param name="text">
        /// Text.
        /// </param>
        /// <param name="flag">
        /// Text update flag.
        /// </param>
        /// <returns>
        /// True if command send.
        /// </returns>
        public bool TextFieldUpdatePreload(
            int layer,
            int textfield,
            string text,
            TextUpdateFlag flag = TextUpdateFlag.Render)
        {
            int f = (int)flag;
            string t = string.Format("hZ0{0:X01}{1:X02}{2:X01}{3}", layer, textfield, f, text);
            t = ReplaceSpecial(t);
            return SendMessage(t);
        }
    }
}