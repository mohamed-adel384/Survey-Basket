namespace SurveyBasket.Api.Services
{
    public class PollService: IPollService
    {
        private static readonly List<poll> _polls = [
           new poll { Id = 1, Title = "Poll 1", Description = "Description for Poll 1" },
            new poll { Id = 2, Title = "Poll 2", Description = "Description for Poll 2" },
            ];

       

        public IEnumerable<poll> GetAll()
        {
            return _polls;
        }
        public poll? GetById(int id)
        {
            var poll = _polls.SingleOrDefault(p => p.Id == id);
            return poll;
        }

        public poll Add(poll poll)
        {
            poll.Id = _polls.Count + 1;
            _polls.Add(poll);
            return poll;
        }

        public bool Update(int id, poll poll)
        {
            var currentPoll = GetById(id);
            if (currentPoll is null)  
                return false;
            currentPoll.Title = poll.Title;
            currentPoll.Description = poll.Description;
            return true;
        }

        public bool Delete(int id)
        {
            var poll = GetById(id);
            if (poll is null)
                return false;
            _polls.Remove(poll);
            return true;
        }
    }
}
