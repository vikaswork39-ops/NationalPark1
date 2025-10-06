using Microsoft.EntityFrameworkCore;
using NationalPark1.Data;
using NationalPark1.Models;
using NationalPark1.Repository.IRepository;

namespace NationalPark1.Repository
{
    public class TrailRepository : ITrailRepository
    {
        private readonly Applicationdbncontext _context;
        public TrailRepository(Applicationdbncontext context)
        {
            _context = context;
        }
        public bool CreateTrail(Trail trail)
        {
            _context.Trails.Add(trail);
            return save();
        }

        public bool DeleteTrail(Trail trail)
        {
            _context.Trails.Remove(trail);
            return save();
        }

        public Trail GetTrail(int trailid)
        {
            return _context.Trails.Find(trailid);
        }

        public ICollection<Trail> GetTrails()
        {
            return _context.Trails.Include(t=>t.NationalPark).ToList();    
        }

        public ICollection<Trail> GetTrailsInNationalPark(int nationalPark)
        {
            return _context.Trails.Include(t=>t.NationalPark).Where(t=>t.NationalParkId == nationalPark).ToList();
        }

        public bool save()
        {
            return _context.SaveChanges()==1?true:false;
        }

        public bool TrailExists(int trailid)
        {
            return _context.Trails.Any(t=>t.Id == trailid);
        }

        public bool TrailExists(string trailName)
        {
            return _context.Trails.Any(t => t.Name == trailName);
        }

        public bool UpdateTrail(Trail trail)
        {
            _context.Trails.Update(trail);
            return save();
        }
    }
}
