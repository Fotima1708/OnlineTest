using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineTest.Data;
using OnlineTest.Models;

namespace OnlineTest.Controllers
{
    public class TeacherController : Controller
    {
        private readonly AppDbContext _context;

        public TeacherController(AppDbContext context)
        {
            _context = context;
        }

        private bool IsTeacher()
        {
            return HttpContext.Session.GetString("Role") == "teacher";
        }

        public IActionResult Dashboard()
        {
            if (!IsTeacher())
                return RedirectToAction("Login", "Auth");

            var teacherId = HttpContext.Session.GetInt32("UserId");
            if (teacherId == null)
                return RedirectToAction("Login", "Auth");

            var tests = _context.Tests.Where(t => t.TeacherId == teacherId).ToList();

            // Get question counts for each test
            var questionCounts = new Dictionary<int, int>();
            foreach (var test in tests)
            {
                var count = _context.Questions.Count(q => q.TestId == test.Id);
                questionCounts[test.Id] = count;
            }

            ViewBag.QuestionCounts = questionCounts;
            return View(tests);
        }

        public IActionResult CreateTest()
        {
            if (!IsTeacher())
                return RedirectToAction("Login", "Auth");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateTest(Test model)
        {
            if (!IsTeacher())
                return RedirectToAction("Login", "Auth");

            var teacherId = HttpContext.Session.GetInt32("UserId");
            var teacherName = HttpContext.Session.GetString("Username");

            if (teacherId == null || string.IsNullOrEmpty(teacherName))
            {
                TempData["Error"] = "Session expired. Please login again.";
                return RedirectToAction("Login", "Auth");
            }

            try
            {
                if (ModelState.IsValid)
                {
                    // Create new test with system-generated values
                    var test = new Test
                    {
                        Title = model.Title,
                        Subject = model.Subject,
                        TeacherId = teacherId.Value,
                        TeacherName = teacherName,
                        IsActive = false,
                        CreatedAt = DateTime.Now,
                        PublishedAt = null
                    };

                    _context.Tests.Add(test);
                    _context.SaveChanges();

                    TempData["Message"] = $"Test '{test.Title}' created successfully! Now add questions.";
                    return RedirectToAction("AddQuestions", new { testId = test.Id });
                }

                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    TempData["Error"] = error.ErrorMessage;
                    break;
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error creating test: {ex.Message}";
            }

            return View(model);
        }

        public IActionResult AddQuestions(int testId)
        {
            if (!IsTeacher())
                return RedirectToAction("Login", "Auth");

            var teacherId = HttpContext.Session.GetInt32("UserId");
            var test = _context.Tests.FirstOrDefault(t => t.Id == testId && t.TeacherId == teacherId);

            if (test == null)
            {
                TempData["Error"] = "Test not found or you don't have permission.";
                return RedirectToAction("Dashboard");
            }

            ViewBag.TestId = testId;
            ViewBag.TestTitle = test.Title;
            var questions = _context.Questions.Where(q => q.TestId == testId).ToList();
            return View(questions);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddQuestion(int testId, IFormCollection form)
        {
            if (!IsTeacher())
                return RedirectToAction("Login", "Auth");

            try
            {
                var question = new Question
                {
                    TestId = testId,
                    QuestionText = form["QuestionText"],
                    OptionA = form["OptionA"],
                    OptionB = form["OptionB"],
                    OptionC = form["OptionC"],
                    OptionD = form["OptionD"],
                    CorrectAnswer = form["CorrectAnswer"],
                    Points = int.TryParse(form["Points"], out int points) ? points : 1
                };

                _context.Questions.Add(question);
                _context.SaveChanges();

                TempData["Message"] = "Question added successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error adding question: {ex.Message}";
            }

            return RedirectToAction("AddQuestions", new { testId = testId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PublishTest(int testId)
        {
            if (!IsTeacher())
                return RedirectToAction("Login", "Auth");

            var teacherId = HttpContext.Session.GetInt32("UserId");
            var test = _context.Tests.FirstOrDefault(t => t.Id == testId && t.TeacherId == teacherId);

            if (test == null)
            {
                TempData["Error"] = "Test not found or you don't have permission.";
                return RedirectToAction("Dashboard");
            }

            var questionCount = _context.Questions.Count(q => q.TestId == testId);
            if (questionCount == 0)
            {
                TempData["Error"] = "Cannot publish test without any questions.";
                return RedirectToAction("AddQuestions", new { testId = testId });
            }

            test.IsActive = true;
            test.PublishedAt = DateTime.Now;
            _context.SaveChanges();

            TempData["Message"] = $"Test '{test.Title}' published successfully! Students can now see it.";
            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteQuestion(int questionId)
        {
            if (!IsTeacher())
                return RedirectToAction("Login", "Auth");

            var teacherId = HttpContext.Session.GetInt32("UserId");

            // Find the question
            var question = _context.Questions.Find(questionId);

            if (question == null)
            {
                TempData["Error"] = "Question not found.";
                return RedirectToAction("Dashboard");
            }

            // Check if the teacher owns the test that this question belongs to
            var test = _context.Tests.FirstOrDefault(t => t.Id == question.TestId && t.TeacherId == teacherId);

            if (test == null)
            {
                TempData["Error"] = "You don't have permission to delete this question.";
                return RedirectToAction("Dashboard");
            }

            // If we get here, we can delete the question
            var testId = question.TestId;
            _context.Questions.Remove(question);
            _context.SaveChanges();

            TempData["Message"] = "Question deleted successfully!";
            return RedirectToAction("AddQuestions", new { testId = testId });
        }
    }
}