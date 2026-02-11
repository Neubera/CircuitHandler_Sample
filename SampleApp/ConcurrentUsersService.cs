namespace SampleApp
{
    public class ConcurrentUsersService
    {
        private int users;

        public event Action<int>? OnUsersChanged;

        public int Users
        {
            get => users;
            set
            {
                users = value;
                OnUsersChanged?.Invoke(value);
            }
        }
    }
}
