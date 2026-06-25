using OmegaRace.Network_Managment.Data_Queues.DataTypes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Network_Managment.Record
{
    internal class Normal : Record
    {
        //Just a null class
        override public void OpenTo(string file)
        {

        }


        override public void ProcessOut(NetworkManager NetMan, MessageQueueManager msgQue)
        {

            Queue<EventMessage> output = msgQue.getOutputQue();
            while (output.Count > 0)
            {
                EventMessage msg = output.Dequeue();

                switch (msg.getEventType())
                {
                    case EventMessage.EventType.Network:
                        msgQue.MessageToServer(msg, NetMan);

                        break;
                    case EventMessage.EventType.Local:
                        msgQue.AddToInputQueue(msg);

                        break;
                    case EventMessage.EventType.Both:
                        msgQue.AddToInputQueue(msg);
                        msgQue.MessageToServer(msg, NetMan);

                        break;
                    default:
                        //Debug.WriteLine("unknown message");
                        break;

                }

            }
        }

        override public void ProcessIn(MessageQueueManager msgQue)
        {
            Queue<EventMessage> input = msgQue.getInputQue();

            while (input.Count > 0)
            {
                EventMessage msg = input.Dequeue();

                msg.Execute();

                msg.ReturnMessage(); //Can be returned after execution
            }
        }


        override public void PrintMe()
        {

        }
    }
}
