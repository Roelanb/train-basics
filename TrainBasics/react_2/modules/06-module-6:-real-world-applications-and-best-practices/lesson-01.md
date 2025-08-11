# Lesson 01: Hooks Best Practices

**Module:** Module 6: Real-World Applications and Best Practices  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Follow best practices for using hooks
- Avoid common pitfalls

## 📚 Lesson Content

---
# Module 6: Real-World Applications and Best Practices  
## Lesson: Hooks Best Practices  
### Topic: React Hooks  
**Skill Level:** Beginner

---

## Learning Objectives

- **Follow best practices for using hooks**
- **Avoid common pitfalls**

---

## 1. Comprehensive Explanation of the Concepts

### Introduction: Why React Hooks?

React hooks were introduced to enable functional components to use state and lifecycle features that were previously only available in class components. By adopting hooks, developers can write cleaner, more reusable, and maintainable code.

### What Are Hooks?

Hooks are JavaScript functions that let you “hook into” React features. The most commonly used hooks are:

- `useState` – for state management
- `useEffect` – for side effects (e.g., data fetching)
- `useContext` – for context API
- (Others include `useReducer`, `useMemo`, `useCallback`, etc.)

### The Importance of Best Practices

Hooks are powerful, but misusing them can lead to bugs, performance issues, and confusing code. By following best practices, you can:

- Write predictable and readable code
- Prevent bugs related to state and side effects
- Make your components easier to test and maintain

### Core Best Practices for Hooks

#### 1. **Only Call Hooks at the Top Level**
- **Do:** Call hooks at the top of your React function, before any return or conditional statements.
- **Don’t:** Call hooks inside loops, conditions, or nested functions.
- **Why?** React relies on the order of hooks to match up state and effects between renders. Calling hooks conditionally can break this order.

#### 2. **Only Call Hooks from React Functions**
- **Do:** Use hooks inside functional components or custom hooks.
- **Don’t:** Use hooks in regular JavaScript functions, class components, or outside React components.
- **Why?** Hooks are designed to work within React’s rendering system.

#### 3. **Name Custom Hooks with 'use'**
- **Do:** Name your custom hooks starting with `use` (e.g., `useFetchData`).
- **Why?** React uses this naming convention to identify hooks.

#### 4. **Manage Effects and Dependencies Carefully**
- Use the dependency array in `useEffect` to control when effects run.
- Omitting dependencies or using the wrong ones can cause bugs.

#### 5. **Keep Components Small and Focused**
- Extract logic into custom hooks when components get too complex.
- This promotes reusability and readability.

#### 6. **Avoid Unnecessary State**
- Don’t use `useState` for values you can compute during render.
- Store only what's necessary in state.

#### 7. **Cleanup Side Effects**
- Always return a cleanup function in `useEffect` if your effect subscribes or listens to something (e.g., timers, event listeners).

#### 8. **Don’t Mutate State Directly**
- Always use the setter function returned by `useState`.
- Mutating state directly can cause unexpected bugs.

#### 9. **Follow the Rules of Hooks**
- Use [eslint-plugin-react-hooks](https://react.dev/reference/react/hooks#rules-of-hooks) to catch violations automatically.

### Common Pitfalls and How to Avoid Them

- **Calling hooks conditionally** – Always call hooks in the same order on every render.
- **Incorrect dependency arrays** – Double-check what variables are referenced in your `useEffect` and add them to the dependency array.
- **Forgetting to clean up effects** – Always clean up to prevent memory leaks.
- **Overusing state** – Store only what you need in state.

---

## 2. Step-by-Step Examples with Code

### Example 1: Correct Usage of `useState` and `useEffect`

```jsx
import React, { useState, useEffect } from 'react';

function Counter() {
  const [count, setCount] = useState(0);

  // Run this effect when 'count' changes
  useEffect(() => {
    document.title = `You clicked ${count} times`;
    // No cleanup needed here
  }, [count]);

  return (
    <div>
      <p>You clicked {count} times</p>
      <button onClick={() => setCount(count + 1)}>
        Click me
      </button>
    </div>
  );
}
```
**Best Practices Demonstrated:**
- Hooks are called at the top level.
- `useEffect` has the correct dependency array.
- State is updated using the setter function.

---

### Example 2: Custom Hook

```jsx
import { useState, useEffect } from 'react';

// Custom hook to fetch data from an API
function useFetch(url) {
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let isMounted = true;
    setLoading(true);

    fetch(url)
      .then((response) => response.json())
      .then((json) => {
        if (isMounted) {
          setData(json);
          setLoading(false);
        }
      });

    // Cleanup
    return () => {
      isMounted = false;
    };
  }, [url]);

  return { data, loading };
}
```
**Best Practices Demonstrated:**
- Custom hook is named with `use`.
- Effect cleans up properly.
- All dependencies are included.

---

### Example 3: Incorrect Usage (For Illustration)

```jsx
import React, { useState } from 'react';

function BadExample({ show }) {
  // ❌ DON'T DO THIS
  if (show) {
    const [count, setCount] = useState(0); // Hooks called conditionally
    // ...
  }
  // ...
}
```
**What’s Wrong?**
- `useState` is called inside a conditional statement, which breaks the Rules of Hooks.

---

## 3. Hands-On Exercises

### Exercise 1: Fix the Conditional Hook (Easy)

**Problem:**  
The following code breaks the Rules of Hooks. Fix it.

```jsx
function MyComponent({ show }) {
  if (show) {
    const [value, setValue] = useState(0);
    return <button onClick={() => setValue(value + 1)}>{value}</button>;
  }
  return <p>Nothing to show</p>;
}
```

---

### Exercise 2: Write a Custom Hook (Medium)

**Task:**  
Write a custom hook called `useWindowWidth` that returns the current window width and updates it when the window is resized.

---

### Exercise 3: Correct the useEffect Dependencies (Medium)

**Problem:**  
The following code has a bug with its effect dependencies. Fix it.

```jsx
function Timer({ start }) {
  const [seconds, setSeconds] = useState(start);

  useEffect(() => {
    const interval = setInterval(() => {
      setSeconds(seconds + 1);
    }, 1000);
    return () => clearInterval(interval);
  }, []); // <-- Problem here

  return <div>{seconds}</div>;
}
```

---

### Exercise 4: Cleanup Side Effects (Challenging)

**Task:**  
Implement a component that listens for mouse movements and displays the current mouse position. Make sure to clean up the event listener properly.

---

## 4. Additional Resources for Further Learning

- [React Official Documentation: Hooks](https://react.dev/reference/react/hooks)
- [React: Rules of Hooks](https://react.dev/reference/react/hooks#rules-of-hooks)
- [React Hooks FAQ](https://react.dev/reference/react/hooks#faq)
- [useEffect’s Gotchas – Kent C. Dodds](https://kentcdodds.com/blog/useeffect-gotchas)
- [eslint-plugin-react-hooks](https://www.npmjs.com/package/eslint-plugin-react-hooks)

---

## 5. Key Takeaways and Summary

- Always call hooks at the top level of your function components or custom hooks.
- Never call hooks conditionally, inside loops, or nested functions.
- Use effect dependencies carefully—always specify all values used inside `useEffect`.
- Cleanup side effects to avoid memory leaks.
- Name custom hooks with `use` and extract logic to custom hooks for reusability.
- Use linting tools to enforce hook rules and catch mistakes early.
- Following hooks best practices helps prevent bugs, enhances maintainability, and leads to cleaner, more efficient React code.

**By adhering to these guidelines and practicing with real-world examples, you’ll be well-equipped to use React hooks confidently and effectively!**

---

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Skill Level:** Beginner

### Exercise 2



### Exercise 3

**Follow best practices for using hooks**

### Exercise 4

**Avoid common pitfalls**

### Exercise 5



### Exercise 6

`useState` – for state management

### Exercise 7

`useEffect` – for side effects (e.g., data fetching)

### Exercise 8

`useContext` – for context API

### Exercise 9

(Others include `useReducer`, `useMemo`, `useCallback`, etc.)

### Exercise 10

Write predictable and readable code

### Exercise 11

Prevent bugs related to state and side effects

### Exercise 12

Make your components easier to test and maintain

### Exercise 13

**Do:** Call hooks at the top of your React function, before any return or conditional statements.

### Exercise 14

**Don’t:** Call hooks inside loops, conditions, or nested functions.

### Exercise 15

**Why?** React relies on the order of hooks to match up state and effects between renders. Calling hooks conditionally can break this order.

### Exercise 16

**Do:** Use hooks inside functional components or custom hooks.

### Exercise 17

**Don’t:** Use hooks in regular JavaScript functions, class components, or outside React components.

### Exercise 18

**Why?** Hooks are designed to work within React’s rendering system.

### Exercise 19

**Do:** Name your custom hooks starting with `use` (e.g., `useFetchData`).

### Exercise 20

**Why?** React uses this naming convention to identify hooks.

### Exercise 21

Use the dependency array in `useEffect` to control when effects run.

### Exercise 22

Omitting dependencies or using the wrong ones can cause bugs.

### Exercise 23

Extract logic into custom hooks when components get too complex.

### Exercise 24

This promotes reusability and readability.

### Exercise 25

Don’t use `useState` for values you can compute during render.

### Exercise 26

Store only what's necessary in state.

### Exercise 27

Always return a cleanup function in `useEffect` if your effect subscribes or listens to something (e.g., timers, event listeners).

### Exercise 28

Always use the setter function returned by `useState`.

### Exercise 29

Mutating state directly can cause unexpected bugs.

### Exercise 30

Best Practices Demonstrated:**

### Exercise 31

Hooks are called at the top level.

### Exercise 32

`useEffect` has the correct dependency array.

### Exercise 33

State is updated using the setter function.

### Exercise 34



### Exercise 35

Best Practices Demonstrated:**

### Exercise 36

Custom hook is named with `use`.

### Exercise 37

Effect cleans up properly.

### Exercise 38

All dependencies are included.

### Exercise 39



### Exercise 40

What’s Wrong?**

### Exercise 41

`useState` is called inside a conditional statement, which breaks the Rules of Hooks.

### Exercise 42



### Exercise 43

Problem:**

### Exercise 44



### Exercise 45

Task:**

### Exercise 46



### Exercise 47

Problem:**

### Exercise 48



### Exercise 49

Task:**

### Exercise 50



### Exercise 51

Following hooks best practices helps prevent bugs, enhances maintainability, and leads to cleaner, more efficient React code.

### Exercise 52

By adhering to these guidelines and practicing with real-world examples, you’ll be well-equipped to use React hooks confidently and effectively!**

### Exercise 53



## 📖 Additional Resources

Explore these resources for deeper understanding:

- Use [eslint-plugin-react-hooks](https://react.dev/reference/react/hooks#rules-of-hooks) to catch violations automatically.
- **Calling hooks conditionally** – Always call hooks in the same order on every render.
- **Incorrect dependency arrays** – Double-check what variables are referenced in your `useEffect` and add them to the dependency array.
- **Forgetting to clean up effects** – Always clean up to prevent memory leaks.
- **Overusing state** – Store only what you need in state.
- 
- [React Official Documentation: Hooks](https://react.dev/reference/react/hooks)
- [React: Rules of Hooks](https://react.dev/reference/react/hooks#rules-of-hooks)
- [React Hooks FAQ](https://react.dev/reference/react/hooks#faq)
- [useEffect’s Gotchas – Kent C. Dodds](https://kentcdodds.com/blog/useeffect-gotchas)
- [eslint-plugin-react-hooks](https://www.npmjs.com/package/eslint-plugin-react-hooks)
- 
- Always call hooks at the top level of your function components or custom hooks.
- Never call hooks conditionally, inside loops, or nested functions.
- Use effect dependencies carefully—always specify all values used inside `useEffect`.
- Cleanup side effects to avoid memory leaks.
- Name custom hooks with `use` and extract logic to custom hooks for reusability.
- Use linting tools to enforce hook rules and catch mistakes early.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
