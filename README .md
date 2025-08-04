# SubtextMatcher

A simple command-line application to find all occurrences of a given subtext within a main text string, with support for multiple subtexts and optional case sensitivity.

## ✅ Features

- Accepts user input for main text and multiple subtexts
- Supports **case-sensitive** and **case-insensitive** matching
- Handles **overlapping matches**
- Clean object-oriented design using interfaces and abstractions
- Includes unit tests for correctness and edge cases

## 🧠 Design Principles

- Follows SOLID and OOP best practices:
  - Interface-based matcher abstraction
  - Clean separation of concerns between input, matching, and result display
  - Easily extensible for future matchers (e.g., optimized algorithms)

Follow the prompts to:
- Enter a main text
- Add one or more subtexts
- Choose case sensitivity for each
- View all match positions

The test suite verifies:
- Exact match detection
- Multiple and overlapping occurrences
- Case sensitivity logic
- Empty input handling
- No match scenarios

## 📝 Notes

- The solution **does not use** `Regex`, `IndexOf`, `Split`, `Substring`, or other built-in string searching methods as per the constraints.
- All matching logic is manually implemented.

---

**Thank you for reviewing this project!**
