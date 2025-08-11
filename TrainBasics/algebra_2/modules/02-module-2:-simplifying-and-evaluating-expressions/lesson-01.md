# Lesson 01: Lesson 1: Combining Like Terms

**Module:** Module 2: Simplifying and Evaluating Expressions  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Identify like terms in algebraic expressions
- Simplify expressions by combining like terms

## 📚 Lesson Content

---

# Module 2: Simplifying and Evaluating Expressions  
## Lesson 1: Combining Like Terms  
**Topic:** Algebra  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of the Concepts

### Introduction

Algebra is a branch of mathematics that uses symbols, letters, and numbers to represent relationships and solve problems. In algebraic expressions, we often see terms that are similar or "like" each other. Simplifying these expressions by combining like terms is one of the first and most important skills to master in algebra.

### What Are Algebraic Expressions?

An **algebraic expression** is a mathematical statement that includes numbers, variables (like x or y), and operations (such as addition, subtraction, multiplication, or division). For example:  
- \( 3x + 5 \)
- \( 2a + 4b - 7a \)

### What Are Terms?

A **term** is a single part of an expression, separated by plus (+) or minus (–) signs. For example, in \( 4x + 3y - 7 \), the terms are \( 4x \), \( 3y \), and \( -7 \).

### What Are Like Terms?

**Like terms** are terms that have the same variable(s) raised to the same power. The coefficients (the numbers in front of the variables) can be different, but the variable part must be exactly the same.

**Examples of like terms:**
- \( 2x \) and \( 5x \) (both have \( x \))
- \( 3y^2 \) and \( -7y^2 \) (both have \( y^2 \))
- \( -4ab \) and \( 9ab \) (both have \( ab \))

**Examples of NOT like terms:**
- \( 2x \) and \( 2y \) (different variables)
- \( 3x \) and \( 3x^2 \) (one has \( x \), one has \( x^2 \))
- \( 4ab \) and \( 4a \) (one has \( ab \), one has \( a \))

### Why Combine Like Terms?

Combining like terms makes expressions simpler and easier to work with. It's a key step before solving equations, evaluating expressions, or applying algebra to real-world problems.

### How to Combine Like Terms

1. **Identify like terms:** Look for terms that have the same variable(s) raised to the same power.
2. **Add or subtract the coefficients:** Keep the variable part the same and combine the numbers in front (the coefficients).
3. **Write the simplified expression:** Replace the like terms with their combined result.

**Example:**

\( 3x + 5x \)
- Both are like terms (\( x \)).
- Add the coefficients: \( 3 + 5 = 8 \).
- Result: \( 8x \).

If there are constants (numbers without variables), they can also be combined with other constants.

**Example:**

\( 2x + 3y + 7 + 4x - 2y + 5 \)
- Combine \( 2x \) and \( 4x \): \( 2x + 4x = 6x \)
- Combine \( 3y \) and \( -2y \): \( 3y - 2y = 1y \) or just \( y \)
- Combine \( 7 \) and \( 5 \): \( 7 + 5 = 12 \)
- Simplified expression: \( 6x + y + 12 \)

### Common Mistakes to Avoid

- Only combine terms with **exactly** the same variable part.
- Do not combine terms with different variables or exponents.
- Don't forget negative signs—they belong to the term that follows them.

### Why Is This Useful?

Simplifying expressions by combining like terms helps us:
- Make calculations easier.
- Prepare for solving equations.
- Clearly see relationships between parts of a problem.
- Model and solve real-world problems, such as budgeting or measuring.

---

## 2. Step-by-Step Examples with Practical Demonstrations

### Example 1: Basic Combination

**Expression:** \( 7a + 3a \)

**Steps:**
1. Identify like terms: Both \( 7a \) and \( 3a \) have the variable \( a \).
2. Add the coefficients: \( 7 + 3 = 10 \).
3. Write the result: \( 10a \).

---

### Example 2: Including Constants

**Expression:** \( 4x + 9 + 2x - 5 \)

**Steps:**
1. Identify like terms: \( 4x \) and \( 2x \) (\( x \) terms), \( 9 \) and \( -5 \) (constants).
2. Combine \( x \) terms: \( 4x + 2x = 6x \).
3. Combine constants: \( 9 - 5 = 4 \).
4. Write the simplified expression: \( 6x + 4 \).

---

### Example 3: Multiple Variables and Signs

**Expression:** \( 5y - 3x + 2y + 8x - y \)

**Steps:**
1. Group like terms:
   - \( y \) terms: \( 5y + 2y - y \)
   - \( x \) terms: \( -3x + 8x \)
2. Combine \( y \) terms: \( 5 + 2 - 1 = 6 \) (\( y \)), so \( 6y \).
3. Combine \( x \) terms: \( -3 + 8 = 5 \), so \( 5x \).
4. Write the simplified expression: \( 6y + 5x \).

---

### Example 4: With Exponents

**Expression:** \( 4z^2 + 3z + 5z^2 - 2z \)

**Steps:**
1. Group like terms:
   - \( z^2 \) terms: \( 4z^2 + 5z^2 = 9z^2 \)
   - \( z \) terms: \( 3z - 2z = 1z \) or just \( z \)
2. Write the simplified expression: \( 9z^2 + z \).

---

### Demonstration with Python Code

You can also use code to combine like terms in simple expressions. Here’s a Python snippet:

```python
from collections import defaultdict
import re

def combine_like_terms(expression):
    terms = re.findall(r'([+-]?\s*\d*)([a-zA-Z]*)', expression.replace(' ', ''))
    result = defaultdict(int)
    for coef, var in terms:
        if coef in ('', '+'):
            coef = 1
        elif coef == '-':
            coef = -1
        else:
            coef = int(coef.replace('+', ''))
        result[var] += coef
    simplified = []
    for var in sorted(result.keys(), key=lambda x: (len(x), x)):
        coef = result[var]
        if coef == 0: continue
        if var:
            term = f"{coef if coef != 1 else ''}{var}"
        else:
            term = f"{coef}"
        simplified.append(term)
    return " + ".join(simplified).replace('+ -', '- ')

# Example usage:
expr = "4x + 9 + 2x - 5"
print(combine_like_terms(expr))  # Output: 6x + 4
```

---

## 3. Detailed Exercises Section

---

### Exercise 1: Simplifying a Shopping List

**Difficulty:** Beginner  
**Estimated Time:** 10 minutes  
**Objective:** Identify and combine like terms in a real-world context.

**Description:**  
Imagine you're helping your family prepare a shopping list for a party. The list is a bit disorganized, with similar items listed at different places. Your task is to simplify the list by combining like items, just as you would combine like terms in algebra.

**Instructions:**
1. Consider the following "shopping list" as an algebraic expression:  
   \( 3\text{apples} + 2\text{bananas} + 5\text{apples} + 4\text{bananas} + 1\text{apple} \)
2. Identify the like terms (same fruit).
3. Add the coefficients (quantities) for each fruit.
4. Write the simplified version of the shopping list.

**Expected Outcome:**  
A simplified shopping list with the total number of apples and bananas.

**Hints:**
- Look for all terms with "apples" and all with "bananas".
- Add the numbers in front of each fruit.

**Sample Solution/Approach:**
- Apples: \( 3 + 5 + 1 = 9 \)
- Bananas: \( 2 + 4 = 6 \)
- Simplified list: \( 9\text{apples} + 6\text{bananas} \)

**Real-World Application:**  
Just as you combine like terms in algebra, simplifying a shopping list by grouping similar items makes shopping easier and avoids mistakes.

**Extension Challenge:**  
What if you buy 2 more bananas and 3 fewer apples at the store? Update your simplified list to reflect the change.

---

### Exercise 2: Organizing a Budget with Variables

**Difficulty:** Beginner  
**Estimated Time:** 12 minutes  
**Objective:** Combine like terms involving variables and constants.

**Description:**  
You're planning a party and keeping track of expenses. The cost for decorations, food, and treats is represented with variables:  
- Decorations: \( d \)
- Food: \( f \)
- Treats: \( t \)  
Your current record shows:  
\( 2d + 3f + 5 + 4d + 2t + 7 - f \)

**Instructions:**
1. Identify all like terms (same variables or constants).
2. Combine the coefficients for each type of expense and the constants.
3. Write the simplified budget expression.

**Expected Outcome:**  
A simplified algebraic expression for the total budget.

**Hints:**
- Group all \( d \), \( f \), and \( t \) terms separately.
- Remember to add or subtract the coefficients.
- Combine the constants last.

**Sample Solution/Approach:**
- Decorations (\( d \)): \( 2d + 4d = 6d \)
- Food (\( f \)): \( 3f - f = 2f \)
- Treats (\( t \)): \( 2t \)
- Constants: \( 5 + 7 = 12 \)
- Final expression: \( 6d + 2f + 2t + 12 \)

**Real-World Application:**  
This is similar to combining expenses in budgeting—grouping costs to see the total for each category and the overall budget.

**Extension Challenge:**  
If you receive a discount of $4 on decorations, how does the expression change?

---

### Exercise 3: Simplifying Expressions with Exponents

**Difficulty:** Intermediate  
**Estimated Time:** 15 minutes  
**Objective:** Combine like terms, including those with exponents.

**Description:**  
You are reviewing a science experiment where measurements are recorded as follows:  
\( 4h^2 + 5h + 3 + 2h^2 - 2h + 7 \)  
Your task is to simplify this expression by combining like terms.

**Instructions:**
1. Identify terms with the same variable and exponent (\( h^2 \), \( h \)), and constants.
2. Add or subtract the coefficients appropriately.
3. Write out the fully simplified expression.

**Expected Outcome:**  
A simplified expression that clearly shows totals for \( h^2 \), \( h \), and constants.

**Hints:**
- The exponent matters: only combine terms if both variable and exponent match.
- Constants (numbers without variables) are like terms.

**Sample Solution/Approach:**
- \( h^2 \) terms: \( 4h^2 + 2h^2 = 6h^2 \)
- \( h \) terms: \( 5h - 2h = 3h \)
- Constants: \( 3 + 7 = 10 \)
- Final simplified expression: \( 6h^2 + 3h + 10 \)

**Real-World Application:**  
Combining like terms with exponents is common in science and engineering for combining measurements, forces, or other quantities.

**Extension Challenge:**  
Suppose you double all the \( h^2 \) terms due to a correction. What is the new simplified expression?

---

### Exercise 4: Expression Analysis in a Word Problem

**Difficulty:** Intermediate  
**Estimated Time:** 20 minutes  
**Objective:** Translate a word problem to an algebraic expression and combine like terms.

**Description:**  
A landscaper is planting trees and flowers in a park. The number of trees planted each day is represented by \( t \), and the number of flowers by \( f \). Over a week, the records show:  
- Monday: \( 2t + 5f \)
- Tuesday: \( 3t + 2f \)
- Wednesday: \( 4f \)
- Thursday: \( t + 3f \)
- Friday: \( 2t + 2f \)

Combine all the terms to find the total number of trees and flowers planted in the week.

**Instructions:**
1. Write the sum of all expressions for each day.
2. Group like terms (\( t \) and \( f \)).
3. Add the coefficients to find the total for each.

**Expected Outcome:**  
The total number of trees (\( t \)) and flowers (\( f \)) planted during the week.

**Hints:**
- List all the \( t \) coefficients and add.
- List all the \( f \) coefficients and add.

**Sample Solution/Approach:**
- \( t \) terms: \( 2 + 3 + 0 + 1 + 2 = 8t \)
- \( f \) terms: \( 5 + 2 + 4 + 3 + 2 = 16f \)
- Total: \( 8t + 16f \)

**Real-World Application:**  
This process is similar to tracking inventory or resources in a business or project over time.

**Extension Challenge:**  
If each tree costs $10 and each flower costs $2, write an expression for the total cost.

---

### Exercise 5: Challenge—Combining Terms from a Data Table

**Difficulty:** Challenge  
**Estimated Time:** 25 minutes  
**Objective:** Interpret data and convert it into an algebraic expression; simplify by combining like terms.

**Description:**  
A small business tracks its weekly sales (in units) for three products: A, B, and C. The data is shown below:

| Day      | Product A | Product B | Product C |
|----------|-----------|-----------|-----------|
| Monday   |    5      |    3      |    2      |
| Tuesday  |    2      |    4      |    3      |
| Wednesday|    3      |    2      |    4      |
| Thursday |    4      |    3      |    1      |
| Friday   |    1      |    5      |    2      |

Write an algebraic expression for total sales for each product over the week and combine like terms to find the weekly totals for each product.

**Instructions:**
1. For each product, add up the daily sales.
2. Write the sum for each product as \( a \), \( b \), and \( c \).
3. Write the final simplified expression for total sales.

**Expected Outcome:**  
An expression showing the total units sold for each product over the week.

**Hints:**
- For each product, add the numbers down the column.
- The result should be a sum of three terms.

**Sample Solution/Approach:**
- Product A: \( 5 + 2 + 3 + 4 + 1 = 15a \)
- Product B: \( 3 + 4 + 2 + 3 + 5 = 17b \)
- Product C: \( 2 + 3 + 4 + 1 + 2 = 12c \)
- Final expression: \( 15a + 17b + 12c \)

**Real-World Application:**  
This mirrors analyzing sales data in a business, helping managers understand performance and plan inventory.

**Extension Challenge:**  
If each unit of product A brings $20, B brings $15, and C brings $10, what is the total revenue for the week? Write and calculate the expression.

---

## 4. Additional Resources for Further Learning

- [Khan Academy: Combining Like Terms](https://www.khanacademy.org/math/algebra/one-variable-linear-equations/variable-expressions-terms/v/combining-like-terms)
- [Math is Fun: Like Terms](https://www.mathsisfun.com/algebra/like-terms.html)
- [Purplemath: Combining Like Terms](https://www.purplemath.com/modules/like_term.htm)
- [CK-12 Foundation: Combining Like Terms](https://www.ck12.org/algebra/combining-like-terms/lesson/Combining-Like-Terms-ALG/)

---

## 5. Key Takeaways and Summary

- **Like terms** are terms that have the same variables raised to the same power.
- **Combining like terms** involves adding or subtracting their coefficients while keeping the variable part the same.
- This process makes algebraic expressions simpler and is an essential skill for solving equations and modeling real-world problems.
- Always group and combine only those terms with matching variable parts.
- Practicing with real-life scenarios—like shopping lists or budgets—helps reinforce the skill.

**Remember:**  
Mastering the ability to identify and combine like terms is a foundation for success in algebra and beyond!

---

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Topic:** Algebra

---

### Exercise 2

📝 **Task:** Skill Level:** Beginner

---

### 🎯 Exercise 3

<details>
<summary><strong>Click to view exercise details</strong></summary>

Like terms** are terms that have the same variable(s) raised to the same power. The coefficients (the numbers in front of the variables) can be different, but the variable part must be exactly the same.

</details>

---

### Exercise 4

📝 **Task:** Examples of like terms:**

---

### Exercise 5

📝 **Task:** Examples of NOT like terms:**

---

### Exercise 6

📝 **Task:** Example:**

---

### Exercise 7

📝 **Task:** Example:**

---

### Exercise 8

📝 **Task:** Expression:** \( 7a + 3a \)

---

### Exercise 9

📝 **Task:** Steps:**

---

### Exercise 10

📝 **Task:** Expression:** \( 4x + 9 + 2x - 5 \)

---

### Exercise 11

📝 **Task:** Steps:**

---

### Exercise 12

📝 **Task:** Expression:** \( 5y - 3x + 2y + 8x - y \)

---

### Exercise 13

📝 **Task:** Steps:**

---

### Exercise 14

📝 **Task:** Expression:** \( 4z^2 + 3z + 5z^2 - 2z \)

---

### Exercise 15

📝 **Task:** Steps:**

---

### Exercise 16

📝 **Task:** 

---

### Exercise 17

📝 **Task:** Difficulty:** Beginner

---

### Exercise 18

📝 **Task:** Estimated Time:** 10 minutes

---

### Exercise 19

📝 **Task:** Objective:** Identify and combine like terms in a real-world context.

---

### Exercise 20

📝 **Task:** Description:**

---

### Exercise 21

📝 **Task:** Instructions:**

---

### Exercise 22

📝 **Task:** Expected Outcome:**

---

### Exercise 23

📝 **Task:** Hints:**

---

### Exercise 24

📝 **Task:** Look for all terms with "apples" and all with "bananas".

---

### Exercise 25

📝 **Task:** Add the numbers in front of each fruit.

---

### Exercise 26

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 27

📝 **Task:** Apples: \( 3 + 5 + 1 = 9 \)

---

### Exercise 28

📝 **Task:** Bananas: \( 2 + 4 = 6 \)

---

### Exercise 29

📝 **Task:** Simplified list: \( 9\text{apples} + 6\text{bananas} \)

---

### Exercise 30

📝 **Task:** Real-World Application:**

---

### Exercise 31

📝 **Task:** Extension Challenge:**

---

### Exercise 32

📝 **Task:** 

---

### Exercise 33

📝 **Task:** Difficulty:** Beginner

---

### Exercise 34

📝 **Task:** Estimated Time:** 12 minutes

---

### Exercise 35

📝 **Task:** Objective:** Combine like terms involving variables and constants.

---

### Exercise 36

📝 **Task:** Description:**

---

### Exercise 37

📝 **Task:** Decorations: \( d \)

---

### Exercise 38

📝 **Task:** Food: \( f \)

---

### Exercise 39

📝 **Task:** Treats: \( t \)

---

### Exercise 40

📝 **Task:** Instructions:**

---

### Exercise 41

📝 **Task:** Expected Outcome:**

---

### Exercise 42

📝 **Task:** Hints:**

---

### Exercise 43

📝 **Task:** Group all \( d \), \( f \), and \( t \) terms separately.

---

### Exercise 44

📝 **Task:** Remember to add or subtract the coefficients.

---

### Exercise 45

📝 **Task:** Combine the constants last.

---

### Exercise 46

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 47

📝 **Task:** Decorations (\( d \)): \( 2d + 4d = 6d \)

---

### Exercise 48

📝 **Task:** Food (\( f \)): \( 3f - f = 2f \)

---

### Exercise 49

📝 **Task:** Treats (\( t \)): \( 2t \)

---

### Exercise 50

📝 **Task:** Constants: \( 5 + 7 = 12 \)

---

### Exercise 51

📝 **Task:** Final expression: \( 6d + 2f + 2t + 12 \)

---

### Exercise 52

📝 **Task:** Real-World Application:**

---

### Exercise 53

📝 **Task:** Extension Challenge:**

---

### Exercise 54

📝 **Task:** 

---

### Exercise 55

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 56

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 57

📝 **Task:** Objective:** Combine like terms, including those with exponents.

---

### Exercise 58

📝 **Task:** Description:**

---

### Exercise 59

📝 **Task:** Instructions:**

---

### Exercise 60

📝 **Task:** Expected Outcome:**

---

### Exercise 61

📝 **Task:** Hints:**

---

### Exercise 62

📝 **Task:** The exponent matters: only combine terms if both variable and exponent match.

---

### Exercise 63

📝 **Task:** Constants (numbers without variables) are like terms.

---

### Exercise 64

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 65

📝 **Task:** \( h^2 \) terms: \( 4h^2 + 2h^2 = 6h^2 \)

---

### Exercise 66

📝 **Task:** \( h \) terms: \( 5h - 2h = 3h \)

---

### Exercise 67

📝 **Task:** Constants: \( 3 + 7 = 10 \)

---

### Exercise 68

📝 **Task:** Final simplified expression: \( 6h^2 + 3h + 10 \)

---

### Exercise 69

📝 **Task:** Real-World Application:**

---

### Exercise 70

📝 **Task:** Extension Challenge:**

---

### Exercise 71

📝 **Task:** 

---

### Exercise 72

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 73

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 74

📝 **Task:** Objective:** Translate a word problem to an algebraic expression and combine like terms.

---

### Exercise 75

📝 **Task:** Description:**

---

### Exercise 76

📝 **Task:** Monday: \( 2t + 5f \)

---

### Exercise 77

📝 **Task:** Tuesday: \( 3t + 2f \)

---

### Exercise 78

📝 **Task:** Wednesday: \( 4f \)

---

### Exercise 79

📝 **Task:** Thursday: \( t + 3f \)

---

### Exercise 80

📝 **Task:** Friday: \( 2t + 2f \)

---

### Exercise 81

📝 **Task:** Instructions:**

---

### Exercise 82

📝 **Task:** Expected Outcome:**

---

### Exercise 83

📝 **Task:** Hints:**

---

### Exercise 84

📝 **Task:** List all the \( t \) coefficients and add.

---

### Exercise 85

📝 **Task:** List all the \( f \) coefficients and add.

---

### Exercise 86

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 87

📝 **Task:** \( t \) terms: \( 2 + 3 + 0 + 1 + 2 = 8t \)

---

### Exercise 88

📝 **Task:** \( f \) terms: \( 5 + 2 + 4 + 3 + 2 = 16f \)

---

### Exercise 89

📝 **Task:** Total: \( 8t + 16f \)

---

### Exercise 90

📝 **Task:** Real-World Application:**

---

### Exercise 91

📝 **Task:** Extension Challenge:**

---

### Exercise 92

📝 **Task:** Difficulty:** Challenge

---

### Exercise 93

📝 **Task:** Estimated Time:** 25 minutes

---

### Exercise 94

📝 **Task:** Objective:** Interpret data and convert it into an algebraic expression; simplify by combining like terms.

---

### Exercise 95

📝 **Task:** Description:**

---

### Exercise 96

📝 **Task:** Instructions:**

---

### Exercise 97

📝 **Task:** Expected Outcome:**

---

### Exercise 98

📝 **Task:** Hints:**

---

### Exercise 99

📝 **Task:** For each product, add the numbers down the column.

---

### Exercise 100

📝 **Task:** The result should be a sum of three terms.

---

### Exercise 101

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 102

📝 **Task:** Product A: \( 5 + 2 + 3 + 4 + 1 = 15a \)

---

### Exercise 103

📝 **Task:** Product B: \( 3 + 4 + 2 + 3 + 5 = 17b \)

---

### Exercise 104

📝 **Task:** Product C: \( 2 + 3 + 4 + 1 + 2 = 12c \)

---

### Exercise 105

📝 **Task:** Final expression: \( 15a + 17b + 12c \)

---

### Exercise 106

📝 **Task:** Real-World Application:**

---

### Exercise 107

📝 **Task:** Extension Challenge:**

---

### Exercise 108

📝 **Task:** 

---

### Exercise 109

📝 **Task:** Remember:**

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- 
- [Khan Academy: Combining Like Terms](https://www.khanacademy.org/math/algebra/one-variable-linear-equations/variable-expressions-terms/v/combining-like-terms)
- [Math is Fun: Like Terms](https://www.mathsisfun.com/algebra/like-terms.html)
- [Purplemath: Combining Like Terms](https://www.purplemath.com/modules/like_term.htm)
- [CK-12 Foundation: Combining Like Terms](https://www.ck12.org/algebra/combining-like-terms/lesson/Combining-Like-Terms-ALG/)
- 
- **Like terms** are terms that have the same variables raised to the same power.
- **Combining like terms** involves adding or subtracting their coefficients while keeping the variable part the same.
- This process makes algebraic expressions simpler and is an essential skill for solving equations and modeling real-world problems.
- Always group and combine only those terms with matching variable parts.
- Practicing with real-life scenarios—like shopping lists or budgets—helps reinforce the skill.
- 

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
