
using OmegaRace.Network_Managment.Data_Queues.DataTypes;
using System;
using System.IO;

namespace OmegaRace.Data_Queues.DataTypes
{
    internal class P2_Bomb_Message : EventMessage
    {
        public P2_Bomb_Message()
        {
            type = EventType.Local;
            method = Lidgren.Network.NetDeliveryMethod.ReliableUnordered; //Needs to happen, but it doesn't matter when
            deliveryChannel = 0;
        }
        override public void Execute()
        {
            // Locate player manager
            PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

            plMgr.P2Data.LayMine();
        }

        override public void ReturnMessage()
        {
            EventMessage_Factory.ReturnP2BombMessage(this);
        }

        override public void printMe()
        {
            Console.Write("Player Two Inputs");
        }

        override public void Serialize(ref BinaryWriter writer)
        {
            DataMessage newHead = new DataMessage();
            newHead.setMessageType(DataMessage.MsgType.P2_Bomb);
            newHead.serialize(ref writer);
        }

        override public void Deserialize(ref BinaryReader reader)
        {

        }
    }
}
