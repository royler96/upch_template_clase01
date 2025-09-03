using AwsDotnetCsharp.Models.Context;
using AwsDotnetCsharp.Providers.Repositories;
using AwsDotnetCsharp.Entity;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using Amazon;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using System.Net;

namespace AwsDotnetCsharp.Providers.Service
{
    public class TemplateService : ITemplateService
    {
        public async Task<ListaTramitesResponse> ListadoTramites(ILambdaContext contextLambda, 
        ITemplateRepository _repository, string id_usuario)
        {
            try
            {
                string secretoBDSQLServer = await GetSecretBDSQLServerPortalNotas();
                return await Task.FromResult(_repository.ListadoTramites(contextLambda, secretoBDSQLServer, id_usuario));                
            }
            catch (Exception ex)
            {
                LogMessage(contextLambda, $"Error listado de tramites usuario: {id_usuario}: {ex.Message}", "LogError");
                LogMessage(contextLambda, JsonConvert.SerializeObject(ex), "LogError");
                return new ListaTramitesResponse()
                {                    
                    codigo_respuesta = (int)HttpStatusCode.InternalServerError,
                    mensaje_respuesta = "Error al obtener el listado de tramites."
                };
            }
        }
        public async Task<ListaPersonaResponse> ListadoPersonas(ILambdaContext contextLambda, ITemplateRepository _repository, string id_usuario,
         int page_num,
        int page_size, string filter_ape_paterno)
        {
            try
            {
                string secretoBDPostgreSQL = await GetSecretBDPostgreSQLPortalNotas();                  

                return await Task.FromResult(_repository.ListadoPersonas(contextLambda, secretoBDPostgreSQL, page_num,
                    page_size, filter_ape_paterno));
            }
            catch (Exception ex)
            {
                LogMessage(contextLambda, $"Error listado de personas usuario {id_usuario}: {ex.Message}", "LogError");
                LogMessage(contextLambda, JsonConvert.SerializeObject(ex), "LogError");
                return new ListaPersonaResponse()
                {                    
                    codigo_respuesta = (int)HttpStatusCode.InternalServerError,
                    mensaje_respuesta = "Error al obtener el listado de personas."
                };
            }
        }
        public async Task<ListaUnidadesResponse> ListadoUnidades(ILambdaContext contextLambda, 
        ITemplateRepository _repository, string id_usuario)
        {
            try
            {
                string secretoBDOracle= await GetSecretBDOraclePortalNotas();
                return await Task.FromResult(_repository.ListadoUnidades(contextLambda, secretoBDOracle, id_usuario));                
            }
            catch (Exception ex)
            {
                LogMessage(contextLambda, $"Error listado de unidades, usuario: {id_usuario}: {ex.Message}", "LogError");
                LogMessage(contextLambda, JsonConvert.SerializeObject(ex), "LogError");
                return new ListaUnidadesResponse()
                {                    
                    codigo_respuesta = (int)HttpStatusCode.InternalServerError,
                    mensaje_respuesta = "Error al obtener el listado de unidades."
                };
            }
        }
        static async Task<string> GetSecretBDSQLServerPortalNotas()
        {
            string secretName = Environment.GetEnvironmentVariable("SECRET_NAME_BD_SQLSERVER");
            string region = Environment.GetEnvironmentVariable("SECRET_NAME_BD_SQLSERVER_REGION");

            IAmazonSecretsManager client = new AmazonSecretsManagerClient(RegionEndpoint.GetBySystemName(region));

            GetSecretValueRequest request = new GetSecretValueRequest
            {
                SecretId = secretName,
                VersionStage = "AWSCURRENT", // VersionStage defaults to AWSCURRENT if unspecified.
            };

            GetSecretValueResponse response;

            try
            {
                response = await client.GetSecretValueAsync(request);
            }
            catch (Exception e)
            {                
                throw e;
            }

            var secret = JsonConvert.DeserializeObject<SecretStringResponse>(response.SecretString);
            return secret.connection_sqlserver;
        }
        
        static async Task<string> GetSecretBDPostgreSQLPortalNotas()
        {
            string secretName = Environment.GetEnvironmentVariable("SECRET_NAME_BD_POSTGRESQL");
            string region = Environment.GetEnvironmentVariable("SECRET_NAME_BD_POSTGRESQL_REGION");

            IAmazonSecretsManager client = new AmazonSecretsManagerClient(RegionEndpoint.GetBySystemName(region));

            GetSecretValueRequest request = new GetSecretValueRequest
            {
                SecretId = secretName,
                VersionStage = "AWSCURRENT", // VersionStage defaults to AWSCURRENT if unspecified.
            };

            GetSecretValueResponse response;

            try
            {
                response = await client.GetSecretValueAsync(request);
            }
            catch (Exception e)
            {                
                throw e;
            }

            var secret = JsonConvert.DeserializeObject<SecretStringResponse>(response.SecretString);
            return secret.connection_postgresql;
        }

        static async Task<string> GetSecretBDOraclePortalNotas()
        {
            string secretName = Environment.GetEnvironmentVariable("SECRET_NAME_BD_ORACLE");
            string region = Environment.GetEnvironmentVariable("SECRET_NAME_BD_ORACLE_REGION");

            IAmazonSecretsManager client = new AmazonSecretsManagerClient(RegionEndpoint.GetBySystemName(region));

            GetSecretValueRequest request = new GetSecretValueRequest
            {
                SecretId = secretName,
                VersionStage = "AWSCURRENT", // VersionStage defaults to AWSCURRENT if unspecified.
            };

            GetSecretValueResponse response;

            try
            {
                response = await client.GetSecretValueAsync(request);
            }
            catch (Exception e)
            {                
                throw e;
            }

            var secret = JsonConvert.DeserializeObject<SecretStringResponse>(response.SecretString);
            return secret.connection_oracle;
        }

        void LogMessage(ILambdaContext ctx, string msg, string tipo_error = "LogLine")
        {
            if (tipo_error == "LogLine") {
                ctx.Logger.LogLine(
                    string.Format("{0}:{1} - {2}",
                        ctx.AwsRequestId,
                        ctx.FunctionName,
                        msg));
            }
            if (tipo_error == "LogInformation") {
                ctx.Logger.LogInformation(
                    string.Format("{0}:{1} - {2}",
                        ctx.AwsRequestId,
                        ctx.FunctionName,
                        msg));
            }
            if (tipo_error == "LogError") {
                ctx.Logger.LogError(
                    string.Format("{0}:{1} - {2}",
                        ctx.AwsRequestId,
                        ctx.FunctionName,
                        msg));
            }
            if (tipo_error == "LogWarning") {
                ctx.Logger.LogWarning(
                    string.Format("{0}:{1} - {2}",
                        ctx.AwsRequestId,
                        ctx.FunctionName,
                        msg));
            }
            if (tipo_error == "LogDebug") {
                ctx.Logger.LogDebug(
                    string.Format("{0}:{1} - {2}",
                        ctx.AwsRequestId,
                        ctx.FunctionName,
                        msg));
            }
        }
    

      
    }

}