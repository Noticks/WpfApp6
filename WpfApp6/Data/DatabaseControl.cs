using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using PhoneDatabaseApp.Models;

namespace PhoneDatabaseApp.Data
{
    public static class DatabaseControl
    {
        public static List<Phone> GetPhonesForView()
        {
            using (var ctx = new DbAppContext())
            {
                return ctx.Телефон
                    .Include(p => p.Company)
                    .ToList();
            }
        }

        public static List<Company> GetCompanies()
        {
            using (var ctx = new DbAppContext())
            {
                return ctx.Компания.ToList();
            }
        }

        public static void AddPhone(Phone phone)
        {
            using (var ctx = new DbAppContext())
            {
                ctx.Телефон.Add(phone);
                ctx.SaveChanges();
            }
        }

        public static void UpdatePhone(Phone phone)
        {
            using (var ctx = new DbAppContext())
            {
                var existingPhone = ctx.Телефон.FirstOrDefault(p => p.Id == phone.Id);

                if (existingPhone == null)
                {
                    throw new ArgumentException("Телефон не найден");
                }

                existingPhone.Title = phone.Title;
                existingPhone.CompanyId = phone.CompanyId;
                existingPhone.Price = phone.Price;

                ctx.SaveChanges();
            }
        }

        public static void DeletePhone(int id)
        {
            using (var ctx = new DbAppContext())
            {
                var phone = ctx.Телефон.Find(id);
                if (phone != null)
                {
                    ctx.Телефон.Remove(phone);
                    ctx.SaveChanges();
                }
            }
        }

        public static void AddCompany(Company company)
        {
            using (var ctx = new DbAppContext())
            {
                ctx.Компания.Add(company);
                ctx.SaveChanges();
            }
        }

        public static void UpdateCompany(Company company)
        {
            using (var ctx = new DbAppContext())
            {
                var existingCompany = ctx.Компания.FirstOrDefault(c => c.Id == company.Id);

                if (existingCompany == null)
                {
                    throw new ArgumentException("Компания не найдена");
                }

                existingCompany.Title = company.Title;
                existingCompany.CEO = company.CEO;
                existingCompany.Capital = company.Capital;

                ctx.SaveChanges();
            }
        }

        public static void DeleteCompany(int id)
        {
            using (var ctx = new DbAppContext())
            {
                var company = ctx.Компания.Find(id);
                if (company != null)
                {
                    ctx.Компания.Remove(company);
                    ctx.SaveChanges();
                }
            }
        }
    }
}