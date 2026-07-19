namespace SurveyBasket.Api.Services
{
    public interface IPollService
    {
        IEnumerable<poll> GetAll();

        poll? GetById(int id);

        poll Add(poll poll);
        bool Update(int id, poll poll);
        bool Delete(int id);
        

    }
}
