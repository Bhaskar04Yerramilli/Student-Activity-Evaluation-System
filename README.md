# Student Activity Evaluation System

A C# console application that dynamically processes and evaluates student performance using **delegates**, **anonymous methods**, and **lambda expressions** — without defining traditional named methods for evaluation logic.

---

## Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Concepts Demonstrated](#concepts-demonstrated)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [How It Works](#how-it-works)
- [Sample Output](#sample-output)
- [Grading Criteria](#grading-criteria)
- [Technologies Used](#technologies-used)

---

## Overview

This project is built as part of a college-level C# programming exercise. The goal is to evaluate students across three performance parameters — exam score, attendance, and participation — and produce a complete performance report using modern C# functional programming features.

Instead of writing multiple separate named methods, all evaluation logic is handled inline through delegates, anonymous methods, and lambda expressions.

---

## Features

- Calculates total marks from exam score, attendance, and participation
- Assigns letter grades (A+ through F) using pattern-matching switch expressions
- Displays formatted console output with ASCII progress bars
- Checks individual student eligibility using a lambda expression
- Filters students into performance groups (top performers, passing, failing) using LINQ and lambdas
- Computes class-wide statistics (average, highest, lowest, pass rate)
- Demonstrates multicast delegates by chaining two anonymous methods into one call
- Supports adding a new student and re-evaluating through the multicast delegate

---

## Concepts Demonstrated

| Concept | Usage in this project |
|---|---|
| `delegate` | Custom `StudentEvaluator` delegate type declared to hold evaluation functions |
| Anonymous Method 1 | `calculateMarks` — computes total marks and assigns letter grade inline |
| Anonymous Method 2 | `displayPerformance` — prints formatted results to console inline |
| Lambda Expression 1 | `isEligible = s => s.TotalMarks > 50` — single-line eligibility check |
| Lambda Expression 2 | `students.Where(s => s.TotalMarks >= 70)` — LINQ-based list filtering |
| Lambda Expression 3 | `students.Average/Max/Min/Count(...)` — class summary aggregation |
| Multicast Delegate | `calculateMarks + displayPerformance` — chains both anonymous methods |

---

## Project Structure

```
StudentActivityEvaluationSystem/
│
├── StudentEvaluationSystem.cs     # Main program file (single-file project)
│
└── README.md                      # Project documentation
```

All logic lives in one file for simplicity. The file contains:

- `Student` class — data model with six properties
- `StudentEvaluator` delegate — custom delegate declaration
- `Program` class — main entry point with all evaluation logic
- Helper utilities — `Banner()`, `Section()`, `PrintGroup()`, `ProgressBar()` for console formatting

---

## Getting Started

### Prerequisites

- [Visual Studio 2022](https://visualstudio.microsoft.com/) (Community edition is free)
- .NET 6.0 SDK or higher (comes bundled with Visual Studio)

### Steps to run

1. Open Visual Studio and click **Create a new project**
2. Select **Console App (C#)** and click **Next**
3. Name the project `StudentActivityEvaluationSystem` and click **Next**
4. Select **.NET 8.0** as the target framework and click **Create**
5. Open `Program.cs` from the Solution Explorer
6. Select all existing code (`Ctrl + A`) and delete it
7. Paste the full contents of `StudentEvaluationSystem.cs`
8. Press **Ctrl + F5** to build and run without the debugger

> Use **Ctrl + F5** (not F5) so the console window stays open after execution.

---

## How It Works

### Step 1 — Seed data
Six students are created with raw scores for exam (out of 60), attendance (out of 20), and participation (out of 20).

### Step 2 — Anonymous Method 1: Calculate marks
The `calculateMarks` anonymous method is assigned to the `StudentEvaluator` delegate. It sums the three scores into `TotalMarks` and assigns a grade using a switch expression.

### Step 3 — Anonymous Method 2: Display performance
The `displayPerformance` anonymous method prints each student's breakdown with a visual progress bar, grade badge, and pass/fail status.

### Step 4 — Lambda 1: Eligibility check
```csharp
Func<Student, bool> isEligible = s => s.TotalMarks > 50;
```
This lambda is called for each student to determine whether they have passed the minimum threshold.

### Step 5 — Lambda 2: Filter students
```csharp
students.Where(s => s.TotalMarks >= 70).ToList()   // top performers
students.Where(s => s.TotalMarks >= 50).ToList()   // passing
students.Where(s => s.TotalMarks <  50).ToList()   // failing
```
Three separate LINQ queries using lambda predicates partition the full list into performance groups.

### Step 6 — Lambda 3: Class statistics
Lambda expressions are passed to `Average()`, `Max()`, `Min()`, and `Count()` to compute summary statistics without any named helper method.

### Step 7 — Multicast delegate
Both anonymous methods are combined using the `+` operator and called once on a new student, executing calculation followed by display in a single delegate invocation.

---

## Sample Output

```
  ╔══════════════════════════════════════════════════════╗
  ║  STUDENT ACTIVITY EVALUATION SYSTEM                  ║
  ╚══════════════════════════════════════════════════════╝

  ┌─ STEP 1 — Calculating & Displaying All Students ─┐
  ────────────────────────────────────────────────────
  ID     : 1
  Name   : Aarav Mehta
  Exam   :  55.0 / 60
  Attend :  18.0 / 20
  Part.  :  17.0 / 20
  Total  :  90.0 / 100   [███████████████████████████░░░]
  Grade  : A+  [EXCL]
  Status : ✔  PASS
  ────────────────────────────────────────────────────
  ...

  ┌─ STEP 4 — Class Summary (Lambda Aggregation) ─┐
  ────────────────────────────────────────────────────
  Class Average   : 65.83 / 100
  Highest Score   : 97.0  (Vikram Nair)
  Lowest  Score   : 34.0
  Students Passed : 4
  Students Failed : 2
  Pass Rate       : 66.7 %
```

---

## Grading Criteria

| Total Marks | Grade |
|---|---|
| 90 and above | A+ |
| 80 – 89 | A |
| 70 – 79 | B |
| 60 – 69 | C |
| 50 – 59 | D |
| Below 50 | F |

A student is considered **eligible (passing)** if their total marks exceed 50.

---

## Technologies Used

- **Language:** C# 10 / C# 11
- **Framework:** .NET 6.0 or higher
- **IDE:** Visual Studio 2022
- **Key C# features:** Delegates, anonymous methods, lambda expressions, LINQ, switch expressions, multicast delegates
