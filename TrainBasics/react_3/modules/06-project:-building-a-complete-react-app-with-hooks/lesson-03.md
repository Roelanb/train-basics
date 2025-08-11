# Lesson 03: Using Context and Custom Hooks

**Module:** Project: Building a Complete React App with Hooks  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Share state across components with useContext
- Implement and reuse custom hooks

## 📚 Lesson Content

---
# Module: Project: Building a Complete React App with Hooks  
## Lesson: Using Context and Custom Hooks  
### Topic: React Hooks  
**Skill Level:** Beginner  
**Language:** English

---

## 1. Comprehensive Explanation of the Concepts

### React Hooks: Sharing State and Reusing Logic

#### What are React Hooks?

React Hooks are special functions that let you “hook into” React features in functional components. Before hooks, sharing stateful logic or accessing React features like state and context required class components. Now, hooks make it possible in function components, making code cleaner and more reusable.

#### The Problem: Sharing State and Logic Across Components

As your React app grows, you’ll often need to:
- Share data (like user info or theme settings) among various components.
- Reuse logic (like fetching data, validating forms) in different places.

Managing this with only props leads to "prop drilling" (passing props through many levels), which makes code harder to read and maintain.

#### Solution 1: useContext

`useContext` is a React hook that helps share data between components without passing props manually at every level.

- **Context** is a way to create global data that components can access no matter where they are in the component tree.
- **useContext** lets you read and use this data in any functional component.

**How It Works:**
1. Create a Context with `React.createContext()`.
2. Wrap your app (or part of it) with a Context Provider, which holds the value you want to share.
3. Use the `useContext` hook in child components to access the shared data.

**Use Cases:** User authentication info, theme settings (light/dark mode), application language, or any global state.

#### Solution 2: Custom Hooks

Custom hooks are JavaScript functions whose names start with "use" and that can call other hooks. They allow you to extract and reuse logic across components, just like functions, but for React features.

**Why Use Custom Hooks?**
- DRY (Don’t Repeat Yourself): Write logic once, use it everywhere.
- Clean, maintainable code: Encapsulate complex logic or side effects.
- Share data-fetching, validation, subscriptions, etc.

**How to Create a Custom Hook:**
- Write a function starting with `use`, which can use built-in hooks (`useState`, `useEffect`, etc).
- Return any state, data, or handlers needed.
- Import and use it in your components like built-in hooks.

**Example Use Cases:** Fetching data from APIs, form field management, toggling UI elements, subscribing to browser events, etc.

#### Combining Context and Custom Hooks

Often, the best approach is to combine these two:
- Use Context to share global data.
- Use Custom Hooks to encapsulate logic for accessing or updating that data.

For example, you might have a `ThemeContext` and then write a `useTheme()` custom hook to read or update the theme easily in any component.

---

## 2. Step-by-Step Examples with Code

### Example 1: Sharing State Using Context and useContext

Suppose you want to share a theme (light/dark) setting across your app.

**Step 1: Create a Context**

```javascript
import React, { createContext, useState } from 'react';

// Create the context
export const ThemeContext = createContext();

// Create a provider component
export function ThemeProvider({ children }) {
  const [theme, setTheme] = useState('light');

  const toggleTheme = () => setTheme(theme === 'light' ? 'dark' : 'light');

  return (
    <ThemeContext.Provider value={{ theme, toggleTheme }}>
      {children}
    </ThemeContext.Provider>
  );
}
```

**Step 2: Use the Provider in Your App**

```javascript
import React from 'react';
import { ThemeProvider } from './ThemeContext';
import ThemeSwitcher from './ThemeSwitcher';

function App() {
  return (
    <ThemeProvider>
      <ThemeSwitcher />
      {/* ...other components */}
    </ThemeProvider>
  );
}

export default App;
```

**Step 3: Consume the Context Using useContext**

```javascript
import React, { useContext } from 'react';
import { ThemeContext } from './ThemeContext';

function ThemeSwitcher() {
  const { theme, toggleTheme } = useContext(ThemeContext);

  return (
    <div>
      <p>Current theme: <b>{theme}</b></p>
      <button onClick={toggleTheme}>Toggle Theme</button>
    </div>
  );
}

export default ThemeSwitcher;
```

---

### Example 2: Creating and Using a Custom Hook

Suppose you want to fetch user data from an API in several components. Let's create a custom hook!

**Step 1: Write the Custom Hook**

```javascript
import { useState, useEffect } from 'react';

function useUserData(userId) {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    setLoading(true);
    fetch(`https://jsonplaceholder.typicode.com/users/${userId}`)
      .then(res => res.json())
      .then(data => {
        setUser(data);
        setLoading(false);
      });
  }, [userId]);

  return { user, loading };
}

export default useUserData;
```

**Step 2: Use the Custom Hook in Components**

```javascript
import React from 'react';
import useUserData from './useUserData';

function UserProfile({ userId }) {
  const { user, loading } = useUserData(userId);

  if (loading) return <p>Loading...</p>;
  if (!user) return <p>No user found.</p>;

  return (
    <div>
      <h2>{user.name}</h2>
      <p>Email: {user.email}</p>
    </div>
  );
}

export default UserProfile;
```

---

### Example 3: Combining Context and Custom Hook

You can make a custom hook for easier context usage.

```javascript
// In ThemeContext.js
import React, { createContext, useState, useContext } from 'react';

const ThemeContext = createContext();

export function ThemeProvider({ children }) {
  const [theme, setTheme] = useState('light');
  const toggleTheme = () => setTheme(theme === 'light' ? 'dark' : 'light');
  return (
    <ThemeContext.Provider value={{ theme, toggleTheme }}>
      {children}
    </ThemeContext.Provider>
  );
}

// Custom hook for using theme context
export function useTheme() {
  return useContext(ThemeContext);
}
```

Then, in any component:

```javascript
import React from 'react';
import { useTheme } from './ThemeContext';

function ThemeSwitcher() {
  const { theme, toggleTheme } = useTheme();
  // ...same as before
}
```

---

## 3. DETAILED EXERCISES SECTION

---

### Exercise 1: Building a Theme Context

**Difficulty:** Beginner  
**Estimated Time:** 15-20 minutes  
**Objective:** Share a theme state (light/dark) across multiple components using Context and useContext.

**Description:**  
In this exercise, you’ll create a simple theme switcher using React Context. You’ll make a provider to manage the state, and two components: one to toggle the theme and another to display the current theme. This will help you understand sharing state across components without prop drilling.

**Instructions:**

1. **Create a `ThemeContext.js` file:**  
   - Use `React.createContext()` to create a context.
   - Build a provider component that manages a `theme` state (`'light'` or `'dark'`) and a `toggleTheme` function to switch themes.

2. **Wrap your App with the Provider:**  
   - Import your provider in `App.js` and wrap your main app content inside it.

3. **Create two components:**  
   - `ThemeDisplay`: Shows the current theme.
   - `ThemeToggle`: Has a button to switch themes.

4. **In each component, use `useContext` to access the theme and toggle function.**

**Expected Outcome:**  
You should be able to toggle the theme by clicking a button, and see the current theme update in both components, no matter where they are in the tree.

**Hints:**
- Make sure both components are children (direct or indirect) of the provider.
- Use `const { theme, toggleTheme } = useContext(ThemeContext);` to access values.

**Sample Solution/Approach:**

```javascript
// ThemeContext.js
import React, { createContext, useState } from 'react';
export const ThemeContext = createContext();
export function ThemeProvider({ children }) {
  const [theme, setTheme] = useState('light');
  const toggleTheme = () => setTheme(theme === 'light' ? 'dark' : 'light');
  return (
    <ThemeContext.Provider value={{ theme, toggleTheme }}>
      {children}
    </ThemeContext.Provider>
  );
}
```

```javascript
// App.js
import React from 'react';
import { ThemeProvider } from './ThemeContext';
import ThemeDisplay from './ThemeDisplay';
import ThemeToggle from './ThemeToggle';

function App() {
  return (
    <ThemeProvider>
      <ThemeDisplay />
      <ThemeToggle />
    </ThemeProvider>
  );
}
```

```javascript
// ThemeDisplay.js
import React, { useContext } from 'react';
import { ThemeContext } from './ThemeContext';
function ThemeDisplay() {
  const { theme } = useContext(ThemeContext);
  return <p>Current theme: {theme}</p>;
}
export default ThemeDisplay;
```

```javascript
// ThemeToggle.js
import React, { useContext } from 'react';
import { ThemeContext } from './ThemeContext';
function ThemeToggle() {
  const { toggleTheme } = useContext(ThemeContext);
  return <button onClick={toggleTheme}>Toggle Theme</button>;
}
export default ThemeToggle;
```

**Real-World Application:**  
Many apps let users toggle a light/dark mode that affects the entire site. This pattern is used in apps like Twitter, Slack, and GitHub.

**Extension Challenge:**  
Style the app’s background and text color dynamically based on the current theme.

---

### Exercise 2: Creating a Custom Hook for Window Width

**Difficulty:** Beginner  
**Estimated Time:** 20-25 minutes  
**Objective:** Build and use a custom hook that tracks the current window width and responds to resizing.

**Description:**  
In this exercise, you’ll write a custom hook, `useWindowWidth`, that returns the current width of the browser window. You’ll use this hook in a component to display the width and update it as the user resizes the window. This will help you see how custom hooks can encapsulate reusable, stateful logic.

**Instructions:**

1. **Create a file called `useWindowWidth.js`.**
2. **Inside, write a function `useWindowWidth` that:**
   - Uses `useState` to store the width.
   - Uses `useEffect` to add an event listener for the window’s `resize` event.
   - Updates the state when the window is resized.
   - Cleans up the event listener when the component unmounts.

3. **Create a component `WindowWidthDisplay.js` that uses your hook and displays the current window width.**

4. **Import and use this component in your `App.js`.**

**Expected Outcome:**  
When you resize your browser window, the displayed width updates in real time.

**Hints:**
- Use `window.innerWidth` to get the current width.
- In `useEffect`, remember to return a cleanup function to remove the event listener.
- Use `addEventListener` and `removeEventListener`.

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
```

```javascript
// WindowWidthDisplay.js
import React from 'react';
import useWindowWidth from './useWindowWidth';

function WindowWidthDisplay() {
  const width = useWindowWidth();
  return <p>Window width: {width}px</p>;
}

export default WindowWidthDisplay;
```

**Real-World Application:**  
Responsive design often needs to know the window size (e.g., hiding menus, changing layouts). This hook can be reused everywhere in your app.

**Extension Challenge:**  
Modify the hook to also return the window’s height.

---

### Exercise 3: Reusing Context with a Custom Hook

**Difficulty:** Intermediate  
**Estimated Time:** 20-30 minutes  
**Objective:** Create a custom hook that encapsulates context logic for easier reuse.

**Description:**  
Now that you can create contexts and hooks, combine them by making a custom hook for your theme context. This will simplify using the context in any component, making your code cleaner and easier to maintain.

**Instructions:**

1. **Update your `ThemeContext.js`:**
   - Add a function `useTheme` that returns `useContext(ThemeContext)`.

2. **Refactor your `ThemeDisplay.js` and `ThemeToggle.js` components:**
   - Replace direct use of `useContext(ThemeContext)` with your new `useTheme` hook.

3. **Test that everything still works.**

**Expected Outcome:**  
Your components should look cleaner, importing and calling `useTheme()` to access theme state and functions.

**Hints:**
- Remember, custom hooks must start with "use".
- Export the `useTheme` function from your context file.

**Sample Solution/Approach:**

```javascript
// ThemeContext.js
import React, { createContext, useState, useContext } from 'react';
export const ThemeContext = createContext();
export function ThemeProvider({ children }) {
  const [theme, setTheme] = useState('light');
  const toggleTheme = () => setTheme(theme === 'light' ? 'dark' : 'light');
  return (
    <ThemeContext.Provider value={{ theme, toggleTheme }}>
      {children}
    </ThemeContext.Provider>
  );
}
// Custom hook for easy access
export function useTheme() {
  return useContext(ThemeContext);
}
```

```javascript
// ThemeDisplay.js
import React from 'react';
import { useTheme } from './ThemeContext';
function ThemeDisplay() {
  const { theme } = useTheme();
  return <p>Current theme: {theme}</p>;
}
```

```javascript
// ThemeToggle.js
import React from 'react';
import { useTheme } from './ThemeContext';
function ThemeToggle() {
  const { toggleTheme } = useTheme();
  return <button onClick={toggleTheme}>Toggle Theme</button>;
}
```

**Real-World Application:**  
Large codebases often contain many context consumers. Using custom hooks for context access standardizes and simplifies context usage throughout your app.

**Extension Challenge:**  
Add another value (e.g., a color or font size) to your context and update your hook and components to support it.

---

### Exercise 4: Custom Hook for API Data Fetching

**Difficulty:** Challenge  
**Estimated Time:** 30-40 minutes  
**Objective:** Build a reusable custom hook for fetching data from any API endpoint.

**Description:**  
Fetching data is a common requirement in apps. You’ll build a flexible custom hook, `useFetch`, that can fetch data from any URL and manage loading and error states. Then, use this hook to display data from a public API in a component.

**Instructions:**

1. **Create a file `useFetch.js`:**
   - Write a function `useFetch(url)` that:
     - Accepts a URL as a parameter.
     - Uses `useState` for `data`, `loading`, and `error`.
     - Uses `useEffect` to fetch data when the URL changes.
     - Sets loading to true when starting, and handles setting the data and error appropriately.

2. **Create a component `PostList.js`:**
   - Use your `useFetch` hook to fetch and display a list of posts from `https://jsonplaceholder.typicode.com/posts`.
   - Handle loading and error states in your UI.

3. **Import and use `PostList` in your app.**

**Expected Outcome:**  
Your app should fetch and display a list of post titles. While loading, it shows a loading message; if there’s an error, it shows an error message.

**Hints:**
- Use async/await inside useEffect, or chain `.then()` and `.catch()`.
- Be sure to handle the cleanup of fetches if the component unmounts early (advanced).

**Sample Solution/Approach:**

```javascript
// useFetch.js
import { useState, useEffect } from 'react';

function useFetch(url) {
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    setLoading(true);
    setError(null);
    fetch(url)
      .then(res => {
        if (!res.ok) throw new Error('Network error');
        return res.json();
      })
      .then(setData)
      .catch(setError)
      .finally(() => setLoading(false));
  }, [url]);

  return { data, loading, error };
}

export default useFetch;
```

```javascript
// PostList.js
import React from 'react';
import useFetch from './useFetch';

function PostList() {
  const { data, loading, error } = useFetch('https://jsonplaceholder.typicode.com/posts');
  if (loading) return <p>Loading...</p>;
  if (error) return <p>Error loading posts.</p>;
  return (
    <ul>
      {data.map(post => <li key={post.id}>{post.title}</li>)}
    </ul>
  );
}

export default PostList;
```

**Real-World Application:**  
Most apps fetch data from APIs—this pattern helps you reuse the fetching logic anywhere, for any endpoint.

**Extension Challenge:**  
Enhance the hook to accept fetch options (method, headers, etc.), or add the ability to refetch the data on demand.

---

## 4. Additional Resources for Further Learning

- [React Docs: Context](https://react.dev/reference/react/useContext)
- [React Docs: Custom Hooks](https://react.dev/reference/react/hooks#using-the-state-hook)
- [Kent C. Dodds: How to Use Context Effectively](https://

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Skill Level:** Beginner

---

### Exercise 2

📝 **Task:** Language:** English

---

### Exercise 3

📝 **Task:** How It Works:**

---

### Exercise 4

📝 **Task:** Use Cases:** User authentication info, theme settings (light/dark mode), application language, or any global state.

---

### Exercise 5

📝 **Task:** Why Use Custom Hooks?**

---

### Exercise 6

📝 **Task:** How to Create a Custom Hook:**

---

### Exercise 7

📝 **Task:** Example Use Cases:** Fetching data from APIs, form field management, toggling UI elements, subscribing to browser events, etc.

---

### Exercise 8

📝 **Task:** Step 1: Create a Context**

---

### Exercise 9

📝 **Task:** Step 2: Use the Provider in Your App**

---

### Exercise 10

📝 **Task:** Step 3: Consume the Context Using useContext**

---

### Exercise 11

📝 **Task:** Step 1: Write the Custom Hook**

---

### Exercise 12

📝 **Task:** Step 2: Use the Custom Hook in Components**

---

### Exercise 13

📝 **Task:** 

---

### Exercise 14

📝 **Task:** Difficulty:** Beginner

---

### Exercise 15

📝 **Task:** Estimated Time:** 15-20 minutes

---

### Exercise 16

📝 **Task:** Objective:** Share a theme state (light/dark) across multiple components using Context and useContext.

---

### Exercise 17

📝 **Task:** Description:**

---

### Exercise 18

📝 **Task:** Instructions:**

---

### Exercise 19

📝 **Task:** Use `React.createContext()` to create a context.

---

### Exercise 20

📝 **Task:** Build a provider component that manages a `theme` state (`'light'` or `'dark'`) and a `toggleTheme` function to switch themes.

---

### Exercise 21

📝 **Task:** Import your provider in `App.js` and wrap your main app content inside it.

---

### Exercise 22

📝 **Task:** `ThemeDisplay`: Shows the current theme.

---

### Exercise 23

📝 **Task:** `ThemeToggle`: Has a button to switch themes.

---

### Exercise 24

📝 **Task:** Expected Outcome:**

---

### Exercise 25

📝 **Task:** Hints:**

---

### Exercise 26

📝 **Task:** Make sure both components are children (direct or indirect) of the provider.

---

### Exercise 27

📝 **Task:** Use `const { theme, toggleTheme } = useContext(ThemeContext);` to access values.

---

### Exercise 28

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 29

📝 **Task:** Real-World Application:**

---

### Exercise 30

📝 **Task:** Extension Challenge:**

---

### Exercise 31

📝 **Task:** 

---

### Exercise 32

📝 **Task:** Difficulty:** Beginner

---

### Exercise 33

📝 **Task:** Estimated Time:** 20-25 minutes

---

### Exercise 34

📝 **Task:** Objective:** Build and use a custom hook that tracks the current window width and responds to resizing.

---

### Exercise 35

📝 **Task:** Description:**

---

### Exercise 36

📝 **Task:** Instructions:**

---

### Exercise 37

📝 **Task:** Uses `useState` to store the width.

---

### Exercise 38

📝 **Task:** Uses `useEffect` to add an event listener for the window’s `resize` event.

---

### Exercise 39

📝 **Task:** Updates the state when the window is resized.

---

### Exercise 40

📝 **Task:** Cleans up the event listener when the component unmounts.

---

### Exercise 41

📝 **Task:** Expected Outcome:**

---

### Exercise 42

📝 **Task:** Hints:**

---

### Exercise 43

📝 **Task:** Use `window.innerWidth` to get the current width.

---

### Exercise 44

📝 **Task:** In `useEffect`, remember to return a cleanup function to remove the event listener.

---

### Exercise 45

📝 **Task:** Use `addEventListener` and `removeEventListener`.

---

### Exercise 46

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 47

📝 **Task:** Real-World Application:**

---

### Exercise 48

📝 **Task:** Extension Challenge:**

---

### Exercise 49

📝 **Task:** 

---

### Exercise 50

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 51

📝 **Task:** Estimated Time:** 20-30 minutes

---

### Exercise 52

📝 **Task:** Objective:** Create a custom hook that encapsulates context logic for easier reuse.

---

### Exercise 53

📝 **Task:** Description:**

---

### Exercise 54

📝 **Task:** Instructions:**

---

### Exercise 55

📝 **Task:** Add a function `useTheme` that returns `useContext(ThemeContext)`.

---

### Exercise 56

📝 **Task:** Replace direct use of `useContext(ThemeContext)` with your new `useTheme` hook.

---

### Exercise 57

📝 **Task:** Expected Outcome:**

---

### Exercise 58

📝 **Task:** Hints:**

---

### Exercise 59

📝 **Task:** Remember, custom hooks must start with "use".

---

### Exercise 60

📝 **Task:** Export the `useTheme` function from your context file.

---

### Exercise 61

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 62

📝 **Task:** Real-World Application:**

---

### Exercise 63

📝 **Task:** Extension Challenge:**

---

### Exercise 64

📝 **Task:** 

---

### Exercise 65

📝 **Task:** Difficulty:** Challenge

---

### Exercise 66

📝 **Task:** Estimated Time:** 30-40 minutes

---

### Exercise 67

📝 **Task:** Objective:** Build a reusable custom hook for fetching data from any API endpoint.

---

### Exercise 68

📝 **Task:** Description:**

---

### Exercise 69

📝 **Task:** Instructions:**

---

### Exercise 70

📝 **Task:** Write a function `useFetch(url)` that:

---

### Exercise 71

📝 **Task:** Accepts a URL as a parameter.

---

### Exercise 72

📝 **Task:** Uses `useState` for `data`, `loading`, and `error`.

---

### Exercise 73

📝 **Task:** Uses `useEffect` to fetch data when the URL changes.

---

### Exercise 74

📝 **Task:** Sets loading to true when starting, and handles setting the data and error appropriately.

---

### Exercise 75

📝 **Task:** Use your `useFetch` hook to fetch and display a list of posts from `https://jsonplaceholder.typicode.com/posts`.

---

### Exercise 76

📝 **Task:** Handle loading and error states in your UI.

---

### Exercise 77

📝 **Task:** Expected Outcome:**

---

### Exercise 78

📝 **Task:** Hints:**

---

### Exercise 79

📝 **Task:** Use async/await inside useEffect, or chain `.then()` and `.catch()`.

---

### Exercise 80

📝 **Task:** Be sure to handle the cleanup of fetches if the component unmounts early (advanced).

---

### Exercise 81

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 82

📝 **Task:** Real-World Application:**

---

### Exercise 83

📝 **Task:** Extension Challenge:**

---

### Exercise 84

📝 **Task:** 

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React Docs: Context](https://react.dev/reference/react/useContext)
- [React Docs: Custom Hooks](https://react.dev/reference/react/hooks#using-the-state-hook)
- [Kent C. Dodds: How to Use Context Effectively](https://

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
