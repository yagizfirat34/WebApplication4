namespace WebApplication4.Models
{
    public static class UserStore
    {
        private static List<Kullanıcı> _kullanıcılar = new List<Kullanıcı>();
        private static int _nextId = 1;

        public static List<Kullanıcı> GetAllUsers()
        {
            return _kullanıcılar;
        }

        public static Kullanıcı GetUserByUsername(string kullanıcıAdı)
        {
            return _kullanıcılar.FirstOrDefault(k => k.KullanıcıAdı == kullanıcıAdı);
        }

        public static Kullanıcı GetUserByEmail(string email)
        {
            return _kullanıcılar.FirstOrDefault(k => k.Email == email);
        }

        public static bool AddUser(Kullanıcı kullanıcı)
        {
            if (GetUserByUsername(kullanıcı.KullanıcıAdı) != null)
                return false;

            if (GetUserByEmail(kullanıcı.Email) != null)
                return false;

            kullanıcı.Id = _nextId++;
            _kullanıcılar.Add(kullanıcı);
            return true;
        }

        public static Kullanıcı ValidateUser(string kullanıcıAdı, string şifre)
        {
            return _kullanıcılar.FirstOrDefault(k => 
                k.KullanıcıAdı == kullanıcıAdı && k.Şifre == şifre);
        }
    }
}
