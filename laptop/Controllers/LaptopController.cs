using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LaptopDSS.Data;
using LaptopDSS.Models;

namespace LaptopDSS.Controllers
{
    public class LaptopController : Controller
    {
        private readonly LaptopDbContext _context;

        public LaptopController(LaptopDbContext context)
        {
            _context = context;
        }

        
        public IActionResult Search()
        {
            return View();
        }


        public IActionResult Dss()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetRecommendations(UserInputs input, string mode)
        {
            var query = _context.Laptops.Include(l => l.LaptopFeatures).AsQueryable();


            ViewBag.ReturnMode = mode;


            if (input.MaxBudget > 0)
            {
                query = query.Where(l => l.Price <= input.MaxBudget);
            }


            if (input.SelectedBrandId != 0)
            {
                query = query.Where(l => l.BrandId == input.SelectedBrandId);
            }

            if (mode == "filter")
            {
                
                if (input.RequiredRam.HasValue)
                {
                    query = query.Where(l => l.Ram >= input.RequiredRam.Value);
                }

                if (input.RequiredStorage.HasValue)
                {
                    query = query.Where(l => l.Storage >= input.RequiredStorage.Value);
                }

                if (input.MaxWeight.HasValue && input.MaxWeight.Value > 0)
                {
   
                    double targetWeight = input.MaxWeight.Value;

                 
                    query = query.Where(l => l.Weight <= targetWeight);
                }


                if (!string.IsNullOrEmpty(input.CardType))
                {
                    if (input.CardType == "Discrete")
                    {
                       
                        query = query.Where(l => l.Cpu.Contains("RTX") || l.Cpu.Contains("GTX") || l.Cpu.Contains("Radeon"));
                    }
                    else if (input.CardType == "Onboard")
                    {
            
                        query = query.Where(l => !l.Cpu.Contains("RTX") && !l.Cpu.Contains("GTX"));
                    }
                }
            }
            else if (mode == "dss")
            {
                
                List<int> requiredFeatureIds = new List<int>();

                if (input.Job == "DoHoa")
                {
                    requiredFeatureIds.Add(1); // Card rời
                    requiredFeatureIds.Add(2); // Màn chuẩn màu
                }
                else if (input.Job == "KeToan")
                {
                    requiredFeatureIds.Add(5); // Phím số phụ
                }
                else if (input.Job == "CNTT")
                {
                    query = query.Where(l => l.Ram >= 16);
                }

                if (input.MoveFrequency == "Nhieu")
                {
                    requiredFeatureIds.Add(3); // Pin trâu
                    requiredFeatureIds.Add(4); // Siêu nhẹ
                }

                if (requiredFeatureIds.Count > 0)
                {
                    query = query.Where(l => l.LaptopFeatures
                                 .Any(lf => requiredFeatureIds.Contains(lf.FeatureId)));
                }
            }

            var results = await query.ToListAsync();
            return View("Results", results);
        }
    }
}