
using System.IO;

namespace OmegaRace.Network_Managment.Data_Queues.DataTypes
{
    public abstract class EventMessage
    {
        public enum EventType
        {
            Local = 1,
            Network = 2,
            Both = 3,
        }

        protected EventType type;
        protected Lidgren.Network.NetDeliveryMethod method;
        protected int deliveryChannel;

        public EventType getEventType() { return type; }
        public Lidgren.Network.NetDeliveryMethod getMethod() { return method; }
        public int getChannel() { return deliveryChannel; }

        abstract public void Serialize(ref BinaryWriter writer);

        abstract public void Deserialize(ref BinaryReader reader);

        abstract public void Execute();

        abstract public void ReturnMessage(); //These could be done in multiple places, but I want a method deticated to it inside the returned message

        abstract public void printMe();
    }
}
