using Jumelo.Model;

namespace Jumelo.Utils.Services
{
    public class HorlogeSysteme : IHorloge
    {
        public DateTime Maintenant => DateTime.Now;
    }
}
