# Lesson 04: Practical Exercise: Displaying External Data

**Module:** Side Effects with useEffect  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Build a component that fetches and displays data
- Apply error handling and loading indicators

## 📚 Lesson Content

# Module: Side Effects with useEffect  
## Lesson: Practical Exercise – Displaying External Data  
**Topic:** React Hooks  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of the Concepts

### Understanding useEffect and Side Effects in React

React is a powerful library for building modern user interfaces. One of React’s core concepts is the use of *hooks*, which allow you to manage state and side effects in functional components. The **useEffect** hook is one of the most important hooks, enabling you to perform side effects in function components.

**Side effects** are actions that can affect other components or cannot be done during rendering. Common examples include:

- Fetching data from an API
- Subscribing to a data stream
- Manually changing the DOM
- Starting or cleaning up timers

When you want your React component to fetch data from an external source (like a remote server or API), you use useEffect to tell React, "After the component renders, please go fetch this data." Placing data-fetching logic inside useEffect ensures it only runs at the right moment in the component lifecycle—after render, and optionally, when dependencies change.

#### How useEffect Works

The useEffect hook accepts two arguments:

1. **A function** (the effect): This function contains the side-effect logic.
2. **A dependency array** (optional): This array determines when the effect runs. If the array is empty (`[]`), the effect runs only once, after the first render (similar to componentDidMount in class components).

Example usage:
```jsx
useEffect(() => {
  // Side-effect logic here (like fetching data)
}, []);
```

#### Fetching Data with useEffect

To display external data in a React component:
- Use the `fetch()` API (or libraries like axios) to load data from a URL.
- Store the data in component state using `useState`.
- Handle loading and error states for a smooth user experience.

##### Example Workflow:
1. When the component mounts, set a loading state (e.g. `isLoading: true`).
2. Fetch the data.
3. If the fetch is successful, save the data and set loading to false.
4. If there’s an error, save the error and set loading to false.
5. Render the UI based on whether you’re loading, have data, or have an error.

#### Error Handling and Loading Indicators

It's important to inform users that data is loading or if something went wrong. This is typically handled by adding two more pieces of state:
- **Loading state:** Shows a spinner or message while data is being fetched.
- **Error state:** Displays an error message if the fetch fails.

By combining these states, you provide a better user experience—users aren't left wondering what's happening.

#### Why is this Useful?

Fetching and displaying external data is fundamental in real-world applications. Whether it's showing user profiles, product lists, or news articles, almost every app relies on data from somewhere else. Mastering useEffect and data fetching sets the foundation for all these scenarios.

---

## 2. Step-by-Step Examples

Let’s build a simple React component that fetches and displays a list of users from a public API.

### Step 1: Set Up State

We'll need three pieces of state: the data, a loading indicator, and an error message.

```jsx
import React, { useState, useEffect } from "react";

function UserList() {
  const [users, setUsers] = useState([]);       // Data state
  const [isLoading, setIsLoading] = useState(true); // Loading state
  const [error, setError] = useState(null);     // Error state

  // ...
}
```

### Step 2: Fetch Data with useEffect

Inside `useEffect`, fetch user data from an API (e.g., https://jsonplaceholder.typicode.com/users).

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
      setIsLoading(false);
    })
    .catch((err) => {
      setError(err.message);
      setIsLoading(false);
    });
}, []);
```

### Step 3: Render with Loading and Error Handling

```jsx
return (
  <div>
    <h2>User List</h2>
    {isLoading && <p>Loading users...</p>}
    {error && <p style={{color: 'red'}}>Error: {error}</p>}
    {!isLoading && !error && (
      <ul>
        {users.map((user) => (
          <li key={user.id}>{user.name} ({user.email})</li>
        ))}
      </ul>
    )}
  </div>
);
```

### Full Example

```jsx
import React, { useState, useEffect } from "react";

function UserList() {
  const [users, setUsers] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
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
        setIsLoading(false);
      })
      .catch((err) => {
        setError(err.message);
        setIsLoading(false);
      });
  }, []);

  return (
    <div>
      <h2>User List</h2>
      {isLoading && <p>Loading users...</p>}
      {error && <p style={{color: 'red'}}>Error: {error}</p>}
      {!isLoading && !error && (
        <ul>
          {users.map((user) => (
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

## 3. DETAILED EXERCISES SECTION

---

### Exercise 1: Fetch and Display Posts

**Difficulty:** Beginner  
**Estimated Time:** 20 minutes  
**Objective:** Build a component that fetches and displays a list of posts from an API.

**Description:**  
You’ll practice using `useEffect` and `useState` to fetch external data. This exercise builds foundational skills for any application that consumes APIs. You'll also handle loading and error states to create a user-friendly interface.

**Instructions:**
1. Create a new functional component called `PostList`.
2. Inside the component, create three pieces of state: `posts`, `isLoading`, and `error`.
3. Use `useEffect` to fetch posts from `https://jsonplaceholder.typicode.com/posts` when the component mounts.
4. While loading, show “Loading posts...”.
5. If an error occurs, display the error message in red text.
6. When posts are loaded, display the title of each post in an unordered list.

**Expected Outcome:**  
A component that fetches and displays a list of post titles, shows a loading message while fetching, and handles any errors gracefully.

**Hints:**
- Use `useEffect` with an empty dependency array to run once.
- Set `isLoading` to `false` in both success and error cases.
- Use `setError(err.message)` in the catch block.

**Sample Solution/Approach:**
```jsx
import React, { useState, useEffect } from "react";

function PostList() {
  const [posts, setPosts] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    fetch("https://jsonplaceholder.typicode.com/posts")
      .then((response) => {
        if (!response.ok) throw new Error("Failed to fetch posts");
        return response.json();
      })
      .then((data) => {
        setPosts(data);
        setIsLoading(false);
      })
      .catch((err) => {
        setError(err.message);
        setIsLoading(false);
      });
  }, []);

  return (
    <div>
      <h2>Posts</h2>
      {isLoading && <p>Loading posts...</p>}
      {error && <p style={{color: 'red'}}>Error: {error}</p>}
      {!isLoading && !error && (
        <ul>
          {posts.map(post => (
            <li key={post.id}>{post.title}</li>
          ))}
        </ul>
      )}
    </div>
  );
}
```

**Real-World Application:**  
Fetching and displaying lists is a core part of many apps, like blogs, social platforms, or product catalogs.

**Extension Challenge:**  
Modify the component to display the first 10 posts only.

---

### Exercise 2: Fetch User Details by ID

**Difficulty:** Intermediate  
**Estimated Time:** 25 minutes  
**Objective:** Fetch and display details of a single user based on a provided user ID.

**Description:**  
You will create a component that fetches user details for a specific user ID. This exercise will help you understand how to use props and dynamic URLs with `useEffect`.

**Instructions:**
1. Create a new component called `UserDetails` that receives a `userId` prop.
2. Set up state for `user`, `isLoading`, and `error`.
3. Use `useEffect` to fetch from `https://jsonplaceholder.typicode.com/users/[userId]` when the component mounts or when `userId` changes.
4. Show “Loading user...” while fetching.
5. On error, show the error message.
6. Display the user’s name, email, and phone number when loaded.

**Expected Outcome:**  
A component that fetches and displays details for a specified user, reacts to prop changes, and shows loading and error states.

**Hints:**
- Place `userId` in the useEffect dependency array.
- Use template literals for the URL: \`${...}\`.
- Reset loading and error states when `userId` changes.

**Sample Solution/Approach:**
```jsx
import React, { useState, useEffect } from "react";

function UserDetails({ userId }) {
  const [user, setUser] = useState(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    setIsLoading(true);
    setError(null);
    fetch(`https://jsonplaceholder.typicode.com/users/${userId}`)
      .then((response) => {
        if (!response.ok) throw new Error("Failed to fetch user");
        return response.json();
      })
      .then((data) => {
        setUser(data);
        setIsLoading(false);
      })
      .catch((err) => {
        setError(err.message);
        setIsLoading(false);
      });
  }, [userId]);

  return (
    <div>
      {isLoading && <p>Loading user...</p>}
      {error && <p style={{color: 'red'}}>Error: {error}</p>}
      {user && !isLoading && !error && (
        <div>
          <h3>{user.name}</h3>
          <p>Email: {user.email}</p>
          <p>Phone: {user.phone}</p>
        </div>
      )}
    </div>
  );
}
```

**Real-World Application:**  
Dynamic data loading by ID is common in profiles, product pages, and dashboards.

**Extension Challenge:**  
Add a dropdown to select user IDs and update the component when the selection changes.

---

### Exercise 3: Implement a Refresh Button

**Difficulty:** Intermediate  
**Estimated Time:** 15 minutes  
**Objective:** Add a button that allows the user to refetch and refresh the displayed data.

**Description:**  
This exercise demonstrates how to trigger data fetching based on user actions, not just when the component mounts. You’ll give users control to reload the data, which is useful for real-time apps or manual updates.

**Instructions:**
1. Use your `PostList` component from Exercise 1.
2. Add a “Refresh” button above the post list.
3. When the button is clicked, refetch the posts and update the display.
4. Show the loading indicator during each fetch.

**Expected Outcome:**  
Users can click “Refresh” to reload the post list, with loading and error handling preserved.

**Hints:**
- Move the fetch logic into a function (e.g., `fetchPosts`).
- Call `fetchPosts()` in both `useEffect` (on mount) and the button’s `onClick`.

**Sample Solution/Approach:**
```jsx
import React, { useState, useEffect } from "react";

function PostList() {
  const [posts, setPosts] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState(null);

  const fetchPosts = () => {
    setIsLoading(true);
    setError(null);
    fetch("https://jsonplaceholder.typicode.com/posts")
      .then((response) => {
        if (!response.ok) throw new Error("Failed to fetch posts");
        return response.json();
      })
      .then((data) => {
        setPosts(data);
        setIsLoading(false);
      })
      .catch((err) => {
        setError(err.message);
        setIsLoading(false);
      });
  };

  useEffect(() => {
    fetchPosts();
  }, []);

  return (
    <div>
      <h2>Posts</h2>
      <button onClick={fetchPosts}>Refresh</button>
      {isLoading && <p>Loading posts...</p>}
      {error && <p style={{color: 'red'}}>Error: {error}</p>}
      {!isLoading && !error && (
        <ul>
          {posts.map(post => (
            <li key={post.id}>{post.title}</li>
          ))}
        </ul>
      )}
    </div>
  );
}
```

**Real-World Application:**  
Manual refresh is common in email clients, dashboards, and news feeds.

**Extension Challenge:**  
Disable the refresh button while loading to prevent multiple requests.

---

### Exercise 4: Display a Custom Loading Spinner

**Difficulty:** Beginner  
**Estimated Time:** 10 minutes  
**Objective:** Replace the text loading indicator with a simple spinner graphic.

**Description:**  
This exercise focuses on improving the user experience by showing a visual spinner instead of plain text while loading data.

**Instructions:**
1. In any of your data-fetching components, replace the `"Loading..."` text with a spinner.
2. You may use a simple CSS spinner or an emoji (e.g., ⏳).
3. Optionally, style the spinner to appear centered.

**Expected Outcome:**  
A more engaging loading experience for users.

**Hints:**
- Use inline styles or CSS classes.
- An emoji can be enough for this exercise.

**Sample Solution/Approach:**
```jsx
{isLoading && (
  <div style={{ textAlign: "center", fontSize: "2em" }}>
    ⏳
  </div>
)}
```

**Real-World Application:**  
Visual feedback keeps users informed and engaged during loading.

**Extension Challenge:**  
Import and use a third-party spinner component (e.g., from `react-spinners`).

---

### Exercise 5: Advanced Error Handling – Display Retry Option

**Difficulty:** Challenge  
**Estimated Time:** 20 minutes  
**Objective:** Let users retry fetching data if an error occurs.

**Description:**  
Sometimes, network issues or server errors prevent data from loading. Allowing users to retry improves resilience and user trust. In this exercise, you’ll give users a button to try fetching the data again if an error happens.

**Instructions:**
1. In your data-fetching component, display a “Retry” button if an error occurs.
2. When the “Retry” button is clicked, attempt to fetch the data again.
3. Make sure loading and error states update correctly.

**Expected Outcome:**  
Users see a “Retry” option on error, and can click it to attempt fetching again.

**Hints:**
- Use a function for your fetch logic, as in previous exercises.
- Reset error state before retrying.

**Sample Solution/Approach:**
```jsx
{error && (
  <div>
    <p style={{color: 'red'}}>Error: {error}</p>
    <button onClick={fetchPosts}>Retry</button>
  </div>
)}
```

**Real-World Application:**  
Many apps (e.g., streaming services, banking apps) offer retry options to handle transient errors gracefully.

**Extension Challenge:**  
Count and display the number of retry attempts.

---

## 4. Additional Resources for Further Learning

- [React Docs: Using the Effect Hook](https://react.dev/reference/react/useEffect)
- [MDN: Using Fetch](https://developer.mozilla.org/en-US/docs/Web/API/Fetch_API/Using_Fetch)
- [React Patterns: Data Fetching](https://reactpatterns.com/#data-fetching)
- [Blog: How to Fetch Data with React Hooks](https://www.freecodecamp.org/news/how-to-fetch-data-with-react-hooks/)
- [react-query (for advanced fetching)](https://tanstack.com/query/latest)

---

## 5. Key Takeaways and Summary

- **useEffect** is the primary way to handle side effects, such as fetching data, in React function components.
- When fetching external data, always manage loading and error states to provide a responsive and user-friendly interface.
- Data fetching should typically occur inside useEffect with an empty dependency array to run once on mount, or with relevant dependencies for dynamic fetching.
- Breaking out fetch logic into a function allows for more flexibility (e.g., refreshing or retrying).
- Providing feedback for loading and errors is essential for real-world applications.
- Mastering these basics prepares you for more complex data handling and real-world React development.

By practicing these patterns, you’ll be ready to build dynamic, responsive React apps that interact with real APIs and provide a great user experience!

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Topic:** React Hooks

---

### Exercise 2

📝 **Task:** Skill Level:** Beginner

---

### Exercise 3

📝 **Task:** 

---

### Exercise 4

📝 **Task:** Side effects** are actions that can affect other components or cannot be done during rendering. Common examples include:

---

### Exercise 5

📝 **Task:** Fetching data from an API

---

### Exercise 6

📝 **Task:** Subscribing to a data stream

---

### Exercise 7

📝 **Task:** Manually changing the DOM

---

### Exercise 8

📝 **Task:** Starting or cleaning up timers

---

### Exercise 9

📝 **Task:** Use the `fetch()` API (or libraries like axios) to load data from a URL.

---

### Exercise 10

📝 **Task:** Store the data in component state using `useState`.

---

### Exercise 11

📝 **Task:** Handle loading and error states for a smooth user experience.

---

### Exercise 12

📝 **Task:** **Loading state:** Shows a spinner or message while data is being fetched.

---

### Exercise 13

📝 **Task:** **Error state:** Displays an error message if the fetch fails.

---

### Exercise 14

📝 **Task:** 

---

### Exercise 15

📝 **Task:** 

---

### Exercise 16

📝 **Task:** 

---

### Exercise 17

📝 **Task:** Difficulty:** Beginner

---

### Exercise 18

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 19

📝 **Task:** Objective:** Build a component that fetches and displays a list of posts from an API.

---

### Exercise 20

📝 **Task:** Description:**

---

### Exercise 21

📝 **Task:** Instructions:**

---

### Exercise 22

📝 **Task:** Expected Outcome:**

---

### Exercise 23

📝 **Task:** Hints:**

---

### Exercise 24

📝 **Task:** Use `useEffect` with an empty dependency array to run once.

---

### Exercise 25

📝 **Task:** Set `isLoading` to `false` in both success and error cases.

---

### Exercise 26

📝 **Task:** Use `setError(err.message)` in the catch block.

---

### Exercise 27

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 28

📝 **Task:** Real-World Application:**

---

### Exercise 29

📝 **Task:** Extension Challenge:**

---

### Exercise 30

📝 **Task:** 

---

### Exercise 31

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 32

📝 **Task:** Estimated Time:** 25 minutes

---

### Exercise 33

📝 **Task:** Objective:** Fetch and display details of a single user based on a provided user ID.

---

### Exercise 34

📝 **Task:** Description:**

---

### Exercise 35

📝 **Task:** Instructions:**

---

### Exercise 36

📝 **Task:** Expected Outcome:**

---

### Exercise 37

📝 **Task:** Hints:**

---

### Exercise 38

📝 **Task:** Place `userId` in the useEffect dependency array.

---

### Exercise 39

📝 **Task:** Use template literals for the URL: \`${...}\`.

---

### Exercise 40

📝 **Task:** Reset loading and error states when `userId` changes.

---

### Exercise 41

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 42

📝 **Task:** Real-World Application:**

---

### Exercise 43

📝 **Task:** Extension Challenge:**

---

### Exercise 44

📝 **Task:** 

---

### Exercise 45

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 46

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 47

📝 **Task:** Objective:** Add a button that allows the user to refetch and refresh the displayed data.

---

### Exercise 48

📝 **Task:** Description:**

---

### Exercise 49

📝 **Task:** Instructions:**

---

### Exercise 50

📝 **Task:** Expected Outcome:**

---

### Exercise 51

📝 **Task:** Hints:**

---

### Exercise 52

📝 **Task:** Move the fetch logic into a function (e.g., `fetchPosts`).

---

### Exercise 53

📝 **Task:** Call `fetchPosts()` in both `useEffect` (on mount) and the button’s `onClick`.

---

### Exercise 54

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 55

📝 **Task:** Real-World Application:**

---

### Exercise 56

📝 **Task:** Extension Challenge:**

---

### Exercise 57

📝 **Task:** 

---

### Exercise 58

📝 **Task:** Difficulty:** Beginner

---

### Exercise 59

📝 **Task:** Estimated Time:** 10 minutes

---

### Exercise 60

📝 **Task:** Objective:** Replace the text loading indicator with a simple spinner graphic.

---

### Exercise 61

📝 **Task:** Description:**

---

### Exercise 62

📝 **Task:** Instructions:**

---

### Exercise 63

📝 **Task:** Expected Outcome:**

---

### Exercise 64

📝 **Task:** Hints:**

---

### Exercise 65

📝 **Task:** Use inline styles or CSS classes.

---

### Exercise 66

📝 **Task:** An emoji can be enough for this exercise.

---

### Exercise 67

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 68

📝 **Task:** Real-World Application:**

---

### Exercise 69

📝 **Task:** Extension Challenge:**

---

### Exercise 70

📝 **Task:** 

---

### Exercise 71

📝 **Task:** Difficulty:** Challenge

---

### Exercise 72

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 73

📝 **Task:** Objective:** Let users retry fetching data if an error occurs.

---

### Exercise 74

📝 **Task:** Description:**

---

### Exercise 75

📝 **Task:** Instructions:**

---

### Exercise 76

📝 **Task:** Expected Outcome:**

---

### Exercise 77

📝 **Task:** Hints:**

---

### Exercise 78

📝 **Task:** Use a function for your fetch logic, as in previous exercises.

---

### Exercise 79

📝 **Task:** Reset error state before retrying.

---

### Exercise 80

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 81

📝 **Task:** Real-World Application:**

---

### Exercise 82

📝 **Task:** Extension Challenge:**

---

### Exercise 83

📝 **Task:** 

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React Docs: Using the Effect Hook](https://react.dev/reference/react/useEffect)
- [MDN: Using Fetch](https://developer.mozilla.org/en-US/docs/Web/API/Fetch_API/Using_Fetch)
- [React Patterns: Data Fetching](https://reactpatterns.com/#data-fetching)
- [Blog: How to Fetch Data with React Hooks](https://www.freecodecamp.org/news/how-to-fetch-data-with-react-hooks/)
- [react-query (for advanced fetching)](https://tanstack.com/query/latest)
- 
- **useEffect** is the primary way to handle side effects, such as fetching data, in React function components.
- When fetching external data, always manage loading and error states to provide a responsive and user-friendly interface.
- Data fetching should typically occur inside useEffect with an empty dependency array to run once on mount, or with relevant dependencies for dynamic fetching.
- Breaking out fetch logic into a function allows for more flexibility (e.g., refreshing or retrying).
- Providing feedback for loading and errors is essential for real-world applications.
- Mastering these basics prepares you for more complex data handling and real-world React development.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
