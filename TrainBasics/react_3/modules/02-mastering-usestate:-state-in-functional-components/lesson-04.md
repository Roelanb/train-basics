# Lesson 04: Practical Exercise: Building a Counter App

**Module:** Mastering useState: State in Functional Components  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Apply useState to build an interactive counter
- Reinforce state concepts through practice

## 📚 Lesson Content

# Module: Mastering useState: State in Functional Components  
## Lesson: Practical Exercise – Building a Counter App  
**Topic:** React Hooks  
**Skill Level:** Beginner  

---

## 1. Comprehensive Explanation of the Concepts

### Understanding State in Functional Components

In React, “state” refers to data or variables that determine how a component behaves and what it displays. Whenever the state changes, React re-renders the component to reflect those changes on the screen. In class components, state is managed using `this.state` and `this.setState()`. However, functional components (which are simpler and more modern) use **React Hooks** to manage state.

### Introducing useState Hook

`useState` is the most basic and essential React Hook. It allows you to add state to your functional components. With `useState`, you can remember information between renders—such as user input, toggles, counters, and more. 

#### Syntax

```javascript
const [stateVariable, setStateFunction] = useState(initialValue);
```

- `stateVariable`: The current value of the state.
- `setStateFunction`: A function to update the state.
- `initialValue`: The initial value assigned to the state when the component mounts.

Here’s what happens:
- When the component is first rendered, `stateVariable` is set to `initialValue`.
- When you want to update the state, you call `setStateFunction(newValue)`.
- React re-renders the component with the new value.

#### Example:

```javascript
import React, { useState } from 'react';

function Example() {
  const [count, setCount] = useState(0);

  return (
    <div>
      <p>The count is {count}</p>
      <button onClick={() => setCount(count + 1)}>Increase</button>
    </div>
  );
}
```

In this example:
- `count` holds the current count value.
- Clicking the button calls `setCount(count + 1)`, increasing the count by one.

### Why is useState Important?

Functional components are now the standard in React because they are simpler and easier to reason about. However, until React 16.8, functional components couldn’t have their own state. With Hooks—especially `useState`—you can now build fully interactive components without writing classes.

### Key Concepts Reinforced with a Counter App

A counter app is a classic beginner project to practice managing state. It demonstrates:
- Initializing state
- Reading state values
- Updating state in response to user actions
- Reactivity: UI automatically updates when state changes

This foundational pattern is repeated throughout all React apps, whether you’re handling forms, toggling UI, or responding to user input.

#### Best Practices

- **Never mutate state directly.** Always use the setter function (`setStateFunction`).
- **State updates are asynchronous.** If you need to use the previous state to calculate the new state, use the functional form:  
  `setCount(prevCount => prevCount + 1);`
- **Keep state minimal and focused.** Only store what you need.

### Summary

The `useState` hook is the entry point to making your functional components interactive. Mastering how to use it, especially through practical exercises like building a counter app, is essential for every React developer. With this knowledge, you can make any component dynamic and responsive to user input.

---

## 2. Step-by-Step Examples with Code

Let’s walk through building a simple counter app using `useState`.

### Step 1: Setting Up the Component

Import React and the `useState` hook:

```javascript
import React, { useState } from 'react';
```

### Step 2: Declaring State

Inside your functional component, declare a state variable called `count` and its setter `setCount`:

```javascript
function Counter() {
  const [count, setCount] = useState(0); // Start at 0
}
```

### Step 3: Displaying State

Render the current count in the UI:

```javascript
return (
  <div>
    <h1>Counter: {count}</h1>
  </div>
);
```

### Step 4: Updating State with a Button

Add a button to increase the count when clicked:

```javascript
<button onClick={() => setCount(count + 1)}>Increment</button>
```

### Step 5: Putting It All Together

Full example:

```javascript
import React, { useState } from 'react';

function Counter() {
  const [count, setCount] = useState(0);

  return (
    <div>
      <h1>Counter: {count}</h1>
      <button onClick={() => setCount(count + 1)}>Increment</button>
    </div>
  );
}

export default Counter;
```

**How it works:**
- The initial count is 0.
- Clicking the button calls `setCount(count + 1)`.
- React re-renders the component, and the new count appears on the screen.

### Step 6: Adding More Controls

You can add more buttons to decrease or reset the count:

```javascript
<button onClick={() => setCount(count - 1)}>Decrement</button>
<button onClick={() => setCount(0)}>Reset</button>
```

---

## 3. DETAILED EXERCISES SECTION

---

### Exercise 1: Creating a Basic Counter Component

**Difficulty:** Beginner  
**Estimated Time:** 10 minutes  
**Objective:** Practice initializing and updating state with `useState`.

**Description:**
Build a functional React component named `SimpleCounter` that displays a number and a button. When the button is clicked, the number should increase by 1. This exercise will help you solidify the basic usage of `useState` for stateful logic in functional components.

**Instructions:**
1. Create a new component called `SimpleCounter`.
2. Initialize a state variable `count` with an initial value of 0 using the `useState` hook.
3. Render the current value of `count` in a `<p>` tag or `<h2>`.
4. Add a button labeled "Increase".
5. When the button is clicked, increase the value of `count` by 1.

**Expected Outcome:**
Clicking the "Increase" button should increase the displayed number by 1 each time.

**Hints:**
- Use the array destructuring syntax to get your state variable and its setter.
- The setter function replaces the state value with a new one.

**Sample Solution/Approach:**
```javascript
import React, { useState } from 'react';

function SimpleCounter() {
  const [count, setCount] = useState(0);

  return (
    <div>
      <h2>Count: {count}</h2>
      <button onClick={() => setCount(count + 1)}>Increase</button>
    </div>
  );
}
```

**Real-World Application:**
Incrementing counters are used in shopping carts, notification badges, or step counters in fitness apps.

**Extension Challenge:**
Add a second button to decrease the count by 1.

---

### Exercise 2: Adding Decrement and Reset Functionality

**Difficulty:** Beginner-Intermediate  
**Estimated Time:** 15 minutes  
**Objective:** Extend the counter with decrementing and resetting, reinforcing state control.

**Description:**
Enhance your counter by adding two new buttons: one to decrease the count by 1, and another to reset the count back to 0. This exercise deepens your understanding of updating state in multiple ways and handling user interactions.

**Instructions:**
1. Reuse your `SimpleCounter` or create a new component called `AdvancedCounter`.
2. Ensure the count starts at 0.
3. Add a "Decrease" button that reduces the count by 1 when clicked.
4. Add a "Reset" button that sets the count back to 0.
5. Display the current count.

**Expected Outcome:**
- "Increase" adds 1 to the count.
- "Decrease" subtracts 1.
- "Reset" sets it to zero.

**Hints:**
- Resetting the state is as simple as calling the setter function with the initial value.
- Use separate `onClick` handlers for each button.

**Sample Solution/Approach:**
```javascript
import React, { useState } from 'react';

function AdvancedCounter() {
  const [count, setCount] = useState(0);

  return (
    <div>
      <h2>Count: {count}</h2>
      <button onClick={() => setCount(count + 1)}>Increase</button>
      <button onClick={() => setCount(count - 1)}>Decrease</button>
      <button onClick={() => setCount(0)}>Reset</button>
    </div>
  );
}
```

**Real-World Application:**
This pattern is used in pagination, stock management, or any interface where users can increment, decrement, or clear a value.

**Extension Challenge:**
Disable the "Decrease" button when the count is already zero (so it doesn’t go negative).

---

### Exercise 3: Counter with Custom Step Value

**Difficulty:** Intermediate  
**Estimated Time:** 20 minutes  
**Objective:** Learn to update state based on user input and props.

**Description:**
Create a counter that allows the user to specify by how much the counter should increase or decrease each time. This exercise shows how to combine controlled form inputs with `useState` to drive more flexible interactivity.

**Instructions:**
1. Create a new component called `StepCounter`.
2. Use `useState` to manage both the count (start at 0) and the step value (default to 1).
3. Add a number input field to allow the user to type a step value.
4. When "Increase" is clicked, add the step value to count.
5. When "Decrease" is clicked, subtract the step value from count.
6. Display the count and current step value.

**Expected Outcome:**
The user can dynamically change the step value, and the counter increases or decreases by that amount.

**Hints:**
- Don’t forget to convert the input value from string to number.
- Use two different state variables: one for count, one for step.

**Sample Solution/Approach:**
```javascript
import React, { useState } from 'react';

function StepCounter() {
  const [count, setCount] = useState(0);
  const [step, setStep] = useState(1);

  return (
    <div>
      <h2>Count: {count}</h2>
      <label>
        Step:
        <input
          type="number"
          value={step}
          onChange={(e) => setStep(Number(e.target.value))}
        />
      </label>
      <button onClick={() => setCount(count + step)}>Increase</button>
      <button onClick={() => setCount(count - step)}>Decrease</button>
    </div>
  );
}
```

**Real-World Application:**
Custom step counters are useful in budgeting tools, adjustable timers, or any scenario where the increment isn’t fixed.

**Extension Challenge:**
Prevent the step value from being set to zero or a negative number.

---

### Exercise 4: Persisting Count Across Page Refreshes

**Difficulty:** Challenge  
**Estimated Time:** 25 minutes  
**Objective:** Connect state management with browser storage for real-world persistence.

**Description:**
Modify your counter so that its value persists even after the user refreshes the page. This requires you to initialize state from `localStorage` and update `localStorage` whenever the count changes. You’ll gain hands-on practice integrating state with side effects.

**Instructions:**
1. Create a component called `PersistentCounter`.
2. On mount, initialize `count` from `localStorage` (if available), otherwise default to 0.
3. Whenever the count changes, save the new value to `localStorage`.
4. Provide "Increase", "Decrease", and "Reset" buttons.

**Expected Outcome:**
The count value will be remembered even if the user reloads the browser tab.

**Hints:**
- Use `useEffect` to synchronize `count` with `localStorage`.
- Use `parseInt` (or `Number`) when reading from `localStorage` as values are stored as strings.

**Sample Solution/Approach:**
```javascript
import React, { useState, useEffect } from 'react';

function PersistentCounter() {
  const getInitialCount = () => {
    const saved = localStorage.getItem('count');
    return saved ? Number(saved) : 0;
  };

  const [count, setCount] = useState(getInitialCount);

  useEffect(() => {
    localStorage.setItem('count', count);
  }, [count]);

  return (
    <div>
      <h2>Count: {count}</h2>
      <button onClick={() => setCount(count + 1)}>Increase</button>
      <button onClick={() => setCount(count - 1)}>Decrease</button>
      <button onClick={() => setCount(0)}>Reset</button>
    </div>
  );
}
```

**Real-World Application:**
Persisting state is vital for saving user progress, shopping carts, or preferences in real apps.

**Extension Challenge:**
Allow the user to clear the saved count from storage (e.g., with a "Clear Storage" button).

---

### Exercise 5: Limiting the Counter’s Range

**Difficulty:** Intermediate  
**Estimated Time:** 15 minutes  
**Objective:** Practice controlling state updates and implementing business logic.

**Description:**
Modify your counter so that it cannot go below 0 or above 10. If the user tries to increase past 10 or decrease below 0, the count should remain at its limit. This exercise helps you implement constraints and safeguards in your state logic.

**Instructions:**
1. Create a component called `BoundedCounter`.
2. Initialize `count` to 0.
3. Add "Increase" and "Decrease" buttons.
4. Prevent the count from going below 0 or above 10.
5. Optionally, disable the buttons when at the limit.

**Expected Outcome:**
The counter never displays values outside the range 0-10.

**Hints:**
- Use conditional logic inside your `onClick` handlers.
- You can use the `disabled` attribute on buttons for user feedback.

**Sample Solution/Approach:**
```javascript
import React, { useState } from 'react';

function BoundedCounter() {
  const [count, setCount] = useState(0);

  return (
    <div>
      <h2>Count: {count}</h2>
      <button
        onClick={() => setCount(count < 10 ? count + 1 : count)}
        disabled={count >= 10}
      >
        Increase
      </button>
      <button
        onClick={() => setCount(count > 0 ? count - 1 : count)}
        disabled={count <= 0}
      >
        Decrease
      </button>
    </div>
  );
}
```

**Real-World Application:**
Range-limited counters are used in form validations, ticket booking systems, and quantity selectors in e-commerce apps.

**Extension Challenge:**
Display a warning message when the user tries to exceed the limits.

---

## 4. Additional Resources for Further Learning

- [React Official Documentation: useState](https://react.dev/reference/react/useState)
- [React Beta Docs: Introducing Hooks](https://react.dev/learn/state-a-components-memory)
- [Codecademy: React Hooks Course](https://www.codecademy.com/learn/react-101/modules/react-hooks)
- [Egghead.io: Using the State Hook in React](https://egghead.io/lessons/react-use-state-with-react-hooks)
- [Kent C. Dodds Blog: How to use React useState hook](https://kentcdodds.com/blog/how-to-use-react-use-state-hook)

---

## 5. Key Takeaways and Summary

- **State is essential** for creating interactive React components; it stores and manages data that changes over time.
- **useState** is the primary hook for managing state in functional components—no need for class components to manage state.
- **State updates trigger re-renders**, ensuring the UI always reflects the latest data.
- **Always use the setter function** returned by `useState` to change state; never mutate state variables directly.
- **You can manage multiple pieces of state** by calling `useState` multiple times within a component.
- **Practical exercises**, like building a counter app, reinforce these concepts and provide a foundation for more complex state management in real-world applications.

By mastering `useState` through practice, you’re well on your way to creating dynamic, user-friendly React applications!

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Topic:** React Hooks

---

### Exercise 2

📝 **Task:** Skill Level:** Beginner

---

### Exercise 3

📝 **Task:** 

---

### Exercise 4

📝 **Task:** `stateVariable`: The current value of the state.

---

### Exercise 5

📝 **Task:** `setStateFunction`: A function to update the state.

---

### Exercise 6

📝 **Task:** `initialValue`: The initial value assigned to the state when the component mounts.

---

### Exercise 7

📝 **Task:** When the component is first rendered, `stateVariable` is set to `initialValue`.

---

### Exercise 8

📝 **Task:** When you want to update the state, you call `setStateFunction(newValue)`.

---

### Exercise 9

📝 **Task:** React re-renders the component with the new value.

---

### Exercise 10

📝 **Task:** `count` holds the current count value.

---

### Exercise 11

📝 **Task:** Clicking the button calls `setCount(count + 1)`, increasing the count by one.

---

### Exercise 12

📝 **Task:** Initializing state

---

### Exercise 13

📝 **Task:** Reading state values

---

### Exercise 14

📝 **Task:** Updating state in response to user actions

---

### Exercise 15

📝 **Task:** Reactivity: UI automatically updates when state changes

---

### Exercise 16

📝 **Task:** **Never mutate state directly.** Always use the setter function (`setStateFunction`).

---

### Exercise 17

📝 **Task:** **State updates are asynchronous.** If you need to use the previous state to calculate the new state, use the functional form:

---

### Exercise 18

📝 **Task:** **Keep state minimal and focused.** Only store what you need.

---

### Exercise 19

📝 **Task:** 

---

### Exercise 20

📝 **Task:** How it works:**

---

### Exercise 21

📝 **Task:** The initial count is 0.

---

### Exercise 22

📝 **Task:** Clicking the button calls `setCount(count + 1)`.

---

### Exercise 23

📝 **Task:** React re-renders the component, and the new count appears on the screen.

---

### Exercise 24

📝 **Task:** 

---

### Exercise 25

📝 **Task:** 

---

### Exercise 26

📝 **Task:** Difficulty:** Beginner

---

### Exercise 27

📝 **Task:** Estimated Time:** 10 minutes

---

### Exercise 28

📝 **Task:** Objective:** Practice initializing and updating state with `useState`.

---

### Exercise 29

📝 **Task:** Description:**

---

### Exercise 30

📝 **Task:** Instructions:**

---

### Exercise 31

📝 **Task:** Expected Outcome:**

---

### Exercise 32

📝 **Task:** Hints:**

---

### Exercise 33

📝 **Task:** Use the array destructuring syntax to get your state variable and its setter.

---

### Exercise 34

📝 **Task:** The setter function replaces the state value with a new one.

---

### Exercise 35

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 36

📝 **Task:** Real-World Application:**

---

### Exercise 37

📝 **Task:** Extension Challenge:**

---

### Exercise 38

📝 **Task:** 

---

### Exercise 39

📝 **Task:** Difficulty:** Beginner-Intermediate

---

### Exercise 40

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 41

📝 **Task:** Objective:** Extend the counter with decrementing and resetting, reinforcing state control.

---

### Exercise 42

📝 **Task:** Description:**

---

### Exercise 43

📝 **Task:** Instructions:**

---

### Exercise 44

📝 **Task:** Expected Outcome:**

---

### Exercise 45

📝 **Task:** "Increase" adds 1 to the count.

---

### Exercise 46

📝 **Task:** "Decrease" subtracts 1.

---

### Exercise 47

📝 **Task:** "Reset" sets it to zero.

---

### Exercise 48

📝 **Task:** Hints:**

---

### Exercise 49

📝 **Task:** Resetting the state is as simple as calling the setter function with the initial value.

---

### Exercise 50

📝 **Task:** Use separate `onClick` handlers for each button.

---

### Exercise 51

📝 **Task:** Sample Solution/Approach:**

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

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 57

📝 **Task:** Objective:** Learn to update state based on user input and props.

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

📝 **Task:** Don’t forget to convert the input value from string to number.

---

### Exercise 63

📝 **Task:** Use two different state variables: one for count, one for step.

---

### Exercise 64

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 65

📝 **Task:** Real-World Application:**

---

### Exercise 66

📝 **Task:** Extension Challenge:**

---

### Exercise 67

📝 **Task:** 

---

### Exercise 68

📝 **Task:** Difficulty:** Challenge

---

### Exercise 69

📝 **Task:** Estimated Time:** 25 minutes

---

### Exercise 70

📝 **Task:** Objective:** Connect state management with browser storage for real-world persistence.

---

### Exercise 71

📝 **Task:** Description:**

---

### Exercise 72

📝 **Task:** Instructions:**

---

### Exercise 73

📝 **Task:** Expected Outcome:**

---

### Exercise 74

📝 **Task:** Hints:**

---

### Exercise 75

📝 **Task:** Use `useEffect` to synchronize `count` with `localStorage`.

---

### Exercise 76

📝 **Task:** Use `parseInt` (or `Number`) when reading from `localStorage` as values are stored as strings.

---

### Exercise 77

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 78

📝 **Task:** Real-World Application:**

---

### Exercise 79

📝 **Task:** Extension Challenge:**

---

### Exercise 80

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 81

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 82

📝 **Task:** Objective:** Practice controlling state updates and implementing business logic.

---

### Exercise 83

📝 **Task:** Description:**

---

### Exercise 84

📝 **Task:** Instructions:**

---

### Exercise 85

📝 **Task:** Expected Outcome:**

---

### Exercise 86

📝 **Task:** Hints:**

---

### Exercise 87

📝 **Task:** Use conditional logic inside your `onClick` handlers.

---

### Exercise 88

📝 **Task:** You can use the `disabled` attribute on buttons for user feedback.

---

### Exercise 89

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 90

📝 **Task:** Real-World Application:**

---

### Exercise 91

📝 **Task:** Extension Challenge:**

---

### Exercise 92

📝 **Task:** 

---

### Exercise 93

📝 **Task:** **Practical exercises**, like building a counter app, reinforce these concepts and provide a foundation for more complex state management in real-world applications.

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- 
- [React Official Documentation: useState](https://react.dev/reference/react/useState)
- [React Beta Docs: Introducing Hooks](https://react.dev/learn/state-a-components-memory)
- [Codecademy: React Hooks Course](https://www.codecademy.com/learn/react-101/modules/react-hooks)
- [Egghead.io: Using the State Hook in React](https://egghead.io/lessons/react-use-state-with-react-hooks)
- [Kent C. Dodds Blog: How to use React useState hook](https://kentcdodds.com/blog/how-to-use-react-use-state-hook)
- 
- **State is essential** for creating interactive React components; it stores and manages data that changes over time.
- **useState** is the primary hook for managing state in functional components—no need for class components to manage state.
- **State updates trigger re-renders**, ensuring the UI always reflects the latest data.
- **Always use the setter function** returned by `useState` to change state; never mutate state variables directly.
- **You can manage multiple pieces of state** by calling `useState` multiple times within a component.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
