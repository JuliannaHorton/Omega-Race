using Box2DX.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OmegaRace.Network_Managment.Data_Queues.DataTypes.EventMessage;

namespace OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages
{
    internal class P2Mi_Message : EventMessage
    {
        private int ID;
        private Vec2 Pos;
        private float Ang;
        private Vec2 Vel;

        PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

        public P2Mi_Message()
        {
            type = EventType.Network;
            method = Lidgren.Network.NetDeliveryMethod.UnreliableSequenced; //Hmmm, this might be wrong. I have been having synching issues
            deliveryChannel = 4; //I don't think I should need to put this on the same channel as collision
        }
        public P2Mi_Message(Missile m)
        {
            ID = m.getID();
            Pos = m.GetPixelPosition();
            Ang = m.GetAngle_Deg();
            Vel = m.GetPixelVelocity();

            type = EventType.Network;
            method = Lidgren.Network.NetDeliveryMethod.UnreliableSequenced; //Hmmm, this might be wrong. I have been having synching issues
            deliveryChannel = 4; //I don't think I should need to put this on the same channel as collision

        }
        override public void Execute()
        {
            Missile m = plMgr.P2Data.GetMissileByID(ID);

            if (m != null)
            {
                m.SetPosAndAngle(Pos.X, Pos.Y, Ang);
                m.SetPixelVelocity(Vel);
            }
        }

        override public void ReturnMessage()
        {
            //EventMessage_Factory.ReturnMissileMoveMessage(this); //Turning off for right now, so I can move onto other stuff
        }

        override public void printMe()
        {
            Console.Write("Message: Missile Positions");
        }


        override public void Serialize(ref BinaryWriter writer)
        {

            DataMessage newHead = new DataMessage();
            newHead.setMessageType(DataMessage.MsgType.P2Mi_DR);
            newHead.serialize(ref writer);

            writer.Write(ID);
            writer.Write(Pos.X);
            writer.Write(Pos.Y);
            writer.Write(Ang);
            writer.Write(Vel.X);
            writer.Write(Vel.Y);

        }

        override public void Deserialize(ref BinaryReader reader)
        {
            ID = reader.ReadInt32();
            Pos.X = reader.ReadSingle();
            Pos.Y = reader.ReadSingle();
            Ang = reader.ReadSingle();
            Vel.X = reader.ReadSingle();
            Vel.Y = reader.ReadSingle();
        }

        public void Initialize(Missile m)
        {
            ID = m.getID();
            Pos = m.GetPixelPosition();
            Ang = m.GetAngle_Deg();
            Vel = m.GetPixelVelocity();

            type = EventType.Network;
            method = Lidgren.Network.NetDeliveryMethod.UnreliableSequenced; //Hmmm, this might be wrong. I have been having synching issues
            deliveryChannel = 4; //I don't think I should need to put this on the same channel as collision
        }
    }
}
