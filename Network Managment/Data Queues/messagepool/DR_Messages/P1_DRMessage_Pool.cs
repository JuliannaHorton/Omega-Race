using OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Network_Managment.Data_Queues.MessagePool.DR_Messages
{
    internal class P1_DRMessage_Pool
    {
        Stack<P1_DRMessage> recycledMag = new Stack<P1_DRMessage>();

        public P1_DRMessage GetMessage()
        {
            P1_DRMessage msg;
            if (recycledMag.Count == 0)
            {
                msg = new P1_DRMessage();
            }
            else
            {
                msg = recycledMag.Pop();
            }

            return msg;
        }

        public void ReturnMessage(P1_DRMessage move)
        {
            recycledMag.Push(move);
        }
    }
}
