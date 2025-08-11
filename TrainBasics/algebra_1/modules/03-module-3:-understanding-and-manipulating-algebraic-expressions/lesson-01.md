# Lesson 01: Lesson 1: Combining Like Terms

**Module:** Module 3: Understanding and Manipulating Algebraic Expressions  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Identify and combine like terms in expressions
- Simplify algebraic expressions

## 📚 Lesson Content

---
# Module 3: Understanding and Manipulating Algebraic Expressions  
## Lesson 1: Combining Like Terms  
**Topic:** Algebra  
**Skill Level:** Beginner  

---

## 1. Comprehensive Explanation of the Concepts

### What Are Algebraic Expressions?

An **algebraic expression** is a combination of numbers, variables (letters that represent unknown values), and mathematical operations (such as addition, subtraction, multiplication, and division). For example:  
- \( 2x + 3 \)
- \( 4a - 5b + 2a \)
- \( 7y + 2y - y \)

These expressions do not contain an equals sign (=) and are not equations, but they can be manipulated and simplified.

### What Are Terms?

A **term** in an algebraic expression is a single part of the expression separated by a plus (+) or minus (-) sign. Terms can be:
- Constants (just numbers, e.g., 5 or -3)
- Variables with coefficients (e.g., 2x, -4y)

For example, in \( 3x + 2y - 7 \), there are three terms: \( 3x \), \( 2y \), and \( -7 \).

### What Are Like Terms?

**Like terms** are terms that have the same variable(s) raised to the same power(s). Only the coefficients (the numbers in front of the variables) can be different.

- \( 3x \) and \( 5x \) are like terms (both have the variable \( x \)).
- \( 7y \) and \( -2y \) are like terms (both have the variable \( y \)).
- \( 4a^2 \) and \( -a^2 \) are like terms (both have the variable \( a^2 \)).
- \( 5x \) and \( 5y \) are **not** like terms (\( x \) and \( y \) are different variables).
- \( 2x \) and \( 2x^2 \) are **not** like terms (\( x \) and \( x^2 \) are different).

### Why Combine Like Terms?

Combining like terms helps us to **simplify** algebraic expressions, making them easier to work with and understand. This is a foundational skill for solving equations and many other algebraic operations.

### How to Identify and Combine Like Terms

**Step 1: Identify like terms**  
Look for terms that have exactly the same variables raised to the same powers.

**Step 2: Combine by adding or subtracting coefficients**  
Add or subtract the coefficients of the like terms while keeping the variable part unchanged.

**Example:**  
\( 2x + 5x = (2 + 5)x = 7x \)

**Step 3: Rewrite the simplified expression**  
After combining, write the new, simpler expression.

**Note:**  
Constants (numbers without variables) are also considered like terms with each other.

#### Key Points
- Only like terms can be combined.
- The variable part (including exponents) must be exactly the same for terms to be like terms.
- Coefficients are the only part that can be added or subtracted when combining like terms.

---

## 2. Step-by-Step Examples

### Example 1: Simple Expression

**Expression:**  
\( 2x + 3x \)

**Step 1:** Identify like terms.  
Both terms have the variable \( x \).

**Step 2:** Add the coefficients.  
\( 2 + 3 = 5 \)

**Step 3:** Write the simplified expression.  
\( 2x + 3x = 5x \)

---

### Example 2: Multiple Variables and Constants

**Expression:**  
\( 4a + 7b - 2a + 3 \)

**Step 1:** Identify like terms.  
- \( 4a \) and \( -2a \) are like terms (both have \( a \)).
- \( 7b \) is by itself (no other \( b \) terms).
- \( 3 \) is a constant.

**Step 2:** Combine like terms.
- \( 4a - 2a = 2a \)
- \( 7b \) remains as is.
- \( 3 \) remains as is.

**Step 3:** Write the simplified expression.  
\( 2a + 7b + 3 \)

---

### Example 3: Including Negative Coefficients

**Expression:**  
\( 5y - 3y + 8 - 2 \)

**Step 1:** Identify like terms.  
- \( 5y \) and \( -3y \) are like terms.
- \( 8 \) and \( -2 \) are like terms (constants).

**Step 2:** Combine like terms.
- \( 5y - 3y = 2y \)
- \( 8 - 2 = 6 \)

**Step 3:** Write the simplified expression.  
\( 2y + 6 \)

---

### Example 4: Practical Demonstration (Python Code)

Let's use Python to combine like terms in a simple way.

```python
# Dictionary to represent terms: key = variable(s), value = coefficient
terms = {'x': 2, 'y': 3, 'x': 5}  # Note: duplicate keys will overwrite in Python dictionaries

# Correct way: sum coefficients for each variable
from collections import defaultdict

expression = ['2x', '3y', '5x']

coeffs = defaultdict(int)
for term in expression:
    if term[-1].isalpha():
        coeff = int(term[:-1])
        var = term[-1]
        coeffs[var] += coeff
    else:
        coeffs['const'] += int(term)

for var, coeff in coeffs.items():
    if var == 'const':
        print(f"{coeff}")
    else:
        print(f"{coeff}{var}")
```
**Output:**
```
7x
3y
```
This shows \( 2x + 5x = 7x \), and \( 3y \) remains.

---

## 3. Hands-On Exercises

### Exercise 1 (Easy)
Simplify the following expression by combining like terms:  
**\( 4x + 2x \)**

---

### Exercise 2 (Medium)
Simplify:  
**\( 5a + 3b - 2a + 7b \)**

---

### Exercise 3 (Medium)
Simplify:  
**\( 8y - 3 + 2y + 4 \)**

---

### Exercise 4 (Challenging)
Simplify:  
**\( 6x - 2y + 3x + 5y - x \)**

---

### Exercise 5 (Challenging)
Simplify:  
**\( 7m - 4n + 2 - 3m + n - 5 \)**

---

## 4. Additional Resources for Further Learning

- [Khan Academy: Combining like terms](https://www.khanacademy.org/math/algebra/introduction-to-algebra/alg1-combining-like-terms/v/combining-like-terms)
- [Math is Fun: Like Terms](https://www.mathsisfun.com/algebra/like-terms.html)
- [Purplemath: Combining Like Terms](https://www.purplemath.com/modules/like_term.htm)
- [IXL: Combine like terms](https://www.ixl.com/math/grade-6/combine-like-terms)

---

## 5. Key Takeaways and Summary

- **Like terms** are terms that have the exact same variable(s) raised to the same power(s).
- **Combining like terms** involves adding or subtracting their coefficients while keeping the variable part unchanged.
- **Simplifying algebraic expressions** makes them easier to use in further calculations.
- Only like terms can be combined; different variables or exponents mean the terms are not like.
- Mastering this skill is essential for solving equations and progressing in algebra.

---

### Remember:  
**Identify, Combine, and Simplify.** Practice regularly, and soon combining like terms will become second nature!

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Topic:** Algebra

### Exercise 2

Skill Level:** Beginner

### Exercise 3

Like terms** are terms that have the same variable(s) raised to the same power(s). Only the coefficients (the numbers in front of the variables) can be different.

### Exercise 4

Step 1: Identify like terms**

### Exercise 5

Step 2: Combine by adding or subtracting coefficients**

### Exercise 6

Example:**

### Exercise 7

Step 3: Rewrite the simplified expression**

### Exercise 8

Note:**

### Exercise 9

Expression:**

### Exercise 10

Step 1:** Identify like terms.

### Exercise 11

Step 2:** Add the coefficients.

### Exercise 12

Step 3:** Write the simplified expression.

### Exercise 13

Expression:**

### Exercise 14

Step 1:** Identify like terms.

### Exercise 15

Step 2:** Combine like terms.

### Exercise 16

Step 3:** Write the simplified expression.

### Exercise 17

Expression:**

### Exercise 18

Step 1:** Identify like terms.

### Exercise 19

Step 2:** Combine like terms.

### Exercise 20

Step 3:** Write the simplified expression.

### Exercise 21

Output:**

### Exercise 22

\( 4x + 2x \)**

### Exercise 23



### Exercise 24

\( 5a + 3b - 2a + 7b \)**

### Exercise 25



### Exercise 26

\( 8y - 3 + 2y + 4 \)**

### Exercise 27



### Exercise 28

\( 6x - 2y + 3x + 5y - x \)**

### Exercise 29



### Exercise 30

\( 7m - 4n + 2 - 3m + n - 5 \)**

### Exercise 31



### Exercise 32

Identify, Combine, and Simplify.** Practice regularly, and soon combining like terms will become second nature!

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [Khan Academy: Combining like terms](https://www.khanacademy.org/math/algebra/introduction-to-algebra/alg1-combining-like-terms/v/combining-like-terms)
- [Math is Fun: Like Terms](https://www.mathsisfun.com/algebra/like-terms.html)
- [Purplemath: Combining Like Terms](https://www.purplemath.com/modules/like_term.htm)
- [IXL: Combine like terms](https://www.ixl.com/math/grade-6/combine-like-terms)
- 
- **Like terms** are terms that have the exact same variable(s) raised to the same power(s).
- **Combining like terms** involves adding or subtracting their coefficients while keeping the variable part unchanged.
- **Simplifying algebraic expressions** makes them easier to use in further calculations.
- Only like terms can be combined; different variables or exponents mean the terms are not like.
- Mastering this skill is essential for solving equations and progressing in algebra.
- 

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
