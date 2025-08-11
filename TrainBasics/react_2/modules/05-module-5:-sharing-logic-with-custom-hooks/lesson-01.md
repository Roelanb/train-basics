# Lesson 01: What are Custom Hooks?

**Module:** Module 5: Sharing Logic with Custom Hooks  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Define custom hooks
- Identify scenarios for custom hook creation

## 📚 Lesson Content

---
# Module 5: Sharing Logic with Custom Hooks  
## Lesson: What are Custom Hooks?  
**Topic:** React Hooks  
**Skill Level:** Beginner

---

## Learning Objectives

By the end of this lesson, you will be able to:
- **Define** what custom hooks are in React.
- **Identify** scenarios where creating a custom hook is beneficial.

---

## 1. Comprehensive Explanation

### What Are Hooks in React?

React Hooks are special functions introduced in React 16.8 that let you “hook into” state and lifecycle features in function components. The most commonly used built-in hooks are `useState`, `useEffect`, `useContext`, etc.

Example:
```jsx
import React, { useState } from "react";

function Counter() {
  const [count, setCount] = useState(0);
  return <button onClick={() => setCount(count + 1)}>{count}</button>;
}
```

### What Are Custom Hooks?

A **custom hook** is a JavaScript function whose name starts with `use` and that may call other hooks. Custom hooks allow you to extract, reuse, and share logic between components.

#### Key Points:
- **Not a component:** Custom hooks are not React components. They don’t return JSX.
- **Naming:** They must start with the word `use` (e.g., `useFetch`, `useToggle`).
- **Purpose:** Encapsulate and share logic that uses React’s hooks (like `useState`, `useEffect`) across multiple components.

#### Why Use Custom Hooks?

Imagine you have two components that fetch data from an API. Both use the same logic: set loading, fetch, handle errors, and update state. Without custom hooks, you’d duplicate code. With a custom hook, you write the logic once and share it.

**Benefits:**
- **Reusability:** Write logic once, use it everywhere.
- **Separation of Concerns:** Break complex logic into manageable, focused pieces.
- **Cleaner Components:** Keep component code focused on rendering, not logic.

### When Should You Create a Custom Hook?

**Scenarios include:**
- Multiple components share similar logic (e.g., data fetching, form handling, timers).
- You want to abstract complicated logic for readability.
- You need to interact with browser APIs in a reusable way.

**Not every repeated code needs a custom hook!** Use them when logic involves React’s features like state, effects, or context.

---

## 2. Step-by-Step Examples

### Example 1: Creating a Simple Custom Hook

#### Scenario:  
You want to reuse toggle logic (like open/close, on/off) in several components.

#### Step 1: Extract the Logic

**Without custom hook:**
```jsx
function ToggleComponent() {
  const [isOpen, setIsOpen] = useState(false);
  const toggle = () => setIsOpen((prev) => !prev);
  return (
    <div>
      <button onClick={toggle}>Toggle</button>
      {isOpen && <p>Open!</p>}
    </div>
  );
}
```

If you need this in several places, code gets duplicated.

#### Step 2: Write a Custom Hook

```jsx
import { useState } from "react";

// Custom hook
function useToggle(initialValue = false) {
  const [value, setValue] = useState(initialValue);
  const toggle = () => setValue((prev) => !prev);
  return [value, toggle];
}
```

#### Step 3: Use the Custom Hook in a Component

```jsx
function ToggleComponent() {
  const [isOpen, toggle] = useToggle();
  return (
    <div>
      <button onClick={toggle}>Toggle</button>
      {isOpen && <p>Open!</p>}
    </div>
  );
}
```
Now, you can use `useToggle` in any component.

---

### Example 2: Custom Hook for Fetching Data

#### Step 1: Write the Custom Hook

```jsx
import { useState, useEffect } from "react";

function useFetch(url) {
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    setLoading(true);
    setError(null);
    fetch(url)
      .then((res) => {
        if (!res.ok) throw new Error("Network error");
        return res.json();
      })
      .then((data) => setData(data))
      .catch((err) => setError(err.message))
      .finally(() => setLoading(false));
  }, [url]);

  return { data, loading, error };
}
```

#### Step 2: Use the Custom Hook

```jsx
function UserList() {
  const { data, loading, error } = useFetch("https://jsonplaceholder.typicode.com/users");

  if (loading) return <p>Loading...</p>;
  if (error) return <p>Error: {error}</p>;
  return (
    <ul>
      {data.map((user) => <li key={user.id}>{user.name}</li>)}
    </ul>
  );
}
```

Now, any component can use `useFetch` to get data from any endpoint.

---

## 3. Hands-on Exercises

### Exercise 1: Basic Custom Hook  
**Difficulty:** Easy  
**Task:** Create a `useCounter` custom hook that provides a count and functions to increment and decrement it. Use it in a component to display and update the count.

---

### Exercise 2: Sharing Form State  
**Difficulty:** Medium  
**Task:** Write a `useFormInput` custom hook that manages the value and onChange handler for an input field. Use it in a form component to handle multiple inputs (e.g., name and email).

---

### Exercise 3: Window Size Tracker  
**Difficulty:** Medium  
**Task:** Create a `useWindowSize` custom hook that returns the current width and height of the window. Display these values in a component and update them when the window is resized.

---

### Exercise 4: Debounced Value  
**Difficulty:** Challenging  
**Task:** Implement a `useDebounce` custom hook that returns a debounced version of a value (waits for a delay before updating). Use it to debounce user input in a search bar.

---

## 4. Additional Resources

- [React Docs: Custom Hooks](https://react.dev/reference/react/hooks#using-the-state-hook)
- [React Docs: Building Your Own Hooks](https://react.dev/learn/reusing-logic-with-custom-hooks)
- [Kent C. Dodds: How to Write a Custom React Hook](https://kentcdodds.com/blog/how-to-write-a-custom-react-hook)
- [usehooks.com – Useful Custom React Hooks](https://usehooks.com/)

---

## 5. Key Takeaways & Summary

- **Custom hooks** are JavaScript functions that let you reuse logic using React’s built-in hooks.
- They must start with `use` and can call other hooks.
- Custom hooks help **share logic** between components, making your code cleaner and more maintainable.
- Create custom hooks when multiple components need the same logic, especially when that logic uses React state, effects, or context.
- By using custom hooks, you can avoid code duplication and improve the readability of your components.

---

**Congratulations!** You’ve learned what custom hooks are, why they’re useful, and how to start building your own. Practice with the exercises and explore the resources to further solidify your understanding.

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Topic:** React Hooks

### Exercise 2

Skill Level:** Beginner

### Exercise 3

Benefits:**

### Exercise 4

Scenarios include:**

### Exercise 5

Not every repeated code needs a custom hook!** Use them when logic involves React’s features like state, effects, or context.

### Exercise 6

Without custom hook:**

### Exercise 7

Difficulty:** Easy

### Exercise 8

Task:** Create a `useCounter` custom hook that provides a count and functions to increment and decrement it. Use it in a component to display and update the count.

### Exercise 9



### Exercise 10

Difficulty:** Medium

### Exercise 11

Task:** Write a `useFormInput` custom hook that manages the value and onChange handler for an input field. Use it in a form component to handle multiple inputs (e.g., name and email).

### Exercise 12



### Exercise 13

Difficulty:** Medium

### Exercise 14

Task:** Create a `useWindowSize` custom hook that returns the current width and height of the window. Display these values in a component and update them when the window is resized.

### Exercise 15



### Exercise 16

Difficulty:** Challenging

### Exercise 17

Task:** Implement a `useDebounce` custom hook that returns a debounced version of a value (waits for a delay before updating). Use it to debounce user input in a search bar.

### Exercise 18



### Exercise 19

Congratulations!** You’ve learned what custom hooks are, why they’re useful, and how to start building your own. Practice with the exercises and explore the resources to further solidify your understanding.

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React Docs: Custom Hooks](https://react.dev/reference/react/hooks#using-the-state-hook)
- [React Docs: Building Your Own Hooks](https://react.dev/learn/reusing-logic-with-custom-hooks)
- [Kent C. Dodds: How to Write a Custom React Hook](https://kentcdodds.com/blog/how-to-write-a-custom-react-hook)
- [usehooks.com – Useful Custom React Hooks](https://usehooks.com/)
- 
- **Custom hooks** are JavaScript functions that let you reuse logic using React’s built-in hooks.
- They must start with `use` and can call other hooks.
- Custom hooks help **share logic** between components, making your code cleaner and more maintainable.
- Create custom hooks when multiple components need the same logic, especially when that logic uses React state, effects, or context.
- By using custom hooks, you can avoid code duplication and improve the readability of your components.
- 

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
