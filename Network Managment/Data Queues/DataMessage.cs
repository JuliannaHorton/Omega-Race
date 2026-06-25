
using System;
using System.IO;

namespace OmegaRace
{

    [Serializable]

    public class DataMessage
    {
        public enum MsgType
        {
            // Input Messages
            P1_Move,
            P1_Fire,
            P1_Bomb,
            P2_Movement,
            P2_Fire,
            P2_Bomb,

            // Special
            CollisionState,
            Time,

            // Dead Reckoning
            P1_DR,
            P2_DR,
            P1Mi_DR,
            P2Mi_DR,
        }

        private MsgType type;
        public MsgType getMessageType() { return type; }
        public void setMessageType(MsgType msg) { type = msg; }

        //Have this function as the header and then send the event message
        public void serialize(ref BinaryWriter writer)
        {
            writer.Write((int)type);
        }

        public void deserialize(ref BinaryReader reader)
        {
            this.type = (MsgType)reader.ReadInt32();
        }

    }
}

