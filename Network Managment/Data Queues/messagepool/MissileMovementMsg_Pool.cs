using OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Network_Managment.Data_Queues.MessagePool
{
    internal class MissileMovementMsg_Pool
    {

        Stack<EventMissileMovement_Message> recycledMag = new Stack<EventMissileMovement_Message>();

        public EventMissileMovement_Message GetMessage()
        {
            EventMissileMovement_Message msg;
            if (recycledMag.Count == 0)
            {
                msg = new EventMissileMovement_Message();
            }
            else
            {
                msg = recycledMag.Pop();
            }

            return msg;
        }

        public void ReturnMessage(EventMissileMovement_Message move)
        {
            recycledMag.Push(move);
        }

    }
}
