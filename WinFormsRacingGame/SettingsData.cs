using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsRacingGame
{
    public class SettingsData
    {
        public int RoadSpeed { get; set; } = 10;

        public int PlayerSpeed { get; set; } = 15;

        public int CarSpeed { get; set; } = 7;


        public bool NaturalDrivingCheck { get; set; } = true;

        public bool SoundCheck { get; set; } = false;

        public bool SoundEffectsCheck { get; set; } = true;

        public bool AutoDifficultCheck { get; set; } = true;

        public bool BlockSpeedCheck { get; set; } = true;


        public SettingsData() { }
        public SettingsData
            (int roadSpeed,
            int playerSpeed,
            int carSpeed,
            bool naturalDrivingCheck,
            bool soundCheck,
            bool soundEffectsCheck,
            bool autoDifficultCheck,
            bool blockSpeedCheck)
        {
            RoadSpeed = roadSpeed;
            PlayerSpeed = playerSpeed;
            CarSpeed = carSpeed;
            NaturalDrivingCheck = naturalDrivingCheck;
            SoundCheck = soundCheck;
            SoundEffectsCheck = soundEffectsCheck;
            AutoDifficultCheck = autoDifficultCheck;
            BlockSpeedCheck = blockSpeedCheck;
        }
    }
}
