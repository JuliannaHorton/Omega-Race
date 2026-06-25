using OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Network_Managment.Data_Queues.MessagePool.DR_Messages
{
    internal class P2_DRMessage_Pool
    {
        Stack<P2_DRMessage> recycledMag = new Stack<P2_DRMessage>();

        public P2_DRMessage GetMessage()
        {
            P2_DRMessage msg;
            if (recycledMag.Count == 0)
            {
                msg = new P2_DRMessage();
            }
            else
            {
                msg = recycledMag.Pop();
            }

            return msg;
        }

        public void ReturnMessage(P2_DRMessage move)
        {
            recycledMag.Push(move);
        }
    }
}
