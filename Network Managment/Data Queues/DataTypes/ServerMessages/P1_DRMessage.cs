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
    internal class P1_DRMessage : EventMessage
    {
        private Vec2 P1_Pos;
        private float P1_Ang;
        private Vec2 P1_Velocity;

        PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

        public P1_DRMessage()
        {
            this.P1_Pos = plMgr.P1Data.ship.GetPixelPosition();
            this.P1_Ang = plMgr.P1Data.ship.GetAngle_Deg();
            this.P1_Velocity = plMgr.P1Data.ship.GetPixelVelocity();

            type = EventType.Network;
            method = Lidgren.Network.NetDeliveryMethod.UnreliableSequenced;
            deliveryChannel = 3; 
        }
        override public void Execute()
        {
            plMgr.P1Data.ship.SetPosAndAngle(P1_Pos.X, P1_Pos.Y, P1_Ang);
            plMgr.P1Data.ship.SetPixelVelocity(P1_Velocity);
        }
        override public void ReturnMessage()
        {
            //EventMessage_Factory.ReturnMoveMessage(this);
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
            writer.Write(P1_Pos.X);
            writer.Write(P1_Pos.Y);
            writer.Write(P1_Ang);
            writer.Write(P1_Velocity.X);
            writer.Write(P1_Velocity.Y);
        }

        override public void Deserialize(ref BinaryReader reader)
        {
            //Read for Player 1
            this.P1_Pos.X = reader.ReadSingle();
            this.P1_Pos.Y = reader.ReadSingle();
            this.P1_Ang = reader.ReadSingle();
            this.P1_Velocity.X = reader.ReadSingle();
            this.P1_Velocity.Y = reader.ReadSingle();
        }

        public void Initialize()
        {
            this.P1_Pos = plMgr.P1Data.ship.GetPixelPosition();
            this.P1_Ang = plMgr.P1Data.ship.GetAngle_Deg();
            this.P1_Velocity = plMgr.P1Data.ship.GetPixelVelocity();
        }
    }
}
