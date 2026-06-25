using OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Network_Managment.Data_Queues.MessagePool.DR_Messages
{
    internal class P2Mi_DRMessage_Pool
    {
        Stack<P2Mi_DRMessage> recycledMag = new Stack<P2Mi_DRMessage>();

        public P2Mi_DRMessage GetMessage()
        {
            P2Mi_DRMessage msg;
            if (recycledMag.Count == 0)
            {
                msg = new P2Mi_DRMessage();
            }
            else
            {
                msg = recycledMag.Pop();
            }

            return msg;
        }

        public void ReturnMessage(P2Mi_DRMessage move)
        {
            recycledMag.Push(move);
        }
    }
}
