using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleGame
{
    /// <summary>
    /// 主场景，一切的开始（主函数默认创建，建议将游戏内容写到这里而不是Program.cs）
    /// </summary>
    public class MainScene : GameObject
    {
        private Player? player;

        private Text pauseText = new Text(new Vector2(WORLD_WIDTH / 2 - 6, WORLD_HEIGHT / 2), "");

        protected override void Init()
        {
            base.Init();
            player = new Player();

            pauseText.TextColor = ConsoleColor.Yellow;
            pauseText.BackgroundColor = ConsoleColor.DarkGray;
        }

        protected override void Update(float deltaSeconds)
        {
            base.Update(deltaSeconds);

            // 暂停功能
            if (InputSystem.IsKeyDown(ConsoleKey.P))
            {
                Time.SetTimeScale(1 - Time.TimeScale);
                if (Time.TimeScale > 0)
                    pauseText.Content = "";
                else
                    pauseText.Content = "---Pausing---";
            }
        }
    }
}
