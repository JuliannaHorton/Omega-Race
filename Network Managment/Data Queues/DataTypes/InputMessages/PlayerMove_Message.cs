using OmegaRace.Network_Managment;
using OmegaRace.Network_Managment.Data_Queues.DataTypes;
using OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Data_Queues
{
    internal class PlayerMove_Message : EventMessage
    {
        private int horzInput;
        private int vertInput;

        public PlayerMove_Message()
        {
            this.horzInput = 0;
            this.vertInput = 0;

            type = EventType.Network;
            method = Lidgren.Network.NetDeliveryMethod.UnreliableSequenced;
            deliveryChannel = 0;
            // Its important for the move input to reliable happen:
            //      - Occurs each frame, so old messages can be dropped 
            //      - Based on our other per-frame messages, this should be sequenced as well
        }

        public PlayerMove_Message(int horzInput, int vertInput)
        {
            this.horzInput = horzInput;
            this.vertInput = vertInput;

            type = EventType.Network;
            method = Lidgren.Network.NetDeliveryMethod.UnreliableSequenced;
        }
        override public void Execute()
        {
            // Locate player manager
            PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

            plMgr.P1Data.ship.Move(vertInput);
            plMgr.P1Data.ship.Rotate(horzInput);
        }

        override public void printMe()
        {
            Console.Write("Player Two Inputs");
        }



        override public void Serialize(ref BinaryWriter writer)
        {
            DataMessage newHead = new DataMessage();
            newHead.setMessageType(DataMessage.MsgType.MoveState);
            newHead.serialize(ref writer);

            writer.Write(horzInput);
            writer.Write(vertInput);

        }

        override public void Deserialize(ref BinaryReader reader)
        {
            this.horzInput = reader.ReadInt32();
            this.vertInput = reader.ReadInt32();
        }

    }
}
