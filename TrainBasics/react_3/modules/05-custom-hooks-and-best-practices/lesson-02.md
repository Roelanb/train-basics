# Lesson 02: Sharing Logic Between Components

**Module:** Custom Hooks and Best Practices  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Identify scenarios for custom hooks
- Refactor components to use custom hooks

## 📚 Lesson Content

# Module: Custom Hooks and Best Practices  
## Lesson: Sharing Logic Between Components  
### Topic: React Hooks  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation

### Sharing Logic Between Components with Custom Hooks in React

When building React applications, you’ll often find that multiple components need to use the same logic. For example, you might want two different components to both fetch data from an API, handle form input, or manage local storage. Copying and pasting code between components is not ideal—it makes maintenance harder, leads to code duplication, and increases the risk of bugs. React’s **custom hooks** offer a clean, reusable way to share logic between components.

#### What Are Hooks?

Hooks are functions that let you “hook into” React features from functional components. Some common built-in hooks are:

- `useState` for managing state
- `useEffect` for side effects (like data fetching)
- `useContext` for context

#### What Are Custom Hooks?

A **custom hook** is a JavaScript function whose name starts with `use` and that can call other hooks. Custom hooks allow you to extract and reuse logic that involves hooks across multiple components.

##### Why Use Custom Hooks?

- **Avoid code duplication:** Write logic once, reuse everywhere.
- **Separation of concerns:** Keep components focused on UI, put logic elsewhere.
- **Cleaner code:** Components are easier to read and maintain.

#### When Should You Create a Custom Hook?

You should consider creating a custom hook when:

- Multiple components use the same logic (e.g., fetching data, form handling, event listeners).
- Logic is complex or makes use of hooks (`useState`, `useEffect`, etc.).
- You want to keep components focused on presentation and delegate logic elsewhere.

#### How to Write a Custom Hook

A custom hook is simply a function that:

- Starts with the word `use`
- Can call other hooks
- Returns any data or functions you want to share

Example structure:

```javascript
function useSomething() {
  // Use other hooks here (useState, useEffect, etc.)
  // Write your logic
  return something; // Return whatever is needed
}
```

#### Using a Custom Hook

You use a custom hook the same way you use built-in hooks—by calling it inside a functional component.

#### Best Practices

- Don’t call hooks inside loops or conditions.
- Always prefix your custom hook with `use`.
- Return only what’s necessary.
- Keep custom hooks focused (single responsibility).
- Provide clear names (e.g., `useFetch`, `useInput`, etc.)

#### Example: Sharing Data Fetching Logic

Suppose you have two components that both fetch user data from an API. Instead of duplicating code, you can write a `useUserData` custom hook that handles data fetching, loading, and errors. Both components can use this hook, reducing repetition and centralizing your logic.

---

## 2. Step-by-Step Examples

### Example: Creating and Using a Custom Hook for Fetching Data

#### Step 1: Without a Custom Hook (Duplicated Logic)

Suppose you have two components that each fetch data:

**UserList.js**
```javascript
import React, { useState, useEffect } from 'react';

function UserList() {
  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    fetch('https://jsonplaceholder.typicode.com/users')
      .then(res => res.json())
      .then(data => {
        setUsers(data);
        setLoading(false);
      });
  }, []);

  if (loading) return <p>Loading...</p>;
  return (
    <ul>
      {users.map(user => <li key={user.id}>{user.name}</li>)}
    </ul>
  );
}
```

**UserEmails.js**
```javascript
import React, { useState, useEffect } from 'react';

function UserEmails() {
  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    fetch('https://jsonplaceholder.typicode.com/users')
      .then(res => res.json())
      .then(data => {
        setUsers(data);
        setLoading(false);
      });
  }, []);

  if (loading) return <p>Loading...</p>;
  return (
    <ul>
      {users.map(user => <li key={user.id}>{user.email}</li>)}
    </ul>
  );
}
```

Notice the duplicated fetching logic.

#### Step 2: Create a Custom Hook

**useUsers.js**
```javascript
import { useState, useEffect } from 'react';

function useUsers() {
  const [users, setUsers] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    fetch('https://jsonplaceholder.typicode.com/users')
      .then(res => res.json())
      .then(data => {
        setUsers(data);
        setLoading(false);
      });
  }, []);

  return { users, loading };
}

export default useUsers;
```

#### Step 3: Use the Custom Hook in Components

**UserList.js**
```javascript
import React from 'react';
import useUsers from './useUsers';

function UserList() {
  const { users, loading } = useUsers();

  if (loading) return <p>Loading...</p>;
  return (
    <ul>
      {users.map(user => <li key={user.id}>{user.name}</li>)}
    </ul>
  );
}
```

**UserEmails.js**
```javascript
import React from 'react';
import useUsers from './useUsers';

function UserEmails() {
  const { users, loading } = useUsers();

  if (loading) return <p>Loading...</p>;
  return (
    <ul>
      {users.map(user => <li key={user.id}>{user.email}</li>)}
    </ul>
  );
}
```

Now, both components share the same fetching logic via the custom hook.

---

## 3. DETAILED EXERCISES SECTION

---

### Exercise 1: Refactoring Form State with a Custom Hook

**Difficulty:** Beginner  
**Estimated Time:** 15 minutes  
**Objective:** Learn how to move shared form input logic into a custom hook for reuse.

**Description:**
Many components use local state to handle form inputs. This can become repetitive if you have multiple forms. In this exercise, you’ll extract input handling logic into a custom hook called `useInput` and use it in two small forms.

**Instructions:**
1. Create a component (e.g., `NameForm`) that has a text input for a name and manages its state with `useState`.
2. Notice how the logic for handling changes and clearing the field is tied to the component.
3. Create a custom hook `useInput` that:
   - Initializes input value with `useState`
   - Returns the value, an `onChange` handler, and a `reset` function
4. Refactor `NameForm` to use this custom hook.
5. Create a second component, `EmailForm`, that also uses the `useInput` hook for an email field.

**Expected Outcome:**
Both forms work independently, but share state management logic via `useInput`.

**Hints:**
- The `onChange` handler should update the input’s value in state.
- The `reset` function should set the value back to an empty string.

**Sample Solution/Approach:**
```javascript
// useInput.js
import { useState } from 'react';

function useInput(initialValue = '') {
  const [value, setValue] = useState(initialValue);
  const onChange = e => setValue(e.target.value);
  const reset = () => setValue('');
  return { value, onChange, reset };
}

export default useInput;

// NameForm.js
import React from 'react';
import useInput from './useInput';

function NameForm() {
  const { value, onChange, reset } = useInput();
  return (
    <div>
      <input value={value} onChange={onChange} placeholder="Name" />
      <button onClick={reset}>Clear</button>
      <p>Your name: {value}</p>
    </div>
  );
}

// EmailForm.js
import React from 'react';
import useInput from './useInput';

function EmailForm() {
  const { value, onChange, reset } = useInput();
  return (
    <div>
      <input value={value} onChange={onChange} placeholder="Email" />
      <button onClick={reset}>Clear</button>
      <p>Your email: {value}</p>
    </div>
  );
}
```

**Real-World Application:**
This pattern is common in apps with several forms. It keeps your code DRY and maintainable.

**Extension Challenge:**  
Modify `useInput` to accept a validation function and return an error message if validation fails.

---

### Exercise 2: Creating a Custom Hook for Window Width

**Difficulty:** Intermediate  
**Estimated Time:** 20 minutes  
**Objective:** Practice using side effects in a custom hook and sharing responsive logic.

**Description:**
Many components need to know the window’s width to render responsively. Instead of duplicating the logic to listen for window resize events, you’ll create a `useWindowWidth` hook to encapsulate this logic and use it in two components.

**Instructions:**
1. Create a custom hook `useWindowWidth`:
   - Use `useState` to store the current window width.
   - Use `useEffect` to add an event listener for `resize` events and update state.
   - Clean up the event listener when the component unmounts.
2. Create two components:
   - `ShowWidth` displays the current window width.
   - `ResponsiveMessage` displays "Mobile" if width < 600px, otherwise "Desktop".
3. Both components should use the `useWindowWidth` hook.

**Expected Outcome:**
Both components update automatically when you resize the browser window, sharing the same logic.

**Hints:**
- Use `window.innerWidth` to get the width.
- Remember to return a cleanup function in `useEffect`.

**Sample Solution/Approach:**
```javascript
// useWindowWidth.js
import { useState, useEffect } from 'react';

function useWindowWidth() {
  const [width, setWidth] = useState(window.innerWidth);

  useEffect(() => {
    const handleResize = () => setWidth(window.innerWidth);
    window.addEventListener('resize', handleResize);
    return () => window.removeEventListener('resize', handleResize);
  }, []);

  return width;
}

export default useWindowWidth;

// ShowWidth.js
import React from 'react';
import useWindowWidth from './useWindowWidth';

function ShowWidth() {
  const width = useWindowWidth();
  return <div>Window width: {width}px</div>;
}

// ResponsiveMessage.js
import React from 'react';
import useWindowWidth from './useWindowWidth';

function ResponsiveMessage() {
  const width = useWindowWidth();
  return <div>{width < 600 ? "Mobile" : "Desktop"}</div>;
}
```

**Real-World Application:**
This is useful in responsive layouts, dashboards, or anywhere you need to adapt the UI to screen size.

**Extension Challenge:**  
Update `useWindowWidth` to also return the window height.

---

### Exercise 3: Building a Custom Hook for Fetching Any API

**Difficulty:** Challenge  
**Estimated Time:** 30 minutes  
**Objective:** Create a flexible custom hook for fetching data from any URL, and use it in two different ways.

**Description:**
Instead of making a custom hook that only fetches users, build a generic `useFetch` hook that can fetch from any API endpoint, manage loading and error state, and can be reused for different resources.

**Instructions:**
1. Create `useFetch`:
   - Accepts a `url` parameter.
   - Uses `useState` for `data`, `loading`, and `error`.
   - Uses `useEffect` to fetch the data when the `url` changes.
   - Handles loading and error states.
2. Use `useFetch` in a `UserList` component to display user names from:
   `https://jsonplaceholder.typicode.com/users`
3. Use `useFetch` in a `PostList` component to display post titles from:
   `https://jsonplaceholder.typicode.com/posts`
4. Display appropriate messages for loading and error states.

**Expected Outcome:**
Both lists fetch and display data from different endpoints using the same hook.

**Hints:**
- Set `loading` to true before fetching.
- Use a `try...catch` block to handle errors.

**Sample Solution/Approach:**
```javascript
// useFetch.js
import { useState, useEffect } from 'react';

function useFetch(url) {
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    let isMounted = true;
    setLoading(true);
    setError(null);

    fetch(url)
      .then(res => {
        if (!res.ok) throw new Error('Network response was not ok');
        return res.json();
      })
      .then(data => {
        if (isMounted) {
          setData(data);
          setLoading(false);
        }
      })
      .catch(err => {
        if (isMounted) {
          setError(err.message);
          setLoading(false);
        }
      });

    return () => { isMounted = false; };
  }, [url]);

  return { data, loading, error };
}

export default useFetch;

// UserList.js
import React from 'react';
import useFetch from './useFetch';

function UserList() {
  const { data: users, loading, error } = useFetch('https://jsonplaceholder.typicode.com/users');

  if (loading) return <p>Loading users...</p>;
  if (error) return <p>Error: {error}</p>;
  return (
    <ul>
      {users.map(user => <li key={user.id}>{user.name}</li>)}
    </ul>
  );
}

// PostList.js
import React from 'react';
import useFetch from './useFetch';

function PostList() {
  const { data: posts, loading, error } = useFetch('https://jsonplaceholder.typicode.com/posts');

  if (loading) return <p>Loading posts...</p>;
  if (error) return <p>Error: {error}</p>;
  return (
    <ul>
      {posts.map(post => <li key={post.id}>{post.title}</li>)}
    </ul>
  );
}
```

**Real-World Application:**
Almost every app needs to fetch data from APIs. A generic fetch hook reduces boilerplate and improves consistency.

**Extension Challenge:**  
Modify `useFetch` to allow manual re-fetching by returning a `refetch` function.

---

## 4. Additional Resources for Further Learning

- [React Docs: Building Your Own Hooks](https://react.dev/learn/reusing-logic-with-custom-hooks)
- [Kent C. Dodds: How to Write a Custom React Hook](https://kentcdodds.com/blog/how-to-write-a-custom-react-hook)
- [usehooks.com](https://usehooks.com/) – Practical examples of custom hooks
- [React Hooks API Reference](https://react.dev/reference/react)
- [Blog: Custom Hooks in React – A Complete Guide](https://blog.logrocket.com/building-custom-react-hooks/)

---

## 5. Key Takeaways and Summary

- **Custom hooks** allow you to extract and share logic between multiple components, making your React code DRY, readable, and maintainable.
- Use custom hooks when you notice repeated logic involving state, side effects, or other hooks.
- A custom hook is just a function starting with `use` that can call other hooks and return values or functions.
- Refactoring your code to use custom hooks helps separate concerns: components focus on rendering UI, while hooks manage logic and state.
- Always follow React’s rules of hooks inside custom hooks: call hooks only at the top level and not inside loops or conditions.
- Common real-world uses include form handling, data fetching, event listeners, and responsive layouts.

By mastering custom hooks, you’ll write more efficient, elegant, and scalable React applications.

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Skill Level:** Beginner

---

### Exercise 2

📝 **Task:** 

---

### Exercise 3

📝 **Task:** `useState` for managing state

---

### Exercise 4

📝 **Task:** `useEffect` for side effects (like data fetching)

---

### Exercise 5

📝 **Task:** `useContext` for context

---

### Exercise 6

📝 **Task:** **Avoid code duplication:** Write logic once, reuse everywhere.

---

### Exercise 7

📝 **Task:** **Separation of concerns:** Keep components focused on UI, put logic elsewhere.

---

### Exercise 8

📝 **Task:** **Cleaner code:** Components are easier to read and maintain.

---

### Exercise 9

📝 **Task:** Multiple components use the same logic (e.g., fetching data, form handling, event listeners).

---

### Exercise 10

📝 **Task:** Logic is complex or makes use of hooks (`useState`, `useEffect`, etc.).

---

### Exercise 11

📝 **Task:** You want to keep components focused on presentation and delegate logic elsewhere.

---

### Exercise 12

📝 **Task:** Starts with the word `use`

---

### Exercise 13

📝 **Task:** Can call other hooks

---

### Exercise 14

📝 **Task:** Returns any data or functions you want to share

---

### Exercise 15

📝 **Task:** Don’t call hooks inside loops or conditions.

---

### Exercise 16

📝 **Task:** Always prefix your custom hook with `use`.

---

### Exercise 17

📝 **Task:** Return only what’s necessary.

---

### Exercise 18

📝 **Task:** Keep custom hooks focused (single responsibility).

---

### Exercise 19

📝 **Task:** Provide clear names (e.g., `useFetch`, `useInput`, etc.)

---

### Exercise 20

📝 **Task:** 

---

### Exercise 21

📝 **Task:** UserList.js**

---

### Exercise 22

📝 **Task:** UserEmails.js**

---

### Exercise 23

📝 **Task:** useUsers.js**

---

### Exercise 24

📝 **Task:** UserList.js**

---

### Exercise 25

📝 **Task:** UserEmails.js**

---

### Exercise 26

📝 **Task:** 

---

### Exercise 27

📝 **Task:** 

---

### Exercise 28

📝 **Task:** Difficulty:** Beginner

---

### Exercise 29

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 30

📝 **Task:** Objective:** Learn how to move shared form input logic into a custom hook for reuse.

---

### Exercise 31

📝 **Task:** Description:**

---

### Exercise 32

📝 **Task:** Instructions:**

---

### Exercise 33

📝 **Task:** Initializes input value with `useState`

---

### Exercise 34

📝 **Task:** Returns the value, an `onChange` handler, and a `reset` function

---

### Exercise 35

📝 **Task:** Expected Outcome:**

---

### Exercise 36

📝 **Task:** Hints:**

---

### Exercise 37

📝 **Task:** The `onChange` handler should update the input’s value in state.

---

### Exercise 38

📝 **Task:** The `reset` function should set the value back to an empty string.

---

### Exercise 39

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 40

📝 **Task:** Real-World Application:**

---

### Exercise 41

📝 **Task:** Extension Challenge:**

---

### Exercise 42

📝 **Task:** 

---

### Exercise 43

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 44

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 45

📝 **Task:** Objective:** Practice using side effects in a custom hook and sharing responsive logic.

---

### Exercise 46

📝 **Task:** Description:**

---

### Exercise 47

📝 **Task:** Instructions:**

---

### Exercise 48

📝 **Task:** Use `useState` to store the current window width.

---

### Exercise 49

📝 **Task:** Use `useEffect` to add an event listener for `resize` events and update state.

---

### Exercise 50

📝 **Task:** Clean up the event listener when the component unmounts.

---

### Exercise 51

📝 **Task:** `ShowWidth` displays the current window width.

---

### Exercise 52

📝 **Task:** `ResponsiveMessage` displays "Mobile" if width < 600px, otherwise "Desktop".

---

### Exercise 53

📝 **Task:** Expected Outcome:**

---

### Exercise 54

📝 **Task:** Hints:**

---

### Exercise 55

📝 **Task:** Use `window.innerWidth` to get the width.

---

### Exercise 56

📝 **Task:** Remember to return a cleanup function in `useEffect`.

---

### Exercise 57

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 58

📝 **Task:** Real-World Application:**

---

### Exercise 59

📝 **Task:** Extension Challenge:**

---

### Exercise 60

📝 **Task:** 

---

### Exercise 61

📝 **Task:** Difficulty:** Challenge

---

### Exercise 62

📝 **Task:** Estimated Time:** 30 minutes

---

### Exercise 63

📝 **Task:** Objective:** Create a flexible custom hook for fetching data from any URL, and use it in two different ways.

---

### Exercise 64

📝 **Task:** Description:**

---

### Exercise 65

📝 **Task:** Instructions:**

---

### Exercise 66

📝 **Task:** Expected Outcome:**

---

### Exercise 67

📝 **Task:** Hints:**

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

- Accepts a `url` parameter.
- Uses `useState` for `data`, `loading`, and `error`.
- Uses `useEffect` to fetch the data when the `url` changes.
- Handles loading and error states.
- Set `loading` to true before fetching.
- Use a `try...catch` block to handle errors.
- 
- [React Docs: Building Your Own Hooks](https://react.dev/learn/reusing-logic-with-custom-hooks)
- [Kent C. Dodds: How to Write a Custom React Hook](https://kentcdodds.com/blog/how-to-write-a-custom-react-hook)
- [usehooks.com](https://usehooks.com/) – Practical examples of custom hooks
- [React Hooks API Reference](https://react.dev/reference/react)
- [Blog: Custom Hooks in React – A Complete Guide](https://blog.logrocket.com/building-custom-react-hooks/)
- 
- **Custom hooks** allow you to extract and share logic between multiple components, making your React code DRY, readable, and maintainable.
- Use custom hooks when you notice repeated logic involving state, side effects, or other hooks.
- A custom hook is just a function starting with `use` that can call other hooks and return values or functions.
- Refactoring your code to use custom hooks helps separate concerns: components focus on rendering UI, while hooks manage logic and state.
- Always follow React’s rules of hooks inside custom hooks: call hooks only at the top level and not inside loops or conditions.
- Common real-world uses include form handling, data fetching, event listeners, and responsive layouts.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
