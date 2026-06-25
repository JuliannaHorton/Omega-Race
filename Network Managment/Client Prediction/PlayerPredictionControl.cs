using Box2DX.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace OmegaRace.Network_Managment.Client_Prediction
{
    public class PlayerPredictionControl
    {
        private GameObject myPlayer;

        // Saved Data
        private float oldTime;
        private Vec2 oldPosition;
        private Vec2 Velocity;
        private float curTime;
        private Vec2 curPosition;

        public PlayerPredictionControl(GameObject player)
        {
            myPlayer = player;

            oldTime = TimeManager.GetCurrentTime();
            oldPosition = myPlayer.GetPixelPosition();
            Velocity = myPlayer.GetPixelVelocity();
        }

        public void MoveToPrediction()
        {

            if (Velocity.X > 0 && Velocity.Y > 0) //If Velocity is Vec2(0,0) then position does not change
            {
                // 𝑝=𝑝_0  + (current time – 𝑡_0) * 𝑣_0
                Vec2 newPosition = oldPosition + (curTime - oldTime) * Velocity;

                myPlayer.SetPosAndAngle(newPosition.X, newPosition.Y, myPlayer.GetAngle_Deg());
            }
        }

        public void Set(Vec2 curPos)
        {
            curTime = TimeManager.GetCurrentTime();
            curPosition = curPos;

            Velocity.X = (curPosition.X - oldPosition.X) / (curTime - oldTime);
            Velocity.Y = (curPosition.Y - oldPosition.Y) / (curTime - oldTime);

            oldPosition = curPosition;
            oldTime = curTime;
        }
    }
}
