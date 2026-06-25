using Lidgren.Network;
using OmegaRace.Data_Queues;
using OmegaRace.Data_Queues.DataTypes;
using OmegaRace.Network_Managment;
using OmegaRace.Network_Managment.Data_Queues.DataTypes;
using OmegaRace.Network_Managment.Data_Queues.DataTypes.MessagePool.DataMessages;
using OmegaRace.Network_Managment.Data_Queues.DataTypes.ServerMessages;
using OmegaRace.Network_Managment.Data_Queues.DataTypes.TimeMessages;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static OmegaRace.DataMessage;

namespace OmegaRace
{
    public class GameScenePlay : IGameScene
    {
        public PlayerManager PlayerMgr { get; }
        public MessageQueueManager MsgQueueMgr { get; private set; }
        NetworkManager NetworkMgr = new NetworkManager("localhost", 14240, 0.15f, 0, 0.1f);

        DisplayManager DisplayMgr;

        public GameScenePlay()
        {
            PlayerMgr = new PlayerManager();
            MsgQueueMgr = new MessageQueueManager();
            DisplayMgr = new DisplayManager();
        }



        void IGameScene.Enter()
        {
            LoadLevel();

            MsgQueueMgr = new MessageQueueManager(GameSceneCollection.SceneTitlePage.recordMode, "test.txt"); //Set the recording mode int the titlepage
            TimeManager.SetTime(0);
        }
        void IGameScene.Update()
        {
            //
            // General Processing
            //


            //This is the client, so no physics

            //Process incoming messages
            NetworkMgr.ProcessIncoming(MsgQueueMgr); //I moved MessagesfromClient to MsgQueueMgr
            //Process Current Messages
            MsgQueueMgr.Process(NetworkMgr); //I moved MessagestoClient to here



            //
            //User inputs --- Gets sent directly to server
            //

            int hor = InputManager.GetAxis(INPUTAXIS.HORIZONTAL_P1);
            int vert = InputManager.GetAxis(INPUTAXIS.VERTICAL_P1);
            InputMove_Message movedata = EventMessage_Factory.CreateMoveInputMessage(hor, vert);
            MsgQueueMgr.AddToOutputQueue(movedata);

            if (InputManager.GetButtonDown(INPUTBUTTON.P1_FIRE))
            {
                InputFire_Message data = EventMessage_Factory.CreateFireInputMessage();
                MsgQueueMgr.AddToOutputQueue(data);
            }
            if (InputManager.GetButtonDown(INPUTBUTTON.P1_LAYMINE))
            {
                InputBomb_Message data = EventMessage_Factory.CreateBombInputMessage();
                MsgQueueMgr.AddToOutputQueue(data);
            }

            PlayerMgr.P1Data.ship.DRCtrl.pedictMovement();
            PlayerMgr.P2Data.ship.DRCtrl.pedictMovement();
            //Missile Positions
            foreach (Missile m in PlayerMgr.P1Data.missileList)
            {
                m.DRCtrl.pedictMovement();
            }

            foreach (Missile m in PlayerMgr.P2Data.missileList)
            {
                m.DRCtrl.pedictMovement();
            }



            //
            // Screenlog stuff for debuging
            //

            ScreenLog.Add(string.Format("Frame Time: {0:0.0}", TimeManager.GetCurrentTime()));

            MsgQueueMgr.PrintMode();
            NetworkMgr.PrintConnection();


            /* Screen log example
            ScreenLog.Add(string.Format("Frame Time: {0:0.0}", 1 / TimeManager.GetFrameTime()));
            ScreenLog.Add(Colors.DarkKhaki, string.Format("P1 ammo: {0}", PlayerMgr.P1Data.missileCount));
            ScreenLog.Add(Colors.Orchid, string.Format("P2 ammo: {0}", PlayerMgr.P2Data.missileCount));
            //*/
        }
        void IGameScene.Draw()
        {
            DisplayMgr.DisplayHUD(PlayerMgr.P1Data, PlayerMgr.P2Data);
        }
        void IGameScene.Leave()
        {
            
        }

        void LoadLevel()
        {
            GameManager.AddGameObject(PlayerMgr.P1Data.ship);
            GameManager.AddGameObject(PlayerMgr.P2Data.ship);

            // Fence OutsideBox

            GameManager.AddGameObject(new Fence(new Azul.Rect(100, 5, 8, 200), 90));
            GameManager.AddGameObject(new Fence(new Azul.Rect(300, 5, 8, 200), 90));
            GameManager.AddGameObject(new Fence(new Azul.Rect(500, 5, 8, 200), 90));
            GameManager.AddGameObject(new Fence(new Azul.Rect(700, 5, 8, 200), 90));
  
            GameManager.AddGameObject(new Fence(new Azul.Rect(100, 495, 8, 200), 90));
            GameManager.AddGameObject(new Fence(new Azul.Rect(300, 495, 8, 200), 90));
            GameManager.AddGameObject(new Fence(new Azul.Rect(500, 495, 8, 200), 90));
            GameManager.AddGameObject(new Fence(new Azul.Rect(700, 495, 8, 200), 90));

            GameManager.AddGameObject(new Fence(new Azul.Rect(5, 125, 8, 250), 0));
            GameManager.AddGameObject(new Fence(new Azul.Rect(5, 375, 8, 250), 0));
            GameManager.AddGameObject(new Fence(new Azul.Rect(795, 125, 8, 250), 0));
            GameManager.AddGameObject(new Fence(new Azul.Rect(795, 375, 8, 250), 0));

            // Fence InsideBox
            GameManager.AddGameObject(new Fence(new Azul.Rect(300, 170, 10, 200), 90));
            GameManager.AddGameObject(new Fence(new Azul.Rect(500, 170, 10, 200), 90));
            GameManager.AddGameObject(new Fence(new Azul.Rect(300, 330, 10, 200), 90));
            GameManager.AddGameObject(new Fence(new Azul.Rect(500, 330, 10, 200), 90));

            GameManager.AddGameObject(new Fence(new Azul.Rect(200, 250, 10, 160), 0));
            GameManager.AddGameObject(new Fence(new Azul.Rect(600, 250, 10, 160), 0));


            // OutsideBox
            GameManager.AddGameObject(new FencePost(new Azul.Rect(5, 5, 10, 10)));
            GameManager.AddGameObject(new FencePost(new Azul.Rect(200, 5, 10, 10)));
            GameManager.AddGameObject(new FencePost(new Azul.Rect(400, 5, 10, 10)));
            GameManager.AddGameObject(new FencePost(new Azul.Rect(600, 5, 10, 10)));
            GameManager.AddGameObject(new FencePost(new Azul.Rect(800 - 5, 5, 10, 10)));

            GameManager.AddGameObject(new FencePost(new Azul.Rect(0 + 5, 495, 10, 10)));
            GameManager.AddGameObject(new FencePost(new Azul.Rect(200, 495, 10, 10)));
            GameManager.AddGameObject(new FencePost(new Azul.Rect(400, 495, 10, 10)));
            GameManager.AddGameObject(new FencePost(new Azul.Rect(600, 495, 10, 10)));
            GameManager.AddGameObject(new FencePost(new Azul.Rect(800 - 5, 495, 10, 10)));

            GameManager.AddGameObject(new FencePost(new Azul.Rect(5, 250, 10, 10)));
            GameManager.AddGameObject(new FencePost(new Azul.Rect(795, 250, 10, 10)));

            // InsideBox

            GameManager.AddGameObject(new FencePost(new Azul.Rect(200, 170, 10, 10)));
            GameManager.AddGameObject(new FencePost(new Azul.Rect(400, 170, 10, 10)));
            GameManager.AddGameObject(new FencePost(new Azul.Rect(600, 170, 10, 10)));
            GameManager.AddGameObject(new FencePost(new Azul.Rect(200, 330, 10, 10)));
            GameManager.AddGameObject(new FencePost(new Azul.Rect(400, 330, 10, 10)));
            GameManager.AddGameObject(new FencePost(new Azul.Rect(600, 330, 10, 10)));
        }
    }
}
