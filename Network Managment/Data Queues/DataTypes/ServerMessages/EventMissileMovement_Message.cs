using Box2DX.Common;
using System;
using System.Collections.Generic;
using System.IO;

namespace OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages
{
    internal class EventMissileMovement_Message : EventMessage
    {

        //
        // Note to self --- I need to seperate these two Missiles into their own classes 
        //
        private int P1_num;
        private int P2_num;

        public class MissileInfo
        {
            public int ID;
            public Vec2 Pos;
            public float Ang;
        }

        //There can only be 3 missiles per player, so I'm gonna use a list with just three items
        private List<MissileInfo> P1 = new List<MissileInfo>() { new MissileInfo(), new MissileInfo(), new MissileInfo() };
        private List<MissileInfo> P2 = new List<MissileInfo>() { new MissileInfo(), new MissileInfo(), new MissileInfo() };

        PlayerManager plMgr = GameSceneCollection.ScenePlay.PlayerMgr;

        public EventMissileMovement_Message()
        {
            //Should only add up to 3
            P1_num = plMgr.P1Data.missileList.Count;

            int n = 0;
            foreach (Missile m in plMgr.P1Data.missileList)
            {
                P1[n].ID = m.getID();
                P1[n].Pos = m.GetPixelPosition();
                P1[n].Ang = m.GetAngle_Deg();

                n++;
            }

            P2_num = plMgr.P2Data.missileList.Count;

            n = 0;
            foreach (Missile m in plMgr.P2Data.missileList)
            {
                P2[n].ID = m.getID();
                P2[n].Pos = m.GetPixelPosition();
                P2[n].Ang = m.GetAngle_Deg();

                n++;
            }

            type = EventType.Network;
            method = Lidgren.Network.NetDeliveryMethod.UnreliableSequenced; //Hmmm, this might be wrong. I have been having synching issues
            deliveryChannel = 4; //I don't think I should need to put this on the same channel as collision

        }
        override public void Execute()
        {
            //for (int n = 0; n < P1_num; n++)
            //{
            //    Missile m = plMgr.P1Data.GetMissileByID(P1[n].ID);

            //    if (m != null) //Since messages can arrive out of order we need to check for null
            //    {
            //        Vec2 Pos = P1[n].Pos;
            //        m.SetPosAndAngle(Pos.X, Pos.Y, P1[n].Ang);
            //    }
            //}

            //for (int n = 0; n < P2_num; n++)
            //{
            //    Missile m = plMgr.P2Data.GetMissileByID(P2[n].ID);

            //    if (m != null) //Since messages can arrive out of order we need to check for null
            //    {
            //        Vec2 Pos = P2[n].Pos;
            //        m.SetPosAndAngle(Pos.X, Pos.Y, P2[n].Ang);
            //    }
            //}
        }

        override public void ReturnMessage()
        {
            //EventMessage_Factory.ReturnMissileMoveMessage(this); //Turning off for right now, so I can move onto other stuff
        }

        override public void printMe()
        {
            Console.Write("Message: Missile Positions");
        }


        override public void Serialize(ref BinaryWriter writer)
        {

            DataMessage newHead = new DataMessage();
            newHead.setMessageType(DataMessage.MsgType.FireState);
            newHead.serialize(ref writer);

            writer.Write(P1_num);
            for (int n = 0; n < P1_num; n++)
            {
                writer.Write(P1[n].ID);

                Vec2 pos = P1[n].Pos;
                writer.Write(pos.X);
                writer.Write(pos.Y);
                writer.Write(P1[n].Ang);
            }

            writer.Write(P2_num);
            for (int n = 0; n < P2_num; n++)
            {
                writer.Write(P2[n].ID);

                Vec2 pos = P2[n].Pos;
                writer.Write(pos.X);
                writer.Write(pos.Y);
                writer.Write(P2[n].Ang);
            }
        }

        override public void Deserialize(ref BinaryReader reader)
        {
            P1_num = reader.ReadInt32();
            for (int n = 0; n < P1_num; n++)
            {
                this.P1[n].ID = reader.ReadInt32();
                Vec2 myM;
                myM.X = reader.ReadSingle();
                myM.Y = reader.ReadSingle();


                this.P1[n].Pos = myM;
                this.P1[n].Ang = reader.ReadSingle();
            }

            P2_num = reader.ReadInt32();
            for (int n = 0; n < P2_num; n++)
            {
                this.P2[n].ID = reader.ReadInt32();
                Vec2 myM;
                myM.X = reader.ReadSingle();
                myM.Y = reader.ReadSingle();


                this.P2[n].Pos = myM;
                this.P2[n].Ang = reader.ReadSingle();
            }

        }

        public void Initialize()
        {
            P1_num = plMgr.P1Data.missileList.Count;

            int n = 0;
            foreach (Missile m in plMgr.P1Data.missileList)
            {
                P1[n].ID = m.getID();
                P1[n].Pos = m.GetPixelPosition();
                P1[n].Ang = m.GetAngle_Deg();

                n++;
            }

            P2_num = plMgr.P2Data.missileList.Count;

            n = 0;
            foreach (Missile m in plMgr.P2Data.missileList)
            {
                P2[n].ID = m.getID();
                P2[n].Pos = m.GetPixelPosition();
                P2[n].Ang = m.GetAngle_Deg();

                n++;
            }
        }
    }
}
