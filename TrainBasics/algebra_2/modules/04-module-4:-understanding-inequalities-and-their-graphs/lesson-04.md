# Lesson 04: Lesson 4: Practical Exercises and Real-World Applications

**Module:** Module 4: Understanding Inequalities and Their Graphs  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Apply inequalities to everyday situations
- Model and solve problems involving constraints

## 📚 Lesson Content

# Module 4: Understanding Inequalities and Their Graphs  
## Lesson 4: Practical Exercises and Real-World Applications  
**Topic:** Algebra  
**Skill Level:** Beginner  

---

## 1. Comprehensive Explanation of the Concepts

Inequalities are an essential part of algebra that help us describe situations where two values are not equal, but one is bigger or smaller than the other. In mathematics, inequalities use symbols such as:

- **<** (less than)
- **>** (greater than)
- **≤** (less than or equal to)
- **≥** (greater than or equal to)
- **≠** (not equal to)

Understanding inequalities allows us to model real-world situations where certain limits or constraints must be met. For example, you may need to spend less than a certain amount of money, or you may be required to have a minimum age to participate in an activity. These scenarios can all be represented and solved using inequalities.

### Applying Inequalities to Everyday Situations

Let’s consider buying snacks with a budget. Suppose you have $10 and want to buy packets of chips at $2 each. The inequality 2x ≤ 10 tells us that the total cost of x packets must be less than or equal to $10. Solving this helps us figure out the maximum number of packets we can buy.

Inequalities are not limited to money; they can also represent age restrictions (e.g., "you must be at least 16 years old"), distance limits ("the bus must travel less than 50 miles"), or time constraints ("you must finish the test in 60 minutes or less").

### Modeling and Solving Problems Involving Constraints

When modeling real-world problems with inequalities, follow these steps:

1. **Identify the variable**: Decide what unknown quantity you are looking for (e.g., number of items, age, distance).
2. **Set up the inequality**: Translate the real-world constraint into a mathematical inequality.
3. **Solve the inequality**: Find the possible values for the variable that satisfy the inequality.
4. **Interpret the solution**: Relate your answer back to the real-world context.

#### Example:  
Suppose a movie theater has a policy that only people aged 13 or older can watch a certain movie. If x is a person’s age, the inequality is:

    x ≥ 13

This inequality describes all ages that are allowed to watch the movie.

### Graphing Inequalities

Graphing helps visualize the range of possible solutions. For a one-variable inequality (like x < 5), you draw a number line, mark the value, and shade the region representing all numbers that satisfy the constraint. An open circle is used for < or > (not including the value), and a closed circle for ≤ or ≥ (including the value).

#### Example:

**Inequality:** x > 2

On the number line, you put an open circle at 2 and shade everything to the right.

### Using Code or Calculators

You can use calculators or simple code to check solutions to inequalities. For example, in Python:

```python
# How many packets can you buy with $10 if each costs $2?
budget = 10
cost_per_packet = 2

max_packets = budget // cost_per_packet
print("Maximum packets:", max_packets)
```

This code helps quickly find the largest whole number of packets you can buy.

### Summary

Inequalities are a powerful tool to model and solve real-world problems involving limits, requirements, and constraints. By understanding how to set them up and interpret their solutions, you can make informed decisions in everyday life.

---

## 2. Step-by-Step Examples with Code or Practical Demonstrations

### Example 1: Budgeting for Snacks

**Problem:**  
You have $15. Each sandwich costs $3. How many sandwiches can you buy?

**Step 1: Define the variable.**  
Let x = number of sandwiches.

**Step 2: Write the inequality.**  
Total cost should not exceed $15:  
3x ≤ 15

**Step 3: Solve the inequality.**  
Divide both sides by 3:  
x ≤ 5

**Step 4: Interpret the solution.**  
You can buy up to 5 sandwiches.

**Practical Demonstration (Python code):**
```python
budget = 15
cost_per_sandwich = 3

max_sandwiches = budget // cost_per_sandwich
print("Maximum sandwiches you can buy:", max_sandwiches)
```

### Example 2: Age Requirements

**Problem:**  
A game is only for kids under 12 years old. Is a 10-year-old eligible?

**Step 1: Define the variable.**  
Let x = age of the child.

**Step 2: Write the inequality.**  
x < 12

**Step 3: Plug in the age.**  
Is 10 < 12? Yes.

**Step 4: Conclusion.**  
A 10-year-old is eligible to play the game.

---

## 3. DETAILED EXERCISES SECTION

### Exercise 1: Planning a Pizza Party  
**Difficulty:** Beginner  
**Estimated Time:** 10 minutes  
**Objective:** Model and solve an inequality based on a budget constraint.

**Description:**  
You and your friends want to order pizzas for a party. Each pizza costs $8. You have a total of $40 to spend. How many pizzas can you buy without exceeding your budget? This exercise helps you apply inequalities to a budgeting scenario.

**Instructions:**  
1. Let x be the number of pizzas you want to buy.
2. Write an inequality to represent the total cost being less than or equal to $40.
3. Solve the inequality to find the maximum number of pizzas you can order.
4. Check your answer by substituting values back into the original inequality.

**Expected Outcome:**  
The learner will find the greatest whole number of pizzas that fits within the $40 budget.

**Hints:**  
- Remember, the total cost is the price per pizza times the number of pizzas (8x).
- You can only buy whole pizzas.

**Sample Solution/Approach:**  
1. Let x = number of pizzas.  
2. 8x ≤ 40  
3. x ≤ 5  
So, you can buy a maximum of 5 pizzas.

**Real-World Application:**  
Budgeting is common in everyday life, from shopping for groceries to planning social events. This exercise models how to use inequalities to manage your spending.

**Extension Challenge:**  
If you also want to buy drinks at $2 each and you need at least one drink per pizza, how many pizzas and drinks can you buy with your $40? Write and solve the new inequality.

---

### Exercise 2: Age Limits for Amusement Park Rides  
**Difficulty:** Beginner  
**Estimated Time:** 10 minutes  
**Objective:** Use inequalities to determine eligibility based on age constraints.

**Description:**  
An amusement park ride requires riders to be at least 10 years old but not older than 15. Use inequalities to describe who can ride, and determine if someone aged 12 can participate.

**Instructions:**  
1. Let x represent the age of the rider.
2. Write two inequalities: one for the minimum age, one for the maximum.
3. Combine them into a compound inequality.
4. Test if x = 12 satisfies the compound inequality.

**Expected Outcome:**  
Learners will write and interpret compound inequalities and check specific values.

**Hints:**  
- The phrase "at least" means greater than or equal to (≥).
- The phrase "not older than" means less than or equal to (≤).

**Sample Solution/Approach:**  
1. Minimum age: x ≥ 10  
2. Maximum age: x ≤ 15  
3. Combined: 10 ≤ x ≤ 15  
4. Test: Is 10 ≤ 12 ≤ 15? Yes, so a 12-year-old can ride.

**Real-World Application:**  
Many activities and events have age restrictions. This exercise helps you understand and apply those rules mathematically.

**Extension Challenge:**  
What ages are not allowed on the ride? Write an inequality for those who cannot participate.

---

### Exercise 3: Meeting a Savings Goal  
**Difficulty:** Intermediate  
**Estimated Time:** 15 minutes  
**Objective:** Model a real-world savings goal with an inequality and solve for the minimum number of weeks needed.

**Description:**  
You want to save at least $100 to buy a new gadget. You save $7 per week. How many weeks will it take to reach your goal? This problem will help you practice setting up and solving inequalities for savings plans.

**Instructions:**  
1. Let w be the number of weeks.
2. Write an inequality to represent the savings goal.
3. Solve for w, making sure to round up to the nearest whole week if necessary.
4. Check your answer by multiplying the number of weeks by the weekly saving.

**Expected Outcome:**  
Learners will determine the minimum number of weeks needed to meet or exceed the savings goal.

**Hints:**  
- Remember, you can’t save for a fraction of a week.
- Use ≥ for “at least.”

**Sample Solution/Approach:**  
1. Let w = number of weeks.  
2. 7w ≥ 100  
3. w ≥ 100/7 ≈ 14.29  
You need to save for at least 15 weeks (since you can’t have a fraction of a week).

**Real-World Application:**  
Setting and achieving financial goals is an essential life skill. This exercise demonstrates how inequalities can help with planning and discipline.

**Extension Challenge:**  
If you receive a one-time bonus of $10 in the first week, how does this affect the number of weeks needed? Write the new inequality and solve.

---

### Exercise 4: Packing for a Trip  
**Difficulty:** Challenge  
**Estimated Time:** 20 minutes  
**Objective:** Model and solve a multi-step inequality problem involving weight limits.

**Description:**  
Your suitcase for a flight can weigh no more than 23 kg. You have 5 items to pack, each weighing a different amount: 4 kg, 5 kg, 3 kg, 7 kg, and x kg (where x is the weight of your toiletries). What is the maximum weight your toiletries can be so your suitcase doesn’t go over the limit?

**Instructions:**  
1. Add up the known weights.
2. Write an inequality for the total weight (including x) being less than or equal to 23 kg.
3. Solve for x.
4. Interpret the solution in context.

**Expected Outcome:**  
Learners will find the maximum value of x that keeps the total at or below 23 kg.

**Hints:**  
- Add up all known weights first before including x.
- The total should not exceed 23 kg.

**Sample Solution/Approach:**  
1. 4 + 5 + 3 + 7 = 19 kg  
2. 19 + x ≤ 23  
3. x ≤ 4  
So, the toiletries can weigh up to 4 kg.

**Real-World Application:**  
Packing within airline luggage limits is a common travel challenge. This exercise shows how inequalities can help avoid extra fees and plan efficiently.

**Extension Challenge:**  
If you want to bring souvenirs back and need to leave 2 kg free in your suitcase, what’s the new maximum weight for your toiletries?

---

### Exercise 5: Healthy Eating Plan  
**Difficulty:** Intermediate  
**Estimated Time:** 15 minutes  
**Objective:** Model nutritional constraints using inequalities.

**Description:**  
You are creating a meal plan and want to eat no more than 2,000 calories per day. Breakfast is 400 calories and lunch is 700 calories. Let x be the number of calories you can have for dinner and snacks combined. Find the maximum calories you can consume for dinner and snacks.

**Instructions:**  
1. Write the inequality based on the total daily calorie limit.
2. Substitute the known values for breakfast and lunch.
3. Solve for x.
4. Suggest some realistic dinner and snack combinations.

**Expected Outcome:**  
Learners will use inequalities to make healthy choices and meal plans.

**Hints:**  
- Total calories: breakfast + lunch + dinner/snacks ≤ 2000.
- Think about how to distribute calories wisely.

**Sample Solution/Approach:**  
1. 400 + 700 + x ≤ 2000  
2. 1100 + x ≤ 2000  
3. x ≤ 900  
You can have up to 900 calories for dinner and snacks.

**Real-World Application:**  
Tracking nutrition is important for health and wellness. This exercise models constraints in meal planning.

**Extension Challenge:**  
If you want to save 200 calories for dessert, how should you adjust your dinner and snack choices?

---

## 4. Additional Resources for Further Learning

- [Khan Academy: Introduction to Inequalities](https://www.khanacademy.org/math/algebra/one-variable-linear-inequalities)
- [CK-12: Linear Inequalities Examples and Practice](https://www.ck12.org/algebra/linear-inequalities/)
- [Math is Fun: Solving Inequalities](https://www.mathsisfun.com/algebra/inequality-solving.html)
- [BBC Bitesize: Inequalities](https://www.bbc.co.uk/bitesize/guides/z36tyrd/revision/1)

---

## 5. Key Takeaways and Summary

- Inequalities allow us to describe and solve problems with real-world constraints, such as budgets, age limits, weight restrictions, and nutritional goals.
- To apply inequalities, translate the scenario into a mathematical statement, solve for the variable, and interpret the result in context.
- Graphing inequalities helps visualize possible solutions.
- Practical exercises make the concepts meaningful and show how inequalities are used in daily life.
- Building skill with inequalities helps with decision-making, planning, and problem-solving in both academic and everyday contexts.

---

This lesson has provided you with practical tools and examples to understand and use inequalities in real life. Practice the exercises and refer to additional resources for more practice and mastery!

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Topic:** Algebra

---

### Exercise 2

📝 **Task:** Skill Level:** Beginner

---

### Exercise 3

📝 **Task:** 

---

### Exercise 4

📝 **Task:** **<** (less than)

---

### Exercise 5

📝 **Task:** **>** (greater than)

---

### Exercise 6

📝 **Task:** **≤** (less than or equal to)

---

### Exercise 7

📝 **Task:** **≥** (greater than or equal to)

---

### Exercise 8

📝 **Task:** **≠** (not equal to)

---

### Exercise 9

📝 **Task:** Inequality:** x > 2

---

### Exercise 10

📝 **Task:** 

---

### Exercise 11

📝 **Task:** Problem:**

---

### Exercise 12

📝 **Task:** Step 1: Define the variable.**

---

### Exercise 13

📝 **Task:** Step 2: Write the inequality.**

---

### Exercise 14

📝 **Task:** Step 3: Solve the inequality.**

---

### Exercise 15

📝 **Task:** Step 4: Interpret the solution.**

---

### Exercise 16

📝 **Task:** Practical Demonstration (Python code):**

---

### Exercise 17

📝 **Task:** Problem:**

---

### Exercise 18

📝 **Task:** Step 1: Define the variable.**

---

### Exercise 19

📝 **Task:** Step 2: Write the inequality.**

---

### Exercise 20

📝 **Task:** Step 3: Plug in the age.**

---

### Exercise 21

📝 **Task:** Step 4: Conclusion.**

---

### Exercise 22

📝 **Task:** 

---

### Exercise 23

📝 **Task:** Difficulty:** Beginner

---

### Exercise 24

📝 **Task:** Estimated Time:** 10 minutes

---

### Exercise 25

📝 **Task:** Objective:** Model and solve an inequality based on a budget constraint.

---

### Exercise 26

📝 **Task:** Description:**

---

### Exercise 27

📝 **Task:** Instructions:**

---

### Exercise 28

📝 **Task:** Expected Outcome:**

---

### Exercise 29

📝 **Task:** Hints:**

---

### Exercise 30

📝 **Task:** Remember, the total cost is the price per pizza times the number of pizzas (8x).

---

### Exercise 31

📝 **Task:** You can only buy whole pizzas.

---

### Exercise 32

📝 **Task:** Sample Solution/Approach:**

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

📝 **Task:** Difficulty:** Beginner

---

### Exercise 37

📝 **Task:** Estimated Time:** 10 minutes

---

### Exercise 38

📝 **Task:** Objective:** Use inequalities to determine eligibility based on age constraints.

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

📝 **Task:** The phrase "at least" means greater than or equal to (≥).

---

### Exercise 44

📝 **Task:** The phrase "not older than" means less than or equal to (≤).

---

### Exercise 45

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 46

📝 **Task:** Real-World Application:**

---

### Exercise 47

📝 **Task:** Extension Challenge:**

---

### Exercise 48

📝 **Task:** 

---

### Exercise 49

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 50

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 51

📝 **Task:** Objective:** Model a real-world savings goal with an inequality and solve for the minimum number of weeks needed.

---

### Exercise 52

📝 **Task:** Description:**

---

### Exercise 53

📝 **Task:** Instructions:**

---

### Exercise 54

📝 **Task:** Expected Outcome:**

---

### Exercise 55

📝 **Task:** Hints:**

---

### Exercise 56

📝 **Task:** Remember, you can’t save for a fraction of a week.

---

### Exercise 57

📝 **Task:** Use ≥ for “at least.”

---

### Exercise 58

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 59

📝 **Task:** Real-World Application:**

---

### Exercise 60

📝 **Task:** Extension Challenge:**

---

### Exercise 61

📝 **Task:** 

---

### Exercise 62

📝 **Task:** Difficulty:** Challenge

---

### Exercise 63

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 64

📝 **Task:** Objective:** Model and solve a multi-step inequality problem involving weight limits.

---

### Exercise 65

📝 **Task:** Description:**

---

### Exercise 66

📝 **Task:** Instructions:**

---

### Exercise 67

📝 **Task:** Expected Outcome:**

---

### Exercise 68

📝 **Task:** Hints:**

---

### Exercise 69

📝 **Task:** Add up all known weights first before including x.

---

### Exercise 70

📝 **Task:** The total should not exceed 23 kg.

---

### Exercise 71

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 72

📝 **Task:** Real-World Application:**

---

### Exercise 73

📝 **Task:** Extension Challenge:**

---

### Exercise 74

📝 **Task:** 

---

### Exercise 75

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 76

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 77

📝 **Task:** Objective:** Model nutritional constraints using inequalities.

---

### Exercise 78

📝 **Task:** Description:**

---

### Exercise 79

📝 **Task:** Instructions:**

---

### Exercise 80

📝 **Task:** Expected Outcome:**

---

### Exercise 81

📝 **Task:** Hints:**

---

### Exercise 82

📝 **Task:** Total calories: breakfast + lunch + dinner/snacks ≤ 2000.

---

### Exercise 83

📝 **Task:** Think about how to distribute calories wisely.

---

### Exercise 84

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 85

📝 **Task:** Real-World Application:**

---

### Exercise 86

📝 **Task:** Extension Challenge:**

---

### Exercise 87

📝 **Task:** 

---

### Exercise 88

📝 **Task:** [CK-12: Linear Inequalities Examples and Practice](https://www.ck12.org/algebra/linear-inequalities/)

---

### Exercise 89

📝 **Task:** [Math is Fun: Solving Inequalities](https://www.mathsisfun.com/algebra/inequality-solving.html)

---

### Exercise 90

📝 **Task:** [BBC Bitesize: Inequalities](https://www.bbc.co.uk/bitesize/guides/z36tyrd/revision/1)

---

### Exercise 91

📝 **Task:** 

---

### Exercise 92

📝 **Task:** Inequalities allow us to describe and solve problems with real-world constraints, such as budgets, age limits, weight restrictions, and nutritional goals.

---

### Exercise 93

📝 **Task:** To apply inequalities, translate the scenario into a mathematical statement, solve for the variable, and interpret the result in context.

---

### Exercise 94

📝 **Task:** Graphing inequalities helps visualize possible solutions.

---

### Exercise 95

📝 **Task:** Practical exercises make the concepts meaningful and show how inequalities are used in daily life.

---

### Exercise 96

📝 **Task:** Building skill with inequalities helps with decision-making, planning, and problem-solving in both academic and everyday contexts.

---

### Exercise 97

📝 **Task:** 

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [Khan Academy: Introduction to Inequalities](https://www.khanacademy.org/math/algebra/one-variable-linear-inequalities)

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
