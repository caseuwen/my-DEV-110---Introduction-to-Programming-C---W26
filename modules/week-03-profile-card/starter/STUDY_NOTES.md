# Week 3: Personal Profile Card - Study Notes

**Name:** Yuwen Chen

## Understanding Variables and Data Types

**What are the four main data types you used in this assignment?**
[List string, int, double, and bool - explain what each stores and give examples from your profile card]

Answer:
The four main data types I used were string, int, double, and bool. I used string to store text-based information such as my full name, hometown, major, and dream job. I used int for whole numbers like age, graduation year, favorite number, and age in months. I used double for values that can include decimals, such as GPA and height in inches. I used bool for true/false values, specifically to represent whether the student is full-time or not and whether the student qualifies as an honor student.

**Why did you use `double` for GPA instead of `int`?**
[Explain the difference and why decimal precision matters for GPA]

Answer:
I used double for GPA because GPA values often include decimal points, such as 3.75 or 3.50. Using int would remove the decimal portion and make the GPA inaccurate. Decimal precision is important because even small differences in GPA can affect academic standing and honors eligibility.

**How did you convert the yes/no input into a boolean?**
[Explain the comparison operation you used]

Answer:
I read the user’s input as a string and converted it to lowercase. Then I compared it to the word yes (or y). If it matched, the boolean value was set to true; otherwise, it was set to false. This allowed user-friendly input while still using a boolean internally.

## Data Modeling Decisions

**How did you organize the information into logical groups?**
[Explain why you grouped certain pieces of information together (personal, academic, etc.)]

Answer:
I organized the information into personal information, academic details, additional details, and calculated statistics. This grouping makes the program easier to read and understand, and it reflects how similar information is organized in real-world forms and profiles.

**Which pieces of information did you calculate rather than ask for?**
[List the derived data: birth year, years to graduation, height conversion, honor status, age in months]

Answer:
I calculated the birth year, years to graduation, height in feet and inches, honor student status, and age in months instead of asking the user directly.
**Why is it better to calculate birth year from age rather than ask for both?**
[Explain data consistency and reducing redundant input]

Answer:
Calculating birth year from age reduces redundant input and prevents inconsistent data. If a user entered an age and a birth year that did not match, the data would be unreliable. Calculating it ensures consistency and accuracy.
## Challenges and Solutions

**Biggest challenge with this assignment:**
[What was the hardest part? Type conversion, calculations, formatting, choosing data types?]

Answer:
The biggest challenge was handling user input correctly and converting it into the proper data types without causing runtime errors.

**How you solved it:**
[Explain your approach to overcoming the challenge]

Answer:
I solved this by using parsing methods and validation checks to ensure that the input was valid before using it in calculations. I also tested the program with different inputs to catch errors early
**Most confusing concept:**
[What was hardest to understand? Type casting, modulus for height, boolean logic, or formatting?]

Answer:
The most confusing concept was using the modulus operator to calculate the remaining inches when converting height from inches to feet and inches.
## Type Conversion and Calculations

**How do you convert string input to a number?**
[Explain Parse methods: int.Parse(), double.Parse()]

Answer:
I convert string input to a number using methods like int.Parse or double.Parse. These methods take the text input from the user and convert it into a numeric value so it can be used in calculations.
**What calculation did you use to convert height from inches to feet and inches?**
[Explain: feet = inches / 12, remaining = inches % 12]

Answer:
I divided the total inches by 12 to get the number of feet, then used the modulus operator to find the remaining inches.
**How did you determine if someone is an honor student?**
[Explain the boolean comparison: gpa >= 3.5]

Answer:
I used a comparison that checks whether the GPA is greater than or equal to 3.5. If the condition is true, the student is considered an honor student.
## Output Formatting

**How did you format the GPA to show exactly 2 decimal places?**
[Explain the :F2 format specifier]

Answer:
I formatted the GPA using a format specifier that forces the number to display exactly two decimal places, which makes the output cleaner and more professional.
**How did you display different text based on whether someone is full-time or part-time?**
[Explain the conditional/ternary operator you used]

Answer:
I used a conditional expression that displays “Yes” if the boolean value is true and “No” if it is false. This allows the output to change automatically based on the stored value.
**What techniques did you use to make the output look organized?**
[Discuss alignment, spacing, section headers, borders]

Answer:
I used section headers, spacing, consistent labels, and decorative borders to separate different parts of the profile card and make the output easy to read.
## Real-World Data Modeling

**What other calculated fields could you add to a profile?**
[Think of other derived data: BMI from height/weight, time to birthday, etc.]

Answer:
Other calculated fields could include BMI, days until next birthday, years of work experience, or expected graduation age.
**Why is choosing the right data type important in real applications?**
[Explain memory, precision, and type safety]

Answer:
Choosing the right data type ensures accuracy, prevents errors, and makes programs safer and more efficient. It also helps prevent invalid operations, such as doing math on text.
**How does this profile card relate to real-world applications?**
[Think about social media profiles, job applications, student records systems]

Answer:
This profile card is similar to real-world systems like student record databases, job application forms, and social media profiles where user data is collected, stored, calculated, and displayed.
## What I Learned

**Key takeaways from this week:**
[What are the 3-5 most important things you learned about variables and data modeling?]

1. Different data types are used for different kinds of information.
2. Correct data modeling makes programs more reliable.
3. User input must be validated and converted carefully.
4. Calculated data reduces redundancy and errors.
5. Clean formatting improves user experience.

**Which data type was most challenging to work with and why?**
[Reflect on your experience with string, int, double, or bool]

Answer:
Double was the most challenging because it involves decimal precision and formatting, especially when displaying values like GPA and height.
**How does understanding data types help you write better programs?**
[Explain the benefits of type safety and appropriate data representation]

Answer:
Understanding data types helps prevent errors, makes code easier to read, and ensures that data is stored and processed correctly.
## Testing and Debugging

**What test cases did you use to verify your calculations?**
[List different inputs you tested - edge cases, typical values, etc.]

Answer:
I tested different GPAs including 3.5 and 4.0, different heights with and without decimals, yes/no inputs in different cases, and graduation years both before and after 2026.
**What bugs or errors did you encounter and fix?**
[Describe any type conversion errors, calculation mistakes, or formatting issues]

Answer:
I encountered input conversion errors when users entered invalid data. I fixed this by validating input before using it in calculations.
**How did you validate that your data types were correct?**
[Explain how you checked that GPA, heights, ages worked correctly]

Answer:
I validated the data types by testing edge cases and confirming that calculations and comparisons behaved as expected.
## Time Spent

**Total time:** 5 hours

**Breakdown:**

-   Understanding data types and planning variables: 1 hours
-   Collecting user input with correct types: [1 hours]
-   Implementing calculations: [1 hours]
-   Formatting output: [1 hours]
-   Testing and debugging: [0.5 hours]
-   Writing documentation: [0.5 hours]

**Most time-consuming part:** [Which aspect took the longest and why?]

Answer:
Designing and formatting the output because it required careful alignment and multiple adjustments.
## Reflection

**What would you do differently if you started over?**
[Consider variable names, calculation order, organization, etc.]

Answer:
I would plan the calculations and output format earlier so I could organize the code more efficiently from the beginning.
**How does proper data modeling make programs easier to maintain?**
[Think about readability, consistency, and reducing errors]

Answer:
Proper data modeling improves readability, reduces bugs, and makes it easier to update or extend the program later.
**What real-world system would you like to model next?**
[Shopping cart, game character, recipe calculator, etc.]

Answer:
I would like to model a game character profile system that tracks stats, levels, and abilities.
