using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using System.ComponentModel;

namespace OmegaRace.Network_Managment.Data_Queues.DataTypes
{
    abstract public class PlayerBaseData : DataMessage
    {
        public abstract override void Execute();

        public abstract override void printMe();

        public abstract override void Serialize(ref BinaryWriter writer);

        public abstract override DataMessage Deserialize(ref BinaryReader reader);
    }
}
