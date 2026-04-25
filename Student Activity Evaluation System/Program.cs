using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentActivityEvaluationSystem
{
    // ─────────────────────────────────────────────────────────────
    //  DELEGATE DECLARATION
    //  A single delegate type that captures all evaluation logic.
    //  Both anonymous methods and lambda expressions are assigned
    //  to instances of this delegate throughout the program.
    // ─────────────────────────────────────────────────────────────
    delegate void StudentEvaluator(Student student);

    // ─────────────────────────────────────────────────────────────
    //  DATA MODEL
    // ─────────────────────────────────────────────────────────────
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double ExamScore { get; set; }   // out of 60
        public double Attendance { get; set; }   // out of 20
        public double Participation { get; set; }   // out of 20

        // Computed lazily by the delegate; set during evaluation
        public double TotalMarks { get; set; }
        public string Grade { get; set; }
    }

    // ─────────────────────────────────────────────────────────────
    //  MAIN PROGRAM
    // ─────────────────────────────────────────────────────────────
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // ── Seed data ────────────────────────────────────────
            List<Student> students = new List<Student>
            {
                new Student { Id = 1, Name = "Aarav Mehta",    ExamScore = 55, Attendance = 18, Participation = 17 },
                new Student { Id = 2, Name = "Priya Sharma",   ExamScore = 30, Attendance = 10, Participation = 08 },
                new Student { Id = 3, Name = "Rohan Das",      ExamScore = 48, Attendance = 15, Participation = 12 },
                new Student { Id = 4, Name = "Sneha Kapoor",   ExamScore = 20, Attendance = 08, Participation = 06 },
                new Student { Id = 5, Name = "Vikram Nair",    ExamScore = 58, Attendance = 19, Participation = 20 },
                new Student { Id = 6, Name = "Divya Rao",      ExamScore = 42, Attendance = 14, Participation = 10 },
            };

            Banner("STUDENT ACTIVITY EVALUATION SYSTEM");

            // ════════════════════════════════════════════════════
            //  ANONYMOUS METHOD 1 — Calculate Total Marks
            //  Assigned to the StudentEvaluator delegate.
            //  Encapsulates the scoring formula inline, without
            //  ever declaring a named method.
            // ════════════════════════════════════════════════════
            StudentEvaluator calculateMarks = delegate (Student s)
            {
                // Total = ExamScore (60) + Attendance (20) + Participation (20)
                s.TotalMarks = s.ExamScore + s.Attendance + s.Participation;

                // Assign letter grade based on total (out of 100)
                s.Grade = s.TotalMarks switch
                {
                    >= 90 => "A+",
                    >= 80 => "A",
                    >= 70 => "B",
                    >= 60 => "C",
                    >= 50 => "D",
                    _ => "F"
                };
            };

            // ════════════════════════════════════════════════════
            //  ANONYMOUS METHOD 2 — Display Student Performance
            //  Another delegate instance with inline display logic.
            //  Runs after marks have been calculated.
            // ════════════════════════════════════════════════════
            StudentEvaluator displayPerformance = delegate (Student s)
            {
                string bar = ProgressBar(s.TotalMarks, 100, 30);
                string status = s.TotalMarks >= 50 ? "✔  PASS" : "✘  FAIL";
                string gradeClr = s.Grade is "A+" or "A" ? "[EXCL]"
                                : s.Grade is "B" ? "[GOOD]"
                                : s.Grade is "C" or "D" ? "[AVGR]"
                                : "[FAIL]";

                Console.WriteLine($"  ID     : {s.Id}");
                Console.WriteLine($"  Name   : {s.Name}");
                Console.WriteLine($"  Exam   : {s.ExamScore,5:F1} / 60");
                Console.WriteLine($"  Attend : {s.Attendance,5:F1} / 20");
                Console.WriteLine($"  Part.  : {s.Participation,5:F1} / 20");
                Console.WriteLine($"  Total  : {s.TotalMarks,5:F1} / 100   {bar}");
                Console.WriteLine($"  Grade  : {s.Grade}  {gradeClr}");
                Console.WriteLine($"  Status : {status}");
                Console.WriteLine(new string('─', 52));
            };

            // Apply both anonymous methods to every student
            Section("STEP 1 — Calculating & Displaying All Students");
            foreach (var student in students)
            {
                calculateMarks(student);      // anonymous method 1
                displayPerformance(student);  // anonymous method 2
            }

            // ════════════════════════════════════════════════════
            //  LAMBDA EXPRESSION 1 — Eligibility Check
            //  A concise Func<Student, bool> that decides whether
            //  a student passes the 50-mark threshold.
            // ════════════════════════════════════════════════════
            Func<Student, bool> isEligible = s => s.TotalMarks > 50;

            Section("STEP 2 — Individual Eligibility Check (Lambda)");
            foreach (var student in students)
            {
                string verdict = isEligible(student) ? "Eligible   ✔" : "Not Eligible ✘";
                Console.WriteLine($"  {student.Name,-18}  Total: {student.TotalMarks,5:F1}   →  {verdict}");
            }
            Console.WriteLine();

            // ════════════════════════════════════════════════════
            //  LAMBDA EXPRESSION 2 — Filter List by Performance
            //  Uses LINQ + lambda to partition students into
            //  passing and failing groups without any named method.
            // ════════════════════════════════════════════════════
            List<Student> topStudents = students.Where(s => s.TotalMarks >= 70).ToList();
            List<Student> passStudents = students.Where(s => s.TotalMarks >= 50 && s.TotalMarks < 70).ToList();
            List<Student> failStudents = students.Where(s => s.TotalMarks < 50).ToList();

            Section("STEP 3 — Filtered Lists by Performance (Lambda + LINQ)");

            PrintGroup("🏆  TOP PERFORMERS  (≥ 70)", topStudents);
            PrintGroup("✔   PASSING         (50–69)", passStudents);
            PrintGroup("✘   FAILING         (< 50)", failStudents);

            // ════════════════════════════════════════════════════
            //  LAMBDA EXPRESSION 3 — Summary Statistics
            //  All aggregation done with lambdas; no helper methods.
            // ════════════════════════════════════════════════════
            Section("STEP 4 — Class Summary (Lambda Aggregation)");

            double classAvg = students.Average(s => s.TotalMarks);
            double highest = students.Max(s => s.TotalMarks);
            double lowest = students.Min(s => s.TotalMarks);
            string topName = students.OrderByDescending(s => s.TotalMarks).First().Name;
            int passCount = students.Count(s => s.TotalMarks >= 50);
            int failCount = students.Count(s => s.TotalMarks < 50);

            Console.WriteLine($"  Class Average   : {classAvg:F2} / 100");
            Console.WriteLine($"  Highest Score   : {highest:F1}  ({topName})");
            Console.WriteLine($"  Lowest  Score   : {lowest:F1}");
            Console.WriteLine($"  Students Passed : {passCount}");
            Console.WriteLine($"  Students Failed : {failCount}");
            Console.WriteLine($"  Pass Rate       : {(passCount * 100.0 / students.Count):F1} %");
            Console.WriteLine();

            // ════════════════════════════════════════════════════
            //  MULTICAST DELEGATE — Chain Both Anonymous Methods
            //  Demonstrates that delegates are first-class objects
            //  that can be combined with the + operator.
            // ════════════════════════════════════════════════════
            Section("STEP 5 — Multicast Delegate (Re-evaluate a New Student)");

            Student newStudent = new Student
            {
                Id = 7,
                Name = "Kavya Iyer",
                ExamScore = 52,
                Attendance = 16,
                Participation = 14
            };

            // Combine both anonymous methods into one multicast delegate
            StudentEvaluator fullEvaluation = calculateMarks + displayPerformance;
            fullEvaluation(newStudent);   // calls calculateMarks THEN displayPerformance

            Console.WriteLine($"  Eligible? → {(isEligible(newStudent) ? "Yes ✔" : "No ✘")}");
            Console.WriteLine();

            Banner("EVALUATION COMPLETE");
        }

        // ─────────────────────────────────────────────────────────
        //  HELPER UTILITIES  (pure console formatting — not
        //  business logic, so named methods are appropriate here)
        // ─────────────────────────────────────────────────────────
        static void Banner(string title)
        {
            string border = new string('═', 54);
            Console.WriteLine($"\n  ╔{border}╗");
            Console.WriteLine($"  ║  {title.PadRight(52)}║");
            Console.WriteLine($"  ╚{border}╝\n");
        }

        static void Section(string title)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n  ┌─ {title} ─┐");
            Console.ResetColor();
            Console.WriteLine(new string('─', 52));
        }

        static void PrintGroup(string label, List<Student> group)
        {
            Console.WriteLine($"\n  {label}");
            if (group.Count == 0)
            {
                Console.WriteLine("    (none)");
                return;
            }
            foreach (var s in group.OrderByDescending(x => x.TotalMarks))
                Console.WriteLine($"    • {s.Name,-18}  {s.TotalMarks,5:F1}  Grade: {s.Grade}");
        }

        static string ProgressBar(double value, double max, int width)
        {
            int filled = (int)(value / max * width);
            return "[" + new string('█', filled) + new string('░', width - filled) + "]";
        }
    }
}
