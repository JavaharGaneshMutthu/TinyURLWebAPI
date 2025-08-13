using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApi.Helpers;
using WebApi.Models;

namespace WebApi.Repository
{
    public class SampleRepository
    {
        private readonly SampleDbContext _context;
        public SampleRepository(SampleDbContext context)
        {
            _context = context;
        }
        public async Task<string> Save(string originalURL, bool isActive)
        {
            string code;
            do
            {
                code = CodeGenerator.GenerateCode(6);
            }
            while (_context.TinyURL.Any(t => t.code == code));


            string shortUrl = $"https://tiny-url-demo.azurewebsites.net/{code}";
            var newTinyURL = new TinyURL
            {
                code = code,
                originalURL = originalURL,
                shortURL = shortUrl,
                totalClicks = 0,
                isPrivate = isActive,
            };
            _context.TinyURL.Add(newTinyURL);

            await _context.SaveChangesAsync();
            return shortUrl;
        }
        public async Task Update(string code)
        {

            var tinyURL = await _context.TinyURL.FirstOrDefaultAsync(e => e.code == code);

            if (tinyURL == null)
                throw new Exception("Code details Not found.");

            tinyURL.totalClicks += 1;
            _context.TinyURL.Update(tinyURL);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> Delete(string code)
        {
            var tinyURL = await _context.TinyURL.FirstOrDefaultAsync(e => e.code == code);

            if (tinyURL == null)
                return false;

            _context.TinyURL.Remove(tinyURL);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteAll()
        {
            var tinyURLs = await _context.TinyURL.ToListAsync(); 

            if (tinyURLs == null || !tinyURLs.Any()) 
            {
                return false; 
            }
            _context.TinyURL.RemoveRange(tinyURLs); 
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<TinyURL> GetTinyURL(string code)
        {
            var tinyURL = _context.TinyURL.Where(x => x.code == code).FirstOrDefault();
            return tinyURL;
        }
        public async Task<List<TinyURL>> GetTinyURLList()
        {
            var tinyURL = _context.TinyURL.ToList();

            return tinyURL;
        }
    }
}