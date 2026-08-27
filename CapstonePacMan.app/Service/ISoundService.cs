namespace CapstonePacMan.app.Services
{
    public interface ISoundService
    {
        void PlayBeginning();
        void PlayChomp();
        void PlayDeath();
        void PlayEatFruit();
        void PlayEatGhost();
        void PlayIntermission();
    }
}

