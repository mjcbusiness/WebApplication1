using FluentValidation;
using FluentValidation.AspNetCore;
using WebApplication1.Models.Dtos.Requests;
using WebApplication1.Models.Validators;
using WebApplication1.Services.Implementations;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ITokenService, TokenService>();

            return services;
        }
        public static IServiceCollection AddValidators(this IServiceCollection services)
        {
            services.AddFluentValidationAutoValidation();

            services.AddScoped<IValidator<ProductRequestDto>, ProductRequestDtoValidator>();

            return services;
        }
        
    }
}
