using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;
using System.ComponentModel;

namespace OmegaRace
{

    [Serializable]
    public abstract class DataMessage
    {

        abstract public void Serialize(ref BinaryWriter writer);

        abstract public DataMessage Deserialize(ref BinaryReader reader);

        abstract public void Execute();

        abstract public void printMe();

    }
}

