using System;
using System.IO;

namespace OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages
{
    internal class P1_Bomb_Message : EventMessage
    {
        public P1_Bomb_Message()
        {
            type = EventType.Local;
            method = Lidgren.Network.NetDeliveryMethod.ReliableUnordered; //Needs to happen, but it doesn't matter when
            deliveryChannel = 0;
        }
        override public void Execute()
        {
            // Locate player manager
            PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

            plMgr.P1Data.LayMine();
        }

        override public void ReturnMessage()
        {
            EventMessage_Factory.ReturnP1BombMessage(this);
        }

        override public void printMe()
        {
            Console.Write("Player Two Inputs");
        }

        override public void Serialize(ref BinaryWriter writer)
        {
            DataMessage newHead = new DataMessage();
            newHead.setMessageType(DataMessage.MsgType.P1_Bomb);
            newHead.serialize(ref writer);
        }

        override public void Deserialize(ref BinaryReader reader)
        {

        }
    }
}
