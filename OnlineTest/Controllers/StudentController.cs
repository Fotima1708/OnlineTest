using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineTest.Data;
using OnlineTest.Models;

namespace OnlineTest.Controllers
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        private bool IsStudent()
        {
            return HttpContext.Session.GetString("Role") == "student";
        }

        public IActionResult Dashboard()
        {
            if (!IsStudent())
                return RedirectToAction("Login", "Auth");

            var tests = _context.Tests.Where(t => t.IsActive).ToList();
            var studentId = HttpContext.Session.GetInt32("UserId");
            var results = _context.TestResults.Where(r => r.StudentId == studentId).ToList();

            ViewBag.Results = results;
            return View(tests);
        }

        public IActionResult TakeTest(int testId)
        {
            if (!IsStudent())
                return RedirectToAction("Login", "Auth");

            var test = _context.Tests.Find(testId);
            if (test == null || !test.IsActive)
                return RedirectToAction("Dashboard");

            var questions = _context.Questions.Where(q => q.TestId == testId).ToList();

            // Check if student already took this test
            var studentId = HttpContext.Session.GetInt32("UserId");
            var existingResult = _context.TestResults
                .FirstOrDefault(r => r.TestId == testId && r.StudentId == studentId);

            if (existingResult != null)
            {
                TempData["Message"] = "You have already taken this test.";
                return RedirectToAction("Dashboard");
            }

            ViewBag.Test = test;
            return View(questions);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SubmitTest(int testId, Dictionary<int, string> answers)
        {
            if (!IsStudent())
                return RedirectToAction("Login", "Auth");

            var questions = _context.Questions.Where(q => q.TestId == testId).ToList();
            int score = 0;

            foreach (var question in questions)
            {
                if (answers != null && answers.ContainsKey(question.Id) && answers[question.Id] == question.CorrectAnswer)
                {
                    score += question.Points;
                }
            }

            var result = new TestResult
            {
                TestId = testId,
                StudentId = (int)HttpContext.Session.GetInt32("UserId"),
                StudentName = HttpContext.Session.GetString("Username"),
                Score = score,
                TotalQuestions = questions.Count
            };

            _context.TestResults.Add(result);
            _context.SaveChanges();

            return RedirectToAction("ViewResult", new { resultId = result.Id });
        }

        public IActionResult ViewResult(int resultId)
        {
            if (!IsStudent())
                return RedirectToAction("Login", "Auth");

            var studentId = HttpContext.Session.GetInt32("UserId");
            var result = _context.TestResults
                .FirstOrDefault(r => r.Id == resultId && r.StudentId == studentId);

            if (result == null)
                return RedirectToAction("Dashboard");

            return View(result);
        }
    }
}