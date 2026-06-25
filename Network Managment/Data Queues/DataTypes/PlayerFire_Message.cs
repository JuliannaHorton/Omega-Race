using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Data_Queues.DataTypes
{
    internal class PlayerFire_Message : DataMessage
    {
        override public void Execute()
        {
            // Locate player manager
            PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

            plMgr.P2Data.FireMissile();
        }

        override public void printMe()
        {
            Console.Write("Player Two Inputs");
        }



        override public void Serialize(ref BinaryWriter writer)
        {

        }

        override public DataMessage Deserialize(ref BinaryReader reader)
        {
            PlayerMove_Message output = new PlayerMove_Message();

            return output;
        }
    }
}
