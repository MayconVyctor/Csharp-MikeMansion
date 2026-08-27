using NetCoreAudio;
using System;

namespace CapstonePacMan.app.Services
{
    public class SoundService : ISoundService
    {
        private Player _sfxPlayer = new Player();
        private Player _chompPlayer = new Player(); 

        public void PlayBeginning()
        {
            _sfxPlayer.Play("Assets/pacman-art/sounds/pacman-beginning/pacman_beginning.wav");
        }

        public void PlayChomp()
        {
            _chompPlayer.Play("Assets/pacman-art/sounds/pacman-chomp/pacman_chomp.wav");
        }

        public void PlayDeath()
        {
            _sfxPlayer.Play("Assets/pacman-art/sounds/pacman-death/pacman_death.wav");
        }

        public void PlayEatFruit()
        {
            _sfxPlayer.Play("Assets/pacman-art/sounds/pacman-eatfruit/pacman_eatfruit.wav");
        }

        public void PlayEatGhost()
        {
            _sfxPlayer.Play("Assets/pacman-art/sounds/pacman-eatghost/pacman_eatghost.wav");
        }
        
        public void PlayIntermission()
        {
            _sfxPlayer.Play("Assets/pacman-art/sounds/pacman-intermission/pacman_intermission.wav");
        }
    }
}