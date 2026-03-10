# Week 9: Score Stats (Methods + LINQ) - Study Notes

**Name:** Yuwen Chen

## Methods and Decomposition

**Why is it helpful to break a program into small methods?**
[Think about readability, testing, and debugging]

Answer:
Breaking a program into small methods makes the code easier to read and understand because each method focuses on one specific task. It also helps with debugging because if something goes wrong, it is easier to locate the problem in a smaller section of code. In addition, smaller methods make testing simpler since each method can be checked individually. This approach also makes programs more organized and easier to maintain.

## LINQ (Stats + Method Chaining)

**Which LINQ methods did you use for basic statistics?**
[Examples: Min, Max, Average, Count with predicates]

Answer:
The LINQ methods used for basic statistics were Min, Max, Average, and Count. The Min method was used to find the lowest score, Max was used to find the highest score, and Average was used to calculate the mean score. The Count method was used both for the total number of scores and for counting passing or failing scores using conditions.

**Which LINQ methods did you chain together for reports?**
[Examples: Where + OrderByDescending, OrderByDescending + Take]

Answer:
Several LINQ methods were chained together to generate reports. For example, Where + OrderByDescending was used to filter scores based on passing or failing and then sort them from highest to lowest. Another example is OrderByDescending + Take, which was used to find the top scores in the list.
**Why is it helpful to put score logic in a class (ScoreReport) instead of keeping everything in Program?**
[Think about organization, reuse, and readability]

Answer:
Putting the score logic in a separate class like ScoreReport helps organize the code better. The Program class can focus on user input and program flow, while the ScoreReport class handles all calculations and reporting. This separation improves readability and makes the program easier to expand or reuse later.
## What I Learned

**Key takeaways from this week:**
[3-5 main things you learned]

1. How to break a program into smaller methods to make the code easier to manage.
2. How to use LINQ methods like Min, Max, Average, and Count to analyze data.
3. How to chain LINQ methods together to filter, sort, and select data.
4. How classes help organize logic and keep programs more structured.
5. How separating input logic from processing logic improves code clarity.

**Which concept felt easiest (methods or LINQ) and why?**

Answer:
Methods felt easier because I have already practiced breaking code into smaller functions in previous assignments. LINQ was interesting but required more attention to understand how method chaining works and how different LINQ operations combine together.
## Time Spent

**Total time:** 3 hours

**Breakdown:**

- Understanding the starter code: 0.5 hours
- Implementing the print methods: 1 hours
- LINQ method chaining: 0.75 hours
- Testing and debugging: 0.25 hours
- Writing documentation: 0.5 hours

**Most time-consuming part:** [Which aspect took the longest and why?]

Answer:
The most time-consuming part was implementing the LINQ method chaining because I had to carefully think about the order of operations such as filtering first and then sorting the results.

## Reflection

**What would you improve next time?**

Answer:
Next time I would try to plan the program structure earlier and sketch out the methods before writing code. This would help me implement the logic more smoothly and reduce the amount of debugging later.
**How did methods make this program easier to work on?**

Answer:
Methods made the program easier to work on because each method handled one specific task, such as printing statistics or sorting scores. This made the code easier to read and understand, and it allowed me to focus on one part of the program at a time instead of dealing with everything in one large block of code.
