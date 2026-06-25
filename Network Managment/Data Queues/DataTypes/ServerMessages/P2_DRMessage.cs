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
    internal class P2_DRMessage : EventMessage
    {
        private Vec2 P2_Pos;
        private float P2_Ang;
        private Vec2 P2_Velocity;

        PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

        public P2_DRMessage()
        {
            this.P2_Pos = plMgr.P2Data.ship.GetPixelPosition();
            this.P2_Ang = plMgr.P2Data.ship.GetAngle_Deg();
            this.P2_Velocity = plMgr.P2Data.ship.GetPixelVelocity();

            type = EventType.Network;
            method = Lidgren.Network.NetDeliveryMethod.UnreliableSequenced;
            deliveryChannel = 3; //I don't think I should need to put this on the same channel as collision
        }
        override public void Execute()
        {
            plMgr.P2Data.ship.SetPosAndAngle(P2_Pos.X, P2_Pos.Y, P2_Ang);
            plMgr.P2Data.ship.SetPixelVelocity(P2_Velocity);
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
            newHead.setMessageType(DataMessage.MsgType.P2_Fire);
            newHead.serialize(ref writer);

            //Write for Player1
            writer.Write(P2_Pos.X);
            writer.Write(P2_Pos.Y);
            writer.Write(P2_Ang);
            writer.Write(P2_Velocity.X);
            writer.Write(P2_Velocity.Y);
        }

        override public void Deserialize(ref BinaryReader reader)
        {
            //Read for Player 1
            this.P2_Pos.X = reader.ReadSingle();
            this.P2_Pos.Y = reader.ReadSingle();
            this.P2_Ang = reader.ReadSingle();
            this.P2_Velocity.X = reader.ReadSingle();
            this.P2_Velocity.Y = reader.ReadSingle();
        }

        public void Initialize()
        {
            this.P2_Pos = plMgr.P2Data.ship.GetPixelPosition();
            this.P2_Ang = plMgr.P2Data.ship.GetAngle_Deg();
            this.P2_Velocity = plMgr.P2Data.ship.GetPixelVelocity();
        }
    }
}
