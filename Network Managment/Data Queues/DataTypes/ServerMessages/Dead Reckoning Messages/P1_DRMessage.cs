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
    internal class P1_DRMessage : EventMessage
    {
        private Vec2 Pos;
        private float Ang;
        private Vec2 Velocity;
        private float Time;

        PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

        public P1_DRMessage()
        {
            this.Pos = plMgr.P1Data.ship.GetPixelPosition();
            this.Ang = plMgr.P1Data.ship.GetAngle_Deg();
            this.Velocity = plMgr.P1Data.ship.GetPixelVelocity();
            this.Time = TimeManager.GetCurrentTime();

            type = EventType.Network;
            method = Lidgren.Network.NetDeliveryMethod.UnreliableSequenced;
            deliveryChannel = 3; 
        }
        override public void Execute()
        {
            plMgr.P1Data.ship.SetPosAndAngle(Pos.X, Pos.Y, Ang);
            plMgr.P1Data.ship.SetPixelVelocity(Velocity);

            plMgr.P1Data.ship.DRCtrl.Set(Pos, Velocity, Ang, Time);
        }
        override public void ReturnMessage()
        {
            DRMessage_Factory.ReturnP1Message(this);
        }

        override public void printMe()
        {
            Console.Write("Message: Dead Reckoning Updated info");
        }


        override public void Serialize(ref BinaryWriter writer)
        {
            DataMessage newHead = new DataMessage();
            newHead.setMessageType(DataMessage.MsgType.P1_DR);
            newHead.serialize(ref writer);

            //Write for Player1
            writer.Write(Time);
            writer.Write(Pos.X);
            writer.Write(Pos.Y);
            writer.Write(Ang);
            writer.Write(Velocity.X);
            writer.Write(Velocity.Y);
        }

        override public void Deserialize(ref BinaryReader reader)
        {
            //Read for Player 1
            this.Time = reader.ReadSingle();
            this.Pos.X = reader.ReadSingle();
            this.Pos.Y = reader.ReadSingle();
            this.Ang = reader.ReadSingle();
            this.Velocity.X = reader.ReadSingle();
            this.Velocity.Y = reader.ReadSingle();
        }

        public void Initialize()
        {
            this.Pos = plMgr.P1Data.ship.GetPixelPosition();
            this.Ang = plMgr.P1Data.ship.GetAngle_Deg();
            this.Velocity = plMgr.P1Data.ship.GetPixelVelocity();
            this.Time = TimeManager.GetCurrentTime();

        }
    }
}
