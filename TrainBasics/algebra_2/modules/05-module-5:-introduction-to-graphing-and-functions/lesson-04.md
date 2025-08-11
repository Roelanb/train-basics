# Lesson 04: Lesson 4: Real-World Applications and Exercises

**Module:** Module 5: Introduction to Graphing and Functions  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Model and interpret real-life situations using graphs and functions
- Analyze patterns using linear functions

## 📚 Lesson Content

# Module 5: Introduction to Graphing and Functions  
## Lesson 4: Real-World Applications and Exercises  
**Topic:** Algebra (Beginner)  

---

## 1. Comprehensive Explanation of the Concepts

**Graphs and Functions in Real Life**

Algebra is not just about solving equations in a classroom—it's a powerful tool for understanding and predicting what happens in the world around us. Two of the most essential concepts are **functions** and **graphs**. A function is like a rule that links one value (the input) to another value (the output). When you represent these relationships visually using a graph, you can see patterns, make predictions, and interpret real-world information.

### What is a Function?

A function is a special relationship between two sets of numbers. For each input (often called *x*), there’s exactly one output (often called *y*). In algebra, we write this as:

> y = f(x)

For example, a function that gives you the total cost (y) for buying x number of movie tickets at $10 each can be written as:

> y = 10x

Here, x is the number of tickets, and y is the total cost.

### Graphing Functions

A graph is a visual representation of a function. The *x*-axis (horizontal) typically represents the input (like time, distance, or quantity), and the *y*-axis (vertical) represents the output (like cost, height, or temperature). When you plot points for different values of x and connect them, you see the pattern of the function.

For **linear functions** (the simplest kind), the graph is a straight line. Linear functions have the form:

> y = mx + b

- **m** is the slope (how steep the line is: the rate of change).
- **b** is the y-intercept (where the line crosses the y-axis).

#### Real-World Example: Earning Money

Imagine you earn $12 per hour at a part-time job. The amount you earn (y) depends on the number of hours (x) you work:

> y = 12x

If you work 1 hour, you earn $12. If you work 5 hours, you earn $60. If you plot these points (x, y) on a graph, the points fall in a straight line.

### Modeling Real-Life Situations

Functions and graphs help us model (represent) real-life situations like:

- Tracking expenses or savings over time
- Predicting distances traveled at constant speed
- Estimating growth, such as plant height over days
- Understanding how temperature changes during the day

By analyzing the graph, you can answer questions like:
- How much will you earn after 8 hours?
- How long will it take to save $100?
- When will you reach a specific distance?

### Analyzing Patterns with Linear Functions

Linear functions are especially useful for finding patterns—when something increases or decreases at a constant rate. The slope (m) tells you how quickly things change. If you know two points, you can find the slope and create the equation for the line.

For example, if you know that after 2 hours you have saved $40, and after 5 hours you have saved $100, you can find the rate at which you’re saving money and predict future savings.

---

## 2. Step-by-Step Examples with Practical Demonstrations

Let’s walk through a real-world scenario, both with a table and a graph.

### Example: Renting a Bike

Suppose you can rent a bike for $5 per hour.

#### Step 1: Create a Table

| Hours (x) | Cost (y) |
|-----------|----------|
|     1     |   $5     |
|     2     |   $10    |
|     3     |   $15    |
|     4     |   $20    |
|     5     |   $25    |

#### Step 2: Write the Function

The cost (y) is 5 times the hours (x):

> y = 5x

#### Step 3: Plot the Points

On graph paper or using a tool like Desmos:
- The x-axis is the number of hours.
- The y-axis is the total cost.
- Plot (1,5), (2,10), (3,15), (4,20), (5,25).

Draw a straight line through the points.

#### Step 4: Interpret the Graph

- The slope (m = 5) shows the cost increases by $5 for every extra hour.
- You can use the graph to answer questions, like "How much does it cost for 4 hours?" (Find x = 4, see y = $20).

#### Code Example (Optional, using Python/Matplotlib):

```python
import matplotlib.pyplot as plt

hours = [1, 2, 3, 4, 5]
cost = [5 * h for h in hours]

plt.plot(hours, cost, marker='o')
plt.title('Bike Rental Cost')
plt.xlabel('Hours')
plt.ylabel('Cost ($)')
plt.grid(True)
plt.show()
```

---

## 3. DETAILED EXERCISES SECTION

---

### Exercise 1: Tracking Weekly Allowance

**Difficulty:** Beginner  
**Estimated Time:** 15 minutes  
**Objective:** Model weekly savings and interpret a linear graph.

**Description:**  
Imagine you receive a weekly allowance of $8. You decide to save all of it. You want to know how your savings grow over several weeks and how to model this relationship with a function and a graph.

**Instructions:**  
1. Create a table showing the total amount saved for weeks 1 through 6.
2. Write the function that models your total savings (S) after w weeks.
3. Plot the points on a graph (x-axis: weeks, y-axis: total savings).
4. Use your function or graph to determine how much you will have after 10 weeks.

**Expected Outcome:**  
- A table and graph showing a straight-line (linear) relationship.
- A function: S = 8w.
- The amount saved after 10 weeks: $80.

**Hints:**  
- Remember that each week adds $8 to your savings.
- The slope is the amount saved per week.

**Sample Solution/Approach:**  
1. Table:

| Weeks (w) | Savings (S) |
|-----------|-------------|
|     1     |    $8       |
|     2     |    $16      |
|     3     |    $24      |
|     4     |    $32      |
|     5     |    $40      |
|     6     |    $48      |

2. Function: S = 8w  
3. Graph: Plot (1,8), (2,16), ..., (6,48)  
4. For 10 weeks: S = 8 × 10 = $80

**Real-World Application:**  
This models how regular savings or investments grow over time—important for managing personal finances.

**Extension Challenge:**  
If you spend $2 each week, modify your function to reflect this and calculate your total after 10 weeks.

---

### Exercise 2: Distance Traveled at a Constant Speed

**Difficulty:** Beginner  
**Estimated Time:** 20 minutes  
**Objective:** Analyze and model linear motion with a function.

**Description:**  
You are riding a scooter at a constant speed of 6 kilometers per hour. You want to model the relationship between time traveled and total distance covered.

**Instructions:**  
1. Fill in a table for hours 0 to 5, showing time (hours) and distance (km).
2. Write the function for total distance (D) as a function of hours (h).
3. Use the function to determine how far you will travel in 3.5 hours.
4. Sketch or plot the graph.

**Expected Outcome:**  
- Function: D = 6h.
- Distance after 3.5 hours: D = 6 × 3.5 = 21 km.

**Hints:**  
- Constant speed means distance increases by the same amount each hour.
- Check your table: after 1 hour, you’ve gone 6 km; after 2 hours, 12 km, etc.

**Sample Solution/Approach:**  
1. Table:

| Time (h) | Distance (D) |
|----------|--------------|
|    0     |      0       |
|    1     |      6       |
|    2     |     12       |
|    3     |     18       |
|    4     |     24       |
|    5     |     30       |

2. Function: D = 6h  
3. For 3.5 hours: D = 6 × 3.5 = 21 km  
4. Graph: Plot (h, D) points, draw a straight line.

**Real-World Application:**  
This is how GPS or fitness apps estimate your travel distance and time for journeys.

**Extension Challenge:**  
What if you take a break? Model the scenario where you stop for 30 minutes (no distance traveled) after 2 hours.

---

### Exercise 3: Comparing Two Phone Plans

**Difficulty:** Intermediate  
**Estimated Time:** 25 minutes  
**Objective:** Analyze and compare two linear functions in a real-world context.

**Description:**  
You are choosing between two phone plans:
- Plan A: $5 per month plus $0.10 per minute of calls.
- Plan B: $10 per month plus $0.05 per minute of calls.

You want to model the cost for each plan as a function of the number of minutes used in a month and decide which plan is better depending on your usage.

**Instructions:**  
1. Write the function for the total monthly cost (C) for each plan, using minutes (m) as the variable.
2. Create a table for each plan showing costs for 0, 50, 100, 150, and 200 minutes.
3. Plot both functions on the same graph.
4. Find out after how many minutes both plans cost the same (the break-even point).
5. Decide which plan is cheaper if you use 120 minutes.

**Expected Outcome:**  
- Plan A: C = 5 + 0.10m  
- Plan B: C = 10 + 0.05m  
- Table and graph comparing both plans.
- Break-even point: When 5 + 0.10m = 10 + 0.05m → m = 100 minutes.
- Plan A is cheaper for up to 100 minutes; Plan B is cheaper for more than 100 minutes.

**Hints:**  
- For the break-even point, set the two cost equations equal and solve for m.
- Use the table to help visualize the costs.

**Sample Solution/Approach:**  
1. Plan A: C = 5 + 0.10m  
   Plan B: C = 10 + 0.05m

| Minutes (m) | Plan A ($) | Plan B ($) |
|-------------|------------|------------|
|     0       |    5.00    |   10.00    |
|    50       |   10.00    |   12.50    |
|   100       |   15.00    |   15.00    |
|   150       |   20.00    |   17.50    |
|   200       |   25.00    |   20.00    |

2. Plot both lines on a graph.
3. Break-even: 5 + 0.10m = 10 + 0.05m → m = 100.
4. For 120 minutes:  
  - Plan A: 5 + 0.10*120 = 17  
  - Plan B: 10 + 0.05*120 = 16  
  So Plan B is cheaper for 120 minutes.

**Real-World Application:**  
This exercise helps with making smart financial choices by comparing service plans.

**Extension Challenge:**  
Suppose Plan B introduces a $2 monthly discount for students. How does this affect your analysis?

---

## 4. Additional Resources for Further Learning

- [Khan Academy: Graphing Linear Functions](https://www.khanacademy.org/math/algebra/linear-equations)
- [Desmos Graphing Calculator](https://www.desmos.com/calculator)
- [Math is Fun: Graphs of Functions](https://www.mathsisfun.com/sets/function-graph.html)
- [CK-12: Real-World Applications of Linear Equations](https://www.ck12.org/algebra/real-world-applications-of-linear-equations/)

---

## 5. Key Takeaways and Summary

- **Functions** describe how one quantity depends on another, often written as y = f(x).
- **Graphs** of functions provide a visual way to see patterns and relationships, especially for linear functions (straight lines).
- **Modeling real-life situations** with graphs and functions helps solve practical problems, such as budgeting, planning, and comparing options.
- **Linear functions** have constant rates of change (slope), making them useful for analyzing steady growth or decline.
- **Real-world applications** include savings, travel, shopping, and utilities.
- Being able to **create tables, write equations, and interpret graphs** are foundational skills in algebra and essential for making informed decisions in daily life.

---

**End of Lesson**

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Topic:** Algebra (Beginner)

---

### Exercise 2

📝 **Task:** 

---

### Exercise 3

📝 **Task:** Graphs and Functions in Real Life**

---

### Exercise 4

📝 **Task:** **m** is the slope (how steep the line is: the rate of change).

---

### Exercise 5

📝 **Task:** **b** is the y-intercept (where the line crosses the y-axis).

---

### Exercise 6

📝 **Task:** Tracking expenses or savings over time

---

### Exercise 7

📝 **Task:** Predicting distances traveled at constant speed

---

### Exercise 8

📝 **Task:** Estimating growth, such as plant height over days

---

### Exercise 9

📝 **Task:** Understanding how temperature changes during the day

---

### Exercise 10

📝 **Task:** How much will you earn after 8 hours?

---

### Exercise 11

📝 **Task:** How long will it take to save $100?

---

### Exercise 12

📝 **Task:** When will you reach a specific distance?

---

### Exercise 13

📝 **Task:** 

---

### Exercise 14

📝 **Task:** The x-axis is the number of hours.

---

### Exercise 15

📝 **Task:** The y-axis is the total cost.

---

### Exercise 16

📝 **Task:** Plot (1,5), (2,10), (3,15), (4,20), (5,25).

---

### Exercise 17

📝 **Task:** The slope (m = 5) shows the cost increases by $5 for every extra hour.

---

### Exercise 18

📝 **Task:** You can use the graph to answer questions, like "How much does it cost for 4 hours?" (Find x = 4, see y = $20).

---

### Exercise 19

📝 **Task:** 

---

### Exercise 20

📝 **Task:** 

---

### Exercise 21

📝 **Task:** Difficulty:** Beginner

---

### Exercise 22

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 23

📝 **Task:** Objective:** Model weekly savings and interpret a linear graph.

---

### Exercise 24

📝 **Task:** Description:**

---

### Exercise 25

📝 **Task:** Instructions:**

---

### Exercise 26

📝 **Task:** Expected Outcome:**

---

### Exercise 27

📝 **Task:** A table and graph showing a straight-line (linear) relationship.

---

### Exercise 28

📝 **Task:** A function: S = 8w.

---

### Exercise 29

📝 **Task:** The amount saved after 10 weeks: $80.

---

### Exercise 30

📝 **Task:** Hints:**

---

### Exercise 31

📝 **Task:** Remember that each week adds $8 to your savings.

---

### Exercise 32

📝 **Task:** The slope is the amount saved per week.

---

### Exercise 33

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 34

📝 **Task:** Real-World Application:**

---

### Exercise 35

📝 **Task:** Extension Challenge:**

---

### Exercise 36

📝 **Task:** 

---

### Exercise 37

📝 **Task:** Difficulty:** Beginner

---

### Exercise 38

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 39

📝 **Task:** Objective:** Analyze and model linear motion with a function.

---

### Exercise 40

📝 **Task:** Description:**

---

### Exercise 41

📝 **Task:** Instructions:**

---

### Exercise 42

📝 **Task:** Expected Outcome:**

---

### Exercise 43

📝 **Task:** Function: D = 6h.

---

### Exercise 44

📝 **Task:** Distance after 3.5 hours: D = 6 × 3.5 = 21 km.

---

### Exercise 45

📝 **Task:** Hints:**

---

### Exercise 46

📝 **Task:** Constant speed means distance increases by the same amount each hour.

---

### Exercise 47

📝 **Task:** Check your table: after 1 hour, you’ve gone 6 km; after 2 hours, 12 km, etc.

---

### Exercise 48

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 49

📝 **Task:** Real-World Application:**

---

### Exercise 50

📝 **Task:** Extension Challenge:**

---

### Exercise 51

📝 **Task:** 

---

### Exercise 52

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 53

📝 **Task:** Estimated Time:** 25 minutes

---

### Exercise 54

📝 **Task:** Objective:** Analyze and compare two linear functions in a real-world context.

---

### Exercise 55

📝 **Task:** Description:**

---

### Exercise 56

📝 **Task:** Plan A: $5 per month plus $0.10 per minute of calls.

---

### Exercise 57

📝 **Task:** Plan B: $10 per month plus $0.05 per minute of calls.

---

### Exercise 58

📝 **Task:** Instructions:**

---

### Exercise 59

📝 **Task:** Expected Outcome:**

---

### Exercise 60

📝 **Task:** Plan A: C = 5 + 0.10m

---

### Exercise 61

📝 **Task:** Plan B: C = 10 + 0.05m

---

### Exercise 62

📝 **Task:** Table and graph comparing both plans.

---

### Exercise 63

📝 **Task:** Break-even point: When 5 + 0.10m = 10 + 0.05m → m = 100 minutes.

---

### Exercise 64

📝 **Task:** Plan A is cheaper for up to 100 minutes; Plan B is cheaper for more than 100 minutes.

---

### Exercise 65

📝 **Task:** Hints:**

---

### Exercise 66

📝 **Task:** For the break-even point, set the two cost equations equal and solve for m.

---

### Exercise 67

📝 **Task:** Use the table to help visualize the costs.

---

### Exercise 68

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 69

📝 **Task:** Plan A: 5 + 0.10*120 = 17

---

### Exercise 70

📝 **Task:** Plan B: 10 + 0.05*120 = 16

---

### Exercise 71

📝 **Task:** Real-World Application:**

---

### Exercise 72

📝 **Task:** Extension Challenge:**

---

### Exercise 73

📝 **Task:** 

---

### Exercise 74

📝 **Task:** End of Lesson**

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [Khan Academy: Graphing Linear Functions](https://www.khanacademy.org/math/algebra/linear-equations)
- [Desmos Graphing Calculator](https://www.desmos.com/calculator)
- [Math is Fun: Graphs of Functions](https://www.mathsisfun.com/sets/function-graph.html)
- [CK-12: Real-World Applications of Linear Equations](https://www.ck12.org/algebra/real-world-applications-of-linear-equations/)
- 
- **Functions** describe how one quantity depends on another, often written as y = f(x).
- **Graphs** of functions provide a visual way to see patterns and relationships, especially for linear functions (straight lines).
- **Modeling real-life situations** with graphs and functions helps solve practical problems, such as budgeting, planning, and comparing options.
- **Linear functions** have constant rates of change (slope), making them useful for analyzing steady growth or decline.
- **Real-world applications** include savings, travel, shopping, and utilities.
- Being able to **create tables, write equations, and interpret graphs** are foundational skills in algebra and essential for making informed decisions in daily life.
- 

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
