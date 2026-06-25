using OmegaRace.Network_Managment.Data_Queues.DataTypes.MessagePool;
using OmegaRace.Network_Managment.Data_Queues.DataTypes.MessagePool.DataMessages;
using OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Network_Managment.Data_Queues.MessagePool.DR_Messages
{
    internal class DRMessage_Factory
    {
        static DRMessage_Factory ptrInstance;

        private P1_DRMessage_Pool P1_MessagePool = new P1_DRMessage_Pool();
        private P2_DRMessage_Pool P2_MessagePool = new P2_DRMessage_Pool();
        private P1Mi_DRMessage_Pool P1Mi_MessagePool = new P1Mi_DRMessage_Pool();
        private P2Mi_DRMessage_Pool P2Mi_MessagePool = new P2Mi_DRMessage_Pool();

        static DRMessage_Factory Instance()
        {
            if (ptrInstance == null)
            {
                ptrInstance = new DRMessage_Factory();
            }
            return ptrInstance;
        }

        //
        // Player Factories
        //
        static public P1_DRMessage CreateCreateP1Message() { return Instance().privCreateP1Message(); }
        static public void ReturnP1Message(P1_DRMessage eventMsg) { Instance().privReturnP1Message(eventMsg); }

        private P1_DRMessage privCreateP1Message()
        {
            P1_DRMessage message = P1_MessagePool.GetMessage();
            message.Initialize();
            return message;
        }
        private void privReturnP1Message(P1_DRMessage eventMsg)
        {
            P1_MessagePool.ReturnMessage(eventMsg);
        }


        static public P2_DRMessage CreateCreateP2Message() { return Instance().privCreateP2Message(); }
        static public void ReturnP2Message(P2_DRMessage eventMsg) { Instance().privReturnP2Message(eventMsg); }

        private P2_DRMessage privCreateP2Message()
        {
            P2_DRMessage message = P2_MessagePool.GetMessage();
            message.Initialize();
            return message;
        }
        private void privReturnP2Message(P2_DRMessage eventMsg)
        {
            P2_MessagePool.ReturnMessage(eventMsg);
        }

        //
        // Missile Factories
        //

        static public P1Mi_DRMessage CreateCreateP1MissileMessage(Missile m) { return Instance().privCreateP1MissileMessage(m); }
        static public P1Mi_DRMessage CreateCreateP1MissileMessage() { return Instance().privCreateP1MissileMessage(); }
        static public void ReturnP2MissileMessage(P1Mi_DRMessage eventMsg) { Instance().privReturnP1MissileMessage(eventMsg); }

        private P1Mi_DRMessage privCreateP1MissileMessage(Missile m)
        {
            P1Mi_DRMessage message = P1Mi_MessagePool.GetMessage();
            message.Initialize(m);
            return message;
        }
        private P1Mi_DRMessage privCreateP1MissileMessage()
        {
            P1Mi_DRMessage message = P1Mi_MessagePool.GetMessage();
            return message;
        }
        private void privReturnP1MissileMessage(P1Mi_DRMessage eventMsg)
        {
            P1Mi_MessagePool.ReturnMessage(eventMsg);
        }


        static public P2Mi_DRMessage CreateCreateP2MissileMessage(Missile m) { return Instance().privCreateP2MissileMessage(m); }
        static public P2Mi_DRMessage CreateCreateP2MissileMessage() { return Instance().privCreateP2MissileMessage(); }
        static public void ReturnP2MissileMessage(P2Mi_DRMessage eventMsg) { Instance().privReturnP2MissileMessage(eventMsg); }

        private P2Mi_DRMessage privCreateP2MissileMessage(Missile m)
        {
            P2Mi_DRMessage message = P2Mi_MessagePool.GetMessage();
            message.Initialize(m);
            return message;
        }
        private P2Mi_DRMessage privCreateP2MissileMessage()
        {
            P2Mi_DRMessage message = P2Mi_MessagePool.GetMessage();
            return message;
        }
        private void privReturnP2MissileMessage(P2Mi_DRMessage eventMsg)
        {
            P2Mi_MessagePool.ReturnMessage(eventMsg);
        }

    }
}
