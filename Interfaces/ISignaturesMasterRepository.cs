using HRManagement.API.Models;
using HRManagement.API.Models.Common;
using HRManagement.API.Models.Training;
using YourProject.Models;


namespace HRManagement.API.Interfaces
{
    public interface ISignaturesMasterRepository
    {
        Task<ApiResponse<dynamic>> SaveSignatureAsync(
            SignaturesMasterModel model
        );

        Task<ApiResponse<dynamic>> GetSignaturesAsync(
    GetSignaturesMasterRequest request);
    }
}