using ApiProjeKampi.WebApi.Entities;
using FluentValidation;

namespace ApiProjeKampi.WebApi.ValidationRules
{
    public class ProductValidator:AbstractValidator<Product>
    {
        public ProductValidator()
        {
            RuleFor(x => x.ProductName).NotEmpty().WithMessage("Ürün adını boş geçmeyin");
            RuleFor(x => x.ProductName).MinimumLength(2).WithMessage("En Az 2 karakter girişi yapın!");
            RuleFor(x => x.ProductName).MaximumLength(50).WithMessage("En fazla 50 karakter girişi yapın!");

            RuleFor(x => x.Price).NotEmpty().WithMessage("Üürn fiyatı boş geçilemez").GreaterThan(0).WithMessage("Negatif " +
                "Sayı Girişi Yapılamaz").LessThan(1000).WithMessage("Ürün Fiyatı Bu Kadar Yüksek Olamaz");
            RuleFor(x => x.ProductDescription).NotEmpty().WithMessage("Ürün açıklaması girin");
        }
    }
}
