using Box2DX.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages
{
    internal class P2_MoveState_Message : GameStateBaseData
    {

        private Vec2 pos;
        private float ang;
        PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

        public P2_MoveState_Message()
        {
            this.pos = plMgr.P2Data.ship.GetPixelPosition();
            this.ang = plMgr.P2Data.ship.GetAngle_Deg();

            type = MsgType.MoveState2;
        }
        override public void Execute()
        {
            plMgr.P2Data.ship.SetPosAndAngle(pos.X, pos.Y, ang);
        }

        override public void printMe()
        {
            Console.Write("Player Two Inputs");
        }


        override public void Serialize(ref BinaryWriter writer)
        {
            header newHead = new header();
            newHead.type = type;
            newHead.serialize(ref writer);

            int x = (int)pos.X;
            int y = (int)pos.Y;
            int z = (int)ang;
            writer.Write(x);
            writer.Write(y);
            writer.Write(z);
        }

        override public DataMessage Deserialize(ref BinaryReader reader)
        {
            P2_MoveState_Message output = new P2_MoveState_Message();
            output.pos.X = reader.ReadInt32();
            output.pos.Y = reader.ReadInt32();
            output.ang = reader.ReadInt32();

            return output;
        }
    }
}
