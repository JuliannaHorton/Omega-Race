
using Lidgren.Network;
using OmegaRace.Network_Managment;
using OmegaRace.Network_Managment.Data_Queues.DataTypes;
using OmegaRace.Network_Managment.Data_Queues.DataTypes.MessagePool.DataMessages;
using OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages;
using OmegaRace.Network_Managment.Data_Queues.DataTypes.TimeMessages;
using OmegaRace.Network_Managment.Data_Queues.MessagePool.DR_Messages;
using OmegaRace.Network_Managment.Record;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using static OmegaRace.DataMessage;
using static System.Net.WebRequestMethods;

namespace OmegaRace
{
    public class MessageQueueManager
    {
        protected Queue<EventMessage> pInputQueue;
        protected Queue<EventMessage> pOutputQueue;

        private Record pRecordMode;
        private int msgcounter;


        public MessageQueueManager()
        {
            pInputQueue = new Queue<EventMessage>();
            pOutputQueue = new Queue<EventMessage>();
        }

        public MessageQueueManager(Record logMode, string file)
        {
            pInputQueue = new Queue<EventMessage>();
            pOutputQueue = new Queue<EventMessage>();

            string myfile = file;
            pRecordMode = logMode;

            pRecordMode.OpenTo(file);
        }

        public Queue<EventMessage> getOutputQue()
        {
            return pOutputQueue;
        }

        public Queue<EventMessage> getInputQue()
        {
            return pInputQueue;
        }

        public void AddToInputQueue(EventMessage msg)
        {
            pInputQueue.Enqueue(msg);
        }

        public void AddToOutputQueue(EventMessage msg)
        {
            pOutputQueue.Enqueue(msg);
        }

        void ProcessOut(NetworkManager NetworkMgr)
        {
            pRecordMode.ProcessOut(NetworkMgr, this);

            ScreenLog.Add("Net msg count: " + msgcounter);
        }

        void ProcessIn()
        {
            pRecordMode.ProcessIn(this);    
        }

        public void Process(NetworkManager NetworkMgr)
        {
            ProcessOut(NetworkMgr);
            ProcessIn();
        }

        public void PrintMode()
        {
            pRecordMode.PrintMe();
        }


        public void MessageToServer(EventMessage t, NetworkManager NetworkMgr)
        {

            MemoryStream stream = new MemoryStream();
            BinaryWriter writer = new BinaryWriter(stream);
            t.Serialize(ref writer);
            NetworkMgr.SendMessage(stream.ToArray(), t.getMethod(), t.getChannel());

        }

        public void MessageFromServer(NetIncomingMessage im)
        {
            DataMessage myHead = DataMessage_Factory.CreateDataMessage();

            byte[] bytes = im.ReadBytes(im.LengthBytes);
            BinaryReader reader = new BinaryReader(new MemoryStream(bytes));
            myHead.deserialize(ref reader);

            EventMessage data;
            switch (myHead.getMessageType())
            {
                case MsgType.CollisionState:
                    CollisionState_Message col = EventMessage_Factory.CreateCollisonMessage();

                    col.Deserialize(ref reader);
                    data = col;
                    break;
                case MsgType.P1_Fire:
                    data = EventMessage_Factory.CreateP1FireMessage();
                    break;
                case MsgType.P1_Bomb:
                    data = EventMessage_Factory.CreateP1BombMessage();
                    break;
                case MsgType.P2_Fire:
                    data = EventMessage_Factory.CreateP2FireMessage();
                    break;
                case MsgType.P2_Bomb:
                    data = EventMessage_Factory.CreateP2BombMessage();
                    break;
                case MsgType.Time:
                    data = new TimeMessage();
                    data.Deserialize(ref reader);

                    break;
                case MsgType.P1_DR:
                    data = DRMessage_Factory.CreateCreateP1Message();
                    msgcounter++;
                    data.Deserialize(ref reader);

                    break;
                case MsgType.P2_DR:
                    data = DRMessage_Factory.CreateCreateP2Message();
                    msgcounter++;
                    data.Deserialize(ref reader);

                    break;
                case MsgType.P1Mi_DR:
                    data = DRMessage_Factory.CreateCreateP1MissileMessage();
                    msgcounter++;
                    data.Deserialize(ref reader);

                    break;
                case MsgType.P2Mi_DR:
                    data = DRMessage_Factory.CreateCreateP2MissileMessage();
                    msgcounter++;
                    data.Deserialize(ref reader);

                    break;
                default:
                    data = EventMessage_Factory.CreateFireInputMessage();
                    Debug.WriteLine("Unknown type... idk gonne fire out of default");
                    break;

            }

            AddToInputQueue(data);

        }
    }
}
