using OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages;
using OmegaRace.Network_Managment.Data_Queues.MessagePool;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Network_Managment.Data_Queues.DataTypes.MessagePool.DataMessages
{
    internal class DataMessage_Factory
    {
        static DataMessage_Factory ptrInstance;

        private DataMessage_Pool DataMessagePool = new DataMessage_Pool();

        static DataMessage_Factory Instance()
        {
            if (ptrInstance == null)
            {
                ptrInstance = new DataMessage_Factory();
            }
            return ptrInstance;
        }

        // Movement Event from Server
        static public DataMessage CreateDataMessage() { return Instance().privCreateMoveMessage(); }
        static public void ReturnDataMessage(DataMessage eventMsg) { Instance().privReturnMoveMessage(eventMsg); }

        private DataMessage privCreateMoveMessage()
        {
            return DataMessagePool.GetMessage();
        }
        private void privReturnMoveMessage(DataMessage eventMsg)
        {
            DataMessagePool.ReturnMessage(eventMsg);
        }
    }
}
