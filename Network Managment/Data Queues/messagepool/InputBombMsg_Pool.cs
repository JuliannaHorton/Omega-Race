using OmegaRace.Data_Queues.DataTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Network_Managment.Data_Queues.MessagePool
{
    internal class InputBombMsg_Pool
    {
        Stack<InputBomb_Message> recycledMag = new Stack<InputBomb_Message>();

        public InputBomb_Message GetMessage()
        {
            InputBomb_Message msg;
            if (recycledMag.Count == 0)
            {
                msg = new InputBomb_Message();
            }
            else
            {
                msg = recycledMag.Pop();
            }

            return msg;
        }

        public void ReturnMessage(InputBomb_Message move)
        {
            recycledMag.Push(move);
        }
    }
}
