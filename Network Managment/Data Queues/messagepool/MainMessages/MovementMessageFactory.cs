using OmegaRace.Data_Queues;
using OmegaRace.Data_Queues.DataTypes;
using OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages;
using OmegaRace.Network_Managment.Data_Queues.MessagePool;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace.Network_Managment.Data_Queues.DataTypes
{
    internal class EventMessage_Factory
    {

        static EventMessage_Factory ptrInstance;

        private CollisionStateMsg_Pool CollisionMsgPool = new CollisionStateMsg_Pool();

        private InputBombMsg_Pool InputBombMsgPool = new InputBombMsg_Pool();
        private InputFireMsg_Pool InputFireMsgPool = new InputFireMsg_Pool();
        private InputMoveMsg_Pool InputMoveMsgPool = new InputMoveMsg_Pool();

        private P2_BombMsg_Pool P2_BombMsgPool = new P2_BombMsg_Pool();
        private P2_FireMsg_Pool P2_FireMsgPool = new P2_FireMsg_Pool();

        private P1_BombMsg_Pool P1_BombMsgPool = new P1_BombMsg_Pool();
        private P1_FireMsg_Pool P1_FireMsgPool = new P1_FireMsg_Pool();

        static EventMessage_Factory Instance()
        {
            if (ptrInstance == null)
            {
                ptrInstance = new EventMessage_Factory();
            }
            return ptrInstance;
        }

        //
        // Collision Event from Server
        //
        static public CollisionState_Message CreateCollisonMessage() { return Instance().privCreateCollisionMessage(); }
        static public void ReturnCollisionMessage(CollisionState_Message eventMsg) { Instance().privReturnCollisionMessage(eventMsg); }
        private CollisionState_Message privCreateCollisionMessage()
        {
            return CollisionMsgPool.GetMessage();
        }
        private void privReturnCollisionMessage(CollisionState_Message eventMsg)
        {
            CollisionMsgPool.ReturnMessage(eventMsg);
        }

        //
        // Input Movement Message
        //
        static public InputMove_Message CreateMoveInputMessage(int horzInput, int vertInput) { return Instance().privCreateMoveInputMessage(horzInput, vertInput); }
        static public void ReturnMoveInputMessage(InputMove_Message eventMsg) { Instance().privReturnMoveInputMessage(eventMsg); }
        private InputMove_Message privCreateMoveInputMessage(int horzInput, int vertInput)
        {
            InputMove_Message input = InputMoveMsgPool.GetMessage();
            input.SetInputs(horzInput, vertInput);
            return input;
        }
        private void privReturnMoveInputMessage(InputMove_Message eventMsg)
        {
            InputMoveMsgPool.ReturnMessage(eventMsg);
        }

        //
        // Input Fire Message
        //
        static public InputFire_Message CreateFireInputMessage() { return Instance().privCreateFireInputMessage(); }
        static public void ReturnFireInputMessage(InputFire_Message eventMsg) { Instance().privReturnFireInputMessage(eventMsg); }
        private InputFire_Message privCreateFireInputMessage()
        {
            return InputFireMsgPool.GetMessage();
        }
        private void privReturnFireInputMessage(InputFire_Message eventMsg)
        {
            InputFireMsgPool.ReturnMessage(eventMsg);
        }

        //
        // Input Bomb Message
        //
        static public InputBomb_Message CreateBombInputMessage() { return Instance().privCreateBombInputMessage(); }
        static public void ReturnBombInputMessage(InputBomb_Message eventMsg) { Instance().privReturnBombInputMessage(eventMsg); }
        private InputBomb_Message privCreateBombInputMessage()
        {
            return InputBombMsgPool.GetMessage();
        }
        private void privReturnBombInputMessage(InputBomb_Message eventMsg)
        {
            InputBombMsgPool.ReturnMessage(eventMsg);
        }

        //
        // P1 Bomb Message
        //
        static public P1_Bomb_Message CreateP1BombMessage() { return Instance().privCreateP1BombMessage(); }
        static public void ReturnP1BombMessage(P1_Bomb_Message eventMsg) { Instance().privReturnP1BombMessage(eventMsg); }
        private P1_Bomb_Message privCreateP1BombMessage()
        {
            return P1_BombMsgPool.GetMessage();
        }
        private void privReturnP1BombMessage(P1_Bomb_Message eventMsg)
        {
            P1_BombMsgPool.ReturnMessage(eventMsg);
        }


        //
        // P1 Fire Message
        //
        static public P1_Fire_Message CreateP1FireMessage() { return Instance().privCreateP1FireMessage(); }
        static public void ReturnP1FireMessage(P1_Fire_Message eventMsg) { Instance().privReturnP1FireMessage(eventMsg); }
        private P1_Fire_Message privCreateP1FireMessage()
        {
            return P1_FireMsgPool.GetMessage();
        }
        private void privReturnP1FireMessage(P1_Fire_Message eventMsg)
        {
            P1_FireMsgPool.ReturnMessage(eventMsg);
        }

        //
        // P2 Bomb Message
        //
        static public P2_Bomb_Message CreateP2BombMessage() { return Instance().privCreateP2BombMessage(); }
        static public void ReturnP2BombMessage(P2_Bomb_Message eventMsg) { Instance().privReturnP2BombMessage(eventMsg); }
        private P2_Bomb_Message privCreateP2BombMessage()
        {
            return P2_BombMsgPool.GetMessage();
        }
        private void privReturnP2BombMessage(P2_Bomb_Message eventMsg)
        {
            P2_BombMsgPool.ReturnMessage(eventMsg);
        }


        //
        // P2 Fire Message
        //
        static public P2_Fire_Message CreateP2FireMessage() { return Instance().privCreateP2FireMessage(); }
        static public void ReturnP2FireMessage(P2_Fire_Message eventMsg) { Instance().privReturnP2FireMessage(eventMsg); }
        private P2_Fire_Message privCreateP2FireMessage()
        {
            return P2_FireMsgPool.GetMessage();
        }
        private void privReturnP2FireMessage(P2_Fire_Message eventMsg)
        {
            P2_FireMsgPool.ReturnMessage(eventMsg);
        }


    }

}