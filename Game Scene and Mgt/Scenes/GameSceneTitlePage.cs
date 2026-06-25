using OmegaRace.Network_Managment.Record;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmegaRace
{
    public class GameSceneTitlePage : IGameScene
    {
        Azul.Sprite titlePageSpr;
        public Record recordMode;
        public GameSceneTitlePage()
        {
            titlePageSpr = new Azul.Sprite(TextureCollection.titleScreenText, new Azul.Rect(0, 0, 800, 480), new Azul.Rect(400, 250, 800, 500));
            titlePageSpr.Update();

            recordMode = new Normal();
        }

        void IGameScene.Enter()
        {
            Program.AdjustWindow();

            AudioManager.PlaySoundEvent(AUDIO_EVENT.MINE_DESPAWN);
        }
        void IGameScene.Update()
        {
            if (InputManager.GetButtonDown(INPUTBUTTON.START))
            {
                GameManager.ChangeState(GameSceneCollection.ScenePlay);
            }

            if (InputManager.GetButtonDown(INPUTBUTTON.RECORD))
            {
                recordMode = new Recording();
            }
            else if (InputManager.GetButtonDown(INPUTBUTTON.PLAYBACK))
            {
                recordMode = new Playback();
            }
        }
        void IGameScene.Draw()
        {
            titlePageSpr.Render();
        }
        void IGameScene.Leave() { }
    }
}
