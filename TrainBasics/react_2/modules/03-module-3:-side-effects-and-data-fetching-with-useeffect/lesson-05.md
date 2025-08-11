# Lesson 05: Practical Exercise: Build a User List with API Data

**Module:** Module 3: Side Effects and Data Fetching with useEffect  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Fetch and display data from a public API
- Show loading and error messages

## 📚 Lesson Content

---
# Module 3: Side Effects and Data Fetching with useEffect

## Lesson: Practical Exercise — Build a User List with API Data

### Topic: React Hooks

---

## 1. Comprehensive Explanation of the Concepts

### Introduction

React is a powerful JavaScript library for building user interfaces. One of its core features is the ability to manage dynamic data and side effects using React hooks. In this lesson, we’ll focus on the `useEffect` hook—a fundamental tool for handling side effects, such as fetching data from APIs, in React function components.

### What is a Side Effect?

A *side effect* in programming refers to any operation that interacts with the outside world or affects something outside the scope of the function, such as:

- Fetching data from an API
- Setting up subscriptions or timers
- Modifying the DOM directly

In React, side effects are separated from rendering logic to keep components predictable and easy to understand.

### Introducing `useEffect`

The `useEffect` hook lets you perform side effects in function components. Its syntax looks like this:

```jsx
useEffect(() => {
  // Side effect logic here
}, [dependencies]);
```

- The first argument is a function containing your side effect code.
- The second argument is an array of dependencies. The effect runs after every render by default, but if you provide dependencies, it runs only when those values change.

### Why Use `useEffect` for Data Fetching?

Fetching data from an external API is a classic side effect. When a component mounts (appears on the screen), you often want to load data—from a public API, for example—and display it. With `useEffect`, you can do this efficiently and safely.

### Fetching Data with `useEffect` and `fetch`

Here’s a typical flow for fetching data in a React component:

1. **Initialize State**: Use `useState` to hold your data, loading state, and any errors.
2. **Start Fetching**: Trigger the fetch operation inside `useEffect`, ideally when the component mounts.
3. **Handle Responses**: Update your state with the fetched data, set loading to false, and handle errors appropriately.

### Showing Loading and Error Messages

User experience matters! While data is being fetched, it’s important to show a loading indicator, so users know something’s happening. If something goes wrong (e.g., no internet connection or server error), display an error message rather than a blank screen.

### Example: Building a User List

Let’s say you want to display a list of users fetched from a public API (e.g., https://jsonplaceholder.typicode.com/users). You’ll:

- Use `useEffect` to fetch user data when the component mounts.
- Show “Loading…” while data is being fetched.
- Show an error message if the fetch fails.
- Display the list of users when data is ready.

This pattern is central to many real-world React applications!

---

## 2. Step-by-Step Examples with Code

### Step 1: Set Up State

We need three pieces of state:

- `users`: Holds the fetched user data
- `loading`: Boolean indicating if data is loading
- `error`: Stores any error message

```jsx
import React, { useState, useEffect } from 'react';

function UserList() {
  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true); // Loading starts as true
  const [error, setError] = useState(null);
  // ...
}
```

### Step 2: Fetch Data with useEffect

Inside the component, use `useEffect` to fetch data when the component mounts:

```jsx
useEffect(() => {
  // Start fetching
  fetch('https://jsonplaceholder.typicode.com/users')
    .then(response => {
      if (!response.ok) {
        throw new Error('Network response was not ok');
      }
      return response.json();
    })
    .then(data => {
      setUsers(data);
      setLoading(false);
    })
    .catch(error => {
      setError(error.message);
      setLoading(false);
    });
}, []); // Empty array means this runs once when the component mounts
```

### Step 3: Render UI Based on State

- If `loading` is true, show "Loading..."
- If `error` has a value, show the error message
- Otherwise, display the users

```jsx
return (
  <div>
    <h1>User List</h1>
    {loading && <p>Loading...</p>}
    {error && <p style={{ color: 'red' }}>Error: {error}</p>}
    {!loading && !error && (
      <ul>
        {users.map(user => (
          <li key={user.id}>{user.name} ({user.email})</li>
        ))}
      </ul>
    )}
  </div>
);
```

### Complete Example

```jsx
import React, { useState, useEffect } from 'react';

function UserList() {
  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    fetch('https://jsonplaceholder.typicode.com/users')
      .then(response => {
        if (!response.ok) {
          throw new Error('Network response was not ok');
        }
        return response.json();
      })
      .then(data => {
        setUsers(data);
        setLoading(false);
      })
      .catch(error => {
        setError(error.message);
        setLoading(false);
      });
  }, []);

  return (
    <div>
      <h1>User List</h1>
      {loading && <p>Loading...</p>}
      {error && <p style={{ color: 'red' }}>Error: {error}</p>}
      {!loading && !error && (
        <ul>
          {users.map(user => (
            <li key={user.id}>{user.name} ({user.email})</li>
          ))}
        </ul>
      )}
    </div>
  );
}

export default UserList;
```

---

## 3. Hands-On Exercises

### Exercise 1: Display Usernames Only

**Level: Easy**

- Modify the example above to display only the usernames (not full names or emails) in the user list.

---

### Exercise 2: Add a Refresh Button

**Level: Medium**

- Add a "Refresh" button that, when clicked, refetches the user data from the API.  
- Hint: Create a function that triggers the fetch logic, and call it from both `useEffect` and the button’s `onClick`.

---

### Exercise 3: Show User Details

**Level: Medium**

- When a user in the list is clicked, display additional details (e.g., phone and website) below the list.
- Tip: Use `useState` to store the selected user, and conditionally render the details.

---

### Exercise 4: Simulate an Error

**Level: Challenge**

- Change the fetch URL to an invalid address (e.g., add a typo to the URL) and observe how your app handles errors.
- Try to improve the error message for a better user experience.

---

## 4. Additional Resources for Further Learning

- [React Official Documentation: useEffect](https://react.dev/reference/react/useEffect)
- [MDN Web Docs: Fetch API](https://developer.mozilla.org/en-US/docs/Web/API/Fetch_API/Using_Fetch)
- [React: Conditional Rendering](https://react.dev/learn/conditional-rendering)
- [React: Managing State](https://react.dev/learn/state-a-components-memory)
- [JavaScript Promises](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Using_promises)

---

## 5. Key Takeaways and Summary

- **`useEffect`** is essential for handling side effects like data fetching in React function components.
- Always use **state** (with `useState`) to manage fetched data, loading status, and errors.
- Show **loading indicators** and **error messages** to improve user experience.
- The pattern of fetching data with `useEffect` is common and foundational for building interactive React apps.
- Practice by modifying and expanding on the basic example to deepen your understanding.

---

**Congratulations!** You’ve learned how to use `useEffect` to fetch data, manage loading and error states, and build a responsive user list. Mastering these basics will empower you to build richer, more dynamic applications with React. Keep exploring and coding!

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1



### Exercise 2

Fetching data from an API

### Exercise 3

Setting up subscriptions or timers

### Exercise 4

Modifying the DOM directly

### Exercise 5

The first argument is a function containing your side effect code.

### Exercise 6

The second argument is an array of dependencies. The effect runs after every render by default, but if you provide dependencies, it runs only when those values change.

### Exercise 7

Use `useEffect` to fetch user data when the component mounts.

### Exercise 8

Show “Loading…” while data is being fetched.

### Exercise 9

Show an error message if the fetch fails.

### Exercise 10

Display the list of users when data is ready.

### Exercise 11



### Exercise 12

`users`: Holds the fetched user data

### Exercise 13

`loading`: Boolean indicating if data is loading

### Exercise 14

`error`: Stores any error message

### Exercise 15

If `loading` is true, show "Loading..."

### Exercise 16

If `error` has a value, show the error message

### Exercise 17

Otherwise, display the users

### Exercise 18



### Exercise 19

Level: Easy**

### Exercise 20

Modify the example above to display only the usernames (not full names or emails) in the user list.

### Exercise 21



### Exercise 22

Level: Medium**

### Exercise 23

Add a "Refresh" button that, when clicked, refetches the user data from the API.

### Exercise 24

Hint: Create a function that triggers the fetch logic, and call it from both `useEffect` and the button’s `onClick`.

### Exercise 25



### Exercise 26

Level: Medium**

### Exercise 27

When a user in the list is clicked, display additional details (e.g., phone and website) below the list.

### Exercise 28

Tip: Use `useState` to store the selected user, and conditionally render the details.

### Exercise 29



### Exercise 30

Level: Challenge**

### Exercise 31

Change the fetch URL to an invalid address (e.g., add a typo to the URL) and observe how your app handles errors.

### Exercise 32

Try to improve the error message for a better user experience.

### Exercise 33



### Exercise 34

Practice by modifying and expanding on the basic example to deepen your understanding.

### Exercise 35



### Exercise 36

Congratulations!** You’ve learned how to use `useEffect` to fetch data, manage loading and error states, and build a responsive user list. Mastering these basics will empower you to build richer, more dynamic applications with React. Keep exploring and coding!

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React Official Documentation: useEffect](https://react.dev/reference/react/useEffect)
- [MDN Web Docs: Fetch API](https://developer.mozilla.org/en-US/docs/Web/API/Fetch_API/Using_Fetch)
- [React: Conditional Rendering](https://react.dev/learn/conditional-rendering)
- [React: Managing State](https://react.dev/learn/state-a-components-memory)
- [JavaScript Promises](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Using_promises)
- 
- **`useEffect`** is essential for handling side effects like data fetching in React function components.
- Always use **state** (with `useState`) to manage fetched data, loading status, and errors.
- Show **loading indicators** and **error messages** to improve user experience.
- The pattern of fetching data with `useEffect` is common and foundational for building interactive React apps.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
