using OmegaRace.Data_Queues;
using OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Network_Managment.Data_Queues.MessagePool
{
    internal class InputMoveMsg_Pool
    {
        Stack<InputMove_Message> recycledMag = new Stack<InputMove_Message>();

        public InputMove_Message GetMessage()
        {
            InputMove_Message msg;
            if (recycledMag.Count == 0)
            {
                msg = new InputMove_Message();
            }
            else
            {
                msg = recycledMag.Pop();
            }

            return msg;
        }

        public void ReturnMessage(InputMove_Message move)
        {
            recycledMag.Push(move);
        }
    }
}
