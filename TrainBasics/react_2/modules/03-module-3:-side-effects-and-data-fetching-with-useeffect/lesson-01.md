# Lesson 01: What are Side Effects?

**Module:** Module 3: Side Effects and Data Fetching with useEffect  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Define side effects in React
- Explain why useEffect is needed

## 📚 Lesson Content

# Module 3: Side Effects and Data Fetching with useEffect  
## Lesson: What are Side Effects?  
**Topic:** React Hooks  
**Skill Level:** Beginner  

---

## 1. Comprehensive Explanation of the Concepts

### What Are Side Effects in React?

When building user interfaces with React, components are primarily responsible for displaying UI based on the current state and props. This is often called the “pure” part of a React component: given the same inputs, the output (UI) remains the same.

However, real applications need to do more than just render UI. Sometimes, components must interact with the outside world—fetching data from an API, subscribing to a data stream, changing the DOM directly, or setting up a timer. These actions are **side effects**.

**Definition:**  
A *side effect* is any action in a component that affects something outside the component, or whose result cannot be computed solely from the component’s inputs (props and state). In other words, it’s any code that interacts with the world outside React’s rendering process.

**Common examples of side effects:**
- Fetching data from a server (AJAX calls)
- Subscribing and unsubscribing to external events (such as WebSocket messages)
- Manually modifying the DOM (e.g., focusing an input field)
- Setting up a timer or interval
- Logging to the console or sending analytics events

React’s rendering process is designed to be predictable and efficient. If you perform side effects directly inside the main body of your component, it can lead to unexpected behavior, bugs, or performance issues.

### Why is `useEffect` Needed?

Before React Hooks, managing side effects was done inside class components using lifecycle methods such as `componentDidMount`, `componentDidUpdate`, and `componentWillUnmount`. With the introduction of Hooks, React provides a more straightforward and functional way to handle side effects in function components—using the `useEffect` Hook.

**Problems without `useEffect`:**
- If you run side effect code (like an API call) directly in the body of your component, it might run on every render, causing endless loops or repeated actions.
- There’s no easy way to clean up (unsubscribe, clear timers, etc.) after the component is removed from the UI.

**How `useEffect` Helps:**
- `useEffect` lets you perform side effects *after* the component renders, at the right time.
- You can control when the side effect runs—after every render, or only when certain values change.
- It provides a built-in way to clean up (unsubscribe, clear timers, etc.) when the component unmounts or before a new effect runs.

In summary:  
- Side effects are essential for real-world React apps.
- The `useEffect` Hook is React’s prescribed way to handle side effects in function components, ensuring code runs at the correct time and place, and is easy to manage and clean up.

---

## 2. Step-by-Step Examples with Code

Let’s explore side effects and `useEffect` with practical demonstrations.

### Example 1: Logging a Message After Every Render (Basic Side Effect)

```jsx
import React, { useState, useEffect } from 'react';

function Counter() {
  const [count, setCount] = useState(0);

  // useEffect runs after the component renders
  useEffect(() => {
    console.log('Component rendered! The count is:', count);
  });

  return (
    <div>
      <p>You clicked {count} times</p>
      <button onClick={() => setCount(count + 1)}>Click me</button>
    </div>
  );
}
```

**What happens?**
- Every time the component renders (including the first time), `useEffect` runs and logs the current count.
- This is a simple example of a side effect (logging).

---

### Example 2: Fetching Data from an API (Typical Side Effect)

```jsx
import React, { useState, useEffect } from 'react';

function UserList() {
  const [users, setUsers] = useState([]);

  useEffect(() => {
    // This side effect fetches data from an external API
    fetch('https://jsonplaceholder.typicode.com/users')
      .then(response => response.json())
      .then(data => setUsers(data));
  }, []); // The empty array means this runs once, after the first render

  return (
    <div>
      <h2>User List</h2>
      <ul>
        {users.map(user => (
          <li key={user.id}>{user.name}</li>
        ))}
      </ul>
    </div>
  );
}
```
**What happens?**
- `useEffect` runs after the first render (because of the empty `[]` dependency array).
- It fetches user data from the API and sets it in state.
- When the data arrives, the component re-renders to show the user list.

---

### Example 3: Setting up and Cleaning up a Timer (Cleanup Side Effect)

```jsx
import React, { useState, useEffect } from 'react';

function Timer() {
  const [seconds, setSeconds] = useState(0);

  useEffect(() => {
    // Set up a timer that increments seconds every second
    const intervalId = setInterval(() => {
      setSeconds(prevSeconds => prevSeconds + 1);
    }, 1000);

    // Return a cleanup function to clear the timer when the component unmounts
    return () => {
      clearInterval(intervalId);
    };
  }, []);

  return (
    <div>Timer: {seconds} seconds</div>
  );
}
```

**What happens?**
- The timer starts when the component mounts.
- When the component is removed, the timer is cleared automatically.
- This prevents memory leaks—a key benefit of effect cleanup.

---

## 3. Hands-On Exercises

### Exercise 1: Log a Message on Render  
**Difficulty:** Easy  
- Create a component that displays a heading.
- Use `useEffect` to log "Component has rendered" every time the component renders.

---

### Exercise 2: Fetch and Display Data  
**Difficulty:** Medium  
- Build a component that fetches a list of posts from `https://jsonplaceholder.typicode.com/posts`.
- Display the titles of the posts in a list.
- Use `useEffect` to fetch the data after the component mounts.

---

### Exercise 3: Set and Clear a Timer  
**Difficulty:** Medium  
- Create a component that displays a number starting from 0.
- Use `useEffect` to start a timer that increases the number by 1 every second.
- Ensure that the timer is cleared when the component unmounts.

---

### Exercise 4: Conditional Side Effect  
**Difficulty:** Challenging  
- Build a component with a text input and a count of how many times the input value has changed.
- Use `useEffect` to update the count only when the input value changes (not on every render).

---

## 4. Additional Resources for Further Learning

- [React Official Docs: Using the Effect Hook](https://react.dev/reference/react/useEffect)
- [React Beta Docs: Effects and Lifecycles](https://react.dev/learn/synchronizing-with-effects)
- [Kent C. Dodds: Understanding useEffect](https://kentcdodds.com/blog/useeffect-vs-uselayouteffect)
- [FreeCodeCamp: How to Fetch Data in React](https://www.freecodecamp.org/news/how-to-fetch-data-in-react/)
- [YouTube: React useEffect Hook Tutorial](https://www.youtube.com/watch?v=0ZJgIjIuY7U)

---

## 5. Key Takeaways and Summary

- **Side effects** are actions that interact with the outside world or cannot be determined solely by a component’s inputs (e.g., data fetching, timers, subscriptions).
- React components should avoid running side effects directly in the render function to keep rendering predictable.
- The `useEffect` Hook lets you perform side effects in function components, after rendering.
- `useEffect` can run after every render, only on mount, or when specific values change, based on its dependency array.
- `useEffect` also enables cleanup (like unsubscribing or clearing timers) to avoid bugs and memory leaks.
- Mastering side effects is essential for building interactive, real-world React applications.

---

**Next Steps:**  
Practice using `useEffect` to handle different kinds of side effects in your own components. Try the exercises above, and explore more in the resources provided!

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Topic:** React Hooks

### Exercise 2

Skill Level:** Beginner

### Exercise 3

Definition:**

### Exercise 4

Common examples of side effects:**

### Exercise 5

Problems without `useEffect`:**

### Exercise 6

How `useEffect` Helps:**

### Exercise 7

What happens?**

### Exercise 8

What happens?**

### Exercise 9

What happens?**

### Exercise 10

Difficulty:** Easy

### Exercise 11

Create a component that displays a heading.

### Exercise 12

Use `useEffect` to log "Component has rendered" every time the component renders.

### Exercise 13



### Exercise 14

Difficulty:** Medium

### Exercise 15

Build a component that fetches a list of posts from `https://jsonplaceholder.typicode.com/posts`.

### Exercise 16

Display the titles of the posts in a list.

### Exercise 17

Use `useEffect` to fetch the data after the component mounts.

### Exercise 18



### Exercise 19

Difficulty:** Medium

### Exercise 20

Create a component that displays a number starting from 0.

### Exercise 21

Use `useEffect` to start a timer that increases the number by 1 every second.

### Exercise 22

Ensure that the timer is cleared when the component unmounts.

### Exercise 23



### Exercise 24

Difficulty:** Challenging

### Exercise 25

Build a component with a text input and a count of how many times the input value has changed.

### Exercise 26

Use `useEffect` to update the count only when the input value changes (not on every render).

### Exercise 27



### Exercise 28

Next Steps:**

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React Official Docs: Using the Effect Hook](https://react.dev/reference/react/useEffect)
- [React Beta Docs: Effects and Lifecycles](https://react.dev/learn/synchronizing-with-effects)
- [Kent C. Dodds: Understanding useEffect](https://kentcdodds.com/blog/useeffect-vs-uselayouteffect)
- [FreeCodeCamp: How to Fetch Data in React](https://www.freecodecamp.org/news/how-to-fetch-data-in-react/)
- [YouTube: React useEffect Hook Tutorial](https://www.youtube.com/watch?v=0ZJgIjIuY7U)
- 
- **Side effects** are actions that interact with the outside world or cannot be determined solely by a component’s inputs (e.g., data fetching, timers, subscriptions).
- React components should avoid running side effects directly in the render function to keep rendering predictable.
- The `useEffect` Hook lets you perform side effects in function components, after rendering.
- `useEffect` can run after every render, only on mount, or when specific values change, based on its dependency array.
- `useEffect` also enables cleanup (like unsubscribing or clearing timers) to avoid bugs and memory leaks.
- Mastering side effects is essential for building interactive, real-world React applications.
- 

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
