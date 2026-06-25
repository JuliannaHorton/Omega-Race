using OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Network_Managment.Data_Queues.MessagePool
{
    internal class CollisionStateMsg_Pool
    {

        Stack<CollisionState_Message> recycledMag = new Stack<CollisionState_Message>();

        public CollisionState_Message GetMessage()
        {
            CollisionState_Message msg;
            if (recycledMag.Count == 0)
            {
                msg = new CollisionState_Message();
            }
            else
            {
                msg = recycledMag.Pop();
            }

            return msg;
        }

        public void ReturnMessage(CollisionState_Message move)
        {
            recycledMag.Push(move);
        }
    }
}
