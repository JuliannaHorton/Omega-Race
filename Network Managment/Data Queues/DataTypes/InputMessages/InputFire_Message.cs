
using OmegaRace.Network_Managment.Data_Queues.DataTypes;
using System;
using System.IO;

namespace OmegaRace.Data_Queues.DataTypes
{
    internal class InputFire_Message : EventMessage
    {
        public InputFire_Message()
        {
            type = EventType.Network;
            //Definatly needs to be reliable, but I think also ordered since it needs to arrive ontime for Position event messages
            method = Lidgren.Network.NetDeliveryMethod.ReliableOrdered;
            deliveryChannel = 2;
        }

        override public void Execute()
        {
            // Locate player manager
            PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

            plMgr.P1Data.FireMissile();
        }

        override public void ReturnMessage()
        {
            EventMessage_Factory.ReturnFireInputMessage(this);
        }

        override public void printMe()
        {
            Console.Write("Player Two Inputs");
        }



        override public void Serialize(ref BinaryWriter writer)
        {
            DataMessage newHead = new DataMessage();
            newHead.setMessageType(DataMessage.MsgType.P1_Fire);
            newHead.serialize(ref writer);
        }

        override public void Deserialize(ref BinaryReader reader)
        {

        }
    }
}
