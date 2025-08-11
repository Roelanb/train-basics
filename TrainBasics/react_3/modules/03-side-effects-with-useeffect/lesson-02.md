# Lesson 02: Effect Dependencies and Cleanup

**Module:** Side Effects with useEffect  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Use the dependency array to control effect execution
- Implement cleanup logic to prevent memory leaks

## 📚 Lesson Content

# Module: Side Effects with useEffect  
## Lesson: Effect Dependencies and Cleanup  
### Topic: React Hooks  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of the Concepts

### Introduction

React’s `useEffect` Hook is a fundamental tool for managing side effects in functional components. Side effects include actions like fetching data, setting up subscriptions, and manually manipulating the DOM—tasks that reach outside of the normal flow of the component rendering. Two of the most important features of `useEffect` are its dependency array and its cleanup mechanism. Understanding these allows you to control **when** your effect runs and **how** to prevent issues like memory leaks, especially in asynchronous or long-lived operations.

### The Dependency Array

The dependency array is the second argument you can pass to `useEffect`:

```jsx
useEffect(() => {
  // Side effect code here
}, [dependency1, dependency2]);
```

The effect will rerun **only** when one of the dependencies changes. Here’s how different usages affect execution:

- **No dependency array:**  
  The effect runs after every render.

  ```jsx
  useEffect(() => {
    console.log('Runs after every render');
  });
  ```

- **Empty dependency array (`[]`):**  
  The effect runs only once, after the first render (componentDidMount).

  ```jsx
  useEffect(() => {
    console.log('Runs only once');
  }, []);
  ```

- **With dependencies (`[value1, value2]`):**  
  The effect runs after the first render and whenever any listed dependency changes.

  ```jsx
  useEffect(() => {
    console.log('Runs when value1 or value2 changes');
  }, [value1, value2]);
  ```

#### Why Is This Important?

If you forget to specify dependencies, your effect might run too often, causing performance issues or even infinite loops if you update state inside the effect. On the other hand, not including the right dependencies can cause the effect to run with stale data.

### Cleanup Logic

Some side effects need to be **cleaned up** when a component unmounts or before the effect runs again. Examples include:

- Subscriptions (e.g., WebSocket, event listeners)
- Timers (setTimeout, setInterval)
- Network requests (abort ongoing fetches)

In `useEffect`, you can return a cleanup function:

```jsx
useEffect(() => {
  // Set up the effect
  const timer = setInterval(() => {
    console.log('Tick');
  }, 1000);

  // Cleanup function
  return () => {
    clearInterval(timer); // Clears the interval when component unmounts or before rerun
    console.log('Cleanup');
  };
}, []);
```

The cleanup function is called:

- Before the effect runs the next time (if dependencies change)
- When the component unmounts

This pattern helps prevent **memory leaks** and unwanted side effects, ensuring your application remains efficient and bug-free.

### Common Pitfalls

- **Missing dependencies:**  
  Failing to list all external values used inside the effect may cause bugs due to stale closures.
- **Not cleaning up:**  
  Forgetting cleanup can cause multiple event listeners, intervals, or network requests to accumulate, leading to performance degradation or memory leaks.

### Summary

- The dependency array gives you precise control over when effects run.
- Cleanup functions prevent resource leaks and keep state consistent.
- Always list all dependencies used in the effect.
- Use cleanup for any side effect that creates a lasting resource or subscription.

---

## 2. Step-by-Step Examples with Code

### Example 1: Effect with No Dependency Array

```jsx
import React, { useState, useEffect } from 'react';

function Counter() {
  const [count, setCount] = useState(0);

  useEffect(() => {
    console.log('Effect runs after every render');
  });

  return (
    <div>
      <p>Count: {count}</p>
      <button onClick={() => setCount(count + 1)}>Increment</button>
    </div>
  );
}
```

**How it works:**  
Every time you click the button, the component re-renders, so the effect runs **every time**.

---

### Example 2: Effect with Dependency Array

```jsx
import React, { useState, useEffect } from 'react';

function NameGreeting() {
  const [name, setName] = useState('Alice');

  useEffect(() => {
    console.log(`Hello, ${name}!`);
  }, [name]);

  return (
    <div>
      <input
        value={name}
        onChange={e => setName(e.target.value)}
        placeholder="Enter your name"
      />
    </div>
  );
}
```

**How it works:**  
The effect only runs when `name` changes, not on every render.

---

### Example 3: Effect Cleanup Logic

```jsx
import React, { useState, useEffect } from 'react';

function Timer() {
  const [seconds, setSeconds] = useState(0);

  useEffect(() => {
    const interval = setInterval(() => {
      setSeconds(prev => prev + 1);
    }, 1000);

    // Cleanup function to clear the interval
    return () => {
      clearInterval(interval);
      console.log('Interval cleared');
    };
  }, []);

  return <div>Seconds: {seconds}</div>;
}
```

**How it works:**  
The interval is set up once and is cleared when the component unmounts, preventing memory leaks.

---

### Example 4: Fetching Data with Cleanup (AbortController)

```jsx
import React, { useState, useEffect } from 'react';

function UserData({ userId }) {
  const [data, setData] = useState(null);

  useEffect(() => {
    const controller = new AbortController();

    fetch(`https://jsonplaceholder.typicode.com/users/${userId}`, {
      signal: controller.signal,
    })
      .then(response => response.json())
      .then(json => setData(json))
      .catch(error => {
        if (error.name !== 'AbortError') {
          console.error('Fetch error:', error);
        }
      });

    return () => {
      controller.abort(); // Cancels the fetch if userId changes or component unmounts
    };
  }, [userId]);

  return (
    <div>
      {data ? <pre>{JSON.stringify(data, null, 2)}</pre> : 'Loading...'}
    </div>
  );
}
```

**How it works:**  
If `userId` changes quickly, the previous fetch is aborted, preventing setting state on an unmounted component or outdated data.

---

## 3. DETAILED EXERCISES SECTION

---

### Exercise 1: Basic Counter with Controlled Effect  
**Difficulty:** Beginner  
**Estimated Time:** 15 minutes  
**Objective:** Use the dependency array to control when an effect runs.

**Description:**  
You will build a simple counter. The effect should log a message only when the count changes, not on every render.

**Instructions:**
1. Create a new functional component named `CounterLogger`.
2. Initialize a state variable called `count` (start at 0).
3. Add a button labeled "Increment" that increases the count by 1 each time it's clicked.
4. Use `useEffect` to log "Count updated: X" (where X is the current count) **only** when the `count` value changes.
5. Ensure that the effect does not log on unrelated renders.

**Expected Outcome:**  
Clicking the button increases the count and logs the updated count to the console. Unrelated renders do not trigger the effect.

**Hints:**
- Use `[count]` as the dependency array.
- Remember to place the `console.log()` inside the effect.

**Sample Solution/Approach:**
```jsx
import React, { useState, useEffect } from 'react';

function CounterLogger() {
  const [count, setCount] = useState(0);

  useEffect(() => {
    console.log(`Count updated: ${count}`);
  }, [count]);

  return (
    <div>
      <p>Count: {count}</p>
      <button onClick={() => setCount(count + 1)}>Increment</button>
    </div>
  );
}
```

**Real-World Application:**  
This is useful in analytics, where you want to track user actions only when relevant data changes.

**Extension Challenge:**  
Add a second state variable (e.g., `color`) and demonstrate that changing `color` does **not** trigger the effect.

---

### Exercise 2: Timer with Proper Cleanup  
**Difficulty:** Beginner/Intermediate  
**Estimated Time:** 20 minutes  
**Objective:** Implement cleanup logic in `useEffect` to prevent memory leaks.

**Description:**  
You will create a timer component that starts counting seconds when mounted and stops when unmounted. Proper cleanup ensures no intervals keep running after the component is gone.

**Instructions:**
1. Create a component called `AutoTimer`.
2. Initialize state for `seconds` (start at 0).
3. In a `useEffect`, set up a `setInterval` to increment `seconds` every second.
4. Return a cleanup function from `useEffect` to clear the interval.
5. Add a button in the parent component to toggle (mount/unmount) the `AutoTimer` component.

**Expected Outcome:**  
When `AutoTimer` is mounted, it counts up. When unmounted, the interval stops (no more counting or console logs).

**Hints:**
- Use `setInterval` and `clearInterval`.
- The cleanup function should clear the interval.
- Use a parent component to control mounting.

**Sample Solution/Approach:**
```jsx
import React, { useState, useEffect } from 'react';

function AutoTimer() {
  const [seconds, setSeconds] = useState(0);

  useEffect(() => {
    const interval = setInterval(() => {
      setSeconds(s => s + 1);
    }, 1000);

    return () => {
      clearInterval(interval);
      console.log('Timer cleaned up');
    };
  }, []);

  return <div>Seconds: {seconds}</div>;
}

// Parent component for toggling
function TimerApp() {
  const [show, setShow] = useState(true);

  return (
    <div>
      <button onClick={() => setShow(!show)}>
        {show ? 'Hide Timer' : 'Show Timer'}
      </button>
      {show && <AutoTimer />}
    </div>
  );
}
```

**Real-World Application:**  
Clearing intervals or subscriptions is crucial in single-page apps to avoid memory leaks or duplicated effects.

**Extension Challenge:**  
Add a "Reset" button to set `seconds` back to 0 without affecting the interval.

---

### Exercise 3: Data Fetch with Cleanup (AbortController)  
**Difficulty:** Intermediate  
**Estimated Time:** 25 minutes  
**Objective:** Clean up network requests when dependencies change or the component unmounts.

**Description:**  
Build a component to fetch user data by user ID. If the user ID changes before the fetch completes, abort the previous request to avoid setting state on an unmounted component.

**Instructions:**
1. Create a component called `UserFetcher`.
2. Accept a `userId` prop.
3. When `userId` changes, fetch user data from `https://jsonplaceholder.typicode.com/users/{userId}`.
4. Use an `AbortController` to cancel the previous request if a new one begins or the component unmounts.
5. Display the user’s name and email, or "Loading..." as appropriate.

**Expected Outcome:**  
When rapidly changing the `userId` prop, the component should not throw errors or display outdated data.

**Hints:**
- Use `AbortController` and pass the signal to `fetch`.
- Abort the controller in the cleanup function.

**Sample Solution/Approach:**
```jsx
import React, { useState, useEffect } from 'react';

function UserFetcher({ userId }) {
  const [user, setUser] = useState(null);

  useEffect(() => {
    const controller = new AbortController();

    fetch(`https://jsonplaceholder.typicode.com/users/${userId}`, {
      signal: controller.signal,
    })
      .then(res => res.json())
      .then(data => setUser(data))
      .catch(err => {
        if (err.name !== 'AbortError') {
          console.error(err);
        }
      });

    return () => {
      controller.abort();
    };
  }, [userId]);

  if (!user) return <div>Loading...</div>;

  return (
    <div>
      <h3>{user.name}</h3>
      <p>{user.email}</p>
    </div>
  );
}

// Usage example (with a parent component to change userId):
function UserApp() {
  const [userId, setUserId] = useState(1);

  return (
    <div>
      <button onClick={() => setUserId(id => id + 1)}>Next User</button>
      <UserFetcher userId={userId} />
    </div>
  );
}
```

**Real-World Application:**  
This pattern is essential for building responsive UIs that fetch data based on user actions, such as search or navigation.

**Extension Challenge:**  
Add error handling to display a message if the fetch fails (excluding abort errors).

---

### Exercise 4: Multiple Dependencies and Stale Closures  
**Difficulty:** Challenge  
**Estimated Time:** 30 minutes  
**Objective:** Understand the importance of listing all dependencies in the dependency array.

**Description:**  
You will create a component that tracks both a `name` and a `counter`. The effect should greet the user every time **either** value changes. Leaving out dependencies can cause stale data to be used.

**Instructions:**
1. Create a component called `MultiDependencyGreeting`.
2. Add two state variables: `name` (string) and `counter` (number).
3. Render an input for `name` and a button to increment `counter`.
4. Use `useEffect` to log `Hello, [name]! Counter: [counter]` whenever `name` or `counter` changes.
5. Experiment by removing one dependency from the array and observe what happens.

**Expected Outcome:**  
The effect should always use the latest values. Omitting a dependency causes the effect to use outdated data.

**Hints:**
- Use `[name, counter]` as the dependency array.
- Pay attention to what is logged when you omit a dependency.

**Sample Solution/Approach:**
```jsx
import React, { useState, useEffect } from 'react';

function MultiDependencyGreeting() {
  const [name, setName] = useState('Alice');
  const [counter, setCounter] = useState(0);

  useEffect(() => {
    console.log(`Hello, ${name}! Counter: ${counter}`);
  }, [name, counter]);

  return (
    <div>
      <input value={name} onChange={e => setName(e.target.value)} />
      <button onClick={() => setCounter(c => c + 1)}>Increment</button>
      <p>{name}: {counter}</p>
    </div>
  );
}
```

**Real-World Application:**  
Accurately listing dependencies prevents subtle bugs in dashboards, forms, and dynamic UIs.

**Extension Challenge:**  
Refactor the effect to update the document title with the greeting.

---

## 4. Additional Resources for Further Learning

- [React Docs: useEffect](https://react.dev/reference/react/useEffect)
- [Overreacted: A Complete Guide to useEffect](https://overreacted.io/a-complete-guide-to-useeffect/)
- [Kent C. Dodds: useEffect and friends](https://kentcdodds.com/blog/useeffect-and-friends)
- [React Patterns: useEffect](https://reactpatterns.com/hooks/useEffect/)
- [Visualizer: useEffect Visualizer Tool](https://alexsidorenko.com/blog/visualizer-useeffect/)

---

## 5. Key Takeaways and Summary

- The `useEffect` Hook manages side effects in React functional components.
- The dependency array allows you to control **when** the effect runs—after every render, only once, or when specific values change.
- Always list **all** dependencies used in the effect to avoid bugs and stale data.
- Cleanup logic (the return function in `useEffect`) is crucial for preventing memory leaks, especially with intervals, subscriptions, and async operations.
- Proper use of dependencies and cleanup leads to more robust, performant, and bug-free React applications.
- Practice is essential—experiment with effects, dependencies, and cleanup to build an intuition for when and how to use them effectively.

---

By mastering effect dependencies and cleanup, you’ll handle real-world side effects safely and efficiently in your React apps!

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Skill Level:** Beginner

---

### Exercise 2

📝 **Task:** How it works:**

---

### Exercise 3

📝 **Task:** How it works:**

---

### Exercise 4

📝 **Task:** How it works:**

---

### Exercise 5

📝 **Task:** How it works:**

---

### Exercise 6

📝 **Task:** 

---

### Exercise 7

📝 **Task:** Difficulty:** Beginner

---

### Exercise 8

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 9

📝 **Task:** Objective:** Use the dependency array to control when an effect runs.

---

### Exercise 10

📝 **Task:** Description:**

---

### Exercise 11

📝 **Task:** Instructions:**

---

### Exercise 12

📝 **Task:** Expected Outcome:**

---

### Exercise 13

📝 **Task:** Hints:**

---

### Exercise 14

📝 **Task:** Use `[count]` as the dependency array.

---

### Exercise 15

📝 **Task:** Remember to place the `console.log()` inside the effect.

---

### Exercise 16

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 17

📝 **Task:** Real-World Application:**

---

### Exercise 18

📝 **Task:** Extension Challenge:**

---

### Exercise 19

📝 **Task:** 

---

### Exercise 20

📝 **Task:** Difficulty:** Beginner/Intermediate

---

### Exercise 21

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 22

📝 **Task:** Objective:** Implement cleanup logic in `useEffect` to prevent memory leaks.

---

### Exercise 23

📝 **Task:** Description:**

---

### Exercise 24

📝 **Task:** Instructions:**

---

### Exercise 25

📝 **Task:** Expected Outcome:**

---

### Exercise 26

📝 **Task:** Hints:**

---

### Exercise 27

📝 **Task:** Use `setInterval` and `clearInterval`.

---

### Exercise 28

📝 **Task:** The cleanup function should clear the interval.

---

### Exercise 29

📝 **Task:** Use a parent component to control mounting.

---

### Exercise 30

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 31

📝 **Task:** Real-World Application:**

---

### Exercise 32

📝 **Task:** Extension Challenge:**

---

### Exercise 33

📝 **Task:** 

---

### Exercise 34

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 35

📝 **Task:** Estimated Time:** 25 minutes

---

### Exercise 36

📝 **Task:** Objective:** Clean up network requests when dependencies change or the component unmounts.

---

### Exercise 37

📝 **Task:** Description:**

---

### Exercise 38

📝 **Task:** Instructions:**

---

### Exercise 39

📝 **Task:** Expected Outcome:**

---

### Exercise 40

📝 **Task:** Hints:**

---

### Exercise 41

📝 **Task:** Use `AbortController` and pass the signal to `fetch`.

---

### Exercise 42

📝 **Task:** Abort the controller in the cleanup function.

---

### Exercise 43

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 44

📝 **Task:** Real-World Application:**

---

### Exercise 45

📝 **Task:** Extension Challenge:**

---

### Exercise 46

📝 **Task:** 

---

### Exercise 47

📝 **Task:** Difficulty:** Challenge

---

### Exercise 48

📝 **Task:** Estimated Time:** 30 minutes

---

### Exercise 49

📝 **Task:** Objective:** Understand the importance of listing all dependencies in the dependency array.

---

### Exercise 50

📝 **Task:** Description:**

---

### Exercise 51

📝 **Task:** Instructions:**

---

### Exercise 52

📝 **Task:** Expected Outcome:**

---

### Exercise 53

📝 **Task:** Hints:**

---

### Exercise 54

📝 **Task:** Use `[name, counter]` as the dependency array.

---

### Exercise 55

📝 **Task:** Pay attention to what is logged when you omit a dependency.

---

### Exercise 56

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 57

📝 **Task:** Real-World Application:**

---

### Exercise 58

📝 **Task:** Extension Challenge:**

---

### Exercise 59

📝 **Task:** 

---

### Exercise 60

📝 **Task:** Practice is essential—experiment with effects, dependencies, and cleanup to build an intuition for when and how to use them effectively.

---

### Exercise 61

📝 **Task:** 

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- Cleanup functions prevent resource leaks and keep state consistent.
- Always list all dependencies used in the effect.
- Use cleanup for any side effect that creates a lasting resource or subscription.
- 
- 
- 
- 
- 
- [React Docs: useEffect](https://react.dev/reference/react/useEffect)
- [Overreacted: A Complete Guide to useEffect](https://overreacted.io/a-complete-guide-to-useeffect/)
- [Kent C. Dodds: useEffect and friends](https://kentcdodds.com/blog/useeffect-and-friends)
- [React Patterns: useEffect](https://reactpatterns.com/hooks/useEffect/)
- [Visualizer: useEffect Visualizer Tool](https://alexsidorenko.com/blog/visualizer-useeffect/)
- 
- The `useEffect` Hook manages side effects in React functional components.
- The dependency array allows you to control **when** the effect runs—after every render, only once, or when specific values change.
- Always list **all** dependencies used in the effect to avoid bugs and stale data.
- Cleanup logic (the return function in `useEffect`) is crucial for preventing memory leaks, especially with intervals, subscriptions, and async operations.
- Proper use of dependencies and cleanup leads to more robust, performant, and bug-free React applications.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
