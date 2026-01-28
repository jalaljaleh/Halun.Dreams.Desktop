using Halun.Dreams.Net;

namespace Halun.Dreams.Data
{

    public class DataClient
    {
        private readonly IDreamsClient _client;
        public UserProfile Me { get; private set; }

        public DataClient()
        {
            _client = new DreamsClient();

        }
    }
}
