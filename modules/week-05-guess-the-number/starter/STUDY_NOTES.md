# Week 5: Guess the Number - Study Notes

**Name:** Yuwen Chen

## Loop Types

**How is a `do-while` loop different from a `while` loop?**
[Explain when each loop is best used]

Answer:
A do-while loop always runs at least once before checking the condition, while a while loop checks the condition first and may not run at all. A do-while loop is best when you need user input at least one time, and a while loop is best when repeating until a condition becomes false.
**Where did you use a `do-while` loop in this assignment and why?**
[Describe the input validation use]

Answer:
I used a do-while loop in the input validation helper method to make sure the user entered a valid number within a specific range. It guarantees the prompt runs at least once and keeps repeating until the input is valid.
**Where did you use a `while` loop and why?**
[Describe the guessing loop]

Answer:
I used a while loop for the guessing logic so the program would keep asking the user for guesses until the correct number was guessed.
**Where did you use a `for` loop and why?**
[Describe the rounds loop]

Answer:
I used a for loop to control how many rounds the game runs because the number of rounds is known ahead of time and needs a clear counter.
## Input Validation

**Why did you create a helper method for input validation?**
[Explain how it avoids repeating code for max value and rounds]

Answer:
The helper method avoids repeating the same input validation logic for both the max value and number of rounds, making the code cleaner and easier to maintain.
**How did you make sure the max value was between 10 and 100?**
[Explain your range check logic]

Answer:
I checked that the parsed number was greater than or equal to 10 and less than or equal to 100 before accepting it.
**How did you make sure the number of rounds was between 1 and 3?**
[Explain your range check logic]

Answer:
I used the same range-check logic in the helper method, ensuring the value was at least 1 and no more than 3.
**How did you handle invalid input (non-numbers)?**
[Explain how int.TryParse works]

Answer:
I used int.TryParse, which safely checks if the input can be converted to a number without crashing the program. If parsing failed, the loop continued and asked again.
## Guessing Logic

**How did you compare the guess to the secret number?**
[Explain the if/else logic for too low, too high, and correct]

Answer:
I used if and else if statements to compare the guess to the secret number and displayed feedback for too low, too high, or correct.
**How did you count the number of guesses?**
[Explain where you incremented the counter]

Answer:
I incremented the guess counter inside the guessing loop each time the user entered a valid guess.
## Random Numbers

**How did you generate the secret number?**
[Explain Random and Next(min, max)]

Answer:
I created a Random object and used the Next method to generate a number between 1 and the maximum value.
**Why does `Random.Next(1, max + 1)` include the max value?**
[Explain why +1 is needed]

Answer:
Random.Next excludes the upper bound, so adding 1 ensures the maximum value can be selected.
## Testing and Debugging

**What inputs did you test to confirm your loops worked correctly?**
[List several test cases]

Answer:
I tested invalid text input, numbers outside the allowed range, the minimum and maximum values, and guessing the correct number on the first try and after multiple tries.
**What bugs or errors did you encounter and fix?**
[Describe any logic or loop errors]

Answer:
I initially forgot to handle invalid input properly, which caused incorrect guesses to be counted, but I fixed it by continuing the loop when parsing failed.
## What I Learned

**Key takeaways from this week:**
[3-5 main things you learned]

1. Different loop types are useful for different situations
2. Input validation prevents crashes and bad data
3. Helper methods reduce repeated code
4. Loop conditions control program flow
5. Random number ranges must be handled carefully

**Which loop felt most natural to use and why?**

Answer:
The while loop felt most natural because it clearly matched the idea of repeating guesses until the correct answer is found.
## Time Spent

**Total time:** 3 hours

**Breakdown:**

- Planning the loops: 0.5 hours
- Input validation: 1 hours
- Guessing logic: 0.5 hours
- Testing and debugging: 0.5 hours
- Writing documentation: 0.5 hours

**Most time-consuming part:** [Which aspect took the longest and why?]

Answer:
Input validation took the longest because I had to carefully handle invalid inputs and ensure the loop conditions worked correctly.
## Reflection

**What would you do differently next time?**

Answer:
Next time, I would plan the helper methods earlier so the main program logic stays simpler from the start.
**How did using three different loop types improve your understanding of repetition?**

Answer:
Using three loop types helped me understand when repetition should always happen at least once, when it should depend on a condition, and when it should run a fixed number of times.
