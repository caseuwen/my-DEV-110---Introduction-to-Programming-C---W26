# Week 7: Class Roster Builder (Arrays) - Study Notes

**Name:** yuwen chen

## Arrays and `count`

**What are “parallel arrays” and how did you use them in this assignment?**
[Explain how rosterNames and rosterCredits stay lined up by index]

Answer:
Parallel arrays are multiple arrays where related data is stored at the same index. In this assignment, rosterNames and rosterCredits are parallel arrays, meaning a student’s name and their credit count are always stored at the same index so the information stays matched correctly.
**What is the purpose of the `count` variable?**
[Explain how it tracks how many roster slots are “in use”]

Answer:
The count variable keeps track of how many students are currently stored in the roster. It tells the program how many slots in the arrays are actually in use, rather than assuming the entire array is full.
**Where did you use `count` in loops and why?**
[Explain why you loop 0..count-1 instead of using the full array length]

Answer:
I used count as the loop limit when printing, copying, and sorting the roster so the program only processes valid student data. Looping from 0 to count − 1 avoids empty or unused array elements.
## Printing and Sorting

**How did you print the class roster using a `foreach` loop?**
[Describe building an array of roster lines and then printing each line]

Answer:
I first built a string array containing formatted roster lines using a for loop. Then I used a foreach loop to print each line, which made the output logic cleaner and easier to read.
**How did you sort the roster while keeping names and credits aligned?**
[Describe copying the used roster into new arrays and using Array.Sort on parallel arrays]

Answer:
I copied only the used portion of the roster into new arrays and then used Array.Sort on the parallel arrays. This allows one array to be the sort key while the other stays aligned automatically.
## What I Learned

**Key takeaways from this week:**
[3-5 main things you learned]

1. How parallel arrays store related data using shared indexes
2. Why a count variable is important for managing array usage
3. When to use for loops versus foreach loops
4. How Array.Sort works with parallel arrays
5. How input validation improves program reliability

**Which loop felt most natural to use and why?**

Answer:
The for loop felt most natural because it gives full control over indexes, which is especially useful when working with arrays and the count variable.
## Time Spent

**Total time:** 4.5 hours

**Breakdown:**

- Planning the arrays/menu: [0.5 hours]
- Input validation: [0.5 hours]
- Add + print roster features: [1.5 hours]
- Sorting feature: [1 hours]
- Testing and debugging: [0.5 hours]
- Writing documentation: [0.5 hours]

**Most time-consuming part:** [Which aspect took the longest and why?]

Answer:
Implementing the sorting feature took the most time because it required copying only the used array elements and making sure names and credits stayed aligned after sorting.
## Reflection

**What would you do differently next time?**

Answer:
Next time, I would plan the helper methods earlier so the main menu logic is simpler from the start and requires less refactoring later.
**How did using `for` and `foreach` improve your understanding of arrays?**

Answer:
Using both loops helped me understand when index control is necessary and when it’s better to simply process all elements. It clarified how arrays are accessed and managed in real programs.
