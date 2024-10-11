using HairDresser.Classes;
using System.Data;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System;

namespace HairDresser.Services
{
    public class WorkerService
    {
        private readonly WorkerRepository _workerRepository;

        public WorkerService(SqlConnection connection)
        {
            _workerRepository = new WorkerRepository(connection);
        }

        public DataTable GetAllWorkers()
        {
            return  _workerRepository.GetAllWorkers();
        }

        public async Task<bool> AddWorkerAsync(Worker worker)
        {
            return await Task.Run(() => _workerRepository.AddWorker(worker));
        }

        public async Task<bool> UpdateWorkerAsync(Worker worker)
        {
            return await Task.Run(() => _workerRepository.UpdateWorker(worker));
        }

        public Worker GetWorkerById(int id)
        {
            return _workerRepository.GetWorkerById(id);
        }

        public async Task<bool> DeleteWorkerAsync(int id)
        {
            return await Task.Run(() => _workerRepository.DeleteWorker(id));
        }


        public DataTable GetNationalities()
        {
            return _workerRepository.GetNationalities();
        }
        public async Task<DataTable> GetAllTasks()
        {
            return await _workerRepository.GetAllTasksAsync();
        }
        public Task<DataTable> GetServesForDateTaskWorkerAsync(DateTime fromDate,DateTime toDate)
        {
            return _workerRepository.GetServesForDateTaskWorkerAsync(fromDate,toDate);
        }
        public async Task SaveWorkerTaskAsync(WorkerTask workerTask)
        {
            try
            {
                // يمكنك إضافة أي منطق أعمال هنا إذا لزم الأمر

                // استدعاء الدالة من WorkerRepository
                await _workerRepository.SaveWorkerTaskAsync(workerTask);
            }
            catch (Exception ex)
            {
                // التعامل مع الاستثناءات أو تسجيلها
                throw new Exception("خطأ أثناء حفظ مهمة العاملة.", ex);
            }
        }
        public async Task<DataTable> CounterTaskWorker(DateTime from ,DateTime to , int IdWorker, bool sortBy)
        {
            return await _workerRepository.CounterTaskWorkerAsync(from,to,IdWorker,sortBy);
        }
        public WorkerTask GetWorkerTaskById(int idworker, int idOrder)
        {
            return _workerRepository.GetTaskWorkerById(idworker, idOrder);
        }

        public async Task<bool> UpdateWorkerTaskAsync(WorkerTask workerTask)
        {
            return await Task.Run(() => _workerRepository.UpdateWorkerTask(workerTask));
        }

        public async Task<bool> DeleteWorkerTaskAsync(int idworker,int idOrder)
        {
            return await Task.Run(() => _workerRepository.DeleteWorkerTask(idworker , idOrder ));
        }
    }
}