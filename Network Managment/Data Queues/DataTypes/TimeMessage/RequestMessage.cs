using System;
using System.IO;

namespace OmegaRace.Network_Managment.Data_Queues.DataTypes.TimeMessage
{
    internal class RequestMessage : EventMessage
    {
        float serverTime;
        float prevTime;
        float curTime;
        public RequestMessage()
        {
            type = EventType.Network;

            method = Lidgren.Network.NetDeliveryMethod.UnreliableSequenced;

            //Needs to be sequenced because we dont want any old times, but we dont need every packet so unreliable is ok
            deliveryChannel = 10;

            this.prevTime = TimeManager.GetCurrentTime();
            this.serverTime = 0; //It grabs its own time, but this can be ignroed on the server side
            this.curTime = 0;
        }

        override public void Execute()
        {
            //Execute shouldn't happen
        }

        override public void ReturnMessage()
        {
            //EventMessage_Factory.ReturnP1FireMessage(this);
        }

        override public void printMe()
        {
            Console.Write("Player Two Inputs");
        }



        override public void Serialize(ref BinaryWriter writer)
        {
            DataMessage newHead = new DataMessage();
            newHead.setMessageType(DataMessage.MsgType.Time);
            newHead.serialize(ref writer);

            writer.Write(serverTime);
            this.curTime = TimeManager.GetCurrentTime(); //grabbing the current time when received
        }

        override public void Deserialize(ref BinaryReader reader)
        {
            this.serverTime = reader.ReadSingle();
        }

        public void Initialize()
        {
            this.prevTime = TimeManager.GetCurrentTime();
            this.serverTime = 0; //It grabs its own time, but this can be ignroed on the server side
            this.curTime = 0;
        }
    }
}
