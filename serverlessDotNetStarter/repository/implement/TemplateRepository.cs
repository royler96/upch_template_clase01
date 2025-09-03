using System.Linq;
using AwsDotnetCsharp.Entity;
using System;
using Amazon.Lambda.Core;
using Newtonsoft.Json;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Net;
using Npgsql;
using Dapper;
using Oracle.ManagedDataAccess.Client;
using Dapper.Oracle;
using System.Collections.Generic;
using System.Reflection;

namespace AwsDotnetCsharp.Providers.Repositories
{
    public class TemplateRepository : ITemplateRepository
    {
        public ListaTramitesResponse ListadoTramites(ILambdaContext contextLambda, string connString, string id_usuario)
        {
            try
            {
                using (IDbConnection dbConnection = new SqlConnection(connString))
                {
                    dbConnection.Open();

                    var parameters = new DynamicParameters();
                    parameters.Add("id_usuario", id_usuario);

                    // Utiliza Dapper para ejecutar la consulta almacenada
                    var resultado = dbConnection.Query<ItemTramiteResponse>(
                        "SP_PORTALNOTAS_MODTRAMITES_LISTAR_TRAMITES",
                        parameters,
                        commandType: CommandType.StoredProcedure
                    ).ToList();
                    
                    return new ListaTramitesResponse()
                    {
                        data = resultado,
                        codigo_respuesta = (int)HttpStatusCode.OK,
                        mensaje_respuesta = "Datos obtenidos."
                    };                    
                }                

            }
            catch (Exception ex)
            {
                LogMessage(contextLambda, "Error invocacion bd SP_PORTALNOTAS_MODTRAMITES_LISTAR_TRAMITES: " + ex.Message, "LogError");
                LogMessage(contextLambda, "Error invocacion bd SP_PORTALNOTAS_MODTRAMITES_LISTAR_TRAMITES cambio test: " + ex.Message, "LogError");
                LogMessage(contextLambda, JsonConvert.SerializeObject(ex), "LogError");
                
                return new ListaTramitesResponse()
                {                    
                    codigo_respuesta = (int)HttpStatusCode.InternalServerError,
                    mensaje_respuesta = "Error al obtener el listado de tramites."
                };
            }
        }
        public ListaPersonaResponse ListadoPersonas(ILambdaContext contextLambda, string connString, int page_num,
        int page_size, string filter_ape_paterno) {
             try
            {
                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    var personas = conn.Query<ItemPersonaResponse>(
                        "SELECT * FROM acad.get_personas_paginadas(@page_num, @page_size, @filter_ape_paterno)",
                        new { page_num = page_num, page_size = page_size, filter_ape_paterno = filter_ape_paterno }
                    );
 
                    return new ListaPersonaResponse()
                    {
                        data = personas?.ToList(),
                        codigo_respuesta = (int)HttpStatusCode.OK,
                        mensaje_respuesta = "Datos obtenidos."
                    };
                }
            }
            catch (NpgsqlException ex)
            {
                LogMessage(contextLambda, "Error invocacion bd acad.get_personas_paginadas (1): " + ex.Message, "LogError");
                LogMessage(contextLambda, JsonConvert.SerializeObject(ex), "LogError");
                return new ListaPersonaResponse()
                {                    
                    codigo_respuesta = (int)HttpStatusCode.InternalServerError,
                    mensaje_respuesta = "Error al obtener el listado de personas. (1)"
                };
            }
            catch (Exception ex)
            {
                LogMessage(contextLambda, "Error invocacion bd acad.get_personas_paginadas (2): " + ex.Message, "LogError");
                LogMessage(contextLambda, JsonConvert.SerializeObject(ex), "LogError");
                return new ListaPersonaResponse()
                {                    
                    codigo_respuesta = (int)HttpStatusCode.InternalServerError,
                    mensaje_respuesta = "Error al obtener el listado de personas. (2)"
                };
            }
        }
        
        public ListaUnidadesResponse ListadoUnidades(ILambdaContext contextLambda, string connString, string id_usuario)
        {
            try
            {
                using (IDbConnection dbConnection = new OracleConnection(connString))
                {
                    dbConnection.Open();

                    // Crear parámetros con mapeo de tipo explícito
                    var parameters = new OracleDynamicParameters();
                    parameters.Add("id_usuario", id_usuario, OracleMappingType.Varchar2, ParameterDirection.Input);
                    parameters.Add("CUR_OUT", dbType: OracleMappingType.RefCursor, direction: ParameterDirection.Output);

                    // Ejecutar el procedimiento almacenado
                    using (var reader = dbConnection.ExecuteReader("sinu.obtener_unidades_por_usuario", parameters, commandType: CommandType.StoredProcedure))
                    {
                        var resultados = new List<ItemUnidadResponse>();

                        while (reader.Read())
                        {
                            var item = new ItemUnidadResponse
                            {
                                COD_UNIDAD = reader["COD_UNIDAD"] != null ? reader["COD_UNIDAD"].ToString() : null,
                                ID_DEPENDENCIA = Convert.ToInt32(reader["ID_DEPENDENCIA"] != null ? reader["ID_DEPENDENCIA"].ToString() : "0"),
                                NOM_UNIDAD = reader["NOM_UNIDAD"] != null ? reader["NOM_UNIDAD"].ToString() : null,
                            };
                            resultados.Add(item);
                        }

                        return new ListaUnidadesResponse()
                        {
                            data = resultados,
                            codigo_respuesta = (int)HttpStatusCode.OK,
                            mensaje_respuesta = "Datos obtenidos."
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                LogMessage(contextLambda, "Error invocacion bd OBTENER_UNIDADES_POR_USUARIO: " + ex.Message, "LogError");
                LogMessage(contextLambda, JsonConvert.SerializeObject(ex), "LogError");
                return new ListaUnidadesResponse()
                {                    
                    codigo_respuesta = (int)HttpStatusCode.InternalServerError,
                    mensaje_respuesta = "Error al obtener el listado de unidades" 
                };
            }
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