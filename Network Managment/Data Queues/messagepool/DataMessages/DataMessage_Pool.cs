using OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Network_Managment.Data_Queues.DataTypes.MessagePool
{
    internal class DataMessage_Pool
    {
        Stack<DataMessage> recycledMag = new Stack<DataMessage>();

        public DataMessage GetMessage()
        {
            DataMessage msg;
            if (recycledMag.Count == 0)
            {
                msg = new DataMessage();
            }
            else
            {
                msg = recycledMag.Pop();
            }

            return msg;
        }

        public void ReturnMessage(DataMessage move)
        {
            recycledMag.Push(move);
        }
    }
}
