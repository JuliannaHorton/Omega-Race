using Box2DX.Common;
using Box2DX.Dynamics;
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
    internal class P2_DRMessage : EventMessage
    {
        private Vec2 Pos;
        private float Ang;
        private Vec2 Vel;
        private float Time;

        PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

        public P2_DRMessage()
        {
            this.Pos = plMgr.P2Data.ship.GetPixelPosition();
            this.Ang = plMgr.P2Data.ship.GetAngle_Deg();
            this.Vel = plMgr.P2Data.ship.GetPixelVelocity();
            this.Time = TimeManager.GetCurrentTime();

            type = EventType.Network;
            method = Lidgren.Network.NetDeliveryMethod.UnreliableSequenced;
            deliveryChannel = 3; //I don't think I should need to put this on the same channel as collision
        }
        override public void Execute()
        {
            plMgr.P2Data.ship.SetPosAndAngle(Pos.X, Pos.Y, Ang);
            plMgr.P2Data.ship.SetPixelVelocity(Vel);

            plMgr.P2Data.ship.DRCtrl.Set(Pos, Vel, Ang, Time);
        }
        override public void ReturnMessage()
        {
            DRMessage_Factory.ReturnP2Message(this);
        }

        override public void printMe()
        {
            Console.Write("Message: Dead Reckoning Updated info");
        }


        override public void Serialize(ref BinaryWriter writer)
        {

            DataMessage newHead = new DataMessage();
            newHead.setMessageType(DataMessage.MsgType.P2_DR);
            newHead.serialize(ref writer);

            //Write for Player1
            writer.Write(Time);
            writer.Write(Pos.X);
            writer.Write(Pos.Y);
            writer.Write(Ang);
            writer.Write(Vel.X);
            writer.Write(Vel.Y);
        }

        override public void Deserialize(ref BinaryReader reader)
        {
            //Read for Player 1
            this.Time = reader.ReadSingle();
            this.Pos.X = reader.ReadSingle();
            this.Pos.Y = reader.ReadSingle();
            this.Ang = reader.ReadSingle();
            this.Vel.X = reader.ReadSingle();
            this.Vel.Y = reader.ReadSingle();
        }

        public void Initialize()
        {
            this.Pos = plMgr.P2Data.ship.GetPixelPosition();
            this.Ang = plMgr.P2Data.ship.GetAngle_Deg();
            this.Vel = plMgr.P2Data.ship.GetPixelVelocity();
            this.Time = TimeManager.GetCurrentTime();
        }
    }
}
