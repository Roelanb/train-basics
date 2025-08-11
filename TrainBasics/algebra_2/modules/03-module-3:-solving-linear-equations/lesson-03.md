# Lesson 03: Lesson 3: Equations with Variables on Both Sides

**Module:** Module 3: Solving Linear Equations  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Solve equations where variables appear on both sides
- Recognize and handle no-solution and infinite-solution cases

## 📚 Lesson Content

---

# Module 3: Solving Linear Equations  
## Lesson 3: Equations with Variables on Both Sides

---

## 1. Comprehensive Explanation of the Concepts

### Introduction

In algebra, a key skill is solving equations. So far, you’ve likely seen equations where the variable (like \( x \)) appears only on one side, such as \( 3x + 5 = 11 \). But what happens when the variable appears on both sides? For example:

\[
2x + 3 = x + 7
\]

This is called a linear equation with variables on both sides. Understanding how to solve these equations is crucial because they model many real-world situations, from budgeting to engineering.

---

### Understanding the Structure

A linear equation with variables on both sides generally looks like:

\[
ax + b = cx + d
\]

Where:
- \( a, c \) are coefficients (numbers multiplying the variable)
- \( b, d \) are constants (numbers without variables)

#### The Goal

The objective is to find the value of \( x \) that makes both sides of the equation equal. This process involves simplifying both sides and isolating \( x \).

---

### Step-by-Step Approach

1. **Simplify both sides:** Expand any parentheses and combine like terms.
2. **Get all variables on one side:** Subtract or add terms to move all \( x \) terms to one side.
3. **Move constants to the opposite side:** Transfer numerical values to the other side.
4. **Solve for \( x \):** Isolate \( x \) by dividing or multiplying, as needed.

#### Example

Let’s look at the equation:

\[
3x + 4 = x + 10
\]

**Step 1:** Move all \( x \) terms to one side.

Subtract \( x \) from both sides:

\[
3x - x + 4 = 10
\]
\[
2x + 4 = 10
\]

**Step 2:** Move all constants to the other side.

Subtract 4 from both sides:

\[
2x = 6
\]

**Step 3:** Solve for \( x \):

Divide both sides by 2:

\[
x = 3
\]

---

### Special Cases: No Solution and Infinite Solutions

Not all equations have a single solution. Sometimes, variables cancel out and you’re left with a statement that is either always true or always false.

**Case 1: No Solution**

Suppose:

\[
2x + 5 = 2x - 3
\]

If you subtract \( 2x \) from both sides:

\[
5 = -3
\]

This is never true. Thus, **there is no solution**. The equation is called inconsistent.

**Case 2: Infinite Solutions**

Suppose:

\[
3x + 4 = 3x + 4
\]

Subtract \( 3x \) from both sides:

\[
4 = 4
\]

This is always true, regardless of the value of \( x \). Thus, **there are infinitely many solutions** (the equation is true for all real numbers).

---

### Why Is This Important?

Equations with variables on both sides appear in many contexts: balancing budgets, comparing rates, or determining when two things are equal (like costs or distances). Being able to solve them allows you to analyze and solve a variety of real-life problems.

---

## 2. Step-by-Step Examples

### Example 1: Basic Linear Equation

**Equation:**  
\[
4x - 7 = 2x + 5
\]

**Step 1:** Move all \( x \) terms to one side:

Subtract \( 2x \) from both sides:

\[
4x - 2x - 7 = 5
\]
\[
2x - 7 = 5
\]

**Step 2:** Move constants to the other side:

Add 7 to both sides:

\[
2x = 12
\]

**Step 3:** Solve for \( x \):

\[
x = \frac{12}{2} = 6
\]

---

### Example 2: No Solution Case

**Equation:**  
\[
5x + 3 = 5x - 4
\]

Subtract \( 5x \) from both sides:

\[
3 = -4
\]

This is not possible. **No solution**.

---

### Example 3: Infinite Solutions

**Equation:**  
\[
2x - 1 = 2x - 1
\]

Subtract \( 2x \) from both sides:

\[
-1 = -1
\]

This is always true. **Infinitely many solutions**.

---

### Example 4: Visualizing with Python (Optional)

If you're familiar with basic Python, you can use the `sympy` library to solve equations:

```python
from sympy import symbols, Eq, solve

x = symbols('x')
equation = Eq(4*x - 7, 2*x + 5)
solution = solve(equation, x)
print(solution)  # Output: [6]
```

---

## 3. DETAILED EXERCISES SECTION

---

### Exercise 1: Solving a Budget Equation

**Difficulty:** Beginner  
**Estimated Time:** 10 minutes  
**Objective:** Practice moving variables and constants to solve for \( x \).

**Description:**

Suppose you and a friend are saving money. You have \$10 and save \$3 each week; your friend has \$4 and saves \$5 each week. After how many weeks will you have the same amount of money?

**Instructions:**
1. Let \( x \) represent the number of weeks.
2. Write an equation where your total equals your friend's total.
3. Move all terms with \( x \) to one side, constants to the other.
4. Solve for \( x \).
5. Check your answer by plugging it back into both sides.

**Expected Outcome:**

You will find the number of weeks after which your savings match.

**Hints:**
- Both sides should have an expression involving \( x \).
- Don’t forget to move all \( x \) terms to one side.

**Sample Solution/Approach:**

Let \( x \) = number of weeks

Your total: \( 10 + 3x \)  
Friend’s total: \( 4 + 5x \)

Set equal:

\[
10 + 3x = 4 + 5x
\]

Subtract \( 3x \) from both sides:

\[
10 = 4 + 2x
\]

Subtract 4 from both sides:

\[
6 = 2x
\]

Divide by 2:

\[
x = 3
\]

Check:  
You: \( 10 + 3 \times 3 = 19 \)  
Friend: \( 4 + 5 \times 3 = 19 \)

**Real-World Application:**

This is a classic budgeting scenario, helpful for personal finance planning.

**Extension Challenge:**

Suppose your friend starts with \$0 but saves \$7 each week. After how many weeks will you have more money than your friend?

---

### Exercise 2: Comparing Mobile Plans

**Difficulty:** Intermediate  
**Estimated Time:** 12 minutes  
**Objective:** Apply equations with variables on both sides to a real-world comparison.

**Description:**

Two mobile phone companies offer different plans:
- Plan A: \$20 per month plus \$0.10 per minute.
- Plan B: \$15 per month plus \$0.20 per minute.

How many minutes of calling make the two plans cost the same in a given month?

**Instructions:**
1. Let \( x \) represent the number of minutes.
2. Write an equation where both total costs are equal.
3. Move all \( x \) terms to one side and constants to the other.
4. Solve for \( x \).
5. Interpret your result.

**Expected Outcome:**

You will find the number of minutes where both plans cost the same.

**Hints:**
- Write cost expressions for each plan.
- Make sure to multiply the per-minute rate by \( x \).

**Sample Solution/Approach:**

Plan A: \( 20 + 0.10x \)  
Plan B: \( 15 + 0.20x \)

Set equal:

\[
20 + 0.10x = 15 + 0.20x
\]

Subtract \( 0.10x \) from both sides:

\[
20 = 15 + 0.10x
\]

Subtract 15 from both sides:

\[
5 = 0.10x
\]

Divide both sides by 0.10:

\[
x = 50
\]

So, at 50 minutes, both plans cost the same:  
Plan A: \( 20 + 0.10 \times 50 = \$25 \)  
Plan B: \( 15 + 0.20 \times 50 = \$25 \)

**Real-World Application:**

This type of analysis is useful when choosing the best service plan based on expected usage.

**Extension Challenge:**

Suppose Plan A increases its monthly fee to \$22. At how many minutes do the plans cost the same now?

---

### Exercise 3: Infinite and No Solution Scenarios

**Difficulty:** Intermediate  
**Estimated Time:** 15 minutes  
**Objective:** Identify equations with no solution or infinite solutions.

**Description:**

For each pair of equations below, determine whether there is one solution, no solution, or infinitely many solutions. Explain your reasoning and show all steps.

a) \( 4x + 2 = 4x - 8 \)  
b) \( 5x + 7 = 2(2.5x + 3.5) \)  
c) \( 2x - 7 = 2x - 7 \)

**Instructions:**
1. Simplify each equation.
2. Move all \( x \) terms to one side.
3. Observe what remains (a true statement, a contradiction, or a solvable equation).
4. State the number of solutions and explain.

**Expected Outcome:**

Correct identification of solution type for each equation.

**Hints:**
- Watch for variables cancelling out.
- If you get a statement like \( 0 = 0 \), what does that mean?

**Sample Solution/Approach:**

a) \( 4x + 2 = 4x - 8 \)  
Subtract \( 4x \) from both sides:  
\( 2 = -8 \)  
No solution.

b) \( 5x + 7 = 2(2.5x + 3.5) \)  
Expand right side: \( 2 \times 2.5x = 5x \), \( 2 \times 3.5 = 7 \)  
So, \( 5x + 7 = 5x + 7 \)  
Subtract \( 5x \): \( 7 = 7 \)  
Infinite solutions.

c) \( 2x - 7 = 2x - 7 \)  
Subtract \( 2x \): \( -7 = -7 \)  
Infinite solutions.

**Real-World Application:**

Understanding these cases helps check if a model or system is set up correctly, or if there’s a logical conflict.

**Extension Challenge:**

Create your own equation that has no solution, and one that has infinite solutions.

---

### Exercise 4: Solving for Temperature Conversion

**Difficulty:** Challenge  
**Estimated Time:** 18 minutes  
**Objective:** Use equations with variables on both sides in a scientific context.

**Description:**

The Celsius and Fahrenheit temperature scales relate by the formula:  
\( F = 1.8C + 32 \)

Suppose you’re given two thermometers, one in Celsius and one in Fahrenheit, and you want to find out at what temperature their readings are numerically equal (the number is the same on both scales).

**Instructions:**
1. Let \( x \) be the temperature where the scales read the same.
2. Set up the equation: \( x = 1.8x + 32 \).
3. Move all \( x \) terms to one side.
4. Solve for \( x \).
5. Interpret your result.

**Expected Outcome:**

You will find the temperature at which both thermometers show the same number.

**Hints:**
- Remember to subtract \( 1.8x \) from both sides.
- The answer will be a negative temperature.

**Sample Solution/Approach:**

\( x = 1.8x + 32 \)

Subtract \( 1.8x \) from both sides:

\( x - 1.8x = 32 \)  
\( -0.8x = 32 \)

Divide both sides by \(-0.8\):

\( x = \frac{32}{-0.8} = -40 \)

**Result:**  
At \(-40^\circ\), both Celsius and Fahrenheit scales read the same number.

**Real-World Application:**

This helps in science and engineering, especially in international contexts where both temperature scales are used.

**Extension Challenge:**

At what temperature does the Fahrenheit reading exceed the Celsius reading by 50?

---

## 4. Additional Resources for Further Learning

- [Khan Academy: Equations with variables on both sides](https://www.khanacademy.org/math/algebra/solving-linear-equations/linear-equations-with-variables-on-both-sides/v/equations-with-variables-on-both-sides)
- [Purplemath: Solving equations with variables on both sides](https://www.purplemath.com/modules/solvelin2.htm)
- [Math is Fun: Linear Equations](https://www.mathsisfun.com/algebra/linear-equations.html)
- [CK-12: Variables on Both Sides](https://www.ck12.org/algebra/solving-equations-with-variables-on-both-sides/lesson/Solving-Equations-with-Variables-on-Both-Sides-ALG1/)

---

## 5. Key Takeaways and Summary

- **Equations with variables on both sides** require moving all variable terms to one side and constants to the other.
- Always simplify both sides before solving.
- If variable terms cancel out and you’re left with a true statement, there are **infinite solutions**.
- If variable terms cancel and you’re left with a false statement, there is **no solution**.
- These equations model many real-world situations, such as comparing plans, budgeting, and scientific formulas.
- Practice identifying and solving these equations to build your algebraic reasoning skills.

---

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### 🎯 Exercise 1

<details>
<summary><strong>Click to view exercise details</strong></summary>

Exercise 1: Comparing Cell Phone Plans

**Title:** Comparing Two Cell Phone Plans Using Linear Equations

**Skill/Concept:** Setting up and solving equations with variables on both sides in a real-world context.

### Instructions:

1. **Background:** Two friends, Jamie and Taylor, are comparing cell phone plans.  
   - Plan A charges a fixed fee of \$20 plus \$5 per gigabyte (GB) of data used.
   - Plan B charges a fixed fee of \$30 plus \$3 per GB.

2. **Set Up the Equation:**  
   - Let \( x \) represent the number of GBs used in a month.
   - Write an equation to find the number of GBs where both plans cost the same.

3. **Equation Formulation:**  
   - Plan A: \( 20 + 5x \)  
   - Plan B: \( 30 + 3x \)  
   - Set them equal: \( 20 + 5x = 30 + 3x \)

4. **Solving Step-by-Step:**  
   - Subtract \( 3x \) from both sides.  
   - Subtract 20 from both sides.  
   - Divide both sides by the coefficient of \( x \).

5. **Interpret the Solution:**  
   - State for how many GBs both plans cost the same.
   - Check your answer by substituting back.

6. **Reflect:**  
   - Explain which plan is cheaper for fewer or greater GBs.

**What to Observe/Produce:**  
- An equation with variables on both sides.
- Step-by-step algebraic solution.
- Interpretation of the solution in the context of the problem.

**Common Pitfalls:**  
- Forgetting to subtract the variable term from both sides.
- Not properly aligning like terms.
- Not interpreting the answer in the context (e.g., negative or non-whole number of GBs).

**Real-World Application:**  
- This mirrors real-life choices where costs depend on usage, such as mobile data, utilities, or subscriptions.

**Solution with Explanation:**  
\[
20 + 5x = 30 + 3x \\
5x - 3x = 30 - 20 \\
2x = 10 \\
x = 5
\]
**At 5 GB, both plans cost the same.**  
- For fewer than 5 GB, Plan A is cheaper; for more than 5 GB, Plan B is cheaper.

---

</details>

---

### 🎯 Exercise 2

<details>
<summary><strong>Click to view exercise details</strong></summary>

Exercise 2: Solving for No Solution or All Solutions

**Title:** Identifying When Equations Have No Solution or Infinite Solutions

**Skill/Concept:** Recognizing and handling special cases: no solution and infinite solutions.

### Instructions:

1. **Given Equations:**  
   For each equation below, perform the steps to determine if it has one solution, no solution, or infinite solutions.

   a) \( 4x + 7 = 4x + 15 \)  
   b) \( 6x - 2 = 2(3x - 1) \)  
   c) \( 7x + 3 = 3x + 4x + 3 \)

2. **Simplify Both Sides:**  
   - Combine like terms, distribute as needed.

3. **Isolate Variable Terms:**  
   - Subtract variable terms from both sides.

4. **Analyze the Result:**  
   - If the variable cancels and a true statement remains (e.g., \( 7 = 7 \)), there are infinite solutions.
   - If the variable cancels and a false statement remains (e.g., \( 7 = 15 \)), there is no solution.
   - If the variable remains, solve as usual.

5. **State the Type of Solution:**  
   - For each, clearly state if there is no solution, infinite solutions, or one solution.

6. **Explain Your Reasoning:**  
   - Write a sentence explaining how you know.

**What to Observe/Produce:**  
- Clear work showing simplification and reasoning for each equation.
- Classification of solution types.

**Common Pitfalls:**  
- Failing to fully simplify both sides first.
- Mistaking a "true" statement for a solution rather than infinite solutions.
- Forgetting to check for these special cases.

**Real-World Application:**  
- In engineering or budgeting, sometimes constraints cannot be satisfied (no solution), or any value works (infinite solutions).

**Solutions with Explanations:**  
a) \( 4x + 7 = 4x + 15 \)  
   \( 4x + 7 - 4x = 15 \)  
   \( 7 = 15 \) → **No solution** (the equation is never true).

b) \( 6x - 2 = 2(3x - 1) \)  
   \( 6x - 2 = 6x - 2 \)  
   \( 6x - 2 - 6x = -2 \)  
   \( -2 = -2 \) → **Infinite solutions** (always true).

c) \( 7x + 3 = 3x + 4x + 3 \)  
   \( 7x + 3 = 7x + 3 \)  
   \( 7x + 3 - 7x = 3 \)  
   \( 3 = 3 \) → **Infinite solutions** (always true).

---

</details>

---

Exercise 3: Budgeting for a School Event

**Title:** Budget Balancing: Equations with Variables on Both Sides

**Skill/Concept:** Applying equations with variables on both sides to a practical budgeting scenario.

### Instructions:

1. **Scenario:**  
   - The school is planning a dance.  
   - Ticket sales are projected at \$8 per ticket.  
   - There are two venues:
     - Venue A charges a flat fee of \$200 plus \$2 per student attending.
     - Venue B charges a flat fee of \$300 plus \$1 per student.

2. **Objective:**  
   - Find the number of students (\( x \)) for which the cost is the same for both venues.

3. **Set Up the Equation:**  
   - Venue A: \( 200 + 2x \)  
   - Venue B: \( 300 + 1x \)  
   - Set equal: \( 200 + 2x = 300 + x \)

4. **Solve the Equation:**  
   - Subtract \( x \) from both sides.
   - Subtract 200 from both sides.
   - Solve for \( x \).

5. **Interpret the Solution:**  
   - What does the solution mean for the event planners?
   - How many tickets must be sold for the costs to be equal?

6. **Check Your Work:**  
   - Substitute your answer back into both original cost formulas to verify equality.

7. **Decision Making:**  
   - Based on your answer, if you expect fewer or more students, which venue should you choose?

**What to Observe/Produce:**  
- A correctly set up and solved equation.
- A clear interpretation of your answer and decision.

**Common Pitfalls:**  
- Switching the fixed fee and per-student amounts.
- Failing to check your answer.

**Real-World Application:**  
- This models real budgeting decisions for events, helping to choose the most cost-effective option.

**Solution with Explanation:**  
\[
200 + 2x = 300 + x \\
2x - x = 300 - 200 \\
x = 100
\]
- **If 100 students attend, both venues cost the same.**
- For fewer than 100 students, Venue A is cheaper; for more than 100, Venue B is better.

---

---

### 🎯 Exercise 4

<details>
<summary><strong>Click to view exercise details</strong></summary>

Exercise 4: Error Analysis in Solving Equations

**Title:** Detecting and Correcting Errors in Algebraic Solutions

**Skill/Concept:** Critical thinking and error analysis in solving equations with variables on both sides.

### Instructions:

1. **Given Student Work:**  
   A student solves the equation \( 5x - 9 = 3x + 7 \) as follows:

   - Step 1: \( 5x - 9 = 3x + 7 \)
   - Step 2: \( 5x = 3x + 16 \) (added 9 to both sides)
   - Step 3: \( 2x = 16 \) (subtracted 3x from both sides)
   - Step 4: \( x = 8 \) (divided both sides by 2)

2. **Analyze Each Step:**  
   - For each step, determine if it is correct. If incorrect, explain why and correct it.

3. **Redo the Problem:**  
   - Write out the correct steps to solve the equation.

4. **Reflect:**  
   - What common mistake(s) did the student make? How can you avoid this?

5. **Check the Solution:**  
   - Substitute your answer back into the original equation to verify.

6. **Explain:**  
   - In a sentence, describe why careful step-by-step work is crucial in solving equations.

**What to Observe/Produce:**  
- Error identification and corrected solution.
- Justification for each correction.
- Verification of your answer.

**Common Pitfalls:**  
- Incorrectly adding or subtracting terms on both sides.
- Losing track of negative signs or constants.

**Real-World Application:**  
- Error analysis is vital in any technical field to ensure accurate results.

**Partial Solution with Explanation:**  
- Step 2 error: When adding 9 to both sides, the right side should be \( 3x + 16 \), which the student did correctly.  
- Steps 3 and 4 are correct.  
- So, \( x = 8 \).

**Verification:**  
\[
5(8) - 9 = 3(8) + 7 \\
40 - 9 = 24 + 7 \\
31 = 31
\]
- The answer is correct, but always check each step for accuracy.

---

These exercises provide a progressive and practical approach to mastering equations with variables on both sides, with a focus on real-life relevance and critical thinking.

</details>

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [Khan Academy: Equations with variables on both sides](https://www.khanacademy.org/math/algebra/solving-linear-equations/linear-equations-with-variables-on-both-sides/v/equations-with-variables-on-both-sides)
- [Purplemath: Solving equations with variables on both sides](https://www.purplemath.com/modules/solvelin2.htm)
- [Math is Fun: Linear Equations](https://www.mathsisfun.com/algebra/linear-equations.html)
- [CK-12: Variables on Both Sides](https://www.ck12.org/algebra/solving-equations-with-variables-on-both-sides/lesson/Solving-Equations-with-Variables-on-Both-Sides-ALG1/)
- 
- **Equations with variables on both sides** require moving all variable terms to one side and constants to the other.
- Always simplify both sides before solving.
- If variable terms cancel out and you’re left with a true statement, there are **infinite solutions**.
- If variable terms cancel and you’re left with a false statement, there is **no solution**.
- These equations model many real-world situations, such as comparing plans, budgeting, and scientific formulas.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
