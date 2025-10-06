using Microsoft.EntityFrameworkCore;
using NationalPark1.Data;
using NationalPark1.Models;
using NationalPark1.Repository.IRepository;

namespace NationalPark1.Repository
{
    public class NationalParkRepository : INationalParkRepository
    {
        private readonly Applicationdbncontext _context;
        public NationalParkRepository(Applicationdbncontext context)
        {
            _context = context;
        }
        public bool CreateNationalPark(NationalPark nationalPark)
        {
            _context.NationalParks.Add(nationalPark);
            return save();
        }

        public bool DeleteNationalPark(NationalPark nationalPark)
        {
            _context.NationalParks.Remove(nationalPark);
            return save();
        }

        public NationalPark GetNationalPark(int nationalParkId)
        {
            return _context.NationalParks.Find(nationalParkId);
        }

        public ICollection<NationalPark> GetNationalParks()
        {
            return _context.NationalParks.ToList(); 
        }

        public bool NationalParkExists(int nationalParkId)
        {
            return _context.NationalParks.Any(np=>np.Id == nationalParkId);
        }

        public bool NationalParkExists(string nationalParkName)
        {
            return _context.NationalParks.Any(np=>np.Name == nationalParkName);
        }

        public bool save()
        {
            return _context.SaveChanges()==1?true:false;
        }

        public bool UpdateNationalPark(NationalPark nationalPark)
        {
            _context.NationalParks.Update(nationalPark);
            return save();
        }
    }
}
