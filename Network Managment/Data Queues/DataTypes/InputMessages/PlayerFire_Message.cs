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
    internal class PlayerFire_Message : EventMessage
    {
        public PlayerFire_Message()
        {
            type = EventType.Network;
            method = Lidgren.Network.NetDeliveryMethod.ReliableSequenced; //Def should be Reliable... but sequenced hmmm
            // Its important for the firing to reliable happen as well as in sequenced order:
            //      - This doesn't happen each frame, only on input and I need this to happen in time with the EventMissileMovement (atleast I think... I might be confused)
            //      - If this doesn't reliable happen each time, I'm like 90% sure the game might crash or the Game State will break
            //      - But this doesn't need to be ReliableOrdered, as that would be overkill

            deliveryChannel = 0;
        }

        override public void Execute()
        {
            // Locate player manager
            PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

            plMgr.P1Data.FireMissile();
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
