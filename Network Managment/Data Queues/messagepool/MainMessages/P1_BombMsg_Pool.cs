using OmegaRace.Data_Queues.DataTypes;
using OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Network_Managment.Data_Queues.MessagePool
{
    internal class P1_BombMsg_Pool
    {
        Stack<P1_Bomb_Message> recycledMag = new Stack<P1_Bomb_Message>();

        public P1_Bomb_Message GetMessage()
        {
            P1_Bomb_Message msg;
            if (recycledMag.Count == 0)
            {
                msg = new P1_Bomb_Message();
            }
            else
            {
                msg = recycledMag.Pop();
            }

            return msg;
        }

        public void ReturnMessage(P1_Bomb_Message move)
        {
            recycledMag.Push(move);
        }
    }
}
