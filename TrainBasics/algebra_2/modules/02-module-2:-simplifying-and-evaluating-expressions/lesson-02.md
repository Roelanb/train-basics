# Lesson 02: Lesson 2: The Distributive Property

**Module:** Module 2: Simplifying and Evaluating Expressions  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Apply the distributive property to expand expressions
- Factor expressions using the distributive property

## 📚 Lesson Content

---

# Module 2: Simplifying and Evaluating Expressions  
## Lesson 2: The Distributive Property  
### Topic: Algebra | Skill Level: Beginner

---

## 1. Comprehensive Explanation of the Concepts

The **distributive property** is a fundamental concept in algebra that helps us simplify and manipulate expressions. It states that when a number (or variable) is multiplied by a sum or difference inside parentheses, you can "distribute" the multiplication to each term inside the parentheses and then add or subtract the results. The distributive property makes it easier to work with expressions, especially when expanding or factoring them.

**Formal Definition:**  
For any numbers (or variables) *a*, *b*, and *c*, the distributive property states:  
**a × (b + c) = a × b + a × c**  
**a × (b – c) = a × b – a × c**

This property works with both numbers and variables. It is essential for simplifying expressions, solving equations, and performing calculations mentally.

### Why is the Distributive Property Useful?

- **Expanding Expressions:** It allows us to remove parentheses and rewrite expressions in a simpler form, which is crucial when solving equations or combining like terms.
- **Factoring:** It helps us to rewrite expressions as a product of factors, which is the reverse process of expanding.
- **Mental Math:** It aids in breaking down complex multiplication into simpler steps. For example, calculating 7 × 13 can be thought of as 7 × (10 + 3) = 70 + 21 = 91.
- **Algebraic Manipulation:** It's the basis for solving equations, simplifying algebraic fractions, and more advanced mathematical operations.

### How Does It Work?

Let’s look at an example using numbers:  
Suppose you have 3 × (4 + 5).  
According to the order of operations, you'd first add 4 + 5 to get 9, then multiply by 3:  
3 × 9 = 27

Using the distributive property, you multiply 3 by each term inside the parentheses:  
3 × 4 = 12  
3 × 5 = 15  
Then, add the two results:  
12 + 15 = 27

Both methods give the same answer, but the distributive property provides a way to break down or reconstruct expressions as needed.

### Using the Distributive Property with Variables

The distributive property becomes especially powerful in algebra. Consider:  
2(x + 6)  
Using the distributive property:  
2 × x = 2x  
2 × 6 = 12  
Combine: 2x + 12

This operation allows you to expand expressions so you can combine like terms, solve equations, or factor.

### Factoring Using the Distributive Property

Factoring is the reverse process of distributing. Suppose you have the expression:  
6x + 18

Notice both terms share a common factor of 6. Using the distributive property in reverse (factoring out 6):  
6x + 18 = 6(x + 3)

Factoring is useful for simplifying expressions, solving equations, and preparing for more advanced math like quadratic equations.

### Key Points to Remember

- The distributive property works with addition and subtraction inside the parentheses.
- It applies to numbers and variables.
- It helps both in expanding and factoring expressions.

---

## 2. Step-by-Step Examples

### Example 1: Expanding with the Distributive Property

**Expression:** 4(y + 2)

**Step 1:** Identify the term outside the parentheses (4) and each term inside (y and 2).  
**Step 2:** Multiply 4 by each term inside the parentheses:

- 4 × y = 4y
- 4 × 2 = 8

**Step 3:** Combine the results:  
**Result:** 4(y + 2) = 4y + 8

---

### Example 2: Using the Distributive Property with Subtraction

**Expression:** 5(x – 3)

**Step 1:** Multiply 5 by x: 5 × x = 5x  
**Step 2:** Multiply 5 by -3: 5 × (–3) = –15  
**Step 3:** Combine:  
**Result:** 5(x – 3) = 5x – 15

---

### Example 3: Factoring Using the Distributive Property

**Expression:** 9m + 18

**Step 1:** Find the greatest common factor (GCF) of 9m and 18, which is 9.  
**Step 2:** Rewrite each term as a multiple of 9:

- 9m = 9 × m
- 18 = 9 × 2

**Step 3:** Factor out the common 9:  
**Result:** 9m + 18 = 9(m + 2)

---

### Example 4: Python Code Demonstration

Here's a simple Python function to expand an expression of the form a(b + c):

```python
def distribute(a, b, c):
    return a*b + a*c

# Example: Expand 3(x + 5) when x = 2
a = 3
b = 2   # x = 2
c = 5
result = distribute(a, b, c)
print("Expansion result:", result)   # Output: 21
```

This code shows how the distributive property can be applied computationally.

---

## 3. DETAILED EXERCISES SECTION

---

### Exercise 1: Expanding Expressions with the Distributive Property

**Difficulty:** Beginner  
**Estimated Time:** 10 minutes  
**Objective:** Expand expressions of the form a(b + c) using the distributive property.

**Description:**  
Suppose you are helping a friend calculate the total cost of buying several packs of pens and pencils. Each pack contains 4 pens and 3 pencils. If you buy 5 packs, what is the total number of pens and pencils? Express this as an expanded algebraic expression using the distributive property.

**Instructions:**
1. Write an expression representing the total items in one pack.
2. Multiply this expression by the number of packs (5).
3. Use the distributive property to expand the expression.
4. State the total number of pens and pencils.

**Expected Outcome:**  
You should write and expand an expression to find the total number of pens and pencils in 5 packs.

**Hints:**
- The expression for one pack is (4 pens + 3 pencils).
- Multiply by 5, then distribute the multiplication.

**Sample Solution/Approach:**
1. One pack: 4 + 3 = 7 items.
2. For 5 packs: 5 × (4 + 3)
3. Expand: 5 × 4 = 20 pens, 5 × 3 = 15 pencils
4. Total: 20 pens + 15 pencils = 35 items.

**Real-World Application:**  
This scenario is similar to calculating total quantities when shopping in bulk, such as ordering supplies for a class or an office.

**Extension Challenge:**  
Suppose each pack also includes 2 erasers. Modify your expression and calculate the total number of items in 5 packs.

---

### Exercise 2: Factoring with the Distributive Property

**Difficulty:** Intermediate  
**Estimated Time:** 15 minutes  
**Objective:** Factor algebraic expressions by identifying and extracting the greatest common factor.

**Description:**  
You are organizing materials for a school project. You have 12 red markers and 18 blue markers, and you want to group them into equal-sized boxes, with each box having the same number of red and blue markers. Write an expression for the total markers, factor it using the distributive property, and determine the maximum number of boxes you can prepare.

**Instructions:**
1. Write an algebraic expression representing the total markers (12 red + 18 blue).
2. Identify the greatest common factor (GCF) of the two numbers.
3. Factor the expression using the distributive property.
4. State how many boxes you can make and how many of each marker goes in a box.

**Expected Outcome:**  
A factored expression representing the total number of boxes and the number of each marker in each box.

**Hints:**
- Find the largest number that divides both 12 and 18.
- Rewrite each term as a product of the GCF and another factor.

**Sample Solution/Approach:**
1. Total markers: 12 + 18
2. GCF of 12 and 18 is 6.
3. 12 = 6 × 2, 18 = 6 × 3. So, 12 + 18 = 6 × 2 + 6 × 3 = 6(2 + 3)
4. You can prepare 6 boxes, each containing 2 red and 3 blue markers.

**Real-World Application:**  
This relates to dividing supplies evenly among groups, such as preparing kits for an event or classroom.

**Extension Challenge:**  
If you also have 24 green markers, factor the new total expression and find the new maximum number of boxes.

---

### Exercise 3: Expanding and Simplifying Expressions with Variables

**Difficulty:** Intermediate  
**Estimated Time:** 20 minutes  
**Objective:** Expand and simplify expressions using the distributive property and combine like terms.

**Description:**  
You are designing banners for a school event. Each banner requires (2x + 3) meters of red and blue ribbon, where x is the number of banners. You have 4 sets of banners to prepare. Write an expression for the total ribbon needed, expand it using the distributive property, and simplify the result.

**Instructions:**
1. Write the expression for ribbon needed for one set: (2x + 3)
2. Multiply by the number of sets: 4 × (2x + 3)
3. Expand using the distributive property.
4. Simplify the expression.

**Expected Outcome:**  
An expanded and simplified algebraic expression for the total ribbon required.

**Hints:**
- Distribute the 4 to both terms inside the parentheses.
- Combine like terms where possible.

**Sample Solution/Approach:**
1. Total ribbon: 4(2x + 3)
2. Expand: 4 × 2x = 8x; 4 × 3 = 12
3. Total: 8x + 12 meters of ribbon.

**Real-World Application:**  
Budgeting and preparing materials for events often requires calculating totals using variables to represent quantities.

**Extension Challenge:**  
If each set also needs (x + 2) meters of green ribbon, write and expand an expression for the combined total ribbon required.

---

### Exercise 4: Factoring Expressions in a Shopping Context

**Difficulty:** Challenge  
**Estimated Time:** 20 minutes  
**Objective:** Factor a more complex expression using the distributive property, modeling a shopping scenario.

**Description:**  
A store sells holiday gift boxes containing an assortment of items. One popular bundle includes 8 chocolate bars, 12 candies, and 16 cookies. You need to prepare as many identical gift boxes as possible with no leftovers. Write an expression for the total items, factor it using the distributive property, and determine the number of boxes and the composition of each box.

**Instructions:**
1. Write the expression for the total items: 8 + 12 + 16.
2. Find the greatest common factor (GCF) of all three numbers.
3. Factor the expression using the GCF.
4. Specify the number of boxes and items per box.

**Expected Outcome:**  
A factored expression and a description of the final packaging.

**Hints:**
- List the factors of each number to find the GCF.
- Rewrite each term as a product of the GCF and another factor.

**Sample Solution/Approach:**
1. GCF of 8, 12, and 16 is 4.
2. 8 = 4 × 2, 12 = 4 × 3, 16 = 4 × 4.
3. Total: 8 + 12 + 16 = 4(2 + 3 + 4) = 4(9)
4. You can prepare 4 boxes, each with 2 chocolate bars, 3 candies, and 4 cookies.

**Real-World Application:**  
This models how businesses package products in bulk or prepare equal shares for distribution.

**Extension Challenge:**  
If you have 20 gift boxes, how many of each item would go into each box? Would you have leftovers?

---

### Exercise 5: Applying the Distributive Property in Programming

**Difficulty:** Challenge  
**Estimated Time:** 25 minutes  
**Objective:** Implement a function to expand expressions using the distributive property.

**Description:**  
Suppose you are writing a simple program to help students practice expanding algebraic expressions. Write a function in Python that takes three numbers: a, b, and c, and returns the expanded result of a(b + c). Test your function with the values a = 6, b = 4, c = 7. Explain how this relates to the distributive property.

**Instructions:**
1. Define a function that accepts three parameters (a, b, c).
2. Inside the function, expand the expression a(b + c) using the distributive property.
3. Return the expanded result.
4. Test the function with the given values and print the result.
5. Explain the connection to the distributive property.

**Expected Outcome:**  
A working function that demonstrates the distributive property and correct output for the sample values.

**Hints:**
- Inside the function, use return a*b + a*c.
- Test with the sample inputs.

**Sample Solution/Approach:**
```python
def expand(a, b, c):
    return a * b + a * c

result = expand(6, 4, 7)
print("Expanded result:", result)  # Output: 66
```
Explanation: 6(4 + 7) = 6*4 + 6*7 = 24 + 42 = 66.

**Real-World Application:**  
Programming mathematical operations is common in calculators, math games, and educational apps.

**Extension Challenge:**  
Modify the function to also accept subtraction (i.e., a(b – c)) and return the expanded result.

---

## 4. Additional Resources for Further Learning

- [Khan Academy: Distributive Property](https://www.khanacademy.org/math/arithmetic/arith-review-properties/a/distributive-property)
- [Math Is Fun: Distributive Law](https://www.mathsisfun.com/associative-commutative-distributive.html)
- [Purplemath: The Distributive Property](https://www.purplemath.com/modules/distrib.htm)
- [YouTube: Distributive Property Explained](https://www.youtube.com/watch?v=dIYF8e5Fvb4)

---

## 5. Key Takeaways and Summary

- The **distributive property** allows you to multiply a single term across terms inside parentheses, helping to expand and simplify expressions.
- It is written as: a(b + c) = ab + ac, and works with both addition and subtraction inside parentheses.
- The distributive property is essential for **expanding** expressions (removing parentheses) and **factoring** (finding common factors and grouping).
- It simplifies calculations in real life, such as budgeting, grouping items, or programming math operations.
- Mastering this property is foundational for future algebraic concepts, including solving equations and working with polynomials.

**Practice applying the distributive property in various contexts, and use the additional resources to reinforce your understanding!**

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Formal Definition:**

---

### Exercise 2

📝 **Task:** a × (b + c) = a × b + a × c**

---

### Exercise 3

📝 **Task:** a × (b – c) = a × b – a × c**

---

### Exercise 4

📝 **Task:** Expression:** 4(y + 2)

---

### Exercise 5

📝 **Task:** Step 1:** Identify the term outside the parentheses (4) and each term inside (y and 2).

---

### Exercise 6

📝 **Task:** Step 2:** Multiply 4 by each term inside the parentheses:

---

### Exercise 7

📝 **Task:** Step 3:** Combine the results:

---

### Exercise 8

📝 **Task:** Result:** 4(y + 2) = 4y + 8

---

### Exercise 9

📝 **Task:** Expression:** 5(x – 3)

---

### Exercise 10

📝 **Task:** Step 1:** Multiply 5 by x: 5 × x = 5x

---

### Exercise 11

📝 **Task:** Step 2:** Multiply 5 by -3: 5 × (–3) = –15

---

### Exercise 12

📝 **Task:** Step 3:** Combine:

---

### Exercise 13

📝 **Task:** Result:** 5(x – 3) = 5x – 15

---

### Exercise 14

📝 **Task:** Expression:** 9m + 18

---

### Exercise 15

📝 **Task:** Step 1:** Find the greatest common factor (GCF) of 9m and 18, which is 9.

---

### Exercise 16

📝 **Task:** Step 2:** Rewrite each term as a multiple of 9:

---

### Exercise 17

📝 **Task:** Step 3:** Factor out the common 9:

---

### Exercise 18

📝 **Task:** Result:** 9m + 18 = 9(m + 2)

---

### Exercise 19

📝 **Task:** 

---

### Exercise 20

📝 **Task:** Difficulty:** Beginner

---

### Exercise 21

📝 **Task:** Estimated Time:** 10 minutes

---

### Exercise 22

📝 **Task:** Objective:** Expand expressions of the form a(b + c) using the distributive property.

---

### Exercise 23

📝 **Task:** Description:**

---

### Exercise 24

📝 **Task:** Instructions:**

---

### Exercise 25

📝 **Task:** Expected Outcome:**

---

### Exercise 26

📝 **Task:** Hints:**

---

### Exercise 27

📝 **Task:** The expression for one pack is (4 pens + 3 pencils).

---

### Exercise 28

📝 **Task:** Multiply by 5, then distribute the multiplication.

---

### Exercise 29

📝 **Task:** Sample Solution/Approach:**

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

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 34

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 35

📝 **Task:** Objective:** Factor algebraic expressions by identifying and extracting the greatest common factor.

---

### Exercise 36

📝 **Task:** Description:**

---

### Exercise 37

📝 **Task:** Instructions:**

---

### Exercise 38

📝 **Task:** Expected Outcome:**

---

### Exercise 39

📝 **Task:** Hints:**

---

### Exercise 40

📝 **Task:** Find the largest number that divides both 12 and 18.

---

### Exercise 41

📝 **Task:** Rewrite each term as a product of the GCF and another factor.

---

### Exercise 42

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 43

📝 **Task:** Real-World Application:**

---

### Exercise 44

📝 **Task:** Extension Challenge:**

---

### Exercise 45

📝 **Task:** 

---

### Exercise 46

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 47

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 48

📝 **Task:** Objective:** Expand and simplify expressions using the distributive property and combine like terms.

---

### Exercise 49

📝 **Task:** Description:**

---

### Exercise 50

📝 **Task:** Instructions:**

---

### Exercise 51

📝 **Task:** Expected Outcome:**

---

### Exercise 52

📝 **Task:** Hints:**

---

### Exercise 53

📝 **Task:** Distribute the 4 to both terms inside the parentheses.

---

### Exercise 54

📝 **Task:** Combine like terms where possible.

---

### Exercise 55

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 56

📝 **Task:** Real-World Application:**

---

### Exercise 57

📝 **Task:** Extension Challenge:**

---

### Exercise 58

📝 **Task:** 

---

### Exercise 59

📝 **Task:** Difficulty:** Challenge

---

### Exercise 60

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 61

📝 **Task:** Objective:** Factor a more complex expression using the distributive property, modeling a shopping scenario.

---

### Exercise 62

📝 **Task:** Description:**

---

### Exercise 63

📝 **Task:** Instructions:**

---

### Exercise 64

📝 **Task:** Expected Outcome:**

---

### Exercise 65

📝 **Task:** Hints:**

---

### Exercise 66

📝 **Task:** List the factors of each number to find the GCF.

---

### Exercise 67

📝 **Task:** Rewrite each term as a product of the GCF and another factor.

---

### Exercise 68

📝 **Task:** Sample Solution/Approach:**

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

📝 **Task:** Difficulty:** Challenge

---

### Exercise 73

📝 **Task:** Estimated Time:** 25 minutes

---

### Exercise 74

📝 **Task:** Objective:** Implement a function to expand expressions using the distributive property.

---

### Exercise 75

📝 **Task:** Description:**

---

### Exercise 76

📝 **Task:** Instructions:**

---

### Exercise 77

📝 **Task:** Expected Outcome:**

---

### Exercise 78

📝 **Task:** Hints:**

---

### Exercise 79

📝 **Task:** Inside the function, use return a*b + a*c.

---

### Exercise 80

📝 **Task:** Test with the sample inputs.

---

### Exercise 81

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 82

📝 **Task:** Real-World Application:**

---

### Exercise 83

📝 **Task:** Extension Challenge:**

---

### Exercise 84

📝 **Task:** 

---

### Exercise 85

📝 **Task:** Practice applying the distributive property in various contexts, and use the additional resources to reinforce your understanding!**

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [Khan Academy: Distributive Property](https://www.khanacademy.org/math/arithmetic/arith-review-properties/a/distributive-property)
- [Math Is Fun: Distributive Law](https://www.mathsisfun.com/associative-commutative-distributive.html)
- [Purplemath: The Distributive Property](https://www.purplemath.com/modules/distrib.htm)
- [YouTube: Distributive Property Explained](https://www.youtube.com/watch?v=dIYF8e5Fvb4)
- 
- The **distributive property** allows you to multiply a single term across terms inside parentheses, helping to expand and simplify expressions.
- It is written as: a(b + c) = ab + ac, and works with both addition and subtraction inside parentheses.
- The distributive property is essential for **expanding** expressions (removing parentheses) and **factoring** (finding common factors and grouping).
- It simplifies calculations in real life, such as budgeting, grouping items, or programming math operations.
- Mastering this property is foundational for future algebraic concepts, including solving equations and working with polynomials.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
