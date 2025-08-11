# Lesson 03: Lesson 3: Introduction to Functions

**Module:** Module 5: Introduction to Graphing and Functions  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Understand the concept of a function
- Represent functions with tables, graphs, and equations

## 📚 Lesson Content

---
# Module 5: Introduction to Graphing and Functions
## Lesson 3: Introduction to Functions
**Topic:** Algebra  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of the Concepts

### What is a Function?

In algebra, a **function** is a special relationship or rule that assigns each input exactly one output. Think of a function as a machine: you put something in (the input), and the machine follows a rule to produce an output. For example, if the function rule is “add 2,” and you input 3, the output is 5.

#### Input, Output, and Rule

- **Input (usually called x):** The value you give to the function.
- **Output (usually called y or f(x)):** The result after applying the function rule to the input.
- **Rule:** The process or formula that tells you how to get from the input to the output.

**Example:**  
Let’s say the rule is “multiply by 3.”  
- If you input 2, the output is 2 × 3 = 6.
- If you input 4, the output is 4 × 3 = 12.

This can be written as a function:  
f(x) = 3x

Here, "f" names the function, "x" is the input, and "3x" is the rule.

### Representing Functions

There are three primary ways to represent functions:

#### 1. Tables

A table lists inputs and their corresponding outputs. For example, for the function f(x) = x + 1:

| x (input) | f(x) (output) |
|-----------|---------------|
|     1     |       2       |
|     2     |       3       |
|     3     |       4       |

#### 2. Equations

An equation shows the rule for the function. For example,  
f(x) = 2x - 5

This means: to find the output, multiply the input by 2 and then subtract 5.

#### 3. Graphs

A graph visually shows how the input and output are related. Usually, the x-axis represents the input, and the y-axis (or f(x)-axis) represents the output.

For the function f(x) = x + 1, the graph is a straight line because for every increase in x, f(x) increases by the same amount.

### Real-Life Examples

- **Vending Machine:** You select a code (input), and the machine dispenses a snack (output).
- **Temperature Conversion:** Converting Celsius to Fahrenheit can be written as a function: F(C) = 1.8C + 32.

### Why Are Functions Important?

Functions help us model and solve real-world problems by showing how one quantity depends on another. They are foundational for understanding algebra, graphs, and advanced math topics.

---

## 2. Step-by-Step Examples

### Example 1: Function as a Table

Suppose we have the function rule f(x) = 2x.

Let’s make a table for x = 1, 2, 3, 4:

| x | f(x) = 2x |
|---|-----------|
| 1 |     2     |
| 2 |     4     |
| 3 |     6     |
| 4 |     8     |

**How to build the table:**
- For each x, multiply by 2 to get f(x).

---

### Example 2: Function as an Equation

Given f(x) = x² (x squared).

- If x = 1, f(1) = 1 × 1 = 1
- If x = 2, f(2) = 2 × 2 = 4
- If x = 3, f(3) = 3 × 3 = 9

---

### Example 3: Function as a Graph

Let’s plot the function f(x) = x + 2.

| x | f(x) |
|---|------|
| 0 |  2   |
| 1 |  3   |
| 2 |  4   |
| 3 |  5   |

Plot these points on a graph: (0,2), (1,3), (2,4), (3,5). Connecting the dots forms a straight line.

#### Practical Demonstration with Code (using Python and matplotlib):

```python
import matplotlib.pyplot as plt

# Define the function
def f(x):
    return x + 2

# Prepare data
x_values = [0, 1, 2, 3]
y_values = [f(x) for x in x_values]

# Plot
plt.plot(x_values, y_values, marker='o')
plt.title('Graph of f(x) = x + 2')
plt.xlabel('x')
plt.ylabel('f(x)')
plt.grid(True)
plt.show()
```

---

## 3. Hands-On Exercises

### Exercise 1: Table Completion (Easy)
Fill in the missing outputs for the function f(x) = 2x + 1.

| x | f(x) = 2x + 1 |
|---|---------------|
| 0 |      ?        |
| 1 |      ?        |
| 2 |      ?        |
| 3 |      ?        |

---

### Exercise 2: Equation Writing (Medium)
Write a function rule (equation) for the following table:

| x | y |
|---|---|
| 1 | 4 |
| 2 | 7 |
| 3 | 10|

---

### Exercise 3: Graphing (Challenging)
Plot the points for the function f(x) = x² for x = 0, 1, 2, 3, 4 on graph paper or using a digital tool. Connect the points and describe the shape of the graph.

---

### Exercise 4: Real-World Function (Application)
A taxi company charges $3 to start the ride plus $2 for every mile driven. Write the function rule, f(m), where m is the number of miles. Fill in the table for m = 0, 1, 2, 3.

---

## 4. Additional Resources for Further Learning

- [Khan Academy: Introduction to Functions](https://www.khanacademy.org/math/algebra/x2f8bb11595b61c86:functions)
- [Math is Fun: Functions](https://www.mathsisfun.com/sets/function.html)
- [Desmos Graphing Calculator](https://www.desmos.com/calculator) (Try graphing your own functions)
- [CK-12 Functions](https://www.ck12.org/book/ck-12-algebra-i/section/2.1/)

---

## 5. Key Takeaways and Summary

- A **function** matches each input to exactly one output according to a specific rule.
- Functions can be represented in **tables** (lists of inputs/outputs), **equations** (rules with variables), and **graphs** (visual plots).
- Understanding how to move between tables, graphs, and equations helps you see patterns and relationships in data.
- Functions are used to model real-life situations, such as pricing, conversions, and more.
- Mastering functions is essential for progressing in algebra and higher-level mathematics.

---

**End of Lesson**

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Topic:** Algebra

### Exercise 2

Skill Level:** Beginner

### Exercise 3

Example:**

### Exercise 4

How to build the table:**

### Exercise 5



### Exercise 6



### Exercise 7



### Exercise 8



### Exercise 9

End of Lesson**

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [Khan Academy: Introduction to Functions](https://www.khanacademy.org/math/algebra/x2f8bb11595b61c86:functions)
- [Math is Fun: Functions](https://www.mathsisfun.com/sets/function.html)
- [Desmos Graphing Calculator](https://www.desmos.com/calculator) (Try graphing your own functions)
- [CK-12 Functions](https://www.ck12.org/book/ck-12-algebra-i/section/2.1/)
- 
- A **function** matches each input to exactly one output according to a specific rule.
- Functions can be represented in **tables** (lists of inputs/outputs), **equations** (rules with variables), and **graphs** (visual plots).
- Understanding how to move between tables, graphs, and equations helps you see patterns and relationships in data.
- Functions are used to model real-life situations, such as pricing, conversions, and more.
- Mastering functions is essential for progressing in algebra and higher-level mathematics.
- 

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
