using OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Network_Managment.Data_Queues.MessagePool.DR_Messages
{
    internal class P1Mi_DRMessage_Pool
    {
        Stack<P1Mi_DRMessage> recycledMag = new Stack<P1Mi_DRMessage>();

        public P1Mi_DRMessage GetMessage()
        {
            P1Mi_DRMessage msg;
            if (recycledMag.Count == 0)
            {
                msg = new P1Mi_DRMessage();
            }
            else
            {
                msg = recycledMag.Pop();
            }

            return msg;
        }

        public void ReturnMessage(P1Mi_DRMessage move)
        {
            recycledMag.Push(move);
        }
    }
}
