using Microsoft.EntityFrameworkCore;
using Portal.Domain.Entities;

namespace Portal.Infrastructure.Persistence.Seeders
{
    public static class LookUpseeder
    {
        // Language seed Data
        public static readonly Guid EnglishLanguageId = Guid.Parse("A0000000-1111-0000-0000-000000000002");
        public static readonly Guid ArabicLanguageId = Guid.Parse("A0000000-1111-0000-0000-000000000001");
        
        // Payment Way seed Data
        public static readonly Guid PaybalID = Guid.Parse("B0000000-2222-0000-0000-000000000001");
        public static readonly Guid PaymobID = Guid.Parse("B0000000-2222-0000-0000-000000000002");

        // Currency seed Data
        public static readonly Guid UsdId = Guid.Parse("C0000000-0000-0000-0000-000000000001");
        public static readonly Guid EgId = Guid.Parse("C0000000-0000-0000-0000-000000000002");

        public static async Task SeedAsync(AppDbContext context)
        {
            if (await context.Set<Lookup>().AnyAsync())
                return;

            var lookups = new List<Lookup>
            {
                // Languages
                new Lookup 
                { 
                    Id = ArabicLanguageId, 
                    NameAr = "العربية", 
                    NameEn = "Arabic", 
                    Type = "Lang" 
                },
                new Lookup 
                { 
                    Id = EnglishLanguageId, 
                    NameAr = "الإنجليزية", 
                    NameEn = "English", 
                    Type = "Lang" 
                },
                
                // Currencies
                new Lookup 
                { 
                    Id = UsdId, 
                    NameAr = "دولار", 
                    NameEn = "US Dollar", 
                    Type = "Currency" 
                },
                new Lookup 
                { 
                    Id = EgId, 
                    NameAr = "جنيه", 
                    NameEn = "Egyptian Pound", 
                    Type = "Currency" 
                },
                
                // Payment Ways
                new Lookup 
                { 
                    Id = PaybalID, 
                    NameAr = "Paybal", 
                    NameEn = "Paybal", 
                    Type = "PaymentWay" 
                },
                new Lookup 
                { 
                    Id = PaymobID, 
                    NameAr = "Paymob", 
                    NameEn = "Paymob", 
                    Type = "PaymentWay" 
                }
            };

            await context.Set<Lookup>().AddRangeAsync(lookups);
            await context.SaveChangesAsync();
        }
    }
}