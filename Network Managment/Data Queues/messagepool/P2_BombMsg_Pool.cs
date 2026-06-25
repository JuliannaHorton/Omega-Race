using OmegaRace.Data_Queues.DataTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Network_Managment.Data_Queues.MessagePool
{
    internal class P2_BombMsg_Pool
    {
        Stack<P2_Bomb_Message> recycledMag = new Stack<P2_Bomb_Message>();

        public P2_Bomb_Message GetMessage()
        {
            P2_Bomb_Message msg;
            if (recycledMag.Count == 0)
            {
                msg = new P2_Bomb_Message();
            }
            else
            {
                msg = recycledMag.Pop();
            }

            return msg;
        }

        public void ReturnMessage(P2_Bomb_Message move)
        {
            recycledMag.Push(move);
        }
    }
}
