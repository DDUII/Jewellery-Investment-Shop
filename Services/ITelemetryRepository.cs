using Assignment.Models;

namespace Assignment.Services
{
    
        public interface ITelemetryRepository
        {
            IEnumerable<TelemetryData> GetAll();
            TelemetryData GetById(int id);
            void Add(TelemetryData data);
            void Save();
        }
    

}
