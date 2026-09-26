using System.Data;
using Dapper;
using HRManagement.API.Data;
using HRManagement.API.Interfaces;

namespace HRManagement.API.Repository
{
    public class AnnouncementRepository : IAnnouncementRepository
    {
        private readonly DapperContext _context;

        public AnnouncementRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<dynamic> SaveAnnouncementAsync(AnnouncementRequest request)
        {
            using var connection = _context.CreateConnection();
            var parameters = new DynamicParameters();

            parameters.Add("@AnnouncementId", request.AnnouncementId);
            parameters.Add("@CompanyId", request.CompanyId);
            parameters.Add("@BranchId", request.BranchId);
            parameters.Add("@Title", request.Title);
            parameters.Add("@Description", request.Description);
            parameters.Add("@AnnouncementType", request.AnnouncementType);
            parameters.Add("@PublishDate", request.PublishDate);
            parameters.Add("@ExpiryDate", request.ExpiryDate);
            parameters.Add("@CreatedBy", request.CreatedBy);
            parameters.Add("@ModifiedBy", request.ModifiedBy);

            return await connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_SaveAnnouncementApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<dynamic> GetAnnouncementAsync(GetAnnouncementRequest request)
        {
            using var connection = _context.CreateConnection();
            var parameters = new DynamicParameters();

            parameters.Add("@CompanyId", request.CompanyId);
            parameters.Add("@BranchId", request.BranchId);
            parameters.Add("@AnnouncementId", request.AnnouncementId);
            parameters.Add("@FromDate", request.FromDate);
            parameters.Add("@ToDate", request.ToDate);

            var result = await connection.QueryAsync<dynamic>(
                "SP_GetAnnouncementApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result.ToList();
        }

        public async Task<dynamic> DeleteAnnouncementAsync(int announcementId, int? modifiedBy)
        {
            using var connection = _context.CreateConnection();
            var parameters = new DynamicParameters();

            parameters.Add("@AnnouncementId", announcementId);
            parameters.Add("@ModifiedBy", modifiedBy);

            return await connection.QueryFirstOrDefaultAsync<dynamic>(
                "SP_DeleteAnnouncementApp",
                parameters,
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
