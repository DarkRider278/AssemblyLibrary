using System;
using System.Threading;
using BaseCommunication;
using BaseCommunication.Drivers;
using BaseCommunication.Drivers.Sony;
using BaseCommunication.Serial;
using BaseCommunication.Summators;

namespace ControlEVS
{
    public class ControlEvs : IDisposable
    {
      
        private readonly string _port = "COM1";
        private readonly SerialChannel _channel;

        private Sony9PinDriver _driver;
        private Communicator _communicator;

        private object _lockobj = new object();
        public ControlEvs(string port)
        {
            _port = port;
            _channel = new SerialChannel();
            _channel.Port = _port;
            _channel.BaudRate = 38400;
            _channel.DataBits = 8;
            _channel.StopBits = StopBits.One;
            _channel.Parity = Parity.Odd;


            SerialBvwSetup.Setup(_channel);
            _communicator = new Communicator(_channel, AditiveCheckSummator.GetInstance());
            _driver = new Sony9PinDriver(_communicator);

        }

        public bool Active
        {
            set
            {
                if (value)
                {
                    _channel.Port = _port;
                    _driver.Active = value;
                }
                else
                {
                    _driver.Active = value;
                }
            }

            get
            {
                return _driver.Active;
            }

        }

        public void Dispose()
        {
            _driver.Active = false;
            if (_channel != null) _channel.Dispose();
        }

        public void SetSpeed(double speed)
        {
            _driver.Shuttle(speed);
        }

        public void Play()
        {
            _driver.Play();
        }

        public void Stop()
        {
            _driver.Stop();
        }

        public void Jog(int jog)
        {
            
            _driver.Shuttle(jog);
            Thread.Sleep(80); // Bewusstes Timing (Shuttle - warten - Stop). Alternative: async-Variante
            // public async Task JogAsync(int jog)
            // {
            //     _driver.Shuttle(jog);
            //     await Task.Delay(80);
            //     _driver.Stop();
            // }
            _driver.Stop();
        }

        public void Next()
        {
            Jog(1);
        }

        public void Prev()
        {
            Jog(-1);
        }

        public void SetClip(int page, int bank, int clip, string camera = "A", string network = "/00")
        {
            _driver.EvsSetClip(page,bank,clip,camera,network);
        }



    }
}
