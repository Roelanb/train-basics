# Lesson 02: Implementing State and Effects

**Module:** Project: Building a Complete React App with Hooks  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Manage component state with useState and useReducer
- Fetch and display data with useEffect

## 📚 Lesson Content

# Lesson: Implementing State and Effects  
**Module:** Project: Building a Complete React App with Hooks  
**Topic:** React Hooks  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of the Concepts

### Introduction to React Hooks

React Hooks are functions that let you “hook into” React state and lifecycle features from function components. Before Hooks, managing state and side effects was only possible in class components. Hooks were introduced to allow developers to use state and other React features without writing classes, making code simpler, easier to read, and more reusable.

Two of the most common and essential hooks are `useState` and `useEffect`. These hooks are crucial for building interactive, data-driven React applications.

---

### Managing State with `useState`

In React, **state** represents dynamic data that can change over time — for example, the current value of a form input, whether a modal is open, or the list of items in a shopping cart. State allows your components to respond to user input, server responses, and other events.

The `useState` hook is the most basic way to add state to a function component:

```js
import React, { useState } from 'react';

function Counter() {
  const [count, setCount] = useState(0);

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

- `useState(0)` initializes the `count` state to `0`.
- `setCount` is a function to update the `count` state.
- When `setCount` is called, React re-renders the component with the new state value.

You can call `useState` multiple times to manage several pieces of state in one component.

---

### Managing Complex State with `useReducer`

For more complex state logic — such as managing objects or arrays, or when the next state depends on the previous one — `useReducer` is often preferable. `useReducer` is similar to Redux’s reducer pattern.

```js
import React, { useReducer } from 'react';

function reducer(state, action) {
  switch (action.type) {
    case 'increment':
      return { count: state.count + 1 };
    case 'decrement':
      return { count: state.count - 1 };
    default:
      throw new Error();
  }
}

function Counter() {
  const [state, dispatch] = useReducer(reducer, { count: 0 });

  return (
    <>
      Count: {state.count}
      <button onClick={() => dispatch({ type: 'decrement' })}>-</button>
      <button onClick={() => dispatch({ type: 'increment' })}>+</button>
    </>
  );
}
```

- The reducer function determines how the state changes in response to actions.
- `useReducer` returns the current state and a dispatch function for triggering state updates.

---

### Fetching and Displaying Data with `useEffect`

React components can perform **side effects**, such as fetching data from an API, directly manipulating the DOM, or setting up timers. The `useEffect` hook allows you to run code after the component renders.

A common use case is fetching data:

```js
import React, { useState, useEffect } from 'react';

function UserList() {
  const [users, setUsers] = useState([]);

  useEffect(() => {
    fetch('https://jsonplaceholder.typicode.com/users')
      .then((response) => response.json())
      .then((data) => setUsers(data));
  }, []); // The empty array means this runs only once after the initial render

  return (
    <ul>
      {users.map(user => (
        <li key={user.id}>{user.name}</li>
      ))}
    </ul>
  );
}
```

- The function inside `useEffect` runs after the component mounts.
- The second argument (`[]`) is a **dependency array**. An empty array means the effect only runs once (like `componentDidMount`).
- If you include state variables in the array, the effect runs whenever those change.

---

### Summary

- **`useState`** is for managing local state in function components.
- **`useReducer`** is for more complex state logic.
- **`useEffect`** lets you perform side effects like data fetching after rendering.

These hooks are foundational for building interactive, data-driven React applications. Mastering them enables you to manage user input, fetch and display remote data, and respond to changes in your app’s state.

---

## 2. Step-by-Step Examples with Code

### Example 1: Using `useState` for a Controlled Input

```js
import React, { useState } from "react";

function NameForm() {
  const [name, setName] = useState("");

  return (
    <div>
      <label>
        Name:
        <input 
          value={name}
          onChange={e => setName(e.target.value)}
        />
      </label>
      <p>Hello, {name ? name : "stranger"}!</p>
    </div>
  );
}
```
**Explanation:**
- `name` holds the current value of the input.
- `onChange` updates `name` as the user types.

---

### Example 2: Using `useReducer` for a Simple Todo List

```js
import React, { useReducer, useState } from "react";

function reducer(todos, action) {
  switch (action.type) {
    case "add":
      return [...todos, { text: action.text, done: false }];
    case "toggle":
      return todos.map((todo, i) =>
        i === action.index ? { ...todo, done: !todo.done } : todo
      );
    default:
      return todos;
  }
}

function TodoList() {
  const [todos, dispatch] = useReducer(reducer, []);
  const [input, setInput] = useState("");

  return (
    <div>
      <input
        value={input}
        onChange={e => setInput(e.target.value)}
        placeholder="New todo"
      />
      <button
        onClick={() => {
          dispatch({ type: "add", text: input });
          setInput("");
        }}
      >
        Add
      </button>
      <ul>
        {todos.map((todo, i) => (
          <li
            key={i}
            onClick={() => dispatch({ type: "toggle", index: i })}
            style={{ textDecoration: todo.done ? "line-through" : "none" }}
          >
            {todo.text}
          </li>
        ))}
      </ul>
    </div>
  );
}
```
**Explanation:**
- The reducer manages an array of todos.
- `add` adds a new todo, `toggle` marks a todo as done or not.

---

### Example 3: Fetching Data with `useEffect`

```js
import React, { useState, useEffect } from "react";

function Posts() {
  const [posts, setPosts] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    fetch("https://jsonplaceholder.typicode.com/posts?_limit=5")
      .then(res => res.json())
      .then(data => {
        setPosts(data);
        setLoading(false);
      });
  }, []);

  if (loading) return <p>Loading...</p>;

  return (
    <ul>
      {posts.map(post => (
        <li key={post.id}>{post.title}</li>
      ))}
    </ul>
  );
}
```
**Explanation:**
- Fetches 5 posts after the component mounts.
- Displays a loading message until the fetch completes.

---

## 3. DETAILED EXERCISES SECTION

---

### Exercise 1: Creating a Counter with `useState`
**Difficulty:** Beginner  
**Estimated Time:** 10-15 minutes  
**Objective:** Understand and implement state management using `useState`.

**Description:**  
You’ll create a simple counter app that increases or decreases a number whenever a button is clicked. This exercise will help you practice reading and updating state, which is a fundamental skill in React.

**Instructions:**
1. Create a new functional component called `Counter`.
2. Inside the component, use the `useState` hook to initialize a state variable `count` with a value of 0.
3. Render the current value of `count` in the UI.
4. Add two buttons: one to increase `count` by 1, and one to decrease it by 1.
5. Ensure that clicking the buttons updates the displayed count.

**Expected Outcome:**  
The component should display the current count and have two buttons ("Increase" and "Decrease") that update the number when clicked.

**Hints:**
- Remember to import `useState` from React.
- The function returned by `useState` (like `setCount`) is used to update the state.

**Sample Solution/Approach:**
```js
import React, { useState } from "react";

function Counter() {
  const [count, setCount] = useState(0);
  return (
    <div>
      <h2>Count: {count}</h2>
      <button onClick={() => setCount(count + 1)}>Increase</button>
      <button onClick={() => setCount(count - 1)}>Decrease</button>
    </div>
  );
}
```

**Real-World Application:**  
Counters are common in UI elements like shopping carts, rating systems, or pagination controls.

**Extension Challenge:**  
Add a "Reset" button that sets the count back to 0.

---

### Exercise 2: Fetching and Displaying Data with `useEffect`
**Difficulty:** Beginner  
**Estimated Time:** 15-20 minutes  
**Objective:** Use `useEffect` to fetch data from an API and display it.

**Description:**  
In this exercise, you will build a component that fetches a list of users from a public API and displays their names in a list. This is a common pattern for populating UIs with dynamic data from a server.

**Instructions:**
1. Create a new functional component called `UserList`.
2. Use `useState` to hold an array of users (initially empty).
3. Use `useEffect` to fetch data from `https://jsonplaceholder.typicode.com/users` when the component mounts.
4. Parse the response as JSON and store the result in your users state.
5. Render a list displaying each user’s `name`.

**Expected Outcome:**  
When the component renders, it should display a list of user names fetched from the API.

**Hints:**
- Use the `.then` method to handle the fetch response.
- Remember to provide an empty dependency array (`[]`) to `useEffect` so it only runs once.

**Sample Solution/Approach:**
```js
import React, { useState, useEffect } from "react";

function UserList() {
  const [users, setUsers] = useState([]);

  useEffect(() => {
    fetch("https://jsonplaceholder.typicode.com/users")
      .then(res => res.json())
      .then(data => setUsers(data));
  }, []);

  return (
    <ul>
      {users.map(user => (
        <li key={user.id}>{user.name}</li>
      ))}
    </ul>
  );
}
```

**Real-World Application:**  
Fetching and displaying data is fundamental for dashboards, product catalogs, and user directories.

**Extension Challenge:**  
Display each user’s email alongside their name.

---

### Exercise 3: Building a Simple Todo List with `useReducer`
**Difficulty:** Intermediate  
**Estimated Time:** 20-30 minutes  
**Objective:** Manage a list of todos using `useReducer` for complex state management.

**Description:**  
Create a basic todo list app where the user can add new tasks and mark them as completed. This will give you practice structuring state and actions more robustly.

**Instructions:**
1. Define a reducer function to handle actions for adding and toggling todos.
2. In your `TodoApp` component, use `useReducer` to manage the list of todos (array of objects `{ text, completed }`).
3. Provide an input field for adding new todos.
4. Display all todos in a list. Clicking a todo should toggle its completed state (e.g., strike through completed items).

**Expected Outcome:**  
Users can add tasks, and clicking a task toggles its completion status with a visual change.

**Hints:**
- Each todo can be represented as `{ text: "...", completed: false }`.
- Use the index or a unique ID for the key when mapping todos.

**Sample Solution/Approach:**
```js
import React, { useReducer, useState } from "react";

function reducer(todos, action) {
  switch (action.type) {
    case "add":
      return [...todos, { text: action.text, completed: false }];
    case "toggle":
      return todos.map((todo, i) =>
        i === action.index ? { ...todo, completed: !todo.completed } : todo
      );
    default:
      return todos;
  }
}

function TodoApp() {
  const [todos, dispatch] = useReducer(reducer, []);
  const [input, setInput] = useState("");

  return (
    <div>
      <input
        value={input}
        onChange={e => setInput(e.target.value)}
        placeholder="Add todo"
      />
      <button
        onClick={() => {
          if (input.trim()) {
            dispatch({ type: "add", text: input });
            setInput("");
          }
        }}
      >
        Add
      </button>
      <ul>
        {todos.map((todo, i) => (
          <li
            key={i}
            onClick={() => dispatch({ type: "toggle", index: i })}
            style={{ textDecoration: todo.completed ? "line-through" : "none" }}
          >
            {todo.text}
          </li>
        ))}
      </ul>
    </div>
  );
}
```

**Real-World Application:**  
Todo lists represent core functionality for productivity apps, project management, and tracking systems.

**Extension Challenge:**  
Allow users to remove a todo from the list by adding a "Delete" button next to each item.

---

### Exercise 4: Displaying Fetched Data with Loading and Error States
**Difficulty:** Intermediate  
**Estimated Time:** 20 minutes  
**Objective:** Handle asynchronous data fetching with user feedback using `useEffect` and `useState`.

**Description:**  
Enhance your data fetching component to display a loading message while data is being fetched and show an error message if the fetch fails. This is a key UX consideration for real-world apps.

**Instructions:**
1. Create a component called `PostList`.
2. Use `useState` to store `posts`, `loading`, and `error` states.
3. In `useEffect`, fetch posts from `https://jsonplaceholder.typicode.com/posts?_limit=10`.
4. Set `loading` to `true` before the fetch, and to `false` after the data is loaded or the fetch fails.
5. If the fetch succeeds, display the posts. If it fails, display an error message.

**Expected Outcome:**  
The UI should show "Loading..." while fetching, display posts when done, and display an error message if the fetch fails.

**Hints:**
- Use `.catch()` on your fetch promise to handle errors.
- Remember to set `loading` back to `false` in both success and error cases.

**Sample Solution/Approach:**
```js
import React, { useState, useEffect } from "react";

function PostList() {
  const [posts, setPosts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    setLoading(true);
    fetch("https://jsonplaceholder.typicode.com/posts?_limit=10")
      .then(res => {
        if (!res.ok) throw new Error("Network error");
        return res.json();
      })
      .then(data => {
        setPosts(data);
        setLoading(false);
      })
      .catch(err => {
        setError(err.message);
        setLoading(false);
      });
  }, []);

  if (loading) return <p>Loading...</p>;
  if (error) return <p>Error: {error}</p>;

  return (
    <ul>
      {posts.map(post => (
        <li key={post.id}>{post.title}</li>
      ))}
    </ul>
  );
}
```

**Real-World Application:**  
Handling loading and error states is essential for reliability and user trust in any data-driven application.

**Extension Challenge:**  
Add a "Reload" button to refetch the data in case of an error.

---

## 4. Additional Resources for Further Learning

- **React Official Documentation:**
  - [Introducing Hooks](https://react.dev/learn/using-the-state-hook)
  - [Hooks API Reference](https://react.dev/reference/react)
- **Tutorials:**
  - [React Hooks at a Glance (freeCodeCamp)](https://www.freecodecamp.org/news/an-introduction-to-react-hooks/)
  - [useState and useEffect by Example (LogRocket)](https://blog.logrocket.com/a-guide-to-react-useeffect-hook/)
- **Videos:**
  - [React Hooks Crash Course – Traversy Media (YouTube)](https://www.youtube.com/watch?v=f687hBjwFcM)
- **Practice:**
  - [exercism.io React Track](https://exercism.io/tracks/react)
  - [Frontend Mentor React Challenges](https://www.frontendmentor.io/challenges?tags=react)

---

## 5. Key Takeaways and Summary

- **React Hooks** let you use state and side effects in function components, making code simpler and more reusable.
- **`useState`** is for managing local, simple state — like form inputs, counters, and toggles.
- **`useReducer`** is for handling more complex state logic, such as lists or states that depend on previous values.
- **`useEffect`** lets you run code after render, typically used for data fetching, timers, or subscriptions.
- Handling **loading and error states** is critical for user experience in real-world React apps.
- Mastering these hooks is foundational for building interactive, data-driven applications in React.

By practicing these exercises and exploring the resources, you'll gain the confidence to manage state and side effects, which are essential skills for any React developer.

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Module:** Project: Building a Complete React App with Hooks

---

### Exercise 2

📝 **Task:** Topic:** React Hooks

---

### Exercise 3

📝 **Task:** Skill Level:** Beginner

---

### Exercise 4

📝 **Task:** Explanation:**

---

### Exercise 5

📝 **Task:** Explanation:**

---

### Exercise 6

📝 **Task:** Explanation:**

---

### Exercise 7

📝 **Task:** 

---

### Exercise 8

📝 **Task:** Difficulty:** Beginner

---

### Exercise 9

📝 **Task:** Estimated Time:** 10-15 minutes

---

### Exercise 10

📝 **Task:** Objective:** Understand and implement state management using `useState`.

---

### Exercise 11

📝 **Task:** Description:**

---

### Exercise 12

📝 **Task:** Instructions:**

---

### Exercise 13

📝 **Task:** Expected Outcome:**

---

### Exercise 14

📝 **Task:** Hints:**

---

### Exercise 15

📝 **Task:** Remember to import `useState` from React.

---

### Exercise 16

📝 **Task:** The function returned by `useState` (like `setCount`) is used to update the state.

---

### Exercise 17

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 18

📝 **Task:** Real-World Application:**

---

### Exercise 19

📝 **Task:** Extension Challenge:**

---

### Exercise 20

📝 **Task:** 

---

### Exercise 21

📝 **Task:** Difficulty:** Beginner

---

### Exercise 22

📝 **Task:** Estimated Time:** 15-20 minutes

---

### Exercise 23

📝 **Task:** Objective:** Use `useEffect` to fetch data from an API and display it.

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

📝 **Task:** Hints:**

---

### Exercise 28

📝 **Task:** Use the `.then` method to handle the fetch response.

---

### Exercise 29

📝 **Task:** Remember to provide an empty dependency array (`[]`) to `useEffect` so it only runs once.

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

📝 **Task:** Estimated Time:** 20-30 minutes

---

### Exercise 36

📝 **Task:** Objective:** Manage a list of todos using `useReducer` for complex state management.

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

📝 **Task:** Each todo can be represented as `{ text: "...", completed: false }`.

---

### Exercise 42

📝 **Task:** Use the index or a unique ID for the key when mapping todos.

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

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 48

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 49

📝 **Task:** Objective:** Handle asynchronous data fetching with user feedback using `useEffect` and `useState`.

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

📝 **Task:** Use `.catch()` on your fetch promise to handle errors.

---

### Exercise 55

📝 **Task:** Remember to set `loading` back to `false` in both success and error cases.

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

📝 **Task:** **Practice:**

---

### Exercise 61

📝 **Task:** [exercism.io React Track](https://exercism.io/tracks/react)

---

### Exercise 62

📝 **Task:** [Frontend Mentor React Challenges](https://www.frontendmentor.io/challenges?tags=react)

---

### Exercise 63

📝 **Task:** 

---

### Exercise 64

📝 **Task:** **React Hooks** let you use state and side effects in function components, making code simpler and more reusable.

---

### Exercise 65

📝 **Task:** **`useState`** is for managing local, simple state — like form inputs, counters, and toggles.

---

### Exercise 66

📝 **Task:** **`useReducer`** is for handling more complex state logic, such as lists or states that depend on previous values.

---

### Exercise 67

📝 **Task:** **`useEffect`** lets you run code after render, typically used for data fetching, timers, or subscriptions.

---

### Exercise 68

📝 **Task:** Handling **loading and error states** is critical for user experience in real-world React apps.

---

### Exercise 69

📝 **Task:** Mastering these hooks is foundational for building interactive, data-driven applications in React.

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- **React Official Documentation:**
- [Introducing Hooks](https://react.dev/learn/using-the-state-hook)
- [Hooks API Reference](https://react.dev/reference/react)
- **Tutorials:**
- [React Hooks at a Glance (freeCodeCamp)](https://www.freecodecamp.org/news/an-introduction-to-react-hooks/)
- [useState and useEffect by Example (LogRocket)](https://blog.logrocket.com/a-guide-to-react-useeffect-hook/)
- **Videos:**
- [React Hooks Crash Course – Traversy Media (YouTube)](https://www.youtube.com/watch?v=f687hBjwFcM)

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
