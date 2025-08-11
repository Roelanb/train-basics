# Lesson 03: Lesson 3: Introduction to Functions

**Module:** Module 5: Introduction to Graphing and Functions  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Understand the concept of a function
- Differentiate between functions and non-functions

## 📚 Lesson Content

---

# Module 5: Introduction to Graphing and Functions  
**Lesson 3: Introduction to Functions**  
**Topic:** Algebra  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of the Concepts

### What is a Function?

In algebra, a function is a special kind of relationship between two sets of values, often called the input (domain) and the output (range). A function assigns exactly **one output** to each input. In simpler terms: for every value you put in, the function gives you only one value out.

Think of a function as a machine:
- **Input:** You put something in (for example, a number).
- **Process:** The machine does something to your input (like doubling it, adding 3, or squaring it).
- **Output:** You get a result.

#### Example:
If you have a function that adds 2 to any number you give it, then:
- Input: 3 → Output: 5 (because 3 + 2 = 5)
- Input: 7 → Output: 9 (because 7 + 2 = 9)

We often write functions using letters (like \( f \), \( g \), or \( h \)), and the function is described by an equation:
- \( f(x) = x + 2 \) means "the function \( f \) takes an input \( x \) and outputs \( x + 2 \)".

### Notation and Vocabulary

- **Domain:** The set of all possible inputs (x-values).
- **Range:** The set of all possible outputs (f(x)-values).
- **Function notation:** \( f(x) \) is read as "f of x".

For example, if \( f(x) = 2x \), then:
- \( f(3) = 2 \times 3 = 6 \)
- \( f(-1) = 2 \times -1 = -2 \)

### Functions vs. Non-Functions

A **function** assigns *exactly one* output to each input. A **non-function** might assign *more than one* output to some inputs.

#### Function:
- Input: 2 → Output: 5  
- Input: 2 → Output: 5 (still okay, same result)

#### Not a Function (Non-Function):
- Input: 2 → Output: 5  
- Input: 2 → Output: 7 (not okay, same input, different outputs)

A classic way to check whether a relation is a function is the **vertical line test** on a graph: If you can draw a vertical line that touches the graph at more than one point at the same x-value, then it's not a function.

### Why Are Functions Important?

Functions are everywhere! They describe relationships:
- Speed as a function of time.
- Cost as a function of the number of items.
- Temperature as a function of location or time.

Understanding functions helps us model real-world situations, make predictions, and solve problems in science, engineering, finance, and everyday life.

---

## 2. Step-by-Step Examples with Practical Demonstrations

### Example 1: Is it a Function? (Table)

Suppose you have the following table:

| x | y |
|---|---|
| 1 | 3 |
| 2 | 6 |
| 3 | 9 |
| 4 | 12 |

**Step 1:** Look at each input (x-value).  
**Step 2:** Do any x-values have more than one y-value?  
- No. Each x has exactly one y.  
**Conclusion:** This is a function.

### Example 2: Not a Function (Table)

| x | y |
|---|---|
| 1 | 3 |
| 2 | 6 |
| 2 | 7 |
| 3 | 9 |

**Step 1:** Look for repeated x-values with different y-values.  
- x = 2 pairs with y = 6 and y = 7  
**Conclusion:** This is *not* a function.

### Example 3: Using Function Notation

Let \( f(x) = x^2 \).  
Find \( f(2) \), \( f(-3) \), \( f(0) \).

- \( f(2) = (2)^2 = 4 \)
- \( f(-3) = (-3)^2 = 9 \)
- \( f(0) = (0)^2 = 0 \)

### Example 4: Visual Test (Vertical Line Test)

Suppose you have the graph of a circle, \( x^2 + y^2 = 4 \).

Draw a vertical line at \( x = 1 \).  
- The line crosses the circle at two points (one above, one below).
- So, for \( x = 1 \), there are two possible y-values.
**Conclusion:** The circle is *not* a function.

### Example 5: Simple Python Demonstration

```python
# Define a function in Python
def f(x):
    return 2 * x + 1

# Test the function for some values
print(f(1))  # Output: 3
print(f(4))  # Output: 9
```
This code shows how you can define and use a function in a programming language.

---

## 3. Detailed Exercises Section

---

### Exercise 1: Identify Functions from Tables  
**Difficulty:** Beginner  
**Estimated Time:** 10 minutes  
**Objective:** Determine whether a relation given as a table is a function.

**Description:**  
You will be given two tables, each showing inputs (x) and outputs (y). Your task is to decide which of them represent functions and explain why. This exercise helps you practice identifying functions using tabular data, a skill useful in math, science, and data analysis.

**Instructions:**
1. Study the two tables below:

    **Table A:**
    | x | y |
    |---|---|
    | 2 | 7 |
    | 4 | 9 |
    | 5 | 11 |
    | 2 | 8 |

    **Table B:**
    | x | y |
    |---|---|
    | 1 | 3 |
    | 2 | 6 |
    | 3 | 9 |
    | 4 | 12 |

2. For each table, check if every input x has only one output y.
3. Write whether each table is a function or not and explain your reasoning.

**Expected Outcome:**  
- Clear identification of which table is a function, with a brief explanation for each.

**Hints:**
- Look for repeated x-values with different y-values.
- If the same x appears with more than one y, it's not a function.

**Sample Solution/Approach:**  
- **Table A:** x = 2 appears twice with y = 7 and y = 8. Not a function.
- **Table B:** Each x appears once. Is a function.

**Real-World Application:**  
In data management, ensuring each identifier (like a student ID) maps to only one person is like ensuring a function.

**Extension Challenge:**  
Create your own table (5 entries) that is *not* a function, and explain why.

---

### Exercise 2: Vertical Line Test on Graphs  
**Difficulty:** Beginner  
**Estimated Time:** 12 minutes  
**Objective:** Use the vertical line test to determine if a graph represents a function.

**Description:**  
You will analyze two graphs: one is a straight line, and the other is a circle. Your goal is to use the vertical line test to determine which graph represents a function. This helps you visually recognize functions, which is foundational in graphing and interpreting real-world data.

**Instructions:**
1. Use the provided images (or imagine):  
    - **Graph 1:** y = 2x + 1 (a straight line)
    - **Graph 2:** x² + y² = 4 (a circle)
2. Imagine drawing vertical lines at various x-values.
3. For each graph, state whether any vertical line would cross the graph in more than one place.
4. Decide if each graph represents a function or not, and explain.

**Expected Outcome:**  
- Correct identification of which graph is a function, with justification.

**Hints:**
- A function can pass the vertical line test at all x-values.
- For a circle, try x = 0.

**Sample Solution/Approach:**  
- **Graph 1:** Any vertical line crosses once. This is a function.
- **Graph 2:** Some vertical lines (e.g., x = 0) cross twice. Not a function.

**Real-World Application:**  
The vertical line test is used in computer graphics to check if a shape can represent a function for rendering curves.

**Extension Challenge:**  
Sketch (or describe) a graph that is *not* a function but *almost* passes the vertical line test.

---

### Exercise 3: Function Notation in Real Life  
**Difficulty:** Intermediate  
**Estimated Time:** 15 minutes  
**Objective:** Apply function notation to a real-world scenario.

**Description:**  
Suppose the temperature in a city at hour \( x \) after midnight is given by the function \( T(x) = 2x + 10 \). You will calculate temperatures at different times and interpret the meaning. This exercise connects mathematical functions to practical contexts like weather prediction.

**Instructions:**
1. For \( x = 0 \), \( x = 3 \), and \( x = 7 \), find the temperature using the given function.
2. Explain what \( T(0) \) represents in context.
3. If the temperature is 24°C, at what hour did this occur? (Solve for \( x \) when \( T(x) = 24 \))

**Expected Outcome:**  
- Correct calculations for each time.
- Clear explanation of what \( T(0) \) means.
- Solution for \( x \) when \( T(x) = 24 \).

**Hints:**
- Substitute x into the formula for each time.
- For the reverse calculation, solve \( 2x + 10 = 24 \).

**Sample Solution/Approach:**  
1. \( T(0) = 2 \times 0 + 10 = 10 \) (temperature at midnight)
2. \( T(3) = 2 \times 3 + 10 = 16 \)
3. \( T(7) = 2 \times 7 + 10 = 24 \)
4. \( 2x + 10 = 24 \) → \( 2x = 14 \) → \( x = 7 \)

**Real-World Application:**  
Weather apps use functions to model and predict temperature changes over time.

**Extension Challenge:**  
If the temperature rises faster, say \( T(x) = 3x + 10 \), how does that change your answers?

---

### Exercise 4: Coding Your Own Function  
**Difficulty:** Challenge  
**Estimated Time:** 20 minutes  
**Objective:** Implement and test a function in Python (or pseudo-code).

**Description:**  
You will write a function in Python (or pseudo-code) that takes an input (number of hours worked) and returns the total pay, given a pay rate of $15 per hour. This exercise demonstrates how mathematical functions are used in programming and payroll systems.

**Instructions:**
1. Write a Python function named `calculate_pay(hours)` that multiplies the input by 15.
2. Test the function with 5, 8, and 10 hours.
3. What is the pay for 0 hours?
4. Modify the function to include overtime: for any hours above 8, pay $22.50 per hour (1.5 times the normal rate).

**Expected Outcome:**  
- Correct Python code for both regular and overtime pay.
- Test results for the given inputs.

**Hints:**
- Use an if-statement for overtime.
- For overtime, calculate extra hours and add to the base pay.

**Sample Solution/Approach:**
```python
def calculate_pay(hours):
    if hours <= 8:
        return hours * 15
    else:
        overtime = hours - 8
        return (8 * 15) + (overtime * 22.5)

print(calculate_pay(5))   # Output: 75
print(calculate_pay(8))   # Output: 120
print(calculate_pay(10))  # Output: 120 + (2 * 22.5) = 165
print(calculate_pay(0))   # Output: 0
```

**Real-World Application:**  
Payroll software uses functions to calculate employee wages based on hours worked and overtime.

**Extension Challenge:**  
Add input validation: if the input is negative, return an error message.

---

## 4. Additional Resources for Further Learning

- [Khan Academy: Introduction to Functions](https://www.khanacademy.org/math/algebra/x2f8bb11595b61c86:functions)
- [Purplemath: What Is a Function?](https://www.purplemath.com/modules/fcns.htm)
- [Math is Fun: Functions](https://www.mathsisfun.com/sets/function.html)
- [Desmos Graphing Calculator](https://www.desmos.com/calculator): Try graphing your own functions!

---

## 5. Key Takeaways and Summary

- **A function** is a rule or relationship that assigns *exactly one* output for every input.
- Functions can be described with equations, tables, graphs, or even computer code.
- To identify a function, make sure that no input has more than one output (table) or apply the vertical line test (graph).
- Functions are crucial for modeling and solving real-world problems, from predicting weather to calculating pay.
- Mastering functions is foundational for further study in algebra, science, and technology.

---

**End of Lesson 3: Introduction to Functions**

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### 🎯 Exercise 1

<details>
<summary><strong>Click to view exercise details</strong></summary>

Exercise 1: **Function or Not? Classifying Relationships**

### Skill/Concept Reinforced:
Identifying whether a given relationship is a function.

### Instructions:

1. Read each scenario below, which describes a relationship between two sets of values.
2. For each scenario, determine if the relationship represents a function.
3. Explain your reasoning for each answer in 1-2 sentences.
4. Fill in a table for each scenario, listing the input and output pairs.
5. Identify any input values that correspond to more than one output.
6. Summarize your findings: What key feature makes a relationship a function?
7. Reflect on one real-world example from your own experience that could be a function.

**Scenarios:**
- **A.** Each employee at a company is assigned one unique employee ID number.
- **B.** A student can register for several different classes, and each class can have several students.
- **C.** Every US state has exactly one capital city.
- **D.** A vending machine returns a random snack for every dollar inserted.

### What Learners Should Produce:
- Completed tables with input/output pairs.
- Written explanations for each scenario.
- A summary of function characteristics.
- A personal real-world example.

### Common Pitfalls:
- Confusing cases where one input gives multiple outputs (not a function) with cases where multiple inputs share the same output (can still be a function).
- Not providing clear reasoning for answers.

### Real-World Application:
Understanding how functions model consistent, predictable relationships in fields like computer programming, business (e.g., employee ID systems), and geography.

### Partial Solution & Explanation:
**A. Employee to ID:**  
- Input: Employee name; Output: ID number.  
- Each employee gets one unique ID. No employee has more than one ID. **This is a function.**

**B. Student to Classes:**  
- Input: Student; Output: Classes registered.  
- Each student can have multiple classes (multiple outputs per input). **Not a function.**

**Summary:**  
A function assigns exactly one output to each input. Multiple outputs for a single input mean it’s not a function.

---

</details>

---

### 🎯 Exercise 2

<details>
<summary><strong>Click to view exercise details</strong></summary>

Exercise 2: **Mapping Diagrams – Visualizing Functions**

### Skill/Concept Reinforced:
Using mapping diagrams to visually represent functions and non-functions.

### Instructions:

1. Given the following input and output lists, draw a mapping diagram by connecting each input to its output(s):
   - Inputs: {1, 2, 3, 4}
   - Outputs: {5, 6, 7}
   - Pairs: (1,5), (2,6), (3,7), (4,6)
2. Repeat the process for this set:
   - Inputs: {a, b, c}
   - Outputs: {x, y}
   - Pairs: (a,x), (b,x), (c,y), (a,y)
3. For each diagram, clearly indicate which lines represent input-output assignments.
4. Determine which diagram represents a function, and which does not.
5. Explain your reasoning based on the “one input, one output” rule.
6. Try creating your own small mapping diagram with at least 3 inputs and 3 outputs, ensuring it is a function.
7. Share your diagrams and written explanations with a partner or in your learning journal.

### What Learners Should Produce:
- Two mapping diagrams (one function, one non-function).
- A self-created mapping diagram (function).
- Written explanations of their decisions.

### Common Pitfalls:
- Drawing multiple lines from one input to multiple outputs (not a function).
- Confusing multiple inputs mapping to the same output (this is still a function).

### Real-World Application:
Mapping diagrams are used in computer science for illustrating input-output processes and in logistics for matching resources to destinations.

### Partial Solution & Explanation:
- **First Diagram:** Each input has only one output. **This is a function.**
- **Second Diagram:** Input 'a' maps to both 'x' and 'y' (multiple outputs). **Not a function.**

---

</details>

---

### 🎯 Exercise 3

<details>
<summary><strong>Click to view exercise details</strong></summary>

Exercise 3: **Function Machines: Inputs and Outputs in Daily Life**

### Skill/Concept Reinforced:
Applying the concept of functions to real-world “function machines.”

### Instructions:

1. Imagine a “function machine” that performs a specific rule: “Multiply the input by 2 and add 3.”
2. Select a set of input numbers: {2, 4, 7, 10}.
3. For each input, pass it through the function machine and write down the output.
4. Now, imagine a non-function machine: “If the input is even, output both the input and the input minus 1. If odd, output the input only.”
5. Use the same set of inputs and write down all possible outputs for each.
6. For each machine, create a table showing all input-output pairs.
7. Analyze: Which machine is a function? Why or why not?
8. Think of a real-life process (e.g., making a smoothie, sending a letter) that could be described as a function. Explain how it fits the definition.

### What Learners Should Produce:
- Two tables: one for the function machine, one for the non-function.
- Written analysis of which is a function.
- Real-life function example.

### Common Pitfalls:
- Forgetting to apply the function rule correctly to each input.
- Not recognizing that multiple outputs from one input means it’s not a function.

### Real-World Application:
Many real-life processes (e.g., converting currency, recipe measurements) can be described as functions if each input yields a single, consistent output.

### Solution with Explanations:
- **Function machine outputs:**  
  Input 2: (2×2)+3=7  
  Input 4: (4×2)+3=11  
  Input 7: (7×2)+3=17  
  Input 10: (10×2)+3=23  
  **Each input has one output – this is a function.**

- **Non-function machine:**  
  Input 2: outputs 2 and 1  
  Input 4: outputs 4 and 3  
  Input 7: output 7  
  Input 10: outputs 10 and 9  
  **Some inputs have multiple outputs – not a function.**

---

</details>

---

### 🎯 Exercise 4

<details>
<summary><strong>Click to view exercise details</strong></summary>

Exercise 4: **Spot the Function in Everyday Data**

### Skill/Concept Reinforced:
Connecting the concept of functions to real-world data and tables.

### Instructions:

1. Consider the following table showing hours worked and pay earned (at $15 per hour):

   | Hours Worked | Pay ($) |
   |--------------|---------|
   | 2            | 30      |
   | 4            | 60      |
   | 6            | 90      |
   | 8            | 120     |

2. For each row, check: Does each “Hours Worked” value correspond to exactly one “Pay” value?
3. Now, imagine a second table where some “Hours Worked” values appear more than once, but with different pay amounts:

   | Hours Worked | Pay ($) |
   |--------------|---------|
   | 2            | 30      |
   | 2            | 40      |
   | 4            | 60      |
   | 6            | 90      |

4. Analyze whether each table represents a function. Give reasons for your answer, using the formal definition.
5. Think of other work scenarios: Could “employee to hours worked” be a function? Why or why not?
6. Explain how keeping accurate payroll records relies on functions for fairness and clarity.
7. Create your own simple data table that represents a function, and explain your reasoning.

### What Learners Should Produce:
- Analysis of both tables (function or not).
- Written explanations.
- Their own data table (function).
- Reflection on why functions matter in real-world record-keeping.

### Common Pitfalls:
- Ignoring repeated inputs with different outputs (signals not a function).
- Misunderstanding that multiple identical outputs for different inputs is allowed.

### Real-World Application:
Functions are crucial in payroll, billing, and record-keeping systems. Ensuring each input (e.g., hours worked) leads to the correct, unique output (pay) is foundational for fairness and accuracy.

### Partial Solution & Explanation:
- **First table:** Each hours worked value matches one pay value. **This is a function.**
- **Second table:** Hours worked = 2 maps to both 30 and 40. **Not a function.**

---

These exercises will help students internalize the definition of a function, see it visually, apply it to real-world scenarios, and understand its importance in everyday algebraic thinking.

</details>

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [Khan Academy: Introduction to Functions](https://www.khanacademy.org/math/algebra/x2f8bb11595b61c86:functions)
- [Purplemath: What Is a Function?](https://www.purplemath.com/modules/fcns.htm)
- [Math is Fun: Functions](https://www.mathsisfun.com/sets/function.html)
- [Desmos Graphing Calculator](https://www.desmos.com/calculator): Try graphing your own functions!
- 
- **A function** is a rule or relationship that assigns *exactly one* output for every input.
- Functions can be described with equations, tables, graphs, or even computer code.
- To identify a function, make sure that no input has more than one output (table) or apply the vertical line test (graph).
- Functions are crucial for modeling and solving real-world problems, from predicting weather to calculating pay.
- Mastering functions is foundational for further study in algebra, science, and technology.
- 

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
