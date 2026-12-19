using Assignment.Data;
using Assignment.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Assignment.Services
{
    public class TelemetryRepository : ITelemetryRepository
    {
        private readonly ApplicationDbContext _context;

        public TelemetryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<TelemetryData> GetAll()
        {
            return _context.TelemetryData.ToList();
        }

        public TelemetryData GetById(int id)
        {
            return _context.TelemetryData.Find(id);
        }

        public void Add(TelemetryData data)
        {
            _context.TelemetryData.Add(data);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
