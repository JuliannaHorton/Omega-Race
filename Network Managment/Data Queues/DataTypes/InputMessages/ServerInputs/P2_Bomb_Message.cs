using OmegaRace.Network_Managment;
using OmegaRace.Network_Managment.Data_Queues.DataTypes;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Data_Queues.DataTypes
{
    internal class P2_Bomb_Message : EventMessage
    {
        public P2_Bomb_Message()
        {
            type = EventType.Local;
            method = Lidgren.Network.NetDeliveryMethod.ReliableUnordered;
            deliveryChannel = 0;
            // Ehhhh, this won't even be sent to server, but if it was reliableUnordered should be good
        }
        override public void Execute()
        {
            // Locate player manager
            PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

            plMgr.P2Data.LayMine();
        }

        override public void ReturnMessage()
        {
            EventMessage_Factory.ReturnReturnP2BombMessage(this);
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
