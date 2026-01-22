using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication55.Data;
using WebApplication55.Models;
using WebApplication55.Services.Interfaces;
using WebApplication55.ViewModels;

namespace WebApplication55.Controllers
{

    //[Area("admin")]
    //[Authorize(Roles = "SuperAdmin, Admin, Manager, HR")]
    public class ResimlersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;

        public ResimlersController(ApplicationDbContext context,IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        // GET: Resimlers
        public async Task<IActionResult> Index()
        {
            return View(await _context.Resimler.ToListAsync());
        }

        // GET: Resimlers/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resimler = await _context.Resimler
                .FirstOrDefaultAsync(m => m.Id == id);
            if (resimler == null)
            {
                return NotFound();
            }

            return View(resimler);
        }

        // GET: Resimlers/Create

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Resimlers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create([Bind("Id,Image,Title,Description")] Resimler resimler)
        //{


        //    if (ModelState.IsValid)
        //    {
        //        _context.Add(resimler);
        //        await _context.SaveChangesAsync();
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(resimler);
        //}

        [HttpPost]

        public async Task<IActionResult> Create(CreateVM model)
        {
            if (!ModelState.IsValid) return View(model);

            var fileName = _fileService.GenerateUniqueName(model.Image.FileName);
            var path = _fileService.GeneratePath("assets/images/team" , fileName);  
            await _fileService.UploadAsync(model.Image, path);

            Resimler resim = new Resimler
            {
                Id = model.Id,
                Description = model.Description,
                Title = model.Title,
                Image = fileName,
            };

            await _context.Resimler.AddAsync(resim);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }


        // GET: Resimlers/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resimler = await _context.Resimler.FindAsync(id);
            if (resimler == null)
            {
                return NotFound();
            }
            return View(resimler);
        }

        // POST: Resimlers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Id,Image,Title,Description")] Resimler resimler)
        {
            if (id != resimler.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(resimler);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ResimlerExists(resimler.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(resimler);
        }

        // GET: Resimlers/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resimler = await _context.Resimler
                .FirstOrDefaultAsync(m => m.Id == id);
            if (resimler == null)
            {
                return NotFound();
            }

            return View(resimler);
        }

        // POST: Resimlers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var resimler = await _context.Resimler.FindAsync(id);
            if (resimler != null)
            {
                _context.Resimler.Remove(resimler);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ResimlerExists(string id)
        {
            return _context.Resimler.Any(e => e.Id == id);
        }
    }
}
