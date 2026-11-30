using CarePlus.API.Models.MedicineBatch;

namespace CarePlus.API.Repository.Interface
{
    public interface IMedicineBatchRepository
    {
        Task<string> CreateMedicineBatchAsync(MedicineBatch medicineBatch);
        Task<MedicineBatch?> GetMedicineBatchByIdAsync(string batchId);
        Task<List<MedicineBatch>> GetAllMedicineBatchesAsync();
        /// <summary>Returns tracked batches in expiry order and locks them until the caller's transaction ends.</summary>
        Task<List<MedicineBatch>> GetAvailableBatchesForUpdateAsync(
            string medicineId, DateTime availableAt, CancellationToken cancellationToken = default);
        Task<bool> UpdateMedicineBatchAsync(MedicineBatch medicineBatch);
    }
}
