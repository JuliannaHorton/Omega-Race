using OmegaRace.Data_Queues;
using OmegaRace.Data_Queues.DataTypes;
using OmegaRace.Network_Managment.Data_Queues.DataTypes;
using OmegaRace.Network_Managment.Data_Queues.DataTypes.MessagePool.DataMessages;
using OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages;
using OmegaRace.Network_Managment.Data_Queues.DataTypes.TimeMessages;
using OmegaRace.Network_Managment.Data_Queues.MessagePool.DR_Messages;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OmegaRace.DataMessage;
using static OmegaRace.MessageQueueManager;

namespace OmegaRace.Network_Managment.Record
{
    internal class Playback : Record
    {
        private BinaryReader reader;

        //OpenToPlayback
        override public void OpenTo(string file)
        {
            reader = new BinaryReader(new FileStream("../bin/Debug/" + file, FileMode.Open));
        }

        override public void ProcessOut(NetworkManager NetMan, MessageQueueManager msgQue)
        {
            Queue<EventMessage> output = msgQue.getOutputQue();

            //Ignore Output Queue
        }

        override public void ProcessIn(MessageQueueManager msgQue)
        {
            float currentTime = TimeManager.GetCurrentTime();

            // Process all messages that occurred at or before the current time

            //Full disclosure I don't fully understand the BaseStream stuff... the online AI's helped me write that part
            while (reader.BaseStream.Position < reader.BaseStream.Length)
            {
                float messageTime = reader.ReadSingle();

                // If the next message is in the future, stop reading and preserve the stream position
                if (messageTime > currentTime)
                {
                    // Backtrack the 4 bytes we just read so the next frame's loop starts correctly
                    reader.BaseStream.Seek(-4, SeekOrigin.Current); // --- Note to Self: ask Andre about Seek later... I'm pretty sure I can do all this without the stream stuff
                    break;
                }

                // The rest of this is basically just

                // Deserialize the message header
                DataMessage myHead = DataMessage_Factory.CreateDataMessage();
                myHead.deserialize(ref reader);

                // Deserialize the specific EventMessage payload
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
                    case MsgType.P1_DR:
                        data = DRMessage_Factory.CreateCreateP1Message();
                        data.Deserialize(ref reader);

                        break;
                    case MsgType.P2_DR:
                        data = DRMessage_Factory.CreateCreateP2Message();
                        data.Deserialize(ref reader);

                        break;
                    case MsgType.P1Mi_DR:
                        data = DRMessage_Factory.CreateCreateP1MissileMessage();
                        data.Deserialize(ref reader);

                        break;
                    case MsgType.P2Mi_DR:
                        data = DRMessage_Factory.CreateCreateP2MissileMessage();
                        data.Deserialize(ref reader);

                        break;
                    case MsgType.Time:
                        data = new TimeMessage();
                        data.Deserialize(ref reader);

                        break;
                    default:
                        data = EventMessage_Factory.CreateFireInputMessage();
                        Debug.WriteLine("Unknown type... idk gonne fire out of default");
                        break;

                }

                // 5. Execute if a valid message was parsed
                data.Execute();
            }
        }

        override public void PrintMe()
        {
            ScreenLog.Add("PLAYBACK");
        }
    }
}
