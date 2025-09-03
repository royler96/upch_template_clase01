using System;
using System.Collections.Generic;
using Amazon.Lambda.Core;
using Amazon.Lambda.APIGatewayEvents;
using Newtonsoft.Json;
using AwsDotnetCsharp.Providers.Repositories;
using Microsoft.Extensions.DependencyInjection;
using AwsDotnetCsharp.Providers.Service;
using System.Threading.Tasks;
using System.Linq;
using AwsDotnetCsharp.Entity;
using Newtonsoft.Json.Linq;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(
typeof(Amazon.Lambda.Serialization.Json.JsonSerializer))]

namespace AwsDotnetCsharp
{
    public class Handler
    {
        private readonly ITemplateService _service;
        private readonly ITemplateRepository _repository;
        public Handler() : this(null)
        {

        }
        internal Handler(ITemplateRepository repository = null,
        ITemplateService service = null)
        {
            Startup.ConfigureServices();
            _repository = repository ?? Startup.Services.GetRequiredService<ITemplateRepository>();
            _service = service ?? Startup.Services.GetRequiredService<ITemplateService>();            
        }
        public async Task<APIGatewayProxyResponse> ListadoTramites(APIGatewayProxyRequest request, ILambdaContext context)
        {
             /*if (!ValidateAccess(request, context, new List<AccesoRequest>() {
                new AccesoRequest() { key = "mantproyinvest-lectura", value = "mantproyinvest-lectura" }                
                }))
            {
                return CreateResponseObject(new { Message = "No tiene acceso al recurso." }, 403);
            }*/

            LogMessage(context, JsonConvert.SerializeObject(request));
           
            var AuthorizerObject = JObject.Parse(JsonConvert.SerializeObject(request.RequestContext.Authorizer));

            var respuestaService = await _service.ListadoTramites(context, _repository, AuthorizerObject["id_usuario"].ToString());

            if (respuestaService.codigo_respuesta == 200) {
                return CreateResponseObject(new {
                    codigo = respuestaService.codigo_respuesta, 
                    mensaje = respuestaService.mensaje_respuesta,
                    respuestaService.data }, respuestaService.codigo_respuesta);
            } else {
                return CreateResponseObject(new {
                    codigo = respuestaService.codigo_respuesta, 
                    mensaje = respuestaService.mensaje_respuesta
                    }, 
                    respuestaService.codigo_respuesta);
            }            
        }        
        public async Task<APIGatewayProxyResponse> ListadoPersonas(APIGatewayProxyRequest request, ILambdaContext context)
        {
             /*if (!ValidateAccess(request, context, new List<AccesoRequest>() {
                new AccesoRequest() { key = "mantproyinvest-lectura", value = "mantproyinvest-lectura" }                
                }))
            {
                return CreateResponseObject(new { Message = "No tiene acceso al recurso." }, 403);
            }*/

            LogMessage(context, JsonConvert.SerializeObject(request));

            int page_num = Convert.ToInt32(request.QueryStringParameters["page_num"] ?? "1");
            int page_size = Convert.ToInt32(request.QueryStringParameters["page_size"] ?? "10");
            string filter_ape_paterno = request.QueryStringParameters["filter_ape_paterno"] ?? "";
            
            var AuthorizerObject = JObject.Parse(JsonConvert.SerializeObject(request.RequestContext.Authorizer));

            var respuestaService = await _service.ListadoPersonas(context, _repository, AuthorizerObject["id_usuario"].ToString(), page_num, page_size, filter_ape_paterno);

            if (respuestaService.codigo_respuesta == 200) {
                return CreateResponseObject(new {
                    codigo = respuestaService.codigo_respuesta, 
                    mensaje = respuestaService.mensaje_respuesta,
                    respuestaService.data }, respuestaService.codigo_respuesta);
            } else {
                return CreateResponseObject(new {
                    codigo = respuestaService.codigo_respuesta, 
                    mensaje = respuestaService.mensaje_respuesta
                    }, 
                    respuestaService.codigo_respuesta);
            }            
        }     
        public async Task<APIGatewayProxyResponse> ListadoUnidades(APIGatewayProxyRequest request, ILambdaContext context)
        {
             /*if (!ValidateAccess(request, context, new List<AccesoRequest>() {
                new AccesoRequest() { key = "mantproyinvest-lectura", value = "mantproyinvest-lectura" }                
                }))
            {
                return CreateResponseObject(new { Message = "No tiene acceso al recurso." }, 403);
            }*/

            LogMessage(context, JsonConvert.SerializeObject(request));
            
            var AuthorizerObject = JObject.Parse(JsonConvert.SerializeObject(request.RequestContext.Authorizer));

            var respuestaService = await _service.ListadoUnidades(context, _repository, AuthorizerObject["id_usuario"].ToString());

            if (respuestaService.codigo_respuesta == 200) {
                return CreateResponseObject(new {
                    codigo = respuestaService.codigo_respuesta, 
                    mensaje = respuestaService.mensaje_respuesta,
                    respuestaService.data }, respuestaService.codigo_respuesta);
            } else {
                return CreateResponseObject(new {
                    codigo = respuestaService.codigo_respuesta, 
                    mensaje = respuestaService.mensaje_respuesta
                    }, 
                    respuestaService.codigo_respuesta);
            }            
        }    
        void LogMessage(ILambdaContext ctx, string msg)
        {
            ctx.Logger.LogLine(
                string.Format("{0}:{1} - {2}",
                    ctx.AwsRequestId,
                    ctx.FunctionName,
                    msg));
        }
        APIGatewayProxyResponse CreateResponseObject(Object result, int statusCodeResponse)
        {
            string body = (result != null) ?
                JsonConvert.SerializeObject(result) : string.Empty;

            return new APIGatewayProxyResponse
            {
                StatusCode = statusCodeResponse,
                Body = body,
                Headers = new Dictionary<string, string>
                {
                    { "Content-Type", "application/json" },
                    { "Access-Control-Allow-Origin", Environment.GetEnvironmentVariable("CORS_ROUTES") }
                }
            };
        }

        private bool ValidateAccess(APIGatewayProxyRequest request, ILambdaContext ctx,
            List<AccesoRequest> permisos)
        {
            int validado = 0;
            if (request.RequestContext.Authorizer != null
            && request.RequestContext.Authorizer.Claims != null)
            {
                var AuthorizerObject = JObject.Parse(JsonConvert.SerializeObject(request.RequestContext.Authorizer));

                foreach (var x in JObject.Parse(AuthorizerObject["claims"].ToString()))
                {
                    string name = x.Key;
                    string value = x.Value.ToString();
                    if (permisos.Any(x => x.key == name && x.value == value))
                    {
                        validado++;
                    }
                }
            }
            return validado > 0;
        }
    }



}

