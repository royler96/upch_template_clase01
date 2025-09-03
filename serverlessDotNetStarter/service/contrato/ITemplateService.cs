using AwsDotnetCsharp.Entity;
using AwsDotnetCsharp.Providers.Repositories;
using Amazon.Lambda.Core;
using System.Threading.Tasks;

namespace AwsDotnetCsharp.Providers.Service
{
    public interface ITemplateService
    {
       Task<ListaTramitesResponse> ListadoTramites(ILambdaContext contextLambda, 
        ITemplateRepository _repository, string id_usuario);
        Task<ListaPersonaResponse> ListadoPersonas(ILambdaContext contextLambda, ITemplateRepository _repository, string id_usuario,
        int page_num, int page_size, string filter_ape_paterno);
        Task<ListaUnidadesResponse> ListadoUnidades(ILambdaContext contextLambda, 
        ITemplateRepository _repository, string id_usuario);
    }    
}