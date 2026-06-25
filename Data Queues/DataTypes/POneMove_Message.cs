using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Data_Queues
{
    internal class POneMove_Message : DataMessage
    {
        public int horzInput;
        public int vertInput;

        override public void Execute()
        {
            // Locate player manager
            PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

            // Hard-coded for P2 for demo
            plMgr.P1Data.ship.Move(vertInput);
            plMgr.P1Data.ship.Rotate(horzInput);
        }

        override public void printMe()
        {
            Console.Write("Player Two Inputs");
        }



        override public void Serialize(ref BinaryWriter writer)
        {
            writer.Write(horzInput);
            writer.Write(vertInput);
        }

        override public DataMessage Deserialize(ref BinaryReader reader)
        {
            POneMove_Message output = new POneMove_Message();
            output.horzInput = reader.ReadInt32();
            output.vertInput = reader.ReadInt32();

            return output;
        }

    }
}
