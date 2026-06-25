using Box2DX.Common;
using OmegaRace.Network_Managment.Data_Queues.MessagePool.DR_Messages;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OmegaRace.Network_Managment.Data_Queues.DataTypes.EventMessage;

namespace OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages
{
    internal class P2Mi_DRMessage : EventMessage
    {
        private int ID;
        private Vec2 Pos;
        private float Ang;
        private Vec2 Vel;
        private float Time;

        PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

        public P2Mi_DRMessage()
        {
            type = EventType.Network;
            method = Lidgren.Network.NetDeliveryMethod.UnreliableSequenced; //Hmmm, this might be wrong. I have been having synching issues
            deliveryChannel = 4; //I don't think I should need to put this on the same channel as collision
        }
        public P2Mi_DRMessage(Missile m)
        {
            ID = m.getID();
            Pos = m.GetPixelPosition();
            Ang = m.GetAngle_Deg();
            Vel = m.GetPixelVelocity();
            Time = TimeManager.GetCurrentTime();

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

                m.DRCtrl.Set(Pos, Vel, Ang, Time);
            }
        }

        override public void ReturnMessage()
        {
            DRMessage_Factory.ReturnP2MissileMessage(this);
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

            writer.Write(Time);
            writer.Write(ID);
            writer.Write(Pos.X);
            writer.Write(Pos.Y);
            writer.Write(Ang);
            writer.Write(Vel.X);
            writer.Write(Vel.Y);

        }

        override public void Deserialize(ref BinaryReader reader)
        {
            Time = reader.ReadSingle();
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
            Time = TimeManager.GetCurrentTime();

            type = EventType.Network;
            method = Lidgren.Network.NetDeliveryMethod.UnreliableSequenced; //Hmmm, this might be wrong. I have been having synching issues
            deliveryChannel = 4; //I don't think I should need to put this on the same channel as collision
        }
    }
}
