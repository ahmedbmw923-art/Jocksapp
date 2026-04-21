using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;

namespace WebApplication2.Controllers
{
    public class JokesController : Controller
    {
        private readonly WebApplication2Context _context;

        public JokesController(WebApplication2Context context)
        {
            _context = context;
        }

        // GET: Jokes
        public async Task<IActionResult> Index()
        {
            return View(await _context.Joke.ToListAsync());
        }

        // 🔍 SEARCH (GET)
        public IActionResult Search()
        {
            return View();
        }

        // 🔍 SEARCH (POST)
        [HttpPost]
        public async Task<IActionResult> Search(string searchText)
        {
            var jokes = from j in _context.Joke
                        select j;

            if (!string.IsNullOrEmpty(searchText))
            {
                jokes = jokes.Where(j =>
                    j.JokesQuestion.Contains(searchText) ||
                    j.JokesAnswer.Contains(searchText));
            }

            return View(await jokes.ToListAsync());
        }

        // GET: Jokes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var joke = await _context.Joke
                .FirstOrDefaultAsync(m => m.Id == id);

            if (joke == null) return NotFound();

            return View(joke);
        }

        // GET: Jokes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Jokes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,JokesQuestion,JokesAnswer")] Joke joke)
        {
            if (ModelState.IsValid)
            {
                _context.Add(joke);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(joke);
        }

        // GET: Jokes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var joke = await _context.Joke.FindAsync(id);

            if (joke == null) return NotFound();

            return View(joke);
        }

        // POST: Jokes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,JokesQuestion,JokesAnswer")] Joke joke)
        {
            if (id != joke.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(joke);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JokeExists(joke.Id))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }
            return View(joke);
        }

        // GET: Jokes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var joke = await _context.Joke
                .FirstOrDefaultAsync(m => m.Id == id);

            if (joke == null) return NotFound();

            return View(joke);
        }

        // POST: Jokes/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var joke = await _context.Joke.FindAsync(id);

            if (joke != null)
            {
                _context.Joke.Remove(joke);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool JokeExists(int id)
        {
            return _context.Joke.Any(e => e.Id == id);
        }
    }
}