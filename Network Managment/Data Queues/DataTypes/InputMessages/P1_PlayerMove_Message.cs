using OmegaRace.Network_Managment;
using OmegaRace.Network_Managment.Data_Queues.DataTypes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Data_Queues
{
    internal class P1_PlayerMove_Message : PlayerBaseData
    {
        private int horzInput;
        private int vertInput;

        public P1_PlayerMove_Message()
        {
            this.horzInput = 0;
            this.vertInput = 0;

            type = MsgType.Move;
        }

        public P1_PlayerMove_Message(int horzInput, int vertInput)
        {
            this.horzInput = horzInput;
            this.vertInput = vertInput;

            type = MsgType.Move;
        }
        override public void Execute()
        {
            // Locate player manager
            PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

            plMgr.P1Data.ship.Move(vertInput);
            plMgr.P1Data.ship.Rotate(horzInput);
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

            writer.Write(horzInput);
            writer.Write(vertInput);
        }

        override public DataMessage Deserialize(ref BinaryReader reader)
        {
            P1_PlayerMove_Message output = new P1_PlayerMove_Message();
            output.horzInput = reader.ReadInt32();
            output.vertInput = reader.ReadInt32();

            return output;
        }

    }
}
