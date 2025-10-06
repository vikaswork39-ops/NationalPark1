using NationalPark1.Models;

namespace NationalPark1.Repository.IRepository
{
    public interface ITrailRepository
    {
        ICollection<Trail> GetTrails();
        Trail GetTrail(int trailid);
        bool TrailExists(int trailid);
        bool TrailExists(string trailName);
        bool CreateTrail(Trail trail);
        bool UpdateTrail(Trail trail);
        bool DeleteTrail(Trail trail);
        bool save();
        ICollection<Trail> GetTrailsInNationalPark(int nationalPark);
    }
}
