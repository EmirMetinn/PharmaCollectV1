using FluentValidation;
using PharmaCollectV1.BL.DTOs;

namespace PharmaCollectV1.BL.Validators
{
    public class EczaneValidator : AbstractValidator<EczaneDTO>
    {
        public EczaneValidator()
        {
            RuleFor(x => x.EczaneAdi)
                .NotEmpty().WithMessage("Eczane adı zorunludur")
                .Length(2, 100).WithMessage("Eczane adı 2-100 karakter arasında olmalıdır")
                .Matches(@"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$").WithMessage("Eczane adı sadece harf içerebilir");

            RuleFor(x => x.SahipAdSoyad)
                .NotEmpty().WithMessage("Sahip adı soyadı zorunludur")
                .Length(2, 50).WithMessage("Sahip adı soyadı 2-50 karakter arasında olmalıdır")
                .Matches(@"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$").WithMessage("Sahip adı soyadı sadece harf içerebilir");

            RuleFor(x => x.Telefon)
                .NotEmpty().WithMessage("Telefon numarası zorunludur")
                .Matches(@"^(\+90|0)?[5][0-9]{9}$").WithMessage("Geçerli bir Türkiye telefon numarası giriniz");

            RuleFor(x => x.Adres)
                .NotEmpty().WithMessage("Adres zorunludur")
                .Length(10, 200).WithMessage("Adres 10-200 karakter arasında olmalıdır");

            RuleFor(x => x.EPosta)
                .NotEmpty().WithMessage("E-posta adresi zorunludur")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz");

            RuleFor(x => x.IlceId)
                .GreaterThan(0).WithMessage("Geçerli bir ilçe seçiniz");

            RuleFor(x => x.Bakiye)
                .GreaterThanOrEqualTo(0).WithMessage("Bakiye negatif olamaz")
                .LessThanOrEqualTo(1000000).WithMessage("Bakiye 1.000.000 TL'den fazla olamaz");

            RuleFor(x => x.TicketAdet)
                .GreaterThanOrEqualTo(0).WithMessage("Ticket adedi negatif olamaz")
                .LessThanOrEqualTo(10000).WithMessage("Ticket adedi 10.000'den fazla olamaz");

            //RuleFor(x => x.)
            //    .Must(x => x == "Standart" || x == "Premium" || string.IsNullOrEmpty(x))
            //    .WithMessage("Üyelik tipi 'Standart' veya 'Premium' olmalıdır");

            //When(x => x.UyelikTipi == "Premium", () =>
            //{
            //    RuleFor(x => x.PremiumBaslangic)
            //        .NotNull().WithMessage("Premium başlangıç tarihi zorunludur");

            //    RuleFor(x => x.PremiumBitis)
            //        .NotNull().WithMessage("Premium bitiş tarihi zorunludur")
            //        .GreaterThan(x => x.PremiumBaslangic).WithMessage("Premium bitiş tarihi başlangıç tarihinden sonra olmalıdır");
            //});
        }
    }


} 