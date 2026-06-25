
using System;
using System.IO;

namespace OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages
{
    internal class CollisionState_Message : EventMessage
    {

        PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

        GameObject GO_1;
        GameObject GO_2;

        public CollisionState_Message()
        {
            GO_1 = null;
            GO_2 = null;

            type = EventType.Local;
            method = Lidgren.Network.NetDeliveryMethod.ReliableOrdered; //Must happen in order with everything else
            deliveryChannel = 5;
        }

        public CollisionState_Message(GameObject gm1, GameObject gm2)
        {
            GO_1 = gm1;
            GO_2 = gm2;

            type = EventType.Local;
            method = Lidgren.Network.NetDeliveryMethod.ReliableOrdered; //Must happen in order with everything else
            deliveryChannel = 5;
        }
        override public void Execute()
        {
            if (GO_1 != null && GO_2 != null) //Since messages can arrive out of order we need to check for null
            {
                GO_1.Accept(GO_2);
            }
        }

        override public void ReturnMessage()
        {
            EventMessage_Factory.ReturnCollisionMessage(this);
        }

        override public void printMe()
        {
            Console.Write("Player Two Inputs");
        }


        override public void Serialize(ref BinaryWriter writer)
        {

            DataMessage newHead = new DataMessage();
            newHead.setMessageType(DataMessage.MsgType.CollisionState);
            newHead.serialize(ref writer);

            if (GO_1 != null)
            {
                writer.Write(GO_1.getID());
            }
            if (GO_2 != null)
            {
                writer.Write(GO_2.getID());
            }
        }

        override public void Deserialize(ref BinaryReader reader)
        {
            int id1 = reader.ReadInt32();
            int id2 = reader.ReadInt32();

            this.GO_1 = GameManager.Find(id1);
            this.GO_2 = GameManager.Find(id2);
        }
    }
}
