using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Utilities;
using Portal.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portal.Infrastructure.Persistence.Seeders
{
    public static class LookUpseeder
    {
        //language seed Data
        public static readonly Guid EnglishLanguageId = Guid.Parse("10000000-0000-0000-0000-000000000001");
        public static readonly Guid ArabicLanguageId = Guid.Parse("10000000-0000-0000-0000-000000000002");
        public static readonly Guid PaybalID = Guid.Parse("10000000-0000-0000-0000-000000000001");
        public static readonly Guid PaymobID = Guid.Parse("10000000-0000-0000-0000-000000000002");

        //Currncy seed Data
        //Currncy seed Data - Corrected
        public static readonly Guid UsdId = Guid.Parse("C0000000-0000-0000-0000-000000000001"); // Changed 'L' to 'C'

        public static readonly Guid EgId = Guid.Parse("C0000000-0000-0000-0000-000000000002"); // Changed 'L' to 'C'

       

        public static async Task SeedAsync(AppDbContext context)
        {



            if (await context.Set<PaymentWay>().AnyAsync()  
                && await context.Set<Curruncy>().AnyAsync()
                && await context.Set<Language>().AnyAsync())
                return;


            var Languages = new List<Language>() {
            new Language(EnglishLanguageId, "English", "الإنجليزية") ,
            new Language(ArabicLanguageId, "Arabic",  "العربية") 
            };


            var currncies = new List<Curruncy>() {
            new Curruncy(UsdId, "US Dollar", "دولار") ,
            new Curruncy(EgId, "Egyptian Pound", "جنيه")
            };

            var PaymentWays = new List<PaymentWay>()
        {
            new PaymentWay(PaybalID,"Paybal","Paybal") ,
            new PaymentWay(PaymobID, "Paymob","Paymob")


        };

            await context.Set<Language>().AddRangeAsync(Languages);
            await context.Set<Curruncy>().AddRangeAsync(currncies);
            await context.Set<PaymentWay>().AddRangeAsync(PaymentWays);
            await context.SaveChangesAsync();

        }

       

        



        }
    }


    
 