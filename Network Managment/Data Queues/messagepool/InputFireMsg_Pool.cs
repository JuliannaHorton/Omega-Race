using OmegaRace.Data_Queues;
using OmegaRace.Data_Queues.DataTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Network_Managment.Data_Queues.MessagePool
{
    internal class InputFireMsg_Pool
    {
        Stack<InputFire_Message> recycledMag = new Stack<InputFire_Message>();

        public InputFire_Message GetMessage()
        {
            InputFire_Message msg;
            if (recycledMag.Count == 0)
            {
                msg = new InputFire_Message();
            }
            else
            {
                msg = recycledMag.Pop();
            }

            return msg;
        }

        public void ReturnMessage(InputFire_Message move)
        {
            recycledMag.Push(move);
        }
    }
}
