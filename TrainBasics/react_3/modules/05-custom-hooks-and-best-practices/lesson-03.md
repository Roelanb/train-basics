# Lesson 03: Best Practices for Using Hooks

**Module:** Custom Hooks and Best Practices  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Follow React’s rules and conventions for hooks
- Optimize component performance

## 📚 Lesson Content

# Module: Custom Hooks and Best Practices  
## Lesson: Best Practices for Using Hooks  
### Topic: React Hooks  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of Concepts

React Hooks, introduced in React 16.8, are special functions that let you “hook into” React state and lifecycle features from function components. They allow developers to use state, context, and other React features without writing a class. While Hooks make React code more concise and reusable, they come with important rules and best practices that must be followed to ensure robust, maintainable, and performant applications.

### **A. React’s Rules and Conventions for Hooks**

#### 1. **Only Call Hooks at the Top Level**

Hooks must always be called at the top level of your React function. Do **not** call Hooks inside loops, conditions, or nested functions. This ensures that Hooks are called in the same order each time a component renders, preserving the correct state and behavior.

**Bad Example:**
```javascript
if (someCondition) {
  useState(); // ❌ Don't do this
}
```

**Good Example:**
```javascript
const [value, setValue] = useState(); // ✅ Always at the top
if (someCondition) {
  // do something else
}
```

#### 2. **Only Call Hooks from React Functions**

Hooks should only be called from:
- React function components
- Custom Hooks (functions whose names start with `use`)

Do **not** call Hooks from regular JavaScript functions or class components.

**Bad Example:**
```javascript
function notAComponent() {
  useState(); // ❌ Don't do this
}
```

**Good Example:**
```javascript
function MyComponent() {
  const [count, setCount] = useState(0); // ✅
}
```

#### 3. **Naming Conventions**

- Custom Hooks should start with `use` (e.g., `useCounter`, `useFetch`).
- This signals that the function follows Hook rules and can use other Hooks inside.

### **B. Optimizing Component Performance with Hooks**

Hooks can have a significant impact on how your components perform. Here are best practices to optimize performance:

#### 1. **Use Memoization**

- **`useMemo()`**: Memorizes the result of a calculation between renders, preventing unnecessary recalculation.
- **`useCallback()`**: Returns a memoized version of a callback function that only changes if dependencies change.
- **`React.memo`**: Memoizes entire components, preventing unnecessary re-renders.

**Example:**
```javascript
const expensiveValue = useMemo(() => computeExpensiveValue(input), [input]);
const memoizedCallback = useCallback(() => doSomething(a, b), [a, b]);
```

#### 2. **Minimize State and Effect Scope**

- Only keep state at the lowest possible component that needs it.
- Only use `useEffect` when necessary and keep dependency arrays specific to avoid extra runs.

#### 3. **Avoid Unnecessary Re-renders**

Each time a component re-renders, all of its child components re-render, unless memoized. Use `useMemo`, `useCallback`, and `React.memo` to prevent this where possible.

#### 4. **Clean Up Side Effects**

Always clean up effects (like subscriptions or timers) in the cleanup function returned by `useEffect` to avoid memory leaks.

**Example:**
```javascript
useEffect(() => {
  const timer = setInterval(() => { /* ... */ }, 1000);
  return () => clearInterval(timer);
}, []);
```

### **C. Summary of Best Practices**

- Always follow the Rules of Hooks
- Use clear, consistent naming conventions for custom Hooks
- Use memoization (`useMemo`, `useCallback`) wisely for performance
- Clean up side effects in `useEffect`
- Keep state and effects as local and specific as possible

By following these practices, you’ll write React code that is not only correct, but also efficient, maintainable, and scalable.

---

## 2. Step-by-Step Examples with Code

### **Example 1: Using `useState` and `useEffect` Correctly**

```javascript
import React, { useState, useEffect } from 'react';

function Timer() {
  const [count, setCount] = useState(0);

  // Increment the timer every second
  useEffect(() => {
    const interval = setInterval(() => {
      setCount(c => c + 1);
    }, 1000);
    // Clean up interval on unmount
    return () => clearInterval(interval);
  }, []);

  return <div>Timer: {count} seconds</div>;
}
```
**Key Points:**
- `useState` and `useEffect` are called at the top level.
- Cleanup is handled properly.
- No unnecessary renders.

### **Example 2: Preventing Unnecessary Re-renders with `useCallback`**

```javascript
import React, { useState, useCallback } from 'react';

function Counter() {
  const [count, setCount] = useState(0);

  // useCallback ensures handleIncrement has the same reference unless count changes
  const handleIncrement = useCallback(() => {
    setCount(c => c + 1);
  }, []);

  return (
    <button onClick={handleIncrement}>
      Increment: {count}
    </button>
  );
}
```
**Key Points:**
- `useCallback` prevents the recreation of `handleIncrement` on each render.
- Useful for passing stable callbacks to child components.

### **Example 3: Custom Hook with Naming Convention**

```javascript
import { useState } from 'react';

// Custom Hook: useToggle
function useToggle(initialValue = false) {
  const [state, setState] = useState(initialValue);
  const toggle = () => setState(s => !s);
  return [state, toggle];
}

function ToggleComponent() {
  const [on, toggle] = useToggle();

  return (
    <button onClick={toggle}>
      {on ? 'ON' : 'OFF'}
    </button>
  );
}
```
**Key Points:**
- Custom Hook starts with `use`.
- Encapsulates logic for reuse.

---

## 3. Detailed Exercises Section

---

### Exercise 1: **Spot the Hook Rule Violation**

**Difficulty:** Beginner  
**Estimated Time:** 10 minutes  
**Objective:** Identify and fix violations of React Hook rules.

**Description:**  
It's crucial to follow React's rules for Hooks to prevent bugs and unpredictable behavior. In this exercise, you'll review a code snippet with Hook rule violations and correct them.

**Instructions:**
1. Read the following component code:
    ```javascript
    function MyComponent({ isEnabled }) {
      if (isEnabled) {
        const [count, setCount] = useState(0);
      }
      // ...rest of component
    }
    ```
2. Identify what rule(s) are being broken.
3. Refactor the code to follow React’s rules for Hooks.
4. Explain why your changes work.

**Expected Outcome:**  
A corrected component that follows the Rules of Hooks and a brief explanation.

**Hints:**
- Hooks should not be inside conditional statements.
- Move all Hook calls to the top level of the component.

**Sample Solution/Approach:**
```javascript
function MyComponent({ isEnabled }) {
  const [count, setCount] = useState(0); // Moved to top level
  // ...rest of component
}
```
**Explanation:**  
By moving `useState` outside the conditional, the Hook is always called in the same order, ensuring React can properly track state.

**Real-World Application:**  
This prevents bugs that occur when React loses track of state because Hooks are conditionally called.

**Extension Challenge:**  
Identify any other possible issues in the rest of the component and suggest improvements.

---

### Exercise 2: **Memoizing Expensive Calculations**

**Difficulty:** Beginner  
**Estimated Time:** 15 minutes  
**Objective:** Use `useMemo` to optimize component performance.

**Description:**  
Suppose you have a component that performs an expensive calculation each render. This can slow down your app. In this exercise, you'll use `useMemo` to prevent unnecessary recalculation unless its inputs actually change.

**Instructions:**
1. Start with the following code:
    ```javascript
    function ExpensiveComponent({ number }) {
      const result = expensiveCalculation(number);
      return <div>Result: {result}</div>;
    }
    ```
2. Import `useMemo` and wrap the calculation so it only runs when `number` changes.
3. Explain why this optimization is helpful.

**Expected Outcome:**  
A component using `useMemo` to optimize performance.

**Hints:**
- `useMemo` takes a function and a dependency array.
- Place the expensive calculation inside the function you pass to `useMemo`.

**Sample Solution/Approach:**
```javascript
import React, { useMemo } from 'react';

function ExpensiveComponent({ number }) {
  const result = useMemo(() => expensiveCalculation(number), [number]);
  return <div>Result: {result}</div>;
}
```
**Explanation:**  
Now, `expensiveCalculation` only runs when `number` changes, not on every render.

**Real-World Application:**  
This is vital in apps where rendering performance is important, such as dashboards or data visualizations.

**Extension Challenge:**  
Add a button that changes a different piece of state and show that the calculation does not rerun.

---

### Exercise 3: **Building a Custom Hook**

**Difficulty:** Intermediate  
**Estimated Time:** 20 minutes  
**Objective:** Create and use a custom Hook following best practices.

**Description:**  
Custom Hooks let you extract and reuse logic across components. You'll build a `useCounter` Hook that manages a counter and provides increment/decrement functions.

**Instructions:**
1. Create a new function `useCounter` that:
    - Uses `useState` to hold the count.
    - Returns the count, an `increment` function, and a `decrement` function.
2. Use your Hook in a component to display the count and two buttons.
3. Ensure your custom Hook follows naming conventions and is reusable.

**Expected Outcome:**  
A reusable custom Hook and a component that uses it.

**Hints:**
- Custom Hooks are functions starting with `use`.
- You can return multiple values using an array or object.

**Sample Solution/Approach:**
```javascript
import { useState } from 'react';

function useCounter(initialValue = 0) {
  const [count, setCount] = useState(initialValue);
  const increment = () => setCount(c => c + 1);
  const decrement = () => setCount(c => c - 1);
  return [count, increment, decrement];
}

// Usage
function CounterComponent() {
  const [count, increment, decrement] = useCounter(5);

  return (
    <div>
      <button onClick={decrement}>-</button>
      <span>{count}</span>
      <button onClick={increment}>+</button>
    </div>
  );
}
```
**Real-World Application:**  
Custom Hooks help you avoid duplicating logic, keeping your codebase clean and DRY.

**Extension Challenge:**  
Add a `reset` function to return the counter to its initial value.

---

### Exercise 4: **Effect Cleanup and Memory Leaks**

**Difficulty:** Intermediate  
**Estimated Time:** 15 minutes  
**Objective:** Properly clean up side effects using `useEffect`.

**Description:**  
When using effects like timers or subscriptions, it's important to clean them up to avoid memory leaks. In this exercise, you'll fix a component with a missing cleanup.

**Instructions:**
1. Examine this code:
    ```javascript
    function Timer() {
      useEffect(() => {
        const interval = setInterval(() => {
          console.log('Tick');
        }, 1000);
      }, []);
      return <div>Timer running...</div>;
    }
    ```
2. Identify what's missing and why it's a problem.
3. Update the code to properly clean up the interval.

**Expected Outcome:**  
A component that properly cleans up its side effect on unmount.

**Hints:**
- `useEffect` can return a cleanup function.
- Use `clearInterval` in the cleanup function.

**Sample Solution/Approach:**
```javascript
import React, { useEffect } from 'react';

function Timer() {
  useEffect(() => {
    const interval = setInterval(() => {
      console.log('Tick');
    }, 1000);

    return () => clearInterval(interval); // Cleanup
  }, []);
  return <div>Timer running...</div>;
}
```
**Real-World Application:**  
Cleanup prevents memory leaks in apps that frequently mount and unmount components (e.g., tabbed interfaces).

**Extension Challenge:**  
Add a button to toggle the Timer component on and off, and verify that no intervals are left running.

---

### Exercise 5: **Avoiding Unnecessary State**

**Difficulty:** Challenge  
**Estimated Time:** 20 minutes  
**Objective:** Refactor a component to keep state as local and minimal as possible.

**Description:**  
Keeping state at the lowest level necessary avoids unnecessary re-renders and improves maintainability. In this exercise, you'll refactor a component that lifts state too high.

**Instructions:**
1. Analyze the following code:
    ```javascript
    function Parent() {
      const [inputValue, setInputValue] = useState('');
      return (
        <div>
          <Child inputValue={inputValue} setInputValue={setInputValue} />
        </div>
      );
    }
    function Child({ inputValue, setInputValue }) {
      return (
        <input
          value={inputValue}
          onChange={e => setInputValue(e.target.value)}
        />
      );
    }
    ```
2. Refactor so that `inputValue` state is managed in `Child`, not `Parent`, unless `Parent` truly needs it.
3. Explain the benefits of this change.

**Expected Outcome:**  
State is handled by the component that actually needs it.

**Hints:**
- Only lift state up when shared between multiple components.
- Simpler components are easier to reuse and maintain.

**Sample Solution/Approach:**
```javascript
function Parent() {
  return (
    <div>
      <Child />
    </div>
  );
}
function Child() {
  const [inputValue, setInputValue] = useState('');
  return (
    <input
      value={inputValue}
      onChange={e => setInputValue(e.target.value)}
    />
  );
}
```
**Explanation:**  
State lives where it's used, reducing unnecessary renders in parent components.

**Real-World Application:**  
In large apps, keeping state local reduces performance bottlenecks and complexity.

**Extension Challenge:**  
If multiple children need to access the input value, how would you manage the state?

---

## 4. Additional Resources for Further Learning

- [React Docs: Rules of Hooks](https://reactjs.org/docs/hooks-rules.html)
- [React Docs: Hooks API Reference](https://reactjs.org/docs/hooks-reference.html)
- [Overreacted: A Complete Guide to useEffect](https://overreacted.io/a-complete-guide-to-useeffect/)
- [React Patterns: Custom Hooks](https://reactpatterns.com/#custom-hooks)
- [Kent C. Dodds: When to useMemo and useCallback](https://kentcdodds.com/blog/usememo-and-usecallback)

---

## 5. Key Takeaways and Summary

- **Hooks** are powerful tools in React that let you use state and lifecycle features in function components.
- **Always follow React’s Rules of Hooks:** call Hooks only at the top level and only in React functions or custom Hooks.
- **Naming matters:** Custom Hooks should start with `use` and be reusable.
- **Optimize performance** with memoization (`useMemo`, `useCallback`) and by minimizing unnecessary state and effects.
- **Always clean up side effects** in `useEffect` to avoid memory leaks.
- **Keep state as local as possible** to improve maintainability and performance.
- Following these best practices will help you write React code that is reliable, efficient, and easy to maintain.

---

**Congratulations!**  
You now have a solid understanding of the best practices for using Hooks in React. Practice regularly and refer to the additional resources to deepen your knowledge.

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Skill Level:** Beginner

---

### Exercise 2

📝 **Task:** 

---

### Exercise 3

📝 **Task:** Bad Example:**

---

### Exercise 4

📝 **Task:** Good Example:**

---

### Exercise 5

📝 **Task:** React function components

---

### Exercise 6

📝 **Task:** Custom Hooks (functions whose names start with `use`)

---

### Exercise 7

📝 **Task:** Bad Example:**

---

### Exercise 8

📝 **Task:** Good Example:**

---

### Exercise 9

📝 **Task:** Custom Hooks should start with `use` (e.g., `useCounter`, `useFetch`).

---

### Exercise 10

📝 **Task:** This signals that the function follows Hook rules and can use other Hooks inside.

---

### Exercise 11

📝 **Task:** **`useMemo()`**: Memorizes the result of a calculation between renders, preventing unnecessary recalculation.

---

### Exercise 12

📝 **Task:** **`useCallback()`**: Returns a memoized version of a callback function that only changes if dependencies change.

---

### Exercise 13

📝 **Task:** **`React.memo`**: Memoizes entire components, preventing unnecessary re-renders.

---

### Exercise 14

📝 **Task:** Example:**

---

### Exercise 15

📝 **Task:** Only keep state at the lowest possible component that needs it.

---

### Exercise 16

📝 **Task:** Only use `useEffect` when necessary and keep dependency arrays specific to avoid extra runs.

---

### Exercise 17

📝 **Task:** Example:**

---

### Exercise 18

📝 **Task:** Always follow the Rules of Hooks

---

### Exercise 19

📝 **Task:** Use clear, consistent naming conventions for custom Hooks

---

### Exercise 20

📝 **Task:** Use memoization (`useMemo`, `useCallback`) wisely for performance

---

### Exercise 21

📝 **Task:** Clean up side effects in `useEffect`

---

### Exercise 22

📝 **Task:** Keep state and effects as local and specific as possible

---

### Exercise 23

📝 **Task:** 

---

### Exercise 24

📝 **Task:** Key Points:**

---

### Exercise 25

📝 **Task:** `useState` and `useEffect` are called at the top level.

---

### Exercise 26

📝 **Task:** Cleanup is handled properly.

---

### Exercise 27

📝 **Task:** No unnecessary renders.

---

### Exercise 28

📝 **Task:** Key Points:**

---

### Exercise 29

📝 **Task:** Key Points:**

---

### Exercise 30

📝 **Task:** 

---

### Exercise 31

📝 **Task:** Difficulty:** Beginner

---

### Exercise 32

📝 **Task:** Estimated Time:** 10 minutes

---

### Exercise 33

📝 **Task:** Objective:** Identify and fix violations of React Hook rules.

---

### Exercise 34

📝 **Task:** Description:**

---

### Exercise 35

📝 **Task:** Instructions:**

---

### Exercise 36

📝 **Task:** Expected Outcome:**

---

### Exercise 37

📝 **Task:** Hints:**

---

### Exercise 38

📝 **Task:** Hooks should not be inside conditional statements.

---

### Exercise 39

📝 **Task:** Move all Hook calls to the top level of the component.

---

### Exercise 40

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 41

📝 **Task:** Explanation:**

---

### Exercise 42

📝 **Task:** Real-World Application:**

---

### Exercise 43

📝 **Task:** Extension Challenge:**

---

### Exercise 44

📝 **Task:** 

---

### Exercise 45

📝 **Task:** Difficulty:** Beginner

---

### Exercise 46

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 47

📝 **Task:** Objective:** Use `useMemo` to optimize component performance.

---

### Exercise 48

📝 **Task:** Description:**

---

### Exercise 49

📝 **Task:** Instructions:**

---

### Exercise 50

📝 **Task:** Expected Outcome:**

---

### Exercise 51

📝 **Task:** Hints:**

---

### Exercise 52

📝 **Task:** `useMemo` takes a function and a dependency array.

---

### Exercise 53

📝 **Task:** Place the expensive calculation inside the function you pass to `useMemo`.

---

### Exercise 54

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 55

📝 **Task:** Explanation:**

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

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 60

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 61

📝 **Task:** Objective:** Create and use a custom Hook following best practices.

---

### Exercise 62

📝 **Task:** Description:**

---

### Exercise 63

📝 **Task:** Instructions:**

---

### Exercise 64

📝 **Task:** Uses `useState` to hold the count.

---

### Exercise 65

📝 **Task:** Returns the count, an `increment` function, and a `decrement` function.

---

### Exercise 66

📝 **Task:** Expected Outcome:**

---

### Exercise 67

📝 **Task:** Hints:**

---

### Exercise 68

📝 **Task:** Custom Hooks are functions starting with `use`.

---

### Exercise 69

📝 **Task:** You can return multiple values using an array or object.

---

### Exercise 70

📝 **Task:** Sample Solution/Approach:**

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

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 75

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 76

📝 **Task:** Objective:** Properly clean up side effects using `useEffect`.

---

### Exercise 77

📝 **Task:** Description:**

---

### Exercise 78

📝 **Task:** Instructions:**

---

### Exercise 79

📝 **Task:** Expected Outcome:**

---

### Exercise 80

📝 **Task:** Hints:**

---

### Exercise 81

📝 **Task:** `useEffect` can return a cleanup function.

---

### Exercise 82

📝 **Task:** Use `clearInterval` in the cleanup function.

---

### Exercise 83

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 84

📝 **Task:** Real-World Application:**

---

### Exercise 85

📝 **Task:** Extension Challenge:**

---

### Exercise 86

📝 **Task:** 

---

### Exercise 87

📝 **Task:** Difficulty:** Challenge

---

### Exercise 88

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 89

📝 **Task:** Objective:** Refactor a component to keep state as local and minimal as possible.

---

### Exercise 90

📝 **Task:** Description:**

---

### Exercise 91

📝 **Task:** Instructions:**

---

### Exercise 92

📝 **Task:** Expected Outcome:**

---

### Exercise 93

📝 **Task:** Hints:**

---

### Exercise 94

📝 **Task:** Only lift state up when shared between multiple components.

---

### Exercise 95

📝 **Task:** Simpler components are easier to reuse and maintain.

---

### Exercise 96

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 97

📝 **Task:** Explanation:**

---

### Exercise 98

📝 **Task:** Real-World Application:**

---

### Exercise 99

📝 **Task:** Extension Challenge:**

---

### Exercise 100

📝 **Task:** 

---

### Exercise 101

📝 **Task:** Following these best practices will help you write React code that is reliable, efficient, and easy to maintain.

---

### Exercise 102

📝 **Task:** 

---

### Exercise 103

📝 **Task:** Congratulations!**

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- `useCallback` prevents the recreation of `handleIncrement` on each render.
- Useful for passing stable callbacks to child components.
- Custom Hook starts with `use`.
- Encapsulates logic for reuse.
- 
- [React Docs: Rules of Hooks](https://reactjs.org/docs/hooks-rules.html)
- [React Docs: Hooks API Reference](https://reactjs.org/docs/hooks-reference.html)
- [Overreacted: A Complete Guide to useEffect](https://overreacted.io/a-complete-guide-to-useeffect/)
- [React Patterns: Custom Hooks](https://reactpatterns.com/#custom-hooks)
- [Kent C. Dodds: When to useMemo and useCallback](https://kentcdodds.com/blog/usememo-and-usecallback)
- 
- **Hooks** are powerful tools in React that let you use state and lifecycle features in function components.
- **Always follow React’s Rules of Hooks:** call Hooks only at the top level and only in React functions or custom Hooks.
- **Naming matters:** Custom Hooks should start with `use` and be reusable.
- **Optimize performance** with memoization (`useMemo`, `useCallback`) and by minimizing unnecessary state and effects.
- **Always clean up side effects** in `useEffect` to avoid memory leaks.
- **Keep state as local as possible** to improve maintainability and performance.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
