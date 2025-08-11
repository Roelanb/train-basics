# Lesson 03: Fetching Data with useEffect

**Module:** Side Effects with useEffect  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Use useEffect to fetch data from an API
- Handle loading and error states

## 📚 Lesson Content

# Module: Side Effects with useEffect  
## Lesson: Fetching Data with useEffect  
### Topic: React Hooks  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of the Concepts (500+ words)

### Introduction

React is a powerful library for building interactive user interfaces. One of its core features is the use of "hooks"—special functions that let you tap into React features in functional components. One essential hook is `useEffect`, which allows you to perform **side effects** in your components. A common use case for `useEffect` is **fetching data from APIs** when a component mounts.

### What is a Side Effect?

In React, a "side effect" is any action that affects something outside the scope of the function being executed. These can include data fetching, subscriptions, manually changing the DOM, or setting up timers. In traditional class components, side effects were handled in lifecycle methods like `componentDidMount`. With hooks, `useEffect` gives you a way to handle side effects in functional components.

### The useEffect Hook

`useEffect` takes two arguments:

```js
useEffect(() => {
  // Side effect logic here
}, [dependencies]);
```

- The first argument is a function where you place your side effect code.
- The second argument is an array of dependencies. If you pass an empty array (`[]`), the effect runs only once—after the first render.

### Fetching Data with useEffect

When you fetch data from an API, you need to perform this operation after the component renders. Otherwise, you can run into issues with server communication or unnecessary re-fetching. Here’s how you do it with `useEffect`:

1. **Initialize state** to store your data, loading status, and error messages.
2. **Use `useEffect`** to make the API call after the component mounts.
3. **Update the state** with the data, loading, or error as needed.

#### Example Breakdown

Suppose you want to display a list of users from an API. You need to:

- Set up state for the data (`users`), loading (`loading`), and error (`error`).
- When the component is first rendered, set loading to `true` and start fetching data.
- Once data is received, update the users state and set loading to `false`.
- If there is an error, update the error state and set loading to `false`.

### Managing Loading and Error States

Handling loading and error states is crucial for providing good user experience. Without clear feedback, users might wonder if the app is working. Here’s a typical pattern:

- **Before fetching:** Set `loading` to `true`, `error` to `null`.
- **On success:** Set `loading` to `false`, store the fetched data.
- **On failure:** Set `loading` to `false`, store the error message.

### Why Not Fetch Data Inside the Render Function?

Fetching data inside the render function (or directly in the component body) is a bad practice—it leads to infinite loops and performance problems. `useEffect` ensures that the fetch only happens at the right time.

### Cleaning Up Side Effects

Some side effects (like subscriptions or timers) require cleanup to prevent memory leaks. While data fetching usually doesn’t need cleanup, it’s good to know that you can return a cleanup function from your effect if needed.

### Summary

- Use `useEffect` for data fetching in functional components.
- Use state to track data, loading, and error.
- Only fetch data when needed (e.g., on component mount).
- Always provide user feedback for loading and error states.

---
## 2. Step-by-Step Examples with Code

### Example: Fetching Users from an API

Let's build a simple React component that fetches and displays user data from a public API.

#### Step 1: Create State for Users, Loading, and Error

```jsx
import React, { useState, useEffect } from "react";

function UserList() {
  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  // Effect will go here

  return (
    <div>
      {/* UI will go here */}
    </div>
  );
}
```

#### Step 2: Use `useEffect` to Fetch Data on Mount

```jsx
useEffect(() => {
  fetch("https://jsonplaceholder.typicode.com/users")
    .then((response) => {
      if (!response.ok) {
        throw new Error("Network response was not ok");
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

#### Step 3: Display Loading, Error, or User Data

```jsx
return (
  <div>
    <h1>User List</h1>
    {loading && <p>Loading users...</p>}
    {error && <p style={{ color: "red" }}>Error: {error}</p>}
    <ul>
      {users.map((user) => (
        <li key={user.id}>{user.name} ({user.email})</li>
      ))}
    </ul>
  </div>
);
```

#### Complete Example

```jsx
import React, { useState, useEffect } from "react";

function UserList() {
  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    fetch("https://jsonplaceholder.typicode.com/users")
      .then((response) => {
        if (!response.ok) {
          throw new Error("Network response was not ok");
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

  return (
    <div>
      <h1>User List</h1>
      {loading && <p>Loading users...</p>}
      {error && <p style={{ color: "red" }}>Error: {error}</p>}
      <ul>
        {users.map((user) => (
          <li key={user.id}>
            {user.name} ({user.email})
          </li>
        ))}
      </ul>
    </div>
  );
}

export default UserList;
```

---

## 3. DETAILED EXERCISES SECTION

---

### Exercise 1: Build a Simple Data Fetching Component
**Difficulty:** Beginner  
**Estimated Time:** 15 minutes  
**Objective:** Create a component that fetches and displays data using `useEffect`.

**Description:**
In this exercise, you'll create a React component that fetches a list of posts from a public API and displays them. This will help you practice setting up state, using `useEffect`, and rendering fetched data.

**Instructions:**
1. Create a new functional component called `PostList`.
2. Initialize three pieces of state using `useState`: an array for posts, a loading boolean, and an error string.
3. Use `useEffect` to fetch data from `https://jsonplaceholder.typicode.com/posts` when the component mounts.
4. While the data is loading, display "Loading posts...".
5. If an error occurs, display the error message.
6. If the data loads successfully, display a list of post titles.

**Expected Outcome:**
- When the component loads, it shows "Loading posts...".
- After fetching, it displays a list of post titles.
- If there's an error, it displays "Error: ..." with the error message.

**Hints:**
- Remember to set `loading` to `false` in both the `.then` and `.catch` blocks.
- Use `setPosts`, `setLoading`, and `setError` to update state.

**Sample Solution/Approach:**
```jsx
import React, { useState, useEffect } from "react";

function PostList() {
  const [posts, setPosts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    fetch("https://jsonplaceholder.typicode.com/posts")
      .then((res) => {
        if (!res.ok) throw new Error("Failed to fetch posts");
        return res.json();
      })
      .then((data) => {
        setPosts(data);
        setLoading(false);
      })
      .catch((err) => {
        setError(err.message);
        setLoading(false);
      });
  }, []);

  if (loading) return <p>Loading posts...</p>;
  if (error) return <p>Error: {error}</p>;

  return (
    <ul>
      {posts.map((post) => (
        <li key={post.id}>{post.title}</li>
      ))}
    </ul>
  );
}
```

**Real-World Application:**
Fetching and displaying lists (like posts, products, or users) is a common requirement in web apps such as blogs, e-commerce sites, or dashboards.

**Extension Challenge:**
- Display the first 10 posts only using `slice`.
---

### Exercise 2: Add Error Handling to Data Fetching
**Difficulty:** Beginner/Intermediate  
**Estimated Time:** 20 minutes  
**Objective:** Practice robust error handling in data fetching scenarios.

**Description:**
Sometimes, network requests fail due to various reasons. In this exercise, you'll modify a data-fetching component to gracefully handle errors and display helpful messages to users.

**Instructions:**
1. Use the `PostList` component you built previously.
2. Change the fetch URL to an invalid endpoint (e.g., `https://jsonplaceholder.typicode.com/invalidendpoint`) to simulate an error.
3. Ensure that when the fetch fails, the component displays a user-friendly error message and does not crash.
4. Optionally, style the error message in red.

**Expected Outcome:**
- When the fetch fails, the error message is displayed (e.g., "Error: Not Found"), and the component does not break.
- The error message is easy to notice (styled in red).

**Hints:**
- Check the response status using `if (!res.ok)`.
- Update the state variable for error and loading accordingly.

**Sample Solution/Approach:**
```jsx
useEffect(() => {
  fetch("https://jsonplaceholder.typicode.com/invalidendpoint")
    .then((res) => {
      if (!res.ok) {
        throw new Error("Failed to fetch posts: Not Found");
      }
      return res.json();
    })
    .then((data) => {
      setPosts(data);
      setLoading(false);
    })
    .catch((err) => {
      setError(err.message);
      setLoading(false);
    });
}, []);
```
And in the render:
```jsx
{error && <p style={{ color: "red" }}>Error: {error}</p>}
```

**Real-World Application:**
Error handling is crucial for user trust and usability. Apps like Twitter, Facebook, or Amazon always display clear messages when data can't be loaded.

**Extension Challenge:**
- Add a "Retry" button that attempts to fetch the data again when clicked.

---

### Exercise 3: Create a Loading Spinner Component
**Difficulty:** Intermediate  
**Estimated Time:** 20 minutes  
**Objective:** Improve user experience by providing a custom loading indicator.

**Description:**
Good user experience often means providing visual feedback. In this exercise, you'll build a simple loading spinner component and integrate it into your data-fetching component.

**Instructions:**
1. Create a new component called `LoadingSpinner` that returns a simple spinner (e.g., a spinning circle using CSS animation, or just a text "Loading...").
2. In your `PostList` component, import and use `LoadingSpinner` instead of plain text when `loading` is `true`.
3. Test the component by simulating a network delay (use `setTimeout` to delay setting posts).

**Expected Outcome:**
- A spinner or animated loading message appears while data is being fetched.

**Hints:**
- Use a timeout to simulate delay: `setTimeout(() => setPosts(data), 2000);`
- Use CSS or a simple emoji (🌀) for the spinner.

**Sample Solution/Approach:**
```jsx
function LoadingSpinner() {
  return <div className="spinner">🌀 Loading...</div>;
}

// In PostList
if (loading) return <LoadingSpinner />;
```
Simulate delay:
```jsx
useEffect(() => {
  fetch("https://jsonplaceholder.typicode.com/posts")
    .then((res) => res.json())
    .then((data) => {
      setTimeout(() => { // simulate network delay
        setPosts(data);
        setLoading(false);
      }, 2000);
    })
    .catch((err) => {
      setError(err.message);
      setLoading(false);
    });
}, []);
```
And add some CSS:
```css
.spinner {
  font-size: 1.5em;
  animation: spin 1s linear infinite;
}
@keyframes spin {
  100% { transform: rotate(360deg); }
}
```

**Real-World Application:**
Apps like Gmail, Facebook, and Instagram use spinners or skeleton screens to keep users informed while data loads.

**Extension Challenge:**
- Make the spinner component reusable by accepting a `message` prop.

---

### Exercise 4: Fetch Data Based on User Input
**Difficulty:** Challenge  
**Estimated Time:** 30 minutes  
**Objective:** Use `useEffect` with dependencies to fetch data when user input changes.

**Description:**
Dynamic data fetching is vital for search functionality. In this exercise, you'll create a component that fetches and displays a specific user's data based on an input field.

**Instructions:**
1. Create a component called `UserSearch`.
2. Add a controlled input for user ID (number).
3. When the user enters an ID (1–10), fetch the user details from `https://jsonplaceholder.typicode.com/users/[id]` using `useEffect`.
4. Display the user's name and email, or an error if the ID does not exist.

**Expected Outcome:**
- When a valid ID is entered, the user's details are displayed.
- For invalid IDs (e.g., 20), show an error message.

**Hints:**
- Use `useEffect` with the user ID as a dependency: `[userId]`.
- Handle cases when the input is empty or not a number.

**Sample Solution/Approach:**
```jsx
function UserSearch() {
  const [userId, setUserId] = useState("");
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  useEffect(() => {
    if (!userId) return;
    setLoading(true);
    setError(null);
    setUser(null);
    fetch(`https://jsonplaceholder.typicode.com/users/${userId}`)
      .then((res) => {
        if (!res.ok) throw new Error("User not found");
        return res.json();
      })
      .then((data) => {
        setUser(data);
        setLoading(false);
      })
      .catch((err) => {
        setError(err.message);
        setLoading(false);
      });
  }, [userId]);

  return (
    <div>
      <input
        value={userId}
        onChange={(e) => setUserId(e.target.value)}
        placeholder="Enter user ID (1-10)"
      />
      {loading && <p>Loading user...</p>}
      {error && <p style={{ color: "red" }}>{error}</p>}
      {user && (
        <div>
          <h2>{user.name}</h2>
          <p>{user.email}</p>
        </div>
      )}
    </div>
  );
}
```

**Real-World Application:**
Dynamic search and filtering are used everywhere—like searching for products, users, or tickets in real apps.

**Extension Challenge:**
- Add a debounce so the fetch only happens 500ms after the user stops typing.

---

### Exercise 5: Combine Multiple Data Fetches
**Difficulty:** Advanced  
**Estimated Time:** 30 minutes  
**Objective:** Fetch and display related data from two endpoints using `Promise.all`.

**Description:**
Many real-world apps need to fetch data from multiple sources simultaneously. In this exercise, you'll fetch a user's details and their posts, displaying both together.

**Instructions:**
1. Create a component called `UserWithPosts`.
2. Accept a user ID as a prop (or hardcode it to 1 for simplicity).
3. Use `useEffect` to fetch:
   - The user's details from `https://jsonplaceholder.typicode.com/users/1`
   - The user's posts from `https://jsonplaceholder.typicode.com/posts?userId=1`
4. Display the user's name and a list of their post titles.
5. Handle loading and error states as before.

**Expected Outcome:**
- User's name and their posts appear after loading.
- Displays an error if either request fails.

**Hints:**
- Use `Promise.all` to fetch both endpoints in parallel.
- Destructure the results: `[userData, postsData]`.

**Sample Solution/Approach:**
```jsx
function UserWithPosts() {
  const [user, setUser] = useState(null);
  const [posts, setPosts] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    Promise.all([
      fetch("https://jsonplaceholder.typicode.com/users/1").then(res => {
        if (!res.ok) throw new Error("Failed to fetch user");
        return res.json();
      }),
      fetch("https://jsonplaceholder.typicode.com/posts?userId=1").then(res => {
        if (!res.ok) throw new Error("Failed to fetch posts");
        return res.json();
      }),
    ])
      .then(([userData, postsData]) => {
        setUser(userData);
        setPosts(postsData);
        setLoading(false);
      })
      .catch(err => {
        setError(err.message);
        setLoading(false);
      });
  }, []);

  if (loading) return <p>Loading user and posts...</p>;
  if (error) return <p style={{ color: "red" }}>{error}</p>;

  return (
    <div>
      <h2>{user.name}</h2>
      <h3>Posts:</h3>
      <ul>
        {posts.map(post => <li key={post

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Skill Level:** Beginner

---

### Exercise 2

📝 **Task:** Use `useEffect` for data fetching in functional components.

---

### Exercise 3

📝 **Task:** Use state to track data, loading, and error.

---

### Exercise 4

📝 **Task:** Only fetch data when needed (e.g., on component mount).

---

### Exercise 5

📝 **Task:** Always provide user feedback for loading and error states.

---

### Exercise 6

📝 **Task:** 

---

### Exercise 7

📝 **Task:** 

---

### Exercise 8

📝 **Task:** 

---

### Exercise 9

📝 **Task:** Difficulty:** Beginner

---

### Exercise 10

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 11

📝 **Task:** Objective:** Create a component that fetches and displays data using `useEffect`.

---

### Exercise 12

📝 **Task:** Description:**

---

### Exercise 13

📝 **Task:** Instructions:**

---

### Exercise 14

📝 **Task:** Expected Outcome:**

---

### Exercise 15

📝 **Task:** When the component loads, it shows "Loading posts...".

---

### Exercise 16

📝 **Task:** After fetching, it displays a list of post titles.

---

### Exercise 17

📝 **Task:** If there's an error, it displays "Error: ..." with the error message.

---

### Exercise 18

📝 **Task:** Hints:**

---

### Exercise 19

📝 **Task:** Remember to set `loading` to `false` in both the `.then` and `.catch` blocks.

---

### Exercise 20

📝 **Task:** Use `setPosts`, `setLoading`, and `setError` to update state.

---

### Exercise 21

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 22

📝 **Task:** Real-World Application:**

---

### Exercise 23

📝 **Task:** Extension Challenge:**

---

### Exercise 24

📝 **Task:** Display the first 10 posts only using `slice`.

---

### Exercise 25

📝 **Task:** 

---

### Exercise 26

📝 **Task:** Difficulty:** Beginner/Intermediate

---

### Exercise 27

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 28

📝 **Task:** Objective:** Practice robust error handling in data fetching scenarios.

---

### Exercise 29

📝 **Task:** Description:**

---

### Exercise 30

📝 **Task:** Instructions:**

---

### Exercise 31

📝 **Task:** Expected Outcome:**

---

### Exercise 32

📝 **Task:** When the fetch fails, the error message is displayed (e.g., "Error: Not Found"), and the component does not break.

---

### Exercise 33

📝 **Task:** The error message is easy to notice (styled in red).

---

### Exercise 34

📝 **Task:** Hints:**

---

### Exercise 35

📝 **Task:** Check the response status using `if (!res.ok)`.

---

### Exercise 36

📝 **Task:** Update the state variable for error and loading accordingly.

---

### Exercise 37

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 38

📝 **Task:** Real-World Application:**

---

### Exercise 39

📝 **Task:** Extension Challenge:**

---

### Exercise 40

📝 **Task:** Add a "Retry" button that attempts to fetch the data again when clicked.

---

### Exercise 41

📝 **Task:** 

---

### Exercise 42

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 43

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 44

📝 **Task:** Objective:** Improve user experience by providing a custom loading indicator.

---

### Exercise 45

📝 **Task:** Description:**

---

### Exercise 46

📝 **Task:** Instructions:**

---

### Exercise 47

📝 **Task:** Expected Outcome:**

---

### Exercise 48

📝 **Task:** A spinner or animated loading message appears while data is being fetched.

---

### Exercise 49

📝 **Task:** Hints:**

---

### Exercise 50

📝 **Task:** Use a timeout to simulate delay: `setTimeout(() => setPosts(data), 2000);`

---

### Exercise 51

📝 **Task:** Use CSS or a simple emoji (🌀) for the spinner.

---

### Exercise 52

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 53

📝 **Task:** Real-World Application:**

---

### Exercise 54

📝 **Task:** Extension Challenge:**

---

### Exercise 55

📝 **Task:** Make the spinner component reusable by accepting a `message` prop.

---

### Exercise 56

📝 **Task:** 

---

### Exercise 57

📝 **Task:** Difficulty:** Challenge

---

### Exercise 58

📝 **Task:** Estimated Time:** 30 minutes

---

### Exercise 59

📝 **Task:** Objective:** Use `useEffect` with dependencies to fetch data when user input changes.

---

### Exercise 60

📝 **Task:** Description:**

---

### Exercise 61

📝 **Task:** Instructions:**

---

### Exercise 62

📝 **Task:** Expected Outcome:**

---

### Exercise 63

📝 **Task:** When a valid ID is entered, the user's details are displayed.

---

### Exercise 64

📝 **Task:** For invalid IDs (e.g., 20), show an error message.

---

### Exercise 65

📝 **Task:** Hints:**

---

### Exercise 66

📝 **Task:** Use `useEffect` with the user ID as a dependency: `[userId]`.

---

### Exercise 67

📝 **Task:** Handle cases when the input is empty or not a number.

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

### Exercise 71

📝 **Task:** Add a debounce so the fetch only happens 500ms after the user stops typing.

---

### Exercise 72

📝 **Task:** 

---

### Exercise 73

📝 **Task:** Difficulty:** Advanced

---

### Exercise 74

📝 **Task:** Estimated Time:** 30 minutes

---

### Exercise 75

📝 **Task:** Objective:** Fetch and display related data from two endpoints using `Promise.all`.

---

### Exercise 76

📝 **Task:** Description:**

---

### Exercise 77

📝 **Task:** Instructions:**

---

### Exercise 78

📝 **Task:** The user's details from `https://jsonplaceholder.typicode.com/users/1`

---

### Exercise 79

📝 **Task:** The user's posts from `https://jsonplaceholder.typicode.com/posts?userId=1`

---

### Exercise 80

📝 **Task:** Expected Outcome:**

---

### Exercise 81

📝 **Task:** User's name and their posts appear after loading.

---

### Exercise 82

📝 **Task:** Displays an error if either request fails.

---

### Exercise 83

📝 **Task:** Hints:**

---

### Exercise 84

📝 **Task:** Use `Promise.all` to fetch both endpoints in parallel.

---

### Exercise 85

📝 **Task:** Destructure the results: `[userData, postsData]`.

---

### Exercise 86

📝 **Task:** Sample Solution/Approach:**

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
