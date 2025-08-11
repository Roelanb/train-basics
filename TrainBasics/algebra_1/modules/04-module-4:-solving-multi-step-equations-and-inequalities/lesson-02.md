# Lesson 02: Lesson 2: Introduction to Inequalities

**Module:** Module 4: Solving Multi-Step Equations and Inequalities  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Understand inequality symbols and their meaning
- Solve and graph simple inequalities

## 📚 Lesson Content

---
# Module 4: Solving Multi-Step Equations and Inequalities  
## Lesson 2: Introduction to Inequalities  
### Topic: Algebra  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of the Concepts

### What are Inequalities?

In algebra, an **inequality** is a statement that compares two values or expressions and shows that they are not necessarily equal, but rather one is greater or less than the other. Inequalities are a fundamental part of mathematics and are used in various real-life situations, such as comparing prices, ages, distances, and more.

### Inequality Symbols and Their Meanings

There are five main inequality symbols in algebra:

| Symbol  | Meaning                 | Example         | Verbal Interpretation          |
|---------|-------------------------|-----------------|------------------------------|
| `<`     | Less than               | 3 < 5           | 3 is less than 5             |
| `>`     | Greater than            | 7 > 2           | 7 is greater than 2          |
| `≤`     | Less than or equal to   | x ≤ 10          | x is less than or equal to 10|
| `≥`     | Greater than or equal to| y ≥ 4           | y is greater than or equal to 4|
| `≠`     | Not equal to            | a ≠ b           | a is not equal to b          |

Inequalities are similar to equations, but instead of an '=' sign, you use one of the symbols above.

### Understanding Solutions to Inequalities

A solution to an inequality is any value (or set of values) that makes the inequality true. For example, if you have the inequality `x < 7`, then any number less than 7 (such as 2, 0, or -5) is a solution.

### Solving Simple Inequalities

Solving an inequality means finding all possible values of the variable that make the inequality true. The process is similar to solving equations:

- You can add or subtract the same number from both sides.
- You can multiply or divide both sides by the same number.
- **Important:** If you multiply or divide both sides by a negative number, you must reverse the inequality symbol.

#### Example:
If `-2x > 6`, dividing both sides by -2 gives `x < -3` (notice the direction change of the inequality).

### Graphing Inequalities on a Number Line

To represent the solutions visually, we often use a number line:

- **Open Circle:** Used for `<` or `>` to show the endpoint is *not* included.
- **Closed Circle:** Used for `≤` or `≥` to show the endpoint *is* included.
- **Arrow:** Shows the direction of the numbers that are solutions.

For instance, to graph `x ≥ 2`, put a closed circle at 2 and shade to the right.

---

## 2. Step-by-Step Examples

### Example 1: Solving and Graphing a Simple Inequality

**Problem:** Solve and graph `x + 4 < 9`.

**Step 1:** Subtract 4 from both sides to isolate `x`:

```
x + 4 < 9
x + 4 - 4 < 9 - 4
x < 5
```

**Step 2:** Graph the solution on a number line:

- Draw a number line.
- Place an open circle at 5 (since 5 is *not* included).
- Shade to the left to show all values less than 5.

### Example 2: Solving an Inequality with Multiplication

**Problem:** Solve and graph `3x ≥ 12`.

**Step 1:** Divide both sides by 3 to solve for `x`:

```
3x ≥ 12
3x/3 ≥ 12/3
x ≥ 4
```

**Step 2:** Graph the solution:

- Draw a number line.
- Place a closed circle at 4 (since the endpoint is included).
- Shade to the right to represent all numbers greater than or equal to 4.

### Example 3: Inequality with a Negative Coefficient

**Problem:** Solve and graph `-2y > 6`.

**Step 1:** Divide both sides by -2. **Remember:** When dividing by a negative number, reverse the inequality symbol.

```
-2y > 6
(-2y)/-2 < 6/-2    (Notice the direction change!)
y < -3
```

**Step 2:** Graph the solution:

- Draw a number line.
- Place an open circle at -3.
- Shade to the left for values less than -3.

### Practical Demonstration (Using Python for Visualization)

If you want to visualize the solution set, here's a simple Python code using matplotlib:

```python
import matplotlib.pyplot as plt
import numpy as np

# Example: x < 5
x = np.linspace(0, 10, 400)
y = x < 5

plt.figure(figsize=(8, 1))
plt.plot(x, y, '|', color='blue')
plt.axvline(5, color='black', linestyle='--')
plt.scatter(5, 0, edgecolor='blue', facecolor='white', s=100, zorder=5)  # Open circle
plt.title('x < 5')
plt.yticks([])
plt.show()
```

---

## 3. Hands-On Exercises

**Exercise 1 (Easy):**  
Solve and graph the inequality: `x - 3 > 2`

**Exercise 2 (Medium):**  
Solve and graph: `2y ≤ 8`

**Exercise 3 (Medium):**  
Solve and graph: `-5a ≥ 10`

**Exercise 4 (Challenging):**  
Solve and graph: `7 < z + 2 ≤ 10`

**Exercise 5 (Challenging/Extension):**  
Which numbers are solutions to the inequality `k ≥ -2`?  
a) -5  
b) -2  
c) 0  
d) 3

---

## 4. Additional Resources for Further Learning

- [Khan Academy: Intro to Inequalities](https://www.khanacademy.org/math/algebra/linear_inequalities)
- [Math is Fun: Solving Inequalities](https://www.mathsisfun.com/algebra/inequality-solving.html)
- [Purplemath: Inequalities](https://www.purplemath.com/modules/ineqs.htm)
- [IXL Practice: Inequalities](https://www.ixl.com/math/algebra-1/graph-inequalities)

---

## 5. Key Takeaways and Summary

- Inequalities compare two values and use symbols like `<`, `>`, `≤`, `≥`, and `≠`.
- Solving inequalities is similar to solving equations, but if you multiply or divide by a negative number, you must reverse the inequality symbol.
- The solution to an inequality is a set of numbers rather than a single value.
- Graphing inequalities on a number line helps visualize the solution set: use open circles for strict inequalities (`<`, `>`) and closed circles for inclusive inequalities (`≤`, `≥`).
- Practice solving and graphing simple inequalities to strengthen your understanding.

---

**Congratulations!**  
You have completed the introduction to inequalities. Practice the exercises, explore the additional resources, and you'll be ready for more advanced topics soon!

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Skill Level:** Beginner

### Exercise 2

Problem:** Solve and graph `x + 4 < 9`.

### Exercise 3

Step 1:** Subtract 4 from both sides to isolate `x`:

### Exercise 4

Step 2:** Graph the solution on a number line:

### Exercise 5

Problem:** Solve and graph `3x ≥ 12`.

### Exercise 6

Step 1:** Divide both sides by 3 to solve for `x`:

### Exercise 7

Step 2:** Graph the solution:

### Exercise 8

Problem:** Solve and graph `-2y > 6`.

### Exercise 9

Step 1:** Divide both sides by -2. **Remember:** When dividing by a negative number, reverse the inequality symbol.

### Exercise 10

Step 2:** Graph the solution:

### Exercise 11

Exercise 1 (Easy):**

### Exercise 12

Exercise 2 (Medium):**

### Exercise 13

Exercise 3 (Medium):**

### Exercise 14

Exercise 4 (Challenging):**

### Exercise 15

Exercise 5 (Challenging/Extension):**

### Exercise 16



### Exercise 17

[IXL Practice: Inequalities](https://www.ixl.com/math/algebra-1/graph-inequalities)

### Exercise 18



### Exercise 19

Inequalities compare two values and use symbols like `<`, `>`, `≤`, `≥`, and `≠`.

### Exercise 20

Solving inequalities is similar to solving equations, but if you multiply or divide by a negative number, you must reverse the inequality symbol.

### Exercise 21

The solution to an inequality is a set of numbers rather than a single value.

### Exercise 22

Graphing inequalities on a number line helps visualize the solution set: use open circles for strict inequalities (`<`, `>`) and closed circles for inclusive inequalities (`≤`, `≥`).

### Exercise 23

Practice solving and graphing simple inequalities to strengthen your understanding.

### Exercise 24



### Exercise 25

Congratulations!**

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [Khan Academy: Intro to Inequalities](https://www.khanacademy.org/math/algebra/linear_inequalities)
- [Math is Fun: Solving Inequalities](https://www.mathsisfun.com/algebra/inequality-solving.html)
- [Purplemath: Inequalities](https://www.purplemath.com/modules/ineqs.htm)

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
