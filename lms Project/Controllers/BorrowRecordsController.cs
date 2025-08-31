using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using lms_Project.Data;
using lms_Project.Models;

namespace lms_Project.Controllers
{
    public class BorrowRecordsController : Controller
    {
        private readonly lms_ProjectContext _context;

        public BorrowRecordsController(lms_ProjectContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // GET: BorrowRecords
        public async Task<IActionResult> Index()
        {
            var lms_ProjectContext = await _context.BorrowRecord.Include(b => b.Book).Include(b => b.User).ToListAsync();
            return View(lms_ProjectContext);
        }

        // GET: BorrowRecords/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var borrowRecord = await _context.BorrowRecord
                .Include(b => b.Book)
                .Include(b => b.User)
                .FirstOrDefaultAsync(m => m.BorrowRecordId == id);
            if (borrowRecord == null)
            {
                return NotFound();
            }

            return View(borrowRecord);
        }
        // GET: BorrowRecords/Create
        public IActionResult Create()
        {
            if (_context.Book == null || _context.Set<User>() == null)
            {
                ModelState.AddModelError("", "Database tables are missing.");
                return View();
            }
            var books = _context.Book.ToList();
            var users = _context.Set<User>().ToList();

            // Check if books and users exist
            if (!books.Any() || !users.Any())
            {
                ModelState.AddModelError("", "No books or users available. Please add them first.");
                return View();
            }

            ViewData["BookId"] = new SelectList(books, "Id", "Title"); // Show Book Titles
            ViewData["UserId"] = new SelectList(users, "Id", "FullName"); // Show User Names
            return View();
        }

        // POST: BorrowRecords/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BorrowRecordId,BookId,UserId,BorrowDate,ReturnDate")] BorrowRecord borrowRecord)
        {
            if (_context.BorrowRecord == null)
            {
                ModelState.AddModelError("", "Database table missing.");
                return View(borrowRecord);
            }

            if (borrowRecord.BorrowDate == DateTime.MinValue)
            {
                borrowRecord.BorrowDate = DateTime.Now;
            }

            // Check if the book is already borrowed by the user and not returned
            bool isAlreadyBorrowed = _context.BorrowRecord.Any(br =>
                br.BookId == borrowRecord.BookId &&
                br.UserId == borrowRecord.UserId &&
                br.ReturnDate == null); // Checking if the book is not yet returned

            if (isAlreadyBorrowed)
            {
                ModelState.AddModelError("", "This book is already borrowed and not yet returned.");
            }

            if (ModelState.IsValid)
            {
                _context.BorrowRecord.Add(borrowRecord);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Reload dropdowns in case of validation failure
            ViewData["BookId"] = new SelectList(_context.Book, "Id", "Title", borrowRecord.BookId);
            ViewData["UserId"] = new SelectList(_context.Set<User>(), "Id", "Name", borrowRecord.UserId);

            return View(borrowRecord);
        }


        // GET: BorrowRecords/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var borrowRecord = await _context.BorrowRecord.FindAsync(id);
            if (borrowRecord == null)
            {
                return NotFound();
            }
            ViewData["BookId"] = new SelectList(_context.Book, "Id", "Id", borrowRecord.BookId);
            ViewData["UserId"] = new SelectList(_context.Set<User>(), "Id", "Id", borrowRecord.UserId);
            return View(borrowRecord);
        }

        // POST: BorrowRecords/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BorrowRecordId,BookId,UserId,BorrowDate,ReturnDate")] BorrowRecord borrowRecord)
        {
            if (id != borrowRecord.BorrowRecordId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(borrowRecord);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BorrowRecordExists(borrowRecord.BorrowRecordId))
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
            ViewData["BookId"] = new SelectList(_context.Book, "Id", "Id", borrowRecord.BookId);
            ViewData["UserId"] = new SelectList(_context.Set<User>(), "Id", "Id", borrowRecord.UserId);
            return View(borrowRecord);
        }

        // GET: BorrowRecords/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var borrowRecord = await _context.BorrowRecord
                .Include(b => b.Book)
                .Include(b => b.User)
                .FirstOrDefaultAsync(m => m.BorrowRecordId == id);
            if (borrowRecord == null)
            {
                return NotFound();
            }

            return View(borrowRecord);
        }

        // POST: BorrowRecords/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var borrowRecord = await _context.BorrowRecord.FindAsync(id);
            if (borrowRecord != null)
            {
                _context.BorrowRecord.Remove(borrowRecord);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BorrowRecordExists(int id)
        {
            return _context.BorrowRecord.Any(e => e.BorrowRecordId == id);
        }
    }
}
