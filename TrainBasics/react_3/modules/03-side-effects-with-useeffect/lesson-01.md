# Lesson 01: Introduction to useEffect

**Module:** Side Effects with useEffect  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Understand what side effects are in React
- Learn basic useEffect syntax

## 📚 Lesson Content

# Module: Side Effects with useEffect  
## Lesson: Introduction to useEffect  
### Topic: React Hooks  
**Skill Level:** Beginner  

---

## 1. Comprehensive Explanation of the Concepts

In React, components are responsible for rendering parts of your user interface (UI) based on state and props. While rendering is a core feature, sometimes you need your components to interact with the outside world or perform actions that are not strictly related to rendering UI. These actions are called **side effects**.

### What Are Side Effects in React?

A **side effect** is any operation that interacts with something outside the scope of the component’s rendering process. Common examples include:

- Fetching data from an API
- Subscribing to a data stream (like a WebSocket)
- Directly manipulating the DOM
- Setting up timers or intervals
- Logging data
- Updating the browser’s document title

In React, rendering should be **pure**—it should only depend on state and props, and it should not cause changes outside the component. Side effects, on the other hand, do things beyond just rendering UI.

### Why Manage Side Effects?

If you place side effect code directly inside the component’s main function, it will run every time the component renders, possibly causing bugs or performance issues. React needs a way to manage when and how these effects run, especially as your components re-render due to state or prop changes.

### Enter useEffect

React introduced **hooks** in version 16.8, allowing functional components to use features previously available only in class components, such as lifecycle methods. The `useEffect` hook is specifically designed to handle side effects in function components.

#### Basic useEffect Syntax

```jsx
import React, { useEffect } from 'react';

function MyComponent() {
  useEffect(() => {
    // Your side effect code here
  });
  
  return <div>Hello, World!</div>;
}
```

- The `useEffect` hook takes a function as its **first argument**. This function is called an "effect."
- By default, the effect runs **after every render** (both the initial render and every update).
- If you want the effect to run only once (on mount), or when specific values change, you can provide a **dependency array** as a second argument:

```jsx
useEffect(() => {
  // Side effect code
}, [dependency1, dependency2]);
```

- If the dependency array is empty (`[]`), the effect runs only once, after the initial render.

#### Why useEffect Is Useful

`useEffect` allows you to tell React, “After rendering, please run this code.” It keeps your side effects organized, ties them to the component lifecycle, and helps prevent bugs caused by running side effects at the wrong time.

### Example Use Cases

- **Fetching data:** Make an API call when the component mounts.
- **Event listeners:** Add and remove a window resize listener.
- **Timers:** Start a timer when the component mounts and clear it when it unmounts.

### Summary

- **Side effects** are actions that interact with the outside world or have effects beyond rendering.
- React’s `useEffect` hook lets you manage side effects in function components.
- You can control when effects run by using the dependency array.

---

## 2. Step-by-Step Examples with Code

### Example 1: Logging to the Console on Render

```jsx
import React, { useEffect } from 'react';

function LoggerComponent() {
  useEffect(() => {
    console.log('Component rendered!');
  });

  return <div>Open the console and see the log.</div>;
}
```

**What happens:** Every time the component renders, the message is logged.

---

### Example 2: Fetch Data on Mount

```jsx
import React, { useEffect, useState } from 'react';

function DataFetcher() {
  const [data, setData] = useState(null);

  useEffect(() => {
    fetch('https://jsonplaceholder.typicode.com/todos/1')
      .then((response) => response.json())
      .then((json) => setData(json));
  }, []); // Empty dependency array: run only once

  return (
    <div>
      <h2>Fetched Data:</h2>
      <pre>{JSON.stringify(data, null, 2)}</pre>
    </div>
  );
}
```

**What happens:** The effect runs only once after the initial render, fetching data from the API and storing it in state.

---

### Example 3: Update Document Title

```jsx
import React, { useEffect, useState } from 'react';

function TitleUpdater() {
  const [count, setCount] = useState(0);

  useEffect(() => {
    document.title = `Clicked ${count} times`;
  }, [count]); // Run effect when `count` changes

  return (
    <button onClick={() => setCount(count + 1)}>
      Clicked {count} times
    </button>
  );
}
```

**What happens:** Each time the button is clicked, the `count` changes, and the document title updates accordingly.

---

## 3. DETAILED EXERCISES SECTION

---

### Exercise 1: Logging on Mount

**Difficulty:** Beginner  
**Estimated Time:** 10 minutes  
**Objective:** Learn to use `useEffect` to perform an action only once when a component mounts.

**Description:**  
In many applications, you may need to perform some setup or initialization when a component first appears on the screen. In this exercise, you’ll create a simple React component that logs a message to the console only when it mounts (not on every re-render).

**Instructions:**
1. Create a new functional component called `WelcomeLogger`.
2. Inside the component, use `useEffect` to log the message “Welcome to the app!” to the console.
3. Ensure the effect only runs once, when the component first mounts.
4. Render the `WelcomeLogger` component in your app.

**Expected Outcome:**  
The message “Welcome to the app!” should appear in the console only once, when the component first renders, regardless of any state changes.

**Hints:**
- Remember the dependency array: an empty array means the effect runs only on mount.
- The effect function is where you place your console log.

**Sample Solution/Approach:**
```jsx
import React, { useEffect } from 'react';

function WelcomeLogger() {
  useEffect(() => {
    console.log('Welcome to the app!');
  }, []); // Empty array: only runs on mount

  return <div>Welcome!</div>;
}
```

**Real-World Application:**  
This pattern is commonly used for initializing analytics, sending page view events, or other setup tasks that should only happen one time per component.

**Extension Challenge:**  
Instead of logging, display a browser alert with the message when the component mounts.

---

### Exercise 2: Fetch and Display Data

**Difficulty:** Beginner  
**Estimated Time:** 20 minutes  
**Objective:** Use `useEffect` to fetch data from an API and display it in the UI.

**Description:**  
Fetching data from an external source is one of the most common side effects in React apps. In this exercise, you’ll build a component that fetches user data from a public API when it mounts and displays the user’s name and email.

**Instructions:**
1. Create a component called `UserProfile`.
2. Use the `useState` hook to store user data.
3. Use the `useEffect` hook to fetch data from `https://jsonplaceholder.typicode.com/users/1` when the component mounts.
4. Store the fetched data in state.
5. Render the user’s name and email in your component.

**Expected Outcome:**  
When the component mounts, it should fetch the user data and display the user’s name and email. The fetch should happen only once.

**Hints:**
- Don’t forget to pass an empty dependency array to `useEffect`.
- Use `fetch` and `.then()` to get and parse the data.
- Use `useState` to store and display the data.

**Sample Solution/Approach:**
```jsx
import React, { useEffect, useState } from 'react';

function UserProfile() {
  const [user, setUser] = useState(null);

  useEffect(() => {
    fetch('https://jsonplaceholder.typicode.com/users/1')
      .then((response) => response.json())
      .then((data) => setUser(data));
  }, []);

  if (!user) return <div>Loading...</div>;

  return (
    <div>
      <h2>{user.name}</h2>
      <p>{user.email}</p>
    </div>
  );
}
```

**Real-World Application:**  
This is the typical approach for loading data in dashboards, profile pages, or anywhere you need to display information from a backend.

**Extension Challenge:**  
Display the user’s phone number as well, and handle any errors that might occur during the fetch.

---

### Exercise 3: Update the Document Title with State

**Difficulty:** Intermediate  
**Estimated Time:** 15 minutes  
**Objective:** Use both `useState` and `useEffect` to update the browser’s document title based on component state.

**Description:**  
Dynamic document titles improve user experience by providing context in browser tabs. In this exercise, you’ll create a counter that updates the document title each time the counter changes.

**Instructions:**
1. Create a `CounterWithTitle` component.
2. Use the `useState` hook to track a `count` value, starting at 0.
3. Display the count in the UI and provide a button to increment it.
4. Use the `useEffect` hook to update `document.title` to `You clicked X times` whenever the count changes.

**Expected Outcome:**  
As the user clicks the button, the counter increases and the browser’s tab title updates to reflect the number of clicks.

**Hints:**
- The dependency array should include `count` so the effect runs whenever `count` changes.
- Use `document.title = ...` inside the effect.

**Sample Solution/Approach:**
```jsx
import React, { useState, useEffect } from 'react';

function CounterWithTitle() {
  const [count, setCount] = useState(0);

  useEffect(() => {
    document.title = `You clicked ${count} times`;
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

**Real-World Application:**  
This pattern is useful for notification counts, chat unread messages, or any time you want to give users feedback outside the main UI.

**Extension Challenge:**  
Add another button to reset the count to zero, and ensure the document title updates accordingly.

---

### Exercise 4: Custom Welcome Message Based on Props

**Difficulty:** Intermediate  
**Estimated Time:** 15 minutes  
**Objective:** Use `useEffect` to react to prop changes and perform a side effect.

**Description:**  
Your component should greet users by name. When the `username` prop changes, the component should log a personalized welcome message to the console.

**Instructions:**
1. Create a component called `PersonalGreeter` that takes a `username` prop.
2. Use `useEffect` to log “Hello, [username]!” to the console whenever `username` changes.
3. Render the component, passing a different `username` prop to test the effect.

**Expected Outcome:**  
Each time the `username` prop changes, the message should log to the console.

**Hints:**
- Include `username` in the dependency array.
- Test by changing the prop in the parent component.

**Sample Solution/Approach:**
```jsx
import React, { useEffect } from 'react';

function PersonalGreeter({ username }) {
  useEffect(() => {
    console.log(`Hello, ${username}!`);
  }, [username]);

  return <div>Hello, {username}!</div>;
}
```

**Real-World Application:**  
This approach is useful for logging, analytics, or responding to user changes (e.g., loading new data when a user logs in).

**Extension Challenge:**  
Display a temporary on-screen notification (for example, with state and a timeout) instead of logging to the console.

---

### Exercise 5: Timer That Cleans Up

**Difficulty:** Challenge  
**Estimated Time:** 25 minutes  
**Objective:** Use `useEffect` to start and clean up a timer when a component mounts and unmounts.

**Description:**  
Timers are a classic example of a side effect that needs proper cleanup to avoid memory leaks. In this exercise, you will create a component that starts a timer when it mounts and stops it when it unmounts.

**Instructions:**
1. Create a component called `Timer`.
2. Use `useState` to track the number of seconds elapsed.
3. In `useEffect`, start an interval timer that increments the counter every second.
4. Make sure to clear the interval when the component unmounts by returning a cleanup function from your effect.
5. Render the elapsed time in the UI.
6. Add a button in the parent component to mount/unmount the `Timer` component.

**Expected Outcome:**  
The timer should start counting seconds when the component appears, and stop (and clean up) when it disappears.

**Hints:**
- Use `setInterval` inside `useEffect`.
- Return a function from `useEffect` to clear the interval.

**Sample Solution/Approach:**
```jsx
import React, { useState, useEffect } from 'react';

function Timer() {
  const [seconds, setSeconds] = useState(0);

  useEffect(() => {
    const intervalId = setInterval(() => {
      setSeconds((prev) => prev + 1);
    }, 1000);

    // Cleanup function
    return () => clearInterval(intervalId);
  }, []);

  return <div>Elapsed time: {seconds}s</div>;
}

// Example parent:
function App() {
  const [showTimer, setShowTimer] = useState(true);
  return (
    <div>
      <button onClick={() => setShowTimer((v) => !v)}>
        {showTimer ? 'Hide' : 'Show'} Timer
      </button>
      {showTimer && <Timer />}
    </div>
  );
}
```

**Real-World Application:**  
Cleaning up effects is crucial for timers, subscriptions, or any resource that needs to be released when a component is removed from the UI.

**Extension Challenge:**  
Add a “Pause/Resume” button to control the timer.

---

## 4. Additional Resources for Further Learning

- [React Docs: useEffect](https://react.dev/reference/react/useEffect)
- [React Hooks at a Glance](https://react.dev/learn/hooks-overview)
- [Blog: A Complete Guide to useEffect](https://overreacted.io/a-complete-guide-to-useeffect/)
- [Codecademy: React Hooks](https://www.codecademy.com/learn/react-101/modules/react-hooks)
- [YouTube: React useEffect Hook Explained](https://www.youtube.com/watch?v=0ZJgIjIuY7U)

---

## 5. Key Takeaways and Summary

- **Side effects** are operations that affect parts of the system outside the component’s rendering logic, such as fetching data, timers, logging, and DOM updates.
- The **useEffect** hook lets you manage side effects in function components, replacing the need for class-based lifecycle methods.
- The **dependency array** controls when your effect runs: `[]` for once on mount, `[value]` for when `value` changes, and no array for every render.
- Always clean up effects (like timers or subscriptions) to prevent resource leaks.
- Practicing with `useEffect` will help you build more interactive, efficient, and bug-free React applications.

By mastering `useEffect`, you unlock the full power of React function components and lay the foundation for handling more complex app behaviors.

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Skill Level:** Beginner

---

### Exercise 2

📝 **Task:** What happens:** Every time the component renders, the message is logged.

---

### Exercise 3

📝 **Task:** What happens:** The effect runs only once after the initial render, fetching data from the API and storing it in state.

---

### Exercise 4

📝 **Task:** What happens:** Each time the button is clicked, the `count` changes, and the document title updates accordingly.

---

### Exercise 5

📝 **Task:** 

---

### Exercise 6

📝 **Task:** Difficulty:** Beginner

---

### Exercise 7

📝 **Task:** Estimated Time:** 10 minutes

---

### Exercise 8

📝 **Task:** Objective:** Learn to use `useEffect` to perform an action only once when a component mounts.

---

### Exercise 9

📝 **Task:** Description:**

---

### Exercise 10

📝 **Task:** Instructions:**

---

### Exercise 11

📝 **Task:** Expected Outcome:**

---

### Exercise 12

📝 **Task:** Hints:**

---

### Exercise 13

📝 **Task:** Remember the dependency array: an empty array means the effect runs only on mount.

---

### Exercise 14

📝 **Task:** The effect function is where you place your console log.

---

### Exercise 15

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 16

📝 **Task:** Real-World Application:**

---

### Exercise 17

📝 **Task:** Extension Challenge:**

---

### Exercise 18

📝 **Task:** 

---

### Exercise 19

📝 **Task:** Difficulty:** Beginner

---

### Exercise 20

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 21

📝 **Task:** Objective:** Use `useEffect` to fetch data from an API and display it in the UI.

---

### Exercise 22

📝 **Task:** Description:**

---

### Exercise 23

📝 **Task:** Instructions:**

---

### Exercise 24

📝 **Task:** Expected Outcome:**

---

### Exercise 25

📝 **Task:** Hints:**

---

### Exercise 26

📝 **Task:** Don’t forget to pass an empty dependency array to `useEffect`.

---

### Exercise 27

📝 **Task:** Use `fetch` and `.then()` to get and parse the data.

---

### Exercise 28

📝 **Task:** Use `useState` to store and display the data.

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

📝 **Task:** Objective:** Use both `useState` and `useEffect` to update the browser’s document title based on component state.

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

📝 **Task:** The dependency array should include `count` so the effect runs whenever `count` changes.

---

### Exercise 41

📝 **Task:** Use `document.title = ...` inside the effect.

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

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 48

📝 **Task:** Objective:** Use `useEffect` to react to prop changes and perform a side effect.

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

📝 **Task:** Include `username` in the dependency array.

---

### Exercise 54

📝 **Task:** Test by changing the prop in the parent component.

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

📝 **Task:** Estimated Time:** 25 minutes

---

### Exercise 61

📝 **Task:** Objective:** Use `useEffect` to start and clean up a timer when a component mounts and unmounts.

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

📝 **Task:** Use `setInterval` inside `useEffect`.

---

### Exercise 67

📝 **Task:** Return a function from `useEffect` to clear the interval.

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

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- 
- [React Docs: useEffect](https://react.dev/reference/react/useEffect)
- [React Hooks at a Glance](https://react.dev/learn/hooks-overview)
- [Blog: A Complete Guide to useEffect](https://overreacted.io/a-complete-guide-to-useeffect/)
- [Codecademy: React Hooks](https://www.codecademy.com/learn/react-101/modules/react-hooks)
- [YouTube: React useEffect Hook Explained](https://www.youtube.com/watch?v=0ZJgIjIuY7U)
- 
- **Side effects** are operations that affect parts of the system outside the component’s rendering logic, such as fetching data, timers, logging, and DOM updates.
- The **useEffect** hook lets you manage side effects in function components, replacing the need for class-based lifecycle methods.
- The **dependency array** controls when your effect runs: `[]` for once on mount, `[value]` for when `value` changes, and no array for every render.
- Always clean up effects (like timers or subscriptions) to prevent resource leaks.
- Practicing with `useEffect` will help you build more interactive, efficient, and bug-free React applications.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
