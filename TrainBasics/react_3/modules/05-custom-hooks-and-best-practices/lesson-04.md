# Lesson 04: Practical Exercise: useLocalStorage Hook

**Module:** Custom Hooks and Best Practices  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Build and use a custom hook for localStorage
- Persist component state across page reloads

## 📚 Lesson Content

# Module: Custom Hooks and Best Practices  
## Lesson: Practical Exercise: useLocalStorage Hook  
### Topic: React Hooks  
**Skill Level:** Beginner  
**Language:** English  

---

## 1. Comprehensive Explanation of the Concepts

### What Are React Hooks?

React Hooks are special functions introduced in React 16.8 that let you “hook into” React state and lifecycle features from function components. The most commonly used built-in hooks are `useState`, `useEffect`, and `useContext`. They allow you to manage state, perform side effects, and share logic without writing class components.

### What Are Custom Hooks?

Custom Hooks are JavaScript functions whose names start with “use” and that may call other hooks. They let you extract component logic into reusable functions. Custom hooks make your code more modular, readable, and easier to maintain by sharing logic across multiple components.

For example, if you find yourself copying and pasting the same stateful logic (like data fetching, or syncing with localStorage) into different components, you can wrap that logic in a custom hook.

### Why Use localStorage in React?

When you refresh a web page, all in-memory state in your React components is lost. Sometimes you want certain data (like user preferences, form inputs, or a to-do list) to persist even after a reload. The browser’s `localStorage` API provides a way to store key-value data in the user's browser that persists across page reloads and even browser restarts.

### The Problem

By default, when you use `useState` in React, your state will reset if the user refreshes the page. But if you want to persist that state, you need to sync it with an external store, like `localStorage`.

### The Solution: useLocalStorage Custom Hook

A `useLocalStorage` hook combines the power of React’s state management (`useState`) with the browser’s `localStorage` API. It automatically synchronizes a state variable to `localStorage` — so when your component mounts, it initializes state from storage; when the state changes, it writes the new value back to storage.

#### How does it work?

- When the hook is first used, it checks if a value for the given key exists in localStorage.
- If it does, it uses that value as the initial state.
- If not, it uses a provided default value.
- When the state changes, the hook updates the value in localStorage as well.

This pattern makes it easy to persist state across reloads with minimal extra code.

### Best Practices for Custom Hooks

- **Prefix with "use":** Always name your custom hooks starting with "use" (e.g., `useLocalStorage`) so React can enforce the rules of hooks.
- **Keep them generic:** Make your custom hooks flexible and reusable by accepting arguments and returning values.
- **Encapsulate logic:** Only put logic specific to the concern (like localStorage syncing) inside the hook.
- **Document usage:** Provide clear documentation and usage examples for your custom hooks.
- **Test and handle errors:** Make sure your custom hooks handle edge cases (e.g., localStorage being unavailable, or JSON parse errors).

### Real-World Use Cases for useLocalStorage

- Saving theme preferences (dark/light mode)
- Persisting shopping cart items
- Remembering form input values
- Saving authentication tokens (with care)
- Storing user settings

By learning to write and use a `useLocalStorage` hook, you’ll unlock a powerful pattern for building user-friendly web applications that remember user choices and data.

---

## 2. Step-by-Step Examples with Code

### Step 1: Basic useState (No Persistence)

```jsx
import React, { useState } from "react";

function Counter() {
  const [count, setCount] = useState(0);

  return (
    <div>
      <p>Count is: {count}</p>
      <button onClick={() => setCount(count + 1)}>Increment</button>
    </div>
  );
}
```

**Problem:** If you reload the page, `count` resets to 0.

---

### Step 2: Creating useLocalStorage Hook

Let's build a simple custom hook that persists state to localStorage.

```jsx
import { useState, useEffect } from "react";

function useLocalStorage(key, initialValue) {
  // Get from localStorage, or use initialValue
  const [storedValue, setStoredValue] = useState(() => {
    try {
      const item = window.localStorage.getItem(key);
      return item !== null ? JSON.parse(item) : initialValue;
    } catch (error) {
      console.error(error);
      return initialValue;
    }
  });

  // Update localStorage whenever storedValue changes
  useEffect(() => {
    try {
      window.localStorage.setItem(key, JSON.stringify(storedValue));
    } catch (error) {
      console.error(error);
    }
  }, [key, storedValue]);

  return [storedValue, setStoredValue];
}
```

---

### Step 3: Using useLocalStorage in a Component

```jsx
function PersistentCounter() {
  const [count, setCount] = useLocalStorage("my-counter", 0);

  return (
    <div>
      <p>Count is: {count}</p>
      <button onClick={() => setCount(count + 1)}>Increment</button>
      <button onClick={() => setCount(0)}>Reset</button>
    </div>
  );
}
```

**Now, when you reload the page, your counter state is remembered!**

---

### Step 4: Handling Complex Data (e.g., Arrays)

You can use the hook with arrays or objects, as JSON.stringify/parse can handle them.

```jsx
function TodoList() {
  const [todos, setTodos] = useLocalStorage("todos", []);

  const addTodo = todo => setTodos([...todos, todo]);

  // ...rest of component
}
```

---

## 3. DETAILED EXERCISES SECTION

---

### Exercise 1: Persisting a Simple Counter

**Difficulty:** Beginner  
**Estimated Time:** 10 minutes  
**Objective:** Build a counter component whose state persists across page reloads using the `useLocalStorage` hook.

**Description:**  
Many apps need to remember simple values across reloads, like a counter or a score. In this exercise, you will refactor a basic counter to use the `useLocalStorage` hook, so the count remains after the page is refreshed.

**Instructions:**
1. Copy the provided `useLocalStorage` hook code into a file named `useLocalStorage.js`.
2. In a new component named `PersistentCounter`, import `useLocalStorage`.
3. Use `useLocalStorage` to create a state variable called `count` with the key `"counter"` and initial value `0`.
4. Render the current count and buttons to increment and reset the count.
5. Test your component: increment the counter, reload the page, and verify that the value persists.

**Expected Outcome:**  
The counter value should stay the same even after you refresh the page.

**Hints:**  
- Remember to import the hook correctly: `import useLocalStorage from './useLocalStorage';`
- The hook returns an array: `[value, setValue]`.

**Sample Solution/Approach:**
```jsx
import useLocalStorage from "./useLocalStorage";

function PersistentCounter() {
  const [count, setCount] = useLocalStorage("counter", 0);

  return (
    <div>
      <p>Count: {count}</p>
      <button onClick={() => setCount(count + 1)}>Increment</button>
      <button onClick={() => setCount(0)}>Reset</button>
    </div>
  );
}
```

**Real-World Application:**  
This pattern is used in games, quizzes, or productivity apps where users’ progress or settings need to be retained across sessions.

**Extension Challenge:**  
Add a “Decrement” button and ensure the value doesn't go below `0`.

---

### Exercise 2: Persisting a To-Do List

**Difficulty:** Intermediate  
**Estimated Time:** 20 minutes  
**Objective:** Use the `useLocalStorage` hook to persist a to-do list array across page reloads.

**Description:**  
Many productivity apps need to remember lists of items. In this exercise, you’ll create a simple to-do list where items are stored in localStorage using your custom hook.

**Instructions:**
1. Use the `useLocalStorage` hook to initialize a `todos` state variable as an empty array.
2. Create an input field and a button to add new to-dos.
3. Display the list of to-dos, with each one rendered as a list item.
4. Allow users to remove a to-do by clicking a “Delete” button next to it.
5. Test that adding/removing items updates both the UI and persists after a page reload.

**Expected Outcome:**  
The to-do list should keep its state even if the browser is refreshed.

**Hints:**  
- When adding a new to-do, create a new array: `[...todos, newTodo]`.
- To delete, filter out the item by index or id.

**Sample Solution/Approach:**
```jsx
import useLocalStorage from "./useLocalStorage";
import { useState } from "react";

function TodoList() {
  const [todos, setTodos] = useLocalStorage("todos", []);
  const [input, setInput] = useState("");

  const addTodo = () => {
    if (input.trim()) {
      setTodos([...todos, input]);
      setInput("");
    }
  };

  const removeTodo = idx => {
    setTodos(todos.filter((_, i) => i !== idx));
  };

  return (
    <div>
      <input value={input} onChange={e => setInput(e.target.value)} />
      <button onClick={addTodo}>Add</button>
      <ul>
        {todos.map((todo, idx) => (
          <li key={idx}>
            {todo} <button onClick={() => removeTodo(idx)}>Delete</button>
          </li>
        ))}
      </ul>
    </div>
  );
}
```

**Real-World Application:**  
To-do lists, shopping carts, and note-taking apps all use persistent arrays of data.

**Extension Challenge:**  
Add a “Clear All” button to remove all items from the to-do list and localStorage.

---

### Exercise 3: Creating a Theme Switcher

**Difficulty:** Intermediate  
**Estimated Time:** 15 minutes  
**Objective:** Use the `useLocalStorage` hook to persist the user’s theme preference (light or dark mode).

**Description:**  
Websites often let users choose between light and dark themes, and they should remember this preference across visits. In this exercise, you’ll build a simple theme switcher that remembers the user’s choice using localStorage.

**Instructions:**
1. Use the `useLocalStorage` hook to store a `theme` state variable, defaulting to `"light"`.
2. Render a button that toggles the theme between `"light"` and `"dark"`.
3. Apply different background and text colors based on the current theme.
4. Verify the theme persists after a page reload.

**Expected Outcome:**  
Switching the theme updates the UI and remembers the preference after reload.

**Hints:**  
- Use conditional rendering or inline styles to change colors.
- The toggle function can be: `setTheme(theme === "light" ? "dark" : "light")`.

**Sample Solution/Approach:**
```jsx
import useLocalStorage from "./useLocalStorage";

function ThemeSwitcher() {
  const [theme, setTheme] = useLocalStorage("theme", "light");

  const styles = {
    background: theme === "dark" ? "#222" : "#fff",
    color: theme === "dark" ? "#fff" : "#222",
    minHeight: "100vh",
    padding: "2rem"
  };

  return (
    <div style={styles}>
      <p>Current theme: {theme}</p>
      <button onClick={() => setTheme(theme === "light" ? "dark" : "light")}>
        Toggle Theme
      </button>
    </div>
  );
}
```

**Real-World Application:**  
Theme switching is common in blogs, dashboards, and productivity tools.

**Extension Challenge:**  
Sync the theme with the system color scheme (optional, advanced).

---

### Exercise 4: Handling JSON Parse Errors

**Difficulty:** Challenge  
**Estimated Time:** 20 minutes  
**Objective:** Make your `useLocalStorage` hook robust against invalid JSON or unavailable localStorage.

**Description:**  
Sometimes, localStorage might contain invalid data (e.g., if a user manually edits it), or it might be unavailable due to browser settings. In this exercise, you’ll update the hook to handle these situations gracefully.

**Instructions:**
1. Modify the `useLocalStorage` hook to:
   - Return the `initialValue` if JSON parsing fails or if localStorage is unavailable.
   - Optionally, log a warning in the console if such an error occurs.
2. Test your hook by manually editing localStorage to an invalid value and refreshing your app.

**Expected Outcome:**  
The app doesn’t crash and uses the default value if storage is corrupted.

**Hints:**  
- Use `try...catch` around `JSON.parse` and `window.localStorage.getItem`.
- Return the `initialValue` in the catch block.

**Sample Solution/Approach:**
```jsx
function useLocalStorage(key, initialValue) {
  const [storedValue, setStoredValue] = useState(() => {
    try {
      const item = window.localStorage.getItem(key);
      return item !== null ? JSON.parse(item) : initialValue;
    } catch (error) {
      console.warn("Invalid localStorage value for key:", key);
      return initialValue;
    }
  });

  useEffect(() => {
    try {
      window.localStorage.setItem(key, JSON.stringify(storedValue));
    } catch (error) {
      console.warn("Could not write to localStorage for key:", key);
    }
  }, [key, storedValue]);

  return [storedValue, setStoredValue];
}
```

**Real-World Application:**  
Robust error handling is essential for production apps, especially when dealing with external APIs or user-modifiable storage.

**Extension Challenge:**  
Show a user-friendly error message if localStorage is unavailable.

---

## 4. Additional Resources for Further Learning

- [React Docs: Hooks API Reference](https://react.dev/reference/react)
- [React Docs: Building Your Own Hooks](https://react.dev/learn/reusing-logic-with-custom-hooks)
- [MDN Web Docs: Window.localStorage](https://developer.mozilla.org/en-US/docs/Web/API/Window/localStorage)
- [Kent C. Dodds: Stop using localStorage directly and create a custom hook instead!](https://kentcdodds.com/blog/use-local-storage)
- [usehooks.com: useLocalStorage](https://usehooks.com/useLocalStorage/)

---

## 5. Key Takeaways and Summary

- **Custom Hooks** allow you to extract and share stateful logic between components in React.
- **localStorage** is a browser API for persisting key-value data across page reloads and browser sessions.
- A **useLocalStorage** custom hook combines React’s `useState` and `useEffect` to keep component state in sync with localStorage.
- This pattern is widely used for persisting user preferences, form data, and other important information.
- Well-designed custom hooks should be generic, handle errors gracefully, and improve code reusability.
- Mastering custom hooks like `useLocalStorage` empowers you to build more user-friendly, robust, and maintainable React applications.

---

**Keep experimenting with custom hooks, and try applying them to different use cases in your projects!**

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Skill Level:** Beginner

---

### Exercise 2

📝 **Task:** Language:** English

---

### Exercise 3

📝 **Task:** 

---

### Exercise 4

📝 **Task:** **Prefix with "use":** Always name your custom hooks starting with "use" (e.g., `useLocalStorage`) so React can enforce the rules of hooks.

---

### Exercise 5

📝 **Task:** **Keep them generic:** Make your custom hooks flexible and reusable by accepting arguments and returning values.

---

### Exercise 6

📝 **Task:** **Encapsulate logic:** Only put logic specific to the concern (like localStorage syncing) inside the hook.

---

### Exercise 7

📝 **Task:** **Document usage:** Provide clear documentation and usage examples for your custom hooks.

---

### Exercise 8

📝 **Task:** **Test and handle errors:** Make sure your custom hooks handle edge cases (e.g., localStorage being unavailable, or JSON parse errors).

---

### Exercise 9

📝 **Task:** Problem:** If you reload the page, `count` resets to 0.

---

### Exercise 10

📝 **Task:** Now, when you reload the page, your counter state is remembered!**

---

### Exercise 11

📝 **Task:** 

---

### Exercise 12

📝 **Task:** Difficulty:** Beginner

---

### Exercise 13

📝 **Task:** Estimated Time:** 10 minutes

---

### Exercise 14

📝 **Task:** Objective:** Build a counter component whose state persists across page reloads using the `useLocalStorage` hook.

---

### Exercise 15

📝 **Task:** Description:**

---

### Exercise 16

📝 **Task:** Instructions:**

---

### Exercise 17

📝 **Task:** Expected Outcome:**

---

### Exercise 18

📝 **Task:** Hints:**

---

### Exercise 19

📝 **Task:** Remember to import the hook correctly: `import useLocalStorage from './useLocalStorage';`

---

### Exercise 20

📝 **Task:** The hook returns an array: `[value, setValue]`.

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

📝 **Task:** 

---

### Exercise 25

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 26

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 27

📝 **Task:** Objective:** Use the `useLocalStorage` hook to persist a to-do list array across page reloads.

---

### Exercise 28

📝 **Task:** Description:**

---

### Exercise 29

📝 **Task:** Instructions:**

---

### Exercise 30

📝 **Task:** Expected Outcome:**

---

### Exercise 31

📝 **Task:** Hints:**

---

### Exercise 32

📝 **Task:** When adding a new to-do, create a new array: `[...todos, newTodo]`.

---

### Exercise 33

📝 **Task:** To delete, filter out the item by index or id.

---

### Exercise 34

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 35

📝 **Task:** Real-World Application:**

---

### Exercise 36

📝 **Task:** Extension Challenge:**

---

### Exercise 37

📝 **Task:** 

---

### Exercise 38

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 39

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 40

📝 **Task:** Objective:** Use the `useLocalStorage` hook to persist the user’s theme preference (light or dark mode).

---

### Exercise 41

📝 **Task:** Description:**

---

### Exercise 42

📝 **Task:** Instructions:**

---

### Exercise 43

📝 **Task:** Expected Outcome:**

---

### Exercise 44

📝 **Task:** Hints:**

---

### Exercise 45

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 46

📝 **Task:** Real-World Application:**

---

### Exercise 47

📝 **Task:** Extension Challenge:**

---

### Exercise 48

📝 **Task:** Difficulty:** Challenge

---

### Exercise 49

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 50

📝 **Task:** Objective:** Make your `useLocalStorage` hook robust against invalid JSON or unavailable localStorage.

---

### Exercise 51

📝 **Task:** Description:**

---

### Exercise 52

📝 **Task:** Instructions:**

---

### Exercise 53

📝 **Task:** Return the `initialValue` if JSON parsing fails or if localStorage is unavailable.

---

### Exercise 54

📝 **Task:** Optionally, log a warning in the console if such an error occurs.

---

### Exercise 55

📝 **Task:** Expected Outcome:**

---

### Exercise 56

📝 **Task:** Hints:**

---

### Exercise 57

📝 **Task:** Use `try...catch` around `JSON.parse` and `window.localStorage.getItem`.

---

### Exercise 58

📝 **Task:** Return the `initialValue` in the catch block.

---

### Exercise 59

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 60

📝 **Task:** Real-World Application:**

---

### Exercise 61

📝 **Task:** Extension Challenge:**

---

### Exercise 62

📝 **Task:** 

---

### Exercise 63

📝 **Task:** Keep experimenting with custom hooks, and try applying them to different use cases in your projects!**

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- When the hook is first used, it checks if a value for the given key exists in localStorage.
- If it does, it uses that value as the initial state.
- If not, it uses a provided default value.
- When the state changes, the hook updates the value in localStorage as well.
- Saving theme preferences (dark/light mode)
- Persisting shopping cart items
- Remembering form input values
- Saving authentication tokens (with care)
- Storing user settings
- 
- 
- 
- 
- 
- Use conditional rendering or inline styles to change colors.
- The toggle function can be: `setTheme(theme === "light" ? "dark" : "light")`.
- 
- [React Docs: Hooks API Reference](https://react.dev/reference/react)
- [React Docs: Building Your Own Hooks](https://react.dev/learn/reusing-logic-with-custom-hooks)
- [MDN Web Docs: Window.localStorage](https://developer.mozilla.org/en-US/docs/Web/API/Window/localStorage)
- [Kent C. Dodds: Stop using localStorage directly and create a custom hook instead!](https://kentcdodds.com/blog/use-local-storage)
- [usehooks.com: useLocalStorage](https://usehooks.com/useLocalStorage/)
- 
- **Custom Hooks** allow you to extract and share stateful logic between components in React.
- **localStorage** is a browser API for persisting key-value data across page reloads and browser sessions.
- A **useLocalStorage** custom hook combines React’s `useState` and `useEffect` to keep component state in sync with localStorage.
- This pattern is widely used for persisting user preferences, form data, and other important information.
- Well-designed custom hooks should be generic, handle errors gracefully, and improve code reusability.
- Mastering custom hooks like `useLocalStorage` empowers you to build more user-friendly, robust, and maintainable React applications.
- 

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
