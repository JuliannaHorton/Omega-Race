
using OmegaRace.Network_Managment.Data_Queues.DataTypes;
using System;
using System.IO;

namespace OmegaRace.Data_Queues
{
    internal class InputMove_Message : EventMessage
    {
        private int horzInput;
        private int vertInput;

        public InputMove_Message()
        {
            this.horzInput = 0;
            this.vertInput = 0;

            type = EventType.Network;
            method = Lidgren.Network.NetDeliveryMethod.UnreliableSequenced;
            deliveryChannel = 1;
        }

        public InputMove_Message(int horzInput, int vertInput)
        {
            this.horzInput = horzInput;
            this.vertInput = vertInput;

            type = EventType.Network;
            method = Lidgren.Network.NetDeliveryMethod.UnreliableSequenced;
            deliveryChannel = 1;
        }
        override public void Execute()
        {
            // Locate player manager
            PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

            plMgr.P1Data.ship.Move(vertInput);
            plMgr.P1Data.ship.Rotate(horzInput);
        }

        override public void ReturnMessage()
        {
            EventMessage_Factory.ReturnMoveInputMessage(this);
        }

        override public void printMe()
        {
            Console.Write("Player Two Inputs");
        }



        override public void Serialize(ref BinaryWriter writer)
        {
            DataMessage newHead = new DataMessage();
            newHead.setMessageType(DataMessage.MsgType.P1_Move);
            newHead.serialize(ref writer);

            writer.Write(horzInput);
            writer.Write(vertInput);

        }

        override public void Deserialize(ref BinaryReader reader)
        {
            this.horzInput = reader.ReadInt32();
            this.vertInput = reader.ReadInt32();
        }


        public void SetInputs(int horzInput, int vertInput)
        {
            this.horzInput = horzInput;
            this.vertInput = vertInput;
        }
    }
}
