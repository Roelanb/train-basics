# Lesson 03: Data Fetching with useEffect

**Module:** Module 3: Side Effects and Data Fetching with useEffect  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Fetch data from APIs using useEffect
- Handle loading and error states

## 📚 Lesson Content

# Module 3: Side Effects and Data Fetching with useEffect  
## Lesson: Data Fetching with useEffect  
**Topic:** React Hooks  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of the Concepts

### What is `useEffect`?

React’s `useEffect` hook lets you perform **side effects** in your functional components. Side effects are operations that interact with the outside world or affect state outside the current function. Examples include:

- Fetching data from an API
- Setting up a subscription
- Changing the DOM manually
- Timers

This lesson focuses on using `useEffect` to fetch data from APIs—a common and essential task in React apps.

### Why Use `useEffect` for Data Fetching?

In React, components render based on state and props. If you fetch data directly in the body of your component, you might trigger infinite loops or fetch data at the wrong times. `useEffect` lets you control **when** a side effect runs (e.g., after the component mounts or when certain values change).

### The Basics of Data Fetching

Fetching data usually involves these steps:

1. **Making the Request**: Use functions like `fetch` or libraries like `axios` to request data from an API.
2. **Updating State**: Store the result (data, loading state, errors) using `useState`.
3. **Handling Loading and Errors**: Show messages or UI feedback while loading or if an error occurs.

### How `useEffect` Works for Data Fetching

The `useEffect` hook takes two arguments:
- A **function** (the effect) that runs after rendering.
- A **dependency array** (optional), which tells React when to run the effect.

For data fetching, you typically want the effect to run **once when the component mounts**. You do this by passing an empty array (`[]`) as the second argument.

#### Example:

```jsx
useEffect(() => {
  // Code to fetch data here
}, []);
```

### Handling Loading and Error States

Fetching data is asynchronous. The UI should reflect:

- **Loading:** While waiting for the data, show a loading indicator.
- **Error:** If the request fails, display an error message.
- **Success:** Once data is loaded, show it in the UI.

You can manage these states using `useState`:

```jsx
const [data, setData] = useState(null);
const [loading, setLoading] = useState(true);
const [error, setError] = useState(null);
```

### Putting It All Together

By combining `useEffect` for side effects and `useState` for managing component state, you can efficiently fetch data and update your UI based on the fetch status.

**Key Points:**
- Use `useEffect` for data fetching to avoid unnecessary or repeated requests.
- Manage loading and error states for a better user experience.
- Clean up or handle errors gracefully.

---

## 2. Step-by-Step Examples with Code

Let’s build a simple component that fetches a list of users from a public API (https://jsonplaceholder.typicode.com/users), manages loading and error states, and displays the data.

### Step 1: Import React Hooks

```jsx
import React, { useState, useEffect } from 'react';
```

### Step 2: Set Up State

```jsx
const [users, setUsers] = useState([]);
const [loading, setLoading] = useState(true);
const [error, setError] = useState(null);
```

### Step 3: Fetch Data with useEffect

```jsx
useEffect(() => {
  fetch('https://jsonplaceholder.typicode.com/users')
    .then((response) => {
      if (!response.ok) {
        throw new Error('Network response was not ok');
      }
      return response.json();
    })
    .then((data) => {
      setUsers(data);
      setLoading(false);
    })
    .catch((error) => {
      setError(error.message);
      setLoading(false);
    });
}, []);
```

### Step 4: Render the UI Based on State

```jsx
if (loading) {
  return <div>Loading...</div>;
}

if (error) {
  return <div>Error: {error}</div>;
}

return (
  <div>
    <h2>User List</h2>
    <ul>
      {users.map((user) => (
        <li key={user.id}>{user.name}</li>
      ))}
    </ul>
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
      .then((response) => {
        if (!response.ok) {
          throw new Error('Network response was not ok');
        }
        return response.json();
      })
      .then((data) => {
        setUsers(data);
        setLoading(false);
      })
      .catch((error) => {
        setError(error.message);
        setLoading(false);
      });
  }, []);

  if (loading) {
    return <div>Loading...</div>;
  }

  if (error) {
    return <div>Error: {error}</div>;
  }

  return (
    <div>
      <h2>User List</h2>
      <ul>
        {users.map((user) => (
          <li key={user.id}>{user.name}</li>
        ))}
      </ul>
    </div>
  );
}

export default UserList;
```

---

## 3. Hands-on Exercises

### Exercise 1: Basic Data Fetching *(Beginner)*

**Task:**  
Create a component that fetches a list of posts from `https://jsonplaceholder.typicode.com/posts` and displays the post titles.

**Hints:**  
- Use `useEffect` to fetch data on mount.
- Use `useState` to store the list of posts.

---

### Exercise 2: Handling Loading and Error States *(Beginner to Intermediate)*

**Task:**  
Expand the previous component:
- Show “Loading...” while fetching.
- If there is a fetch error (e.g., if you change the URL to an invalid one), display an error message.

---

### Exercise 3: Dynamic Fetching Based on User Input *(Intermediate)*

**Task:**  
Create a component with an input field for a user ID. When the user enters an ID and clicks a button, fetch and display details for that specific user from `https://jsonplaceholder.typicode.com/users/{id}`.

**Hints:**  
- Use an input field and a button.
- Fetch data when the button is clicked (not on every keystroke).
- Handle loading and error states.

---

### Exercise 4: Refactor with Async/Await *(Intermediate)*

**Task:**  
Rewrite the data-fetching logic using `async`/`await` inside the `useEffect` hook for better readability.

**Hints:**  
- You’ll need to define an async function inside `useEffect` and call it.

---

### Exercise 5: Bonus – Display More Information *(Intermediate)*

**Task:**  
Update your user list component to display not just the user’s name, but also their email and company name.

---

## 4. Additional Resources for Further Learning

- [React Docs: useEffect](https://react.dev/reference/react/useEffect)
- [React Docs: Data Fetching](https://react.dev/learn/synchronizing-with-effects#fetching-data)
- [MDN: Fetch API](https://developer.mozilla.org/en-US/docs/Web/API/Fetch_API/Using_Fetch)
- [FreeCodeCamp: How to Fetch Data in React with useEffect](https://www.freecodecamp.org/news/how-to-fetch-data-with-react-hooks/)
- [JavaScript Promises](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Using_promises)

---

## 5. Key Takeaways and Summary

- **`useEffect` is essential for performing side effects** like data fetching in React functional components.
- **Always use state variables** (with `useState`) to store fetched data, loading, and error states.
- **Use an empty dependency array** with `useEffect` to fetch data only once when the component mounts.
- **Handle loading and error states** to provide a smooth user experience.
- **Fetching data is asynchronous**; use Promises (with `.then`/`.catch`) or `async`/`await`.
- **React updates the UI automatically** when state changes, so your components stay in sync with fetched data.

By mastering data fetching with `useEffect`, you unlock the ability to connect your React apps with real-world data and APIs—an essential skill for any React developer.

---

**Keep practicing! Try different APIs, handle edge cases, and explore more about React hooks to build robust and interactive applications.**

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Topic:** React Hooks

### Exercise 2

Skill Level:** Beginner

### Exercise 3

Key Points:**

### Exercise 4

Task:**

### Exercise 5

Hints:**

### Exercise 6

Use `useEffect` to fetch data on mount.

### Exercise 7

Use `useState` to store the list of posts.

### Exercise 8



### Exercise 9

Task:**

### Exercise 10

Show “Loading...” while fetching.

### Exercise 11

If there is a fetch error (e.g., if you change the URL to an invalid one), display an error message.

### Exercise 12



### Exercise 13

Task:**

### Exercise 14

Hints:**

### Exercise 15

Use an input field and a button.

### Exercise 16

Fetch data when the button is clicked (not on every keystroke).

### Exercise 17

Handle loading and error states.

### Exercise 18



### Exercise 19

Task:**

### Exercise 20

Hints:**

### Exercise 21

You’ll need to define an async function inside `useEffect` and call it.

### Exercise 22



### Exercise 23

Task:**

### Exercise 24



### Exercise 25

Keep practicing! Try different APIs, handle edge cases, and explore more about React hooks to build robust and interactive applications.**

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React Docs: useEffect](https://react.dev/reference/react/useEffect)
- [React Docs: Data Fetching](https://react.dev/learn/synchronizing-with-effects#fetching-data)
- [MDN: Fetch API](https://developer.mozilla.org/en-US/docs/Web/API/Fetch_API/Using_Fetch)
- [FreeCodeCamp: How to Fetch Data in React with useEffect](https://www.freecodecamp.org/news/how-to-fetch-data-with-react-hooks/)
- [JavaScript Promises](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Using_promises)
- 
- **`useEffect` is essential for performing side effects** like data fetching in React functional components.
- **Always use state variables** (with `useState`) to store fetched data, loading, and error states.
- **Use an empty dependency array** with `useEffect` to fetch data only once when the component mounts.
- **Handle loading and error states** to provide a smooth user experience.
- **Fetching data is asynchronous**; use Promises (with `.then`/`.catch`) or `async`/`await`.
- **React updates the UI automatically** when state changes, so your components stay in sync with fetched data.
- 

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
