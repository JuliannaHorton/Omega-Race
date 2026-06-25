using Box2DX.Common;
using System;
using System.IO;

namespace OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages
{
    internal class EventMovement_Message : EventMessage
    {
        private Vec2 P1_Pos;
        private float P1_Ang;
        private Vec2 P2_Pos;
        private float P2_Ang;

        PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

        public EventMovement_Message()
        {
            this.P1_Pos = plMgr.P1Data.ship.GetPixelPosition();
            this.P1_Ang = plMgr.P1Data.ship.GetAngle_Deg();

            this.P2_Pos = plMgr.P2Data.ship.GetPixelPosition();
            this.P2_Ang = plMgr.P2Data.ship.GetAngle_Deg();

            type = EventType.Local;
            method = Lidgren.Network.NetDeliveryMethod.UnreliableSequenced;
            deliveryChannel = 3;
        }
        override public void Execute()
        {
            //plMgr.P1Data.ship.SetPosAndAngle(P1_Pos.X, P1_Pos.Y, P1_Ang);
            //plMgr.P2Data.ship.SetPosAndAngle(P2_Pos.X, P2_Pos.Y, P2_Ang);
        }

        override public void ReturnMessage()
        {
            EventMessage_Factory.ReturnMoveMessage(this);
        }

        override public void printMe()
        {
            Console.Write("Player Two Inputs");
        }


        override public void Serialize(ref BinaryWriter writer)
        {

            DataMessage newHead = new DataMessage();
            newHead.setMessageType(DataMessage.MsgType.MoveState);
            newHead.serialize(ref writer);

            //Write for Player1
            writer.Write(P1_Pos.X);
            writer.Write(P1_Pos.Y);
            writer.Write(P1_Ang);

            //Write for Player2
            writer.Write(P2_Pos.X);
            writer.Write(P2_Pos.Y);
            writer.Write(P2_Ang);
        }

        override public void Deserialize(ref BinaryReader reader)
        {
            //Read for Player 1
            this.P1_Pos.X = reader.ReadSingle();
            this.P1_Pos.Y = reader.ReadSingle();
            this.P1_Ang = reader.ReadSingle();

            //Read for Player 2
            this.P2_Pos.X = reader.ReadSingle();
            this.P2_Pos.Y = reader.ReadSingle();
            this.P2_Ang = reader.ReadSingle();
        }

    }
}
