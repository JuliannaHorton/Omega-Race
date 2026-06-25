using OmegaRace.Network_Managment;
using OmegaRace.Network_Managment.Data_Queues.DataTypes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Data_Queues.DataTypes
{
    internal class P1_PlayerFire_Message : PlayerBaseData
    {
        public P1_PlayerFire_Message()
        {
            type = MsgType.Fire;
        }

        override public void Execute()
        {
            // Locate player manager
            PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

            plMgr.P1Data.FireMissile();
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
        }

        override public DataMessage Deserialize(ref BinaryReader reader)
        {
            P1_PlayerFire_Message output = new P1_PlayerFire_Message();

            return output;
        }
    }
}
