# Lesson 03: Lesson 3: Graphing Inequalities on a Number Line

**Module:** Module 4: Understanding Inequalities and Their Graphs  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Graph solutions to inequalities
- Interpret and communicate solutions visually

## 📚 Lesson Content

---
# Module 4: Understanding Inequalities and Their Graphs  
## Lesson 3: Graphing Inequalities on a Number Line  
**Topic:** Algebra  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of Concepts

### What is an Inequality?

An **inequality** is a mathematical statement that compares two values using symbols such as `<` (less than), `>` (greater than), `≤` (less than or equal to), and `≥` (greater than or equal to). Unlike equations, which state that two expressions are equal, inequalities show that one side is larger or smaller than the other.

**Examples of inequalities:**
- \( x < 5 \) (x is less than 5)
- \( y \geq 8 \) (y is greater than or equal to 8)

### Why Graph Inequalities?

Graphing inequalities on a number line helps us **visually interpret** all possible solutions that satisfy the statement. Instead of identifying a single solution (as with equations), inequalities have **many solutions**—an entire section of the number line may satisfy the inequality.

### Number Line Basics

A **number line** is a straight horizontal line with numbers placed at equal intervals. The center is usually zero, and the line extends infinitely in both the positive and negative directions.

### Graphing the Solution Set

When you graph an inequality, you show **all the numbers** that satisfy the inequality. Here’s how you can graph the solutions:

#### 1. **Plotting the Boundary Point**
- **Open circle:** Use this for `<` or `>` (the endpoint is **not included** in the solution).
- **Closed circle:** Use this for `≤` or `≥` (the endpoint **is included**).

#### 2. **Shading the Solution**
- If the inequality is `<` or `≤`, shade to the **left** of the point.
- If the inequality is `>` or `≥`, shade to the **right** of the point.

**Example:**
For \( x > 2 \):
- Draw a number line.
- Place an **open circle** at 2.
- Shade all numbers to the **right** of 2 (the numbers greater than 2).

For \( x \leq -1 \):
- Draw a number line.
- Place a **closed circle** at -1.
- Shade all numbers to the **left** of -1 (the numbers less than or equal to -1).

### Why Do We Use Open and Closed Circles?

- **Open circle:** The endpoint is *not included* in the solution (for `<` or `>`).
- **Closed circle:** The endpoint *is included* (for `≤` or `≥`).

This helps others immediately see if the boundary value (the number where the shading starts) is part of the solution.

### Communicating Solutions Visually

Graphing inequalities is a **universal language** in mathematics. By looking at a number line, anyone can quickly understand which values are included in the solution set, without reading the inequality itself.

### Practical Example

Suppose a school’s policy is that students must be **at least 12 years old** to join a club. The inequality is \( x \geq 12 \). On a number line, we'd put a closed circle at 12 and shade to the right, showing all ages 12 and up are allowed.

---

## 2. Step-by-Step Examples

Let's walk through two examples, including a simple Python snippet to visualize number lines (optional for interested learners).

---

### Example 1: Graphing \( x < 3 \)

#### Step 1: Draw a Number Line

Mark points from, say, 0 to 5.

#### Step 2: Locate and Mark the Boundary Point

Find 3 on the number line. Draw an **open circle** at 3.

#### Step 3: Shade the Solution

Since \( x < 3 \), shade all numbers to the **left** of 3.

#### Step 4: Label

Label the shaded region as the solution to \( x < 3 \).

**Quick ASCII Art:**
```
0   1   2   3   4   5
|---|---|---|---|---|
            o========>
          (open circle at 3, shade left)
```

---

### Example 2: Graphing \( x \geq -2 \)

#### Step 1: Draw a Number Line

Mark points from, say, -5 to 2.

#### Step 2: Locate and Mark the Boundary Point

Find -2 on the number line. Draw a **closed circle** at -2.

#### Step 3: Shade the Solution

Shade all numbers to the **right** of -2.

**Quick ASCII Art:**
```
-5  -4  -3  -2  -1   0   1   2
|---|---|---|---|---|---|---|
                ●========>
            (closed circle at -2, shade right)
```

---

#### (Optional) Simple Python Code for Visualization

For students interested in coding, here’s a sample using `matplotlib`:

```python
import matplotlib.pyplot as plt
import numpy as np

# Example: x < 3
x = np.linspace(0, 5, 500)
plt.figure(figsize=(6,1))
plt.plot(x[x<3], np.zeros_like(x[x<3]), color='blue', linewidth=5, label='x < 3')
plt.scatter(3, 0, facecolors='none', edgecolors='blue', s=100)  # open circle
plt.yticks([])
plt.xticks(np.arange(0,6,1))
plt.xlabel('x')
plt.title('Graph of x < 3')
plt.grid(True)
plt.show()
```

---

## 3. Detailed Exercises Section

---

### Exercise 1: Graphing a Simple "Less Than" Inequality

**Difficulty:** Beginner  
**Estimated Time:** 10 minutes  
**Objective:** Graph \( x < 4 \) on a number line and explain the solution.

**Description:**  
You are given the inequality \( x < 4 \). Practice graphing this inequality on a number line and describing what the solution set represents. Understanding this will help you visually interpret what it means for a number to be "less than" another value.

**Instructions:**
1. Draw a horizontal number line. Mark numbers from 1 to 6.
2. Locate the number 4 on your number line.
3. Place an **open circle** at 4.
4. Shade all values to the **left** of 4, indicating all numbers less than 4.
5. Write a short explanation in your own words describing which values are included in the solution.

**Expected Outcome:**  
A number line with an open circle at 4, shaded to the left, and a brief written explanation that the solution includes all real numbers less than 4 but not 4 itself.

**Hints:**
- An open circle means the endpoint (4) is not included.
- Shading left means "less than" values.

**Sample Solution/Approach:**
```
1   2   3   4   5   6
|---|---|---|---|---|
            o========>
       (open circle at 4, shade left)
```
**Explanation:**  
All numbers to the left of 4 are solutions. 4 is not included because the inequality is strictly less than.

**Real-World Application:**  
Suppose a game only allows players with scores **less than 4** to enter a beginner’s level. The number line helps quickly see which scores qualify.

**Extension Challenge:**  
Graph \( x \leq 4 \) and explain how the graph changes.

---

### Exercise 2: Age Restrictions – "At Least" Inequality

**Difficulty:** Beginner  
**Estimated Time:** 15 minutes  
**Objective:** Graph \( x \geq 16 \) and connect the concept to a real-world restriction.

**Description:**  
A local cinema only allows people aged **16 or older** to watch a specific movie. Graph the solution set for \( x \geq 16 \) and explain what it means in practical terms.

**Instructions:**
1. Draw a number line, marking at least from 14 to 20.
2. Find and mark 16 on your line.
3. Place a **closed circle** at 16.
4. Shade all values to the **right** of 16.
5. Write a brief statement about which ages are allowed in the cinema under this rule.

**Expected Outcome:**  
A number line with a closed circle at 16, shaded to the right, and a statement such as: "All ages 16 and above can watch the movie, including 16 itself."

**Hints:**
- Closed circle means the age 16 is included.
- Shading right means "greater than or equal to."

**Sample Solution/Approach:**
```
14  15  16  17  18  19  20
|---|---|---|---|---|---|
            ●========>
    (closed circle at 16, shade right)
```
**Statement:**  
Anyone aged 16, 17, 18, 19, 20, or older meets the requirement.

**Real-World Application:**  
This models age-based eligibility for movies, voting, driving, or entering competitions.

**Extension Challenge:**  
Suppose the rule was "over 16" (\( x > 16 \)). How would the graph change?

---

### Exercise 3: Temperature Safety Range

**Difficulty:** Intermediate  
**Estimated Time:** 20 minutes  
**Objective:** Graph and interpret \( t \leq 5 \) on a number line (where \( t \) is temperature in °C allowed for storing food safely).

**Description:**  
A health regulation states that food must be kept at **no more than 5°C** to prevent spoilage. Graph the solution set for \( t \leq 5 \) on a number line and explain its significance.

**Instructions:**
1. Draw a number line from -5 to 10.
2. Mark 5 on your number line.
3. Place a **closed circle** at 5.
4. Shade all values to the **left** of 5.
5. Write an explanation of how this graph helps a restaurant worker check if the temperature is safe.

**Expected Outcome:**  
A number line with a closed circle at 5, shaded to the left, and a statement that any temperature up to and including 5°C is safe.

**Hints:**
- "No more than" means "less than or equal to."
- Remember to include 5°C as a safe temperature.

**Sample Solution/Approach:**
```
-5  0   5   10
|---|---|---|---|
        ●========>
(closed circle at 5, shade left)
```
**Explanation:**  
If the food storage temperature is any value up to 5°C (including 5°C), it meets the regulation.

**Real-World Application:**  
Food safety standards, medical storage, and refrigeration all rely on such temperature inequalities.

**Extension Challenge:**  
Suppose the safe range is \( t \geq 2 \) and \( t \leq 5 \). How would you graph all safe temperatures?

---

### Exercise 4: Combining Two Inequalities (Challenge)

**Difficulty:** Challenge  
**Estimated Time:** 25 minutes  
**Objective:** Graph \( 2 < x \leq 7 \) and explain the result.

**Description:**  
A contest is open to participants with IDs numbered **greater than 2 but less than or equal to 7**. Graph the solution set for \( 2 < x \leq 7 \) on a number line and describe which IDs qualify.

**Instructions:**
1. Draw a number line from 0 to 10.
2. Mark 2 and 7 on your number line.
3. Place an **open circle** at 2 and a **closed circle** at 7.
4. Shade the region **between** the two points (not including 2, including 7).
5. List all whole numbers that are in the solution set.

**Expected Outcome:**  
A number line with an open circle at 2, closed circle at 7, and shading between them. The qualifying whole numbers are 3, 4, 5, 6, and 7.

**Hints:**
- Use open/closed circles to show which endpoints are included.
- Only shade between the two circles.

**Sample Solution/Approach:**
```
0   1   2   3   4   5   6   7   8   9   10
|---|---|---|---|---|---|---|---|---|---|
        o=======●
(open at 2, closed at 7, shade between)
```
**Qualifying IDs:**  
3, 4, 5, 6, 7

**Real-World Application:**  
Eligibility ranges for ages, scores, or measurements in competitions are often described using inequalities.

**Extension Challenge:**  
Write the solution set in **interval notation**.

---

## 4. Additional Resources for Further Learning

- [Khan Academy: Graphing Inequalities on Number Lines](https://www.khanacademy.org/math/algebra/x2f8bb11595b61c86:inequalities-absolute-value)
- [Purplemath: Inequalities and Number Lines](https://www.purplemath.com/modules/ineqnum.htm)
- [Math is Fun: Solving Inequalities](https://www.mathsisfun.com/algebra/inequality-solving.html)
- [Math Open Reference: Number Line Graphing Tool](https://www.mathopenref.com/numberlineinequality.html)
- Video: [Graphing Inequalities on a Number Line (YouTube)](https://www.youtube.com/watch?v=N8dYw3w6qPo)

---

## 5. Key Takeaways and Summary

- **Inequalities** compare values using `<`, `>`, `≤`, or `≥`.
- **Graphing inequalities on a number line** visually shows all numbers that satisfy the inequality.
- Use an **open circle** for `<` and `>`, and a **closed circle** for `≤` and `≥`.
- Shade **left** for "less than" and **right** for "greater than."
- Visual representation helps in **interpreting and communicating** solution sets quickly.
- Graphing inequalities is widely used in **real-world scenarios** like age restrictions, safety regulations, or eligibility requirements.
- Mastery of these basics prepares you for multi-step inequalities, graphing in two variables, and more advanced algebra.

---

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Topic:** Algebra

---

### Exercise 2

📝 **Task:** Skill Level:** Beginner

---

### Exercise 3

📝 **Task:** Examples of inequalities:**

---

### Exercise 4

📝 **Task:** Example:**

---

### Exercise 5

📝 **Task:** Quick ASCII Art:**

---

### Exercise 6

📝 **Task:** Quick ASCII Art:**

---

### Exercise 7

📝 **Task:** 

---

### Exercise 8

📝 **Task:** Difficulty:** Beginner

---

### Exercise 9

📝 **Task:** Estimated Time:** 10 minutes

---

### Exercise 10

📝 **Task:** Objective:** Graph \( x < 4 \) on a number line and explain the solution.

---

### Exercise 11

📝 **Task:** Description:**

---

### Exercise 12

📝 **Task:** Instructions:**

---

### Exercise 13

📝 **Task:** Expected Outcome:**

---

### Exercise 14

📝 **Task:** Hints:**

---

### Exercise 15

📝 **Task:** An open circle means the endpoint (4) is not included.

---

### Exercise 16

📝 **Task:** Shading left means "less than" values.

---

### Exercise 17

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 18

📝 **Task:** Explanation:**

---

### Exercise 19

📝 **Task:** Real-World Application:**

---

### Exercise 20

📝 **Task:** Extension Challenge:**

---

### Exercise 21

📝 **Task:** 

---

### Exercise 22

📝 **Task:** Difficulty:** Beginner

---

### Exercise 23

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 24

📝 **Task:** Objective:** Graph \( x \geq 16 \) and connect the concept to a real-world restriction.

---

### Exercise 25

📝 **Task:** Description:**

---

### Exercise 26

📝 **Task:** Instructions:**

---

### Exercise 27

📝 **Task:** Expected Outcome:**

---

### Exercise 28

📝 **Task:** Hints:**

---

### Exercise 29

📝 **Task:** Closed circle means the age 16 is included.

---

### Exercise 30

📝 **Task:** Shading right means "greater than or equal to."

---

### Exercise 31

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 32

📝 **Task:** Statement:**

---

### Exercise 33

📝 **Task:** Real-World Application:**

---

### Exercise 34

📝 **Task:** Extension Challenge:**

---

### Exercise 35

📝 **Task:** 

---

### Exercise 36

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 37

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 38

📝 **Task:** Objective:** Graph and interpret \( t \leq 5 \) on a number line (where \( t \) is temperature in °C allowed for storing food safely).

---

### Exercise 39

📝 **Task:** Description:**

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

📝 **Task:** "No more than" means "less than or equal to."

---

### Exercise 44

📝 **Task:** Remember to include 5°C as a safe temperature.

---

### Exercise 45

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 46

📝 **Task:** 5  0   5   10

---

### Exercise 47

📝 **Task:** Explanation:**

---

### Exercise 48

📝 **Task:** Real-World Application:**

---

### Exercise 49

📝 **Task:** Extension Challenge:**

---

### Exercise 50

📝 **Task:** 

---

### Exercise 51

📝 **Task:** Difficulty:** Challenge

---

### Exercise 52

📝 **Task:** Estimated Time:** 25 minutes

---

### Exercise 53

📝 **Task:** Objective:** Graph \( 2 < x \leq 7 \) and explain the result.

---

### Exercise 54

📝 **Task:** Description:**

---

### Exercise 55

📝 **Task:** Instructions:**

---

### Exercise 56

📝 **Task:** Expected Outcome:**

---

### Exercise 57

📝 **Task:** Hints:**

---

### Exercise 58

📝 **Task:** Use open/closed circles to show which endpoints are included.

---

### Exercise 59

📝 **Task:** Only shade between the two circles.

---

### Exercise 60

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 61

📝 **Task:** Qualifying IDs:**

---

### Exercise 62

📝 **Task:** Real-World Application:**

---

### Exercise 63

📝 **Task:** Extension Challenge:**

---

### Exercise 64

📝 **Task:** 

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [Khan Academy: Graphing Inequalities on Number Lines](https://www.khanacademy.org/math/algebra/x2f8bb11595b61c86:inequalities-absolute-value)
- [Purplemath: Inequalities and Number Lines](https://www.purplemath.com/modules/ineqnum.htm)
- [Math is Fun: Solving Inequalities](https://www.mathsisfun.com/algebra/inequality-solving.html)
- [Math Open Reference: Number Line Graphing Tool](https://www.mathopenref.com/numberlineinequality.html)
- Video: [Graphing Inequalities on a Number Line (YouTube)](https://www.youtube.com/watch?v=N8dYw3w6qPo)
- 
- **Inequalities** compare values using `<`, `>`, `≤`, or `≥`.
- **Graphing inequalities on a number line** visually shows all numbers that satisfy the inequality.
- Use an **open circle** for `<` and `>`, and a **closed circle** for `≤` and `≥`.
- Shade **left** for "less than" and **right** for "greater than."
- Visual representation helps in **interpreting and communicating** solution sets quickly.
- Graphing inequalities is widely used in **real-world scenarios** like age restrictions, safety regulations, or eligibility requirements.
- Mastery of these basics prepares you for multi-step inequalities, graphing in two variables, and more advanced algebra.
- 

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
