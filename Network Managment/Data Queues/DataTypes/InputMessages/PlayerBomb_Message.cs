using OmegaRace.Network_Managment;
using OmegaRace.Network_Managment.Data_Queues.DataTypes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Data_Queues.DataTypes
{
    internal class PlayerBomb_Message : EventMessage
    {
        public PlayerBomb_Message()
        {
            type = EventType.Network;
            method = Lidgren.Network.NetDeliveryMethod.ReliableUnordered;
            deliveryChannel = 0;
            // Its important for the bomb to reliable happen, but it def  doesn't need to be sequenced:
            //      - This doesn't happen each frame, only on input (so Reliable is nessissary)
            //      - It has no relationship to other events, so it can be unordered
        }
        override public void Execute()
        {
            // Locate player manager
            PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

            plMgr.P1Data.LayMine();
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
