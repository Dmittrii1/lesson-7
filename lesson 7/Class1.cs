using System;
using System.Collections.Generic;
using System.Text;

namespace lesson_7
{

    public interface IRemoteControle
    {
        void TurnOn();
        void TurnOff();
        void ChangeChannel(int channelNumber);

    }
    public class Televithor : IRemoteControle
    {
        public void TurnOn()
        {
            Console.WriteLine("The televithor is now ON.");
        }
        public void TurnOff()
        {
            Console.WriteLine("The televithor is now OFF.");
        }

        public void ChangeChannel(int channelNumber)
        {
            Console.WriteLine($"Changing to channel {channelNumber}.");
        }
    }

    public class  Radio : IRemoteControle
    {
        public void TurnOn()
        {
            Console.WriteLine("The radio is now ON.");
        }
        public void TurnOff()
        {
            Console.WriteLine("The radio is now OFF.");
        }
        public void ChangeChannel(int channelNumber)
        {
            Console.WriteLine($"Changing to channel {channelNumber}.");
        }
    }
}
