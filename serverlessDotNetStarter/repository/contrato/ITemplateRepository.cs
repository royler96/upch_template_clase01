using AwsDotnetCsharp.Models.Context;
using AwsDotnetCsharp.Entity;
using Amazon.Lambda.Core;

namespace AwsDotnetCsharp.Providers.Repositories
{
    public interface ITemplateRepository
    {
        ListaTramitesResponse ListadoTramites(ILambdaContext contextLambda, string connString, string id_usuario);
        ListaPersonaResponse ListadoPersonas(ILambdaContext contextLambda, string connString, int page_num,
        int page_size, string filter_ape_paterno);
        ListaUnidadesResponse ListadoUnidades(ILambdaContext contextLambda, string connString, string id_usuario);
    }
}