# Week 6: Text Menu App - Study Notes

**Name:** Yuwen Chen

## Loop Types

**How is a `do-while` loop different from a `while` loop?**
[Explain when each loop is best used]

Answer:
A do-while loop always runs the code block at least once and checks the condition after, while a while loop checks the condition first and may run zero times. Do-while is best for input prompts because you want to ask at least once, and while is best when you only want to keep looping as long as something stays true (like keeping a menu running until Exit).

**Where did you use a `do-while` loop in this assignment and why?**
[Describe how you validated the menu choice and numeric inputs]

Answer:
I used do-while loops inside my input helper methods to validate input, because the program must prompt the user at least once and then keep prompting until the value is valid. This was used for the menu choice (1–6), the quantity range (1–9), and the price as a valid number.

**Where did you use a `while` loop and why?**
[Describe the menu loop and why it repeats]

Answer:
I used a while loop for the main menu loop so the program keeps showing the menu and running options until the user chooses option 6 to exit. This makes the app interactive and allows the user to try multiple options in one run.

**Where did you use a `for` loop and why?**
[If you didn’t use a for loop, explain why it wasn’t needed]

Answer:
I did not need a for loop because the assignment did not require repeating a fixed number of times. The main repetition was based on user choices and valid input, so while and do-while loops were the best fit.

## Input Validation

**Why did you create a helper method for input validation?**
[Explain how it avoids repeating code for multiple prompts]

Answer:
I created helper methods to avoid repeating the same validation logic in every menu option. This keeps the code cleaner, easier to read, and easier to update because all validation rules are in one place.

**How did you validate the menu choice (1–6)?**
[Explain your range check logic and do-while loop]

Answer:
I used a do-while loop that keeps prompting until int.TryParse succeeds and the number is within the required range (min to max). If the input is outside 1–6, the program prints an error and asks again.

**How did you handle invalid input (non-numbers)?**
[Explain how int.TryParse and double.TryParse work]

Answer:
I used int.TryParse and double.TryParse to safely attempt converting the input string to a number without crashing. If TryParse returns false, the input is not a valid number, so the program prints an error message and reprompts the user.

## String Operations

**Which string methods did you use across the different menu options?**
[List key methods like Trim, ToUpper, ToLower, Replace, Split, Join, Contains, PadLeft, PadRight, and formatting techniques]

Answer:
Across the options I used Trim to clean inputs, ToUpper and ToLower for case changes, Replace to swap spaces with dashes, Split to break a phrase into words, Join to rebuild a word list, Contains to check for a character, PadLeft/PadRight for alignment, and both interpolation and string.Format/composite formatting for formatted output (including alignment and currency formatting).

**Which four string methods did you demonstrate in Option 6 (String Analysis)?**
[Explain Equals with StringComparison, Substring, EndsWith, and IndexOf]

Answer:
In Option 6 I used Equals with StringComparison.OrdinalIgnoreCase to compare input to "goodbye" without case sensitivity, Substring to extract the first 3 characters (after checking length), EndsWith to see if the text ends with "!", and IndexOf to find the position of the first space character (or -1 if none).

**What's the difference between string concatenation and interpolation?**
[Explain when you used each approach and which you prefer]

Answer:
Concatenation uses + to combine strings, while interpolation uses $"" and { } to insert values directly into the string. I used both, but I prefer interpolation because it is easier to read and reduces messy + signs.

## What I Learned

**Key takeaways from this week:**
[3-5 main things you learned]

1. Menu driven program works best with a while loop so it can repeat until Exit.
2. Dowhile loops are very useful for input validation because they always run at least once.
3. TryParse prevents crashes and makes programs more user-friendly.
4. String methods like Trim, Replace, Split, and Join make it easy to transform and analyze text.
5. Composite formatting with alignment and currency formatting makes console output look professional.

**Which loop felt most natural to use and why?**

Answer:
The while loop felt most natural because it matches how I think about menus: keep running until the user chooses to stop. It also makes the program flow very clear.

## Time Spent

**Total time:** 4 hours

**Breakdown:**

- Planning the loops: [0.5 hours]
- Input validation: [1 hours]
- String formatting: [1 hours]
- Testing and debugging: [1 hours]
- Writing documentation: [0.5 hours]

**Most time-consuming part:** [Which aspect took the longest and why?]

Answer:
Testing and debugging took the longest because small output formatting details mattered for passing the tests, so I had to carefully adjust prompts, labels, and string formatting.

## Reflection

**What would you do differently next time?**

Answer:
Next time I would build and test one menu option at a time before moving on, and I would run unit tests more often so I catch formatting issues earlier instead of fixing many at the end.

**How did using three different loop types improve your understanding of repetition?**

Answer:
Using while for the menu and do-while for validation helped me see that loop choice depends on when the condition should be checked. It made repetition feel more intentional: while is for “keep going until,” and do-while is for “ask at least once then verify.”
