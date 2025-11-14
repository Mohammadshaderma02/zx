using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ZainEMPProtal.Filters
{
    public class FileUploadOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            // Check if the action has IFormFile parameters
            var fileParameters = context.MethodInfo.GetParameters()
                .Where(p => p.ParameterType == typeof(IFormFile) ||
                           p.ParameterType == typeof(IEnumerable<IFormFile>) ||
                           p.ParameterType == typeof(IFormFileCollection) ||
                           p.ParameterType == typeof(IFormFile[]))
                .ToList();

            if (!fileParameters.Any())
                return;

            // Remove the existing parameters from Swagger (they'll be in the request body)
            var parametersToRemove = operation.Parameters
                .Where(p => fileParameters.Any(fp => fp.Name == p.Name))
                .ToList();

            foreach (var param in parametersToRemove)
            {
                operation.Parameters.Remove(param);
            }

            // Create multipart/form-data request body
            operation.RequestBody = new OpenApiRequestBody
            {
                Required = true,
                Content = new Dictionary<string, OpenApiMediaType>
                {
                    ["multipart/form-data"] = new OpenApiMediaType
                    {
                        Schema = new OpenApiSchema
                        {
                            Type = "object",
                            Properties = new Dictionary<string, OpenApiSchema>(),
                            Required = new HashSet<string>()
                        }
                    }
                }
            };

            var formSchema = operation.RequestBody.Content["multipart/form-data"].Schema;

            // Add file parameters to the schema
            foreach (var fileParam in fileParameters)
            {
                var isArray = fileParam.ParameterType == typeof(IEnumerable<IFormFile>) ||
                             fileParam.ParameterType == typeof(IFormFileCollection) ||
                             fileParam.ParameterType == typeof(IFormFile[]);

                if (isArray)
                {
                    formSchema.Properties.Add(fileParam.Name!, new OpenApiSchema
                    {
                        Type = "array",
                        Items = new OpenApiSchema
                        {
                            Type = "string",
                            Format = "binary"
                        },
                        Description = "Upload multiple files"
                    });
                }
                else
                {
                    formSchema.Properties.Add(fileParam.Name!, new OpenApiSchema
                    {
                        Type = "string",
                        Format = "binary",
                        Description = "Upload a file"
                    });
                }

                formSchema.Required.Add(fileParam.Name!);
            }

            // Add other [FromForm] parameters
            var otherFormParameters = context.MethodInfo.GetParameters()
                .Where(p => p.GetCustomAttributes(typeof(FromFormAttribute), false).Any() &&
                           !fileParameters.Contains(p))
                .ToList();

            foreach (var param in otherFormParameters)
            {
                var paramType = param.ParameterType;
                var openApiType = "string";

                if (paramType == typeof(int) || paramType == typeof(int?))
                    openApiType = "integer";
                else if (paramType == typeof(bool) || paramType == typeof(bool?))
                    openApiType = "boolean";
                else if (paramType == typeof(decimal) || paramType == typeof(decimal?) ||
                         paramType == typeof(double) || paramType == typeof(double?) ||
                         paramType == typeof(float) || paramType == typeof(float?))
                    openApiType = "number";

                formSchema.Properties.Add(param.Name!, new OpenApiSchema
                {
                    Type = openApiType,
                    Description = param.Name
                });

                // Check if parameter is required (not nullable)
                if (!param.HasDefaultValue && !IsNullable(paramType))
                {
                    formSchema.Required.Add(param.Name!);
                }
            }

            // Remove other form parameters from the parameter list
            var otherParamsToRemove = operation.Parameters
                .Where(p => otherFormParameters.Any(op => op.Name == p.Name))
                .ToList();

            foreach (var param in otherParamsToRemove)
            {
                operation.Parameters.Remove(param);
            }
        }

        private static bool IsNullable(Type type)
        {
            return Nullable.GetUnderlyingType(type) != null ||
                   !type.IsValueType;
        }
    }
}