# Lesson 02: Basic useEffect Usage

**Module:** Module 3: Side Effects and Data Fetching with useEffect  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Implement useEffect for simple effects
- Control when effects run using dependency arrays

## 📚 Lesson Content

# Module 3: Side Effects and Data Fetching with `useEffect`
## Lesson: Basic `useEffect` Usage
### Topic: React Hooks  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of Concepts

### What is `useEffect`?

React Hooks, introduced in React 16.8, allow you to use state and other React features without writing a class. One of the most important hooks is `useEffect`, which enables you to perform side effects in your function components.

**Side effects** are operations that affect something outside the scope of the function being executed. Common examples in React include:
- Fetching data from an API
- Setting up a subscription or timer
- Manually changing the DOM
- Logging

In class components, you might have used lifecycle methods like `componentDidMount`, `componentDidUpdate`, and `componentWillUnmount`. In function components, `useEffect` provides this functionality.

---

### Basic Syntax

```jsx
useEffect(() => {
  // Your effect code here
});
```

- The function passed to `useEffect` is called the **effect**.
- By default, the effect runs **after every render**.

---

### Controlling When Effects Run: Dependency Arrays

Often, you don't want the effect to run after every render, but only when certain values change. This is where the **dependency array** comes in.

```jsx
useEffect(() => {
  // Effect code
}, [dependency1, dependency2]);
```

- The effect will **only run** if any value in the array changes between renders.
- If you pass an **empty array `[]`**, the effect runs **once after the initial render** (similar to `componentDidMount`).

---

### Cleaning Up Effects

Some effects need to be cleaned up to avoid memory leaks (e.g., timers, subscriptions). You can return a cleanup function from your effect:

```jsx
useEffect(() => {
  // Set up
  return () => {
    // Clean up
  };
}, [dependencies]);
```

---

### Why is `useEffect` Important?

- Keeps your side-effect code organized and tied to component lifecycle
- Prevents inconsistent or buggy behavior from side effects running at the wrong time
- Enables better separation of concerns in your code

---

## 2. Step-by-Step Examples

### Example 1: Updating the Document Title

Let's change the browser tab's title every time a counter changes.

```jsx
import React, { useState, useEffect } from "react";

function Counter() {
  const [count, setCount] = useState(0);

  useEffect(() => {
    document.title = `You clicked ${count} times`;
  }, [count]); // Only re-run the effect if count changes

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
**Explanation:**
- The effect sets the document title every time `count` changes.
- The dependency array `[count]` ensures the effect only runs when `count` updates.

---

### Example 2: Running an Effect Only Once

Suppose you want to log a message only when the component mounts:

```jsx
useEffect(() => {
  console.log("Component mounted!");

  // Optionally, add cleanup here
}, []); // Empty array means this runs once, after the first render
```

---

### Example 3: Cleanup with `useEffect`

Let's set up and clean up a timer:

```jsx
import React, { useState, useEffect } from "react";

function Timer() {
  const [seconds, setSeconds] = useState(0);

  useEffect(() => {
    const interval = setInterval(() => {
      setSeconds(s => s + 1);
    }, 1000);

    // Cleanup function
    return () => clearInterval(interval);
  }, []); // Start timer once, clean up on unmount

  return <div>Timer: {seconds} seconds</div>;
}
```
**Explanation:**
- The effect starts a timer on mount.
- The cleanup function clears the timer when the component unmounts, preventing memory leaks.

---

## 3. Hands-On Exercises

### Exercise 1: Update Document Title (Easy)

**Task:**  
Create a component with a button. Each click increments a counter. Use `useEffect` to update the document title with the count.

---

### Exercise 2: Show an Alert When a Value Changes (Medium)

**Task:**  
Create a text input and a piece of state to store its value. Use `useEffect` to show an alert saying "Input changed!" every time the user changes the input.

---

### Exercise 3: Fetch Data on Mount (Medium)

**Task:**  
Build a component that fetches and displays a random joke from [https://official-joke-api.appspot.com/random_joke](https://official-joke-api.appspot.com/random_joke) when it first mounts. Use `useEffect` with an empty dependency array.

---

### Exercise 4: Timer with Cleanup (Challenging)

**Task:**  
Create a timer that starts counting seconds when the component is mounted. Add a "Stop Timer" button to clear the timer (using the cleanup function in `useEffect`).

---

### Exercise 5: Effect with Multiple Dependencies (Challenging)

**Task:**  
Make a component with two number inputs. Whenever either value changes, use `useEffect` to calculate and display their sum.

---

## 4. Additional Resources

- [React Official Documentation: useEffect](https://react.dev/reference/react/useEffect)
- [Dan Abramov: A Complete Guide to useEffect](https://overreacted.io/a-complete-guide-to-useeffect/)
- [React Hooks at a Glance](https://react.dev/learn/state-a-components-memory#state-as-a-snapshot)
- [Learn useEffect by Building Projects (Video)](https://www.youtube.com/watch?v=0ZJgIjIuY7U)

---

## 5. Key Takeaways & Summary

- `useEffect` lets you perform side effects in function components, replacing lifecycle methods in class components.
- By default, effects run after every render, but you can control when they run using the dependency array.
- Use an empty dependency array `[]` to run an effect only once after mount.
- Always clean up effects that set up subscriptions, timers, or listeners to prevent memory leaks.
- Understanding and using `useEffect` is essential for managing data fetching, subscriptions, and other side effects in React apps.

**Practice using `useEffect` in small projects to build confidence. Experiment with different dependencies and cleanups to see how they affect your components!**

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Skill Level:** Beginner

### Exercise 2

Side effects** are operations that affect something outside the scope of the function being executed. Common examples in React include:

### Exercise 3

Explanation:**

### Exercise 4

Explanation:**

### Exercise 5

Task:**

### Exercise 6



### Exercise 7

Task:**

### Exercise 8



### Exercise 9

Task:**

### Exercise 10



### Exercise 11

Task:**

### Exercise 12



### Exercise 13

Task:**

### Exercise 14



### Exercise 15

Practice using `useEffect` in small projects to build confidence. Experiment with different dependencies and cleanups to see how they affect your components!**

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React Official Documentation: useEffect](https://react.dev/reference/react/useEffect)
- [Dan Abramov: A Complete Guide to useEffect](https://overreacted.io/a-complete-guide-to-useeffect/)
- [React Hooks at a Glance](https://react.dev/learn/state-a-components-memory#state-as-a-snapshot)
- [Learn useEffect by Building Projects (Video)](https://www.youtube.com/watch?v=0ZJgIjIuY7U)
- 
- `useEffect` lets you perform side effects in function components, replacing lifecycle methods in class components.
- By default, effects run after every render, but you can control when they run using the dependency array.
- Use an empty dependency array `[]` to run an effect only once after mount.
- Always clean up effects that set up subscriptions, timers, or listeners to prevent memory leaks.
- Understanding and using `useEffect` is essential for managing data fetching, subscriptions, and other side effects in React apps.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
