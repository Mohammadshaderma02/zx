using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;

namespace ZainEMPProtal.Models.SkillGapAnalysis
{
    /// <summary>
    /// Operation filter to handle file uploads in Swagger UI
    /// This filter automatically configures endpoints that use IFormFile parameters
    /// to display properly in the Swagger documentation with file upload capabilities
    /// </summary>
    public class FileUploadOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            // Find all parameters that are file types
            var fileParameters = context.MethodInfo.GetParameters()
                .Where(p => IsFileParameter(p.ParameterType))
                .ToList();

            // If no file parameters found, nothing to do
            if (!fileParameters.Any())
                return;

            // Check if this is a multipart/form-data endpoint
            var hasConsumesAttribute = context.MethodInfo
                .GetCustomAttributes<Microsoft.AspNetCore.Mvc.ConsumesAttribute>()
                .Any(attr => attr.ContentTypes.Contains("multipart/form-data"));

            if (!hasConsumesAttribute)
            {
                // If no explicit Consumes attribute, check if it's likely a file upload endpoint
                var isFileUploadEndpoint = fileParameters.Any() ||
                    context.MethodInfo.GetParameters().Any(p =>
                        p.GetCustomAttribute<Microsoft.AspNetCore.Mvc.FromFormAttribute>() != null);

                if (!isFileUploadEndpoint)
                    return;
            }

            // Clear existing parameters for file upload endpoints
            operation.Parameters?.Clear();

            // Create or update request body for multipart/form-data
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
                            Properties = new Dictionary<string, OpenApiSchema>()
                        }
                    }
                }
            };

            var schema = operation.RequestBody.Content["multipart/form-data"].Schema;

            // Add file parameter(s)
            foreach (var fileParam in fileParameters)
            {
                var paramName = fileParam.Name ?? "file";

                if (IsArrayFileParameter(fileParam.ParameterType))
                {
                    // Multiple files
                    schema.Properties[paramName] = new OpenApiSchema
                    {
                        Type = "array",
                        Items = new OpenApiSchema
                        {
                            Type = "string",
                            Format = "binary"
                        },
                        Description = "Upload multiple files"
                    };
                }
                else
                {
                    // Single file
                    schema.Properties[paramName] = new OpenApiSchema
                    {
                        Type = "string",
                        Format = "binary",
                        Description = GetFileDescription(fileParam)
                    };
                }

                // Mark as required if parameter is not nullable
                if (!IsNullableParameter(fileParam))
                {
                    schema.Required.Add(paramName);
                }
            }

            // Add any additional form parameters (non-file)
            var formParameters = context.MethodInfo.GetParameters()
                .Where(p => HasFromFormAttribute(p) && !IsFileParameter(p.ParameterType))
                .ToList();

            foreach (var formParam in formParameters)
            {
                var paramName = formParam.Name ?? "parameter";
                var paramType = GetOpenApiTypeForParameter(formParam.ParameterType);

                schema.Properties[paramName] = new OpenApiSchema
                {
                    Type = paramType.Type,
                    Format = paramType.Format,
                    Description = GetParameterDescription(formParam)
                };

                // Mark as required if parameter is not nullable and doesn't have a default value
                if (!IsNullableParameter(formParam) && !formParam.HasDefaultValue)
                {
                    schema.Required.Add(paramName);
                }
            }

            // Update operation tags and summary for better organization
            if (operation.Tags == null || !operation.Tags.Any())
            {
                operation.Tags = new List<OpenApiTag>
                {
                    new OpenApiTag { Name = "File Upload" }
                };
            }

            // Add file upload specific responses if not already present
            if (!operation.Responses.ContainsKey("400"))
            {
                operation.Responses["400"] = new OpenApiResponse
                {
                    Description = "Bad Request - Invalid file or file format"
                };
            }

            if (!operation.Responses.ContainsKey("413"))
            {
                operation.Responses["413"] = new OpenApiResponse
                {
                    Description = "Payload Too Large - File size exceeds limit"
                };
            }
        }

        /// <summary>
        /// Check if parameter type is a file type
        /// </summary>
        private static bool IsFileParameter(Type type)
        {
            return type == typeof(IFormFile) ||
                   type == typeof(IFormFile[]) ||
                   type == typeof(IEnumerable<IFormFile>) ||
                   type == typeof(List<IFormFile>) ||
                   type == typeof(ICollection<IFormFile>);
        }

        /// <summary>
        /// Check if parameter type is an array/collection of files
        /// </summary>
        private static bool IsArrayFileParameter(Type type)
        {
            return type == typeof(IFormFile[]) ||
                   type == typeof(IEnumerable<IFormFile>) ||
                   type == typeof(List<IFormFile>) ||
                   type == typeof(ICollection<IFormFile>);
        }

        /// <summary>
        /// Check if parameter has FromForm attribute
        /// </summary>
        private static bool HasFromFormAttribute(ParameterInfo parameter)
        {
            return parameter.GetCustomAttribute<Microsoft.AspNetCore.Mvc.FromFormAttribute>() != null;
        }

        /// <summary>
        /// Check if parameter is nullable
        /// </summary>
        private static bool IsNullableParameter(ParameterInfo parameter)
        {
            return parameter.ParameterType.IsGenericType &&
                   parameter.ParameterType.GetGenericTypeDefinition() == typeof(Nullable<>) ||
                   !parameter.ParameterType.IsValueType ||
                   parameter.HasDefaultValue;
        }

        /// <summary>
        /// Get description for file parameter
        /// </summary>
        private static string GetFileDescription(ParameterInfo parameter)
        {
            var paramName = parameter.Name ?? "file";

            if (IsArrayFileParameter(parameter.ParameterType))
            {
                return $"Upload multiple {paramName} files";
            }

            return parameter.Name?.ToLower() switch
            {
                "csv" or "csvfile" => "Upload CSV file for data import",
                "excel" or "excelfile" => "Upload Excel file for data import",
                "image" or "imagefile" => "Upload image file",
                "document" or "documentfile" => "Upload document file",
                _ => $"Upload {paramName} file"
            };
        }

        /// <summary>
        /// Get description for regular parameter
        /// </summary>
        private static string GetParameterDescription(ParameterInfo parameter)
        {
            return $"Form parameter: {parameter.Name}";
        }

        /// <summary>
        /// Convert .NET type to OpenAPI type information
        /// </summary>
        private static (string Type, string? Format) GetOpenApiTypeForParameter(Type type)
        {
            // Handle nullable types
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                type = type.GetGenericArguments()[0];
            }

            return type switch
            {
                Type t when t == typeof(string) => ("string", null),
                Type t when t == typeof(int) => ("integer", "int32"),
                Type t when t == typeof(long) => ("integer", "int64"),
                Type t when t == typeof(float) => ("number", "float"),
                Type t when t == typeof(double) => ("number", "double"),
                Type t when t == typeof(decimal) => ("number", "double"),
                Type t when t == typeof(bool) => ("boolean", null),
                Type t when t == typeof(DateTime) => ("string", "date-time"),
                Type t when t == typeof(DateOnly) => ("string", "date"),
                Type t when t == typeof(TimeOnly) => ("string", "time"),
                Type t when t == typeof(Guid) => ("string", "uuid"),
                Type t when t.IsEnum => ("string", null),
                _ => ("string", null) // Default fallback
            };
        }
    }
}
