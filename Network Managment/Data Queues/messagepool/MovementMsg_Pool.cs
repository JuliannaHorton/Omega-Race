using OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Network_Managment.Data_Queues.DataTypes
{
    internal class MovementMsg_Pool
    {

        Stack<EventMovement_Message> recycledMag = new Stack<EventMovement_Message>();

        public EventMovement_Message GetMessage()
        {
            EventMovement_Message msg;
            if (recycledMag.Count == 0)
            {
                msg = new EventMovement_Message();
            }
            else
            {
                msg = recycledMag.Pop();
            }

            return msg;
        }

        public void ReturnMessage(EventMovement_Message move)
        {
            recycledMag.Push(move);
        }



    }
}
