using JustPOS.Api.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace JustPOS.Api.Swagger
{
    // Documents the responses of every endpoint in Swagger
    public class ErrorResponsesFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var schema = context.SchemaGenerator.GenerateSchema(typeof(ApiResponse), context.SchemaRepository);

            var methodAttributes = context.MethodInfo.GetCustomAttributes(true);

            var authorize = methodAttributes
                .Concat(context.MethodInfo.DeclaringType!.GetCustomAttributes(true))
                .OfType<AuthorizeAttribute>()
                .ToList();

            // Success is 200 with a message, unless the endpoint declares something else
            if (!methodAttributes.OfType<ProducesResponseTypeAttribute>().Any())
            {
                operation.Responses?.Remove("200");
                Add("200", "Success");
            }

            Add("400", "Invalid input");

            if (authorize.Count > 0)
            {
                // A role check fails in the middleware, which sends no body
                var checksRole = authorize.Any(attribute => attribute.Roles is not null);

                Add("401", "Not logged in", hasBody: false);
                Add("403", "Not allowed", hasBody: !checksRole);
                Add("404", "Not found");
                Add("409", "Already exists");
            }
            else
            {
                Add("401", "Unauthorized");

                // An endpoint that creates something can find that it already exists
                if (methodAttributes.OfType<ProducesResponseTypeAttribute>()
                    .Any(attribute => attribute.StatusCode == StatusCodes.Status201Created))
                {
                    Add("409", "Already exists");
                }
            }

            void Add(string code, string description, bool hasBody = true)
            {
                operation.Responses ??= new OpenApiResponses();

                // Keeps anything an endpoint has declared itself
                if (operation.Responses.ContainsKey(code))
                    return;

                var response = new OpenApiResponse { Description = description };

                if (hasBody)
                {
                    response.Content = new Dictionary<string, OpenApiMediaType>
                    {
                        ["application/json"] = new OpenApiMediaType { Schema = schema }
                    };
                }

                operation.Responses.Add(code, response);
            }
        }
    }
}