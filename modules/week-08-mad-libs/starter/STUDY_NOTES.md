# Week 8: Mad Libs (Structure + Debugging) - Study Notes

**Name:** Yuwen Chen

## Program Structure

**What helper methods did you create (and what does each one do)?**
[List your methods and briefly describe each]

Answer:I created several helper methods to keep `Main` simple and organized. `ChooseTemplate` handles displaying the menu and validating the user’s template choice. `CollectWords` asks the user for each required word based on the template prompts. `ReadNonEmptyString` ensures the user cannot enter empty input. `ReadYesNo` validates whether the user wants to play again. These methods each handle one clear task.


**Why is it helpful to move code out of `Main` and into helper methods?**
[Explain how this improves readability and reduces bugs]

Answer:Moving code into helper methods makes the program easier to read and understand because each method has a single responsibility. It also makes debugging easier since problems can be isolated to a specific method instead of searching through one long `Main` method. This structure reduces repeated code and lowers the chance of logic errors.


## Data Modeling

**What is the purpose of the `StoryTemplate` class in this assignment?**
[Explain what data it stores and why]

Answer:
The `StoryTemplate` class stores the data needed to generate a Mad Lib story, including the title, the list of prompts, and the template text. It also contains the logic for validating input length and formatting the final story. This keeps story-related logic separate from user interaction logic.

**How did using a template make it easier to support two different stories?**
[Explain how the same logic can work with different prompts/text]

Answer:
Using a template allowed the same program flow to work for multiple stories. The prompts and story text change, but the logic for collecting input and generating the story stays the same. This makes the program flexible and easier to extend with additional templates in the future.

## Testing and Debugging

**Where did you set a breakpoint while debugging this program (what line or method)?**
[Be specific - example: inside GenerateStory, at the beginning of CollectWords, etc.]

Answer:
I set breakpoints inside `GenerateStory` and at the beginning of `CollectWords` to verify that the correct number of inputs were collected and passed into the story formatting logic.

**What did you learn from stepping through your code line by line?**
[Describe how watching execution helped you understand flow or find bugs]

Answer:
Stepping through the code helped me see the exact order in which methods were called and how data flowed between them. It made it clear how user input was stored, validated, and later inserted into the story text.

**What bug or logic mistake did you encounter (and how did you fix it)?**
[Describe a real issue you ran into and how breakpoints/stepping helped]

Answer:
One issue I encountered was a mismatch between the number of prompts and the placeholders in the template string. This caused formatting errors. I fixed it by carefully matching `{0}`, `{1}`, etc., with the correct number of prompts and validating input length in `GenerateStory`.

## What I Learned

**Key takeaways from this week:**
[3 main things you learned]
1. How parallel arrays store related data using shared indexes
2. Why a count variable is important for managing array usage
3. When to use for loops versus foreach loops

**What part of this assignment helped you understand program structure the most?**
[Breaking into methods, using public/private methods, separating concerns, etc.]

Answer:
Designing helper methods and deciding which logic belonged in `Program` versus `StoryTemplate` helped me better understand separation of concerns and clean program structure.

## Time Spent

**Total time:** 3 hours

**Breakdown:**

- Planning structure (methods/classes): [0.5 hours]
- Input validation: [0.5 hours]
- Story templates + formatting: [1 hours]
- Testing and debugging: [0.5 hours]
- Writing documentation: [0.5 hours]

**Most time-consuming part:** [Which aspect took the longest and why?]

Answer:
Testing and debugging took the longest because I needed to carefully match the program behavior with the automated tests and fix compile and logic errors.

## Reflection

**What would you improve if you had more time?**
[Ideas: more templates, better formatting, more validation, etc.]

Answer:
I would add more story templates, improve the formatting of the output, and add more detailed error messages for invalid input.

**How did breaking your program into smaller parts help you debug?**
[Explain the connection between structure and debugging]

Answer:
Smaller methods made it easier to pinpoint where errors occurred. Instead of checking the entire program, I could focus on one method at a time, which made debugging faster and less overwhelming.
