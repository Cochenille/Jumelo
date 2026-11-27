namespace Jumelo.Model
{
    public class ResultatOperation
    {
        private ResultatOperation(IReadOnlyList<string> erreurs)
        {
            Erreurs = erreurs;
        }

        public IReadOnlyList<string> Erreurs { get; }

        public bool EstReussie => Erreurs.Count == 0;

        public static ResultatOperation Reussite() => new(Array.Empty<string>());

        public static ResultatOperation Echec(params string[] erreurs) => new(erreurs);

        public static ResultatOperation Echec(IReadOnlyList<string> erreurs) => new(erreurs);
    }
}
