# Lesson 04: Practical Exercise: Theme Toggler with Context

**Module:** Working with Common Hooks  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Build a light/dark theme toggler using useContext and useState
- Demonstrate state sharing across components

## 📚 Lesson Content

# Module: Working with Common Hooks  
## Lesson: Practical Exercise – Theme Toggler with Context  
### Topic: React Hooks  
#### Skill Level: Beginner  
---

## 1. Comprehensive Explanation of the Concepts

### Introduction

React is a powerful library for building user interfaces, and it shines when it comes to managing and sharing state across components. Two hooks—`useState` and `useContext`—are especially useful for state management and sharing data without prop drilling (passing props through many layers of components). In this lesson, you'll learn how to use these hooks to build a practical theme toggler that switches between light and dark modes across your application.

### useState: Managing Local State

The `useState` hook is the primary way to add state to functional components. It lets you declare a piece of state and a function to update it within your component.

**Example:**
```jsx
const [theme, setTheme] = useState('light');
```
Here, `theme` is the current state value, and `setTheme` is the function to update it.

### useContext: Sharing State Across Components

While `useState` is great for local component state, sometimes you need to share state across multiple, deeply nested components. This is where the React Context API comes in handy. `useContext` is a hook that allows any component to subscribe to context changes and access the shared value.

#### How Context Works

1. **Create a Context:** Use `React.createContext()` to create a context object.
2. **Provide the Context:** Use `<Context.Provider value={...}>` to wrap your component tree and supply the shared data.
3. **Consume the Context:** Use `useContext(MyContext)` inside any component to access the value.

### Why Use Context for a Theme Toggler?

A theme toggler is a common UI feature that lets users switch between light and dark themes. The selected theme should be accessible across the entire app—header, footer, buttons, and more. Instead of passing the theme prop through every component, you can use Context to provide the theme to any component that needs it, making your code cleaner and more maintainable.

### How State and Context Work Together

- **State (`useState`)**: Tracks the current theme (light or dark).
- **Context (`useContext`)**: Makes the theme and toggling function available to any component.

You’ll typically:
- Store the theme in a state variable (in a top-level component).
- Provide the theme and the toggle function via context.
- Consume the context in any component to apply the theme or trigger the toggle.

### Example Use Case

Imagine a blogging platform with a navigation bar, content area, and footer. Users can toggle between light and dark modes, and each part of the UI should update accordingly. Using Context, you can ensure all components respond to the theme change without cumbersome prop chains.

### Benefits

- **Centralized State Management:** Manage the theme in one place.
- **No Prop Drilling:** Avoid passing props through intermediate components.
- **Reusable:** Any component can access or update the theme.

---

## 2. Step-by-Step Examples with Code

### Step 1: Create a Theme Context

```jsx
import React, { createContext, useState, useContext } from 'react';

// 1. Create the context
const ThemeContext = createContext();

export default ThemeContext;
```

### Step 2: Build a Theme Provider Component

```jsx
export function ThemeProvider({ children }) {
  const [theme, setTheme] = useState('light');

  function toggleTheme() {
    setTheme((prevTheme) => (prevTheme === 'light' ? 'dark' : 'light'));
  }

  // Provide both theme and toggle function
  const value = { theme, toggleTheme };

  return (
    <ThemeContext.Provider value={value}>
      {children}
    </ThemeContext.Provider>
  );
}
```

### Step 3: Use the Theme in Child Components

```jsx
function ThemedButton() {
  const { theme, toggleTheme } = useContext(ThemeContext);

  const buttonStyle = {
    backgroundColor: theme === 'light' ? '#eee' : '#222',
    color: theme === 'light' ? '#222' : '#eee',
    padding: '10px 20px',
    border: 'none',
    borderRadius: '5px',
    cursor: 'pointer'
  };

  return (
    <button style={buttonStyle} onClick={toggleTheme}>
      Toggle Theme (Current: {theme})
    </button>
  );
}
```

### Step 4: Wrap Your App with the Provider

```jsx
import React from 'react';
import ReactDOM from 'react-dom';
import { ThemeProvider } from './ThemeContext';
import ThemedButton from './ThemedButton';

function App() {
  return (
    <ThemeProvider>
      <div>
        <h1>Welcome to the Theme Toggler App</h1>
        <ThemedButton />
      </div>
    </ThemeProvider>
  );
}

ReactDOM.render(<App />, document.getElementById('root'));
```

### Visual Flow

1. **ThemeProvider** holds the theme state and toggler function.
2. **ThemedButton** gets theme and function via `useContext`.
3. Clicking the button toggles the theme, and all components consuming context update.

---

## 3. DETAILED EXERCISES SECTION

---

### Exercise 1: Basic Theme Toggler Button

**Difficulty:** Beginner  
**Estimated Time:** 15 minutes  
**Objective:** Create a button that toggles between light and dark themes using Context and State.

**Description:**
You’ll build a simple theme toggler button. The button will display the current theme and change it when clicked. This is essential for understanding how to use `useState` and `useContext` together.

**Instructions:**
1. Create a new context called `ThemeContext`.
2. Build a `ThemeProvider` component:
   - Use `useState` to store a `theme` state with an initial value of `'light'`.
   - Add a `toggleTheme` function to switch between `'light'` and `'dark'`.
   - Provide both `theme` and `toggleTheme` via the context.
3. Create a `ThemeTogglerButton` component:
   - Use `useContext(ThemeContext)` to get `theme` and `toggleTheme`.
   - Render a button that shows the current theme and calls `toggleTheme` on click.
4. Wrap your `App` component with the `ThemeProvider` and render the button.

**Expected Outcome:**
Clicking the button toggles the theme between light and dark, and the button text updates to reflect the current theme.

**Hints:**
- Remember to wrap your entire app (or at least the part using the theme) with the `ThemeProvider`.
- Use a conditional to set the button label based on the current theme.

**Sample Solution/Approach:**
```jsx
// ThemeContext.js
import React, { createContext, useState } from 'react';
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
export default ThemeContext;

// ThemeTogglerButton.js
import React, { useContext } from 'react';
import ThemeContext from './ThemeContext';
export default function ThemeTogglerButton() {
  const { theme, toggleTheme } = useContext(ThemeContext);
  return (
    <button onClick={toggleTheme}>
      Switch to {theme === 'light' ? 'dark' : 'light'} theme (Current: {theme})
    </button>
  );
}

// App.js
import React from 'react';
import { ThemeProvider } from './ThemeContext';
import ThemeTogglerButton from './ThemeTogglerButton';
function App() {
  return (
    <ThemeProvider>
      <ThemeTogglerButton />
    </ThemeProvider>
  );
}
export default App;
```

**Real-World Application:**
This is the foundation for global theme toggling in modern apps, such as toggling night mode in productivity or social media apps.

**Extension Challenge:**
Style the button so that its background and text color also switch according to the theme.

---

### Exercise 2: Themed Layout with Shared State

**Difficulty:** Intermediate  
**Estimated Time:** 20 minutes  
**Objective:** Apply the theme to multiple components, demonstrating state sharing across the app.

**Description:**
Expand your theme toggler so that more than one component uses the current theme. Create a header and a main content area, both styled according to the theme. This exercise reinforces how context makes state accessible everywhere.

**Instructions:**
1. Reuse your existing `ThemeContext` and `ThemeProvider`.
2. Create a `Header` component that:
   - Gets the current theme from context.
   - Changes its background and text color based on the theme.
3. Create a `MainContent` component that:
   - Also uses the theme from context for its styling.
   - Shows some sample text.
4. Display the `ThemeTogglerButton`, `Header`, and `MainContent` in your app.
5. Ensure all components update styles when the theme is toggled.

**Expected Outcome:**
Toggling the theme updates the styles of all components consuming the theme, not just the button.

**Hints:**
- Use inline styles or CSS classes that react to the theme value.
- Each component should call `useContext(ThemeContext)` separately.

**Sample Solution/Approach:**
```jsx
// Header.js
import React, { useContext } from 'react';
import ThemeContext from './ThemeContext';
export default function Header() {
  const { theme } = useContext(ThemeContext);
  const style = {
    background: theme === 'light' ? '#f5f5f5' : '#333',
    color: theme === 'light' ? '#222' : '#eee',
    padding: '1rem'
  };
  return <header style={style}>My App Header</header>;
}

// MainContent.js
import React, { useContext } from 'react';
import ThemeContext from './ThemeContext';
export default function MainContent() {
  const { theme } = useContext(ThemeContext);
  const style = {
    background: theme === 'light' ? '#fff' : '#222',
    color: theme === 'light' ? '#222' : '#fff',
    padding: '2rem'
  };
  return <main style={style}>This is the main content area.</main>;
}

// App.js (update)
import Header from './Header';
import MainContent from './MainContent';
function App() {
  return (
    <ThemeProvider>
      <Header />
      <ThemeTogglerButton />
      <MainContent />
    </ThemeProvider>
  );
}
```

**Real-World Application:**
This demonstrates how global themes are implemented in large web apps, ensuring a consistent look and feel as users move between different sections.

**Extension Challenge:**
Add a footer that uses the theme, and try using CSS classes instead of inline styles.

---

### Exercise 3: Custom Theme Switcher with User Preferences

**Difficulty:** Challenge  
**Estimated Time:** 30+ minutes  
**Objective:** Extend the theme toggler to remember the user’s preference using localStorage, so the theme persists across reloads.

**Description:**
Modern apps remember user preferences, like theme selection, even after the browser is closed. In this exercise, you’ll enhance your theme toggler by saving the selected theme to localStorage and loading it on startup.

**Instructions:**
1. In your `ThemeProvider`, use `localStorage` to:
   - Check if a theme is saved when the component mounts.
   - If yes, use it as the initial theme; if not, default to `'light'`.
2. Update the `toggleTheme` function to save the new theme to localStorage each time it changes.
3. Test your app by toggling the theme, refreshing, and ensuring the selected theme persists.

**Expected Outcome:**
The app loads with the user’s previously selected theme even after a browser refresh.

**Hints:**
- Use `useEffect` to read from localStorage on mount.
- Remember to stringify and parse data correctly when using localStorage.
- `useEffect` can also be used to save the theme whenever it changes.

**Sample Solution/Approach:**
```jsx
import React, { createContext, useState, useEffect } from 'react';
const ThemeContext = createContext();
export function ThemeProvider({ children }) {
  const [theme, setTheme] = useState('light');
  // Load theme from localStorage
  useEffect(() => {
    const savedTheme = localStorage.getItem('theme');
    if (savedTheme) setTheme(savedTheme);
  }, []);
  // Save theme to localStorage when it changes
  useEffect(() => {
    localStorage.setItem('theme', theme);
  }, [theme]);
  const toggleTheme = () => setTheme(theme === 'light' ? 'dark' : 'light');
  return (
    <ThemeContext.Provider value={{ theme, toggleTheme }}>
      {children}
    </ThemeContext.Provider>
  );
}
export default ThemeContext;
```

**Real-World Application:**
Apps like Twitter, GitHub, and Gmail save user theme preferences across sessions for a better user experience.

**Extension Challenge:**
Add a third theme (e.g., 'system' or 'blue') and allow the user to choose from multiple options.

---

## 4. Additional Resources for Further Learning

- [React Documentation: Context](https://react.dev/reference/react/useContext)
- [React Documentation: useState](https://react.dev/reference/react/useState)
- [React Docs: Context Advanced Guide](https://react.dev/learn/passing-data-deeply-with-context)
- [MDN Web Docs: localStorage](https://developer.mozilla.org/en-US/docs/Web/API/Window/localStorage)
- [Building a Theme Switcher in React (freeCodeCamp)](https://www.freecodecamp.org/news/how-to-build-a-dark-mode-switcher-in-react/)
- [React Patterns – Context](https://reactpatterns.com/#context)

---

## 5. Key Takeaways and Summary

- **useState** is used to manage state within a component, such as the current theme.
- **useContext** allows sharing state and functions across many components without prop drilling.
- By combining useState and useContext, you can centralize state management and make your app scalable and maintainable.
- Building a theme toggler is a practical, real-world example of how these hooks work together.
- Context is ideal for global state like themes, authentication, or user settings.
- Enhancing your theme toggler with persistent storage (like localStorage) creates a better user experience.
- Applying these concepts prepares you to handle more complex state sharing and management in React applications.

---

**Next Steps:**  
Try extending your theme toggler with animations, multiple theme options, or integrating it into a larger project!

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** 

---

### Exercise 2

📝 **Task:** Example:**

---

### Exercise 3

📝 **Task:** **State (`useState`)**: Tracks the current theme (light or dark).

---

### Exercise 4

📝 **Task:** **Context (`useContext`)**: Makes the theme and toggling function available to any component.

---

### Exercise 5

📝 **Task:** Store the theme in a state variable (in a top-level component).

---

### Exercise 6

📝 **Task:** Provide the theme and the toggle function via context.

---

### Exercise 7

📝 **Task:** Consume the context in any component to apply the theme or trigger the toggle.

---

### Exercise 8

📝 **Task:** **Centralized State Management:** Manage the theme in one place.

---

### Exercise 9

📝 **Task:** **No Prop Drilling:** Avoid passing props through intermediate components.

---

### Exercise 10

📝 **Task:** **Reusable:** Any component can access or update the theme.

---

### Exercise 11

📝 **Task:** 

---

### Exercise 12

📝 **Task:** 

---

### Exercise 13

📝 **Task:** 

---

### Exercise 14

📝 **Task:** Difficulty:** Beginner

---

### Exercise 15

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 16

📝 **Task:** Objective:** Create a button that toggles between light and dark themes using Context and State.

---

### Exercise 17

📝 **Task:** Description:**

---

### Exercise 18

📝 **Task:** Instructions:**

---

### Exercise 19

📝 **Task:** Use `useState` to store a `theme` state with an initial value of `'light'`.

---

### Exercise 20

📝 **Task:** Add a `toggleTheme` function to switch between `'light'` and `'dark'`.

---

### Exercise 21

📝 **Task:** Provide both `theme` and `toggleTheme` via the context.

---

### Exercise 22

📝 **Task:** Use `useContext(ThemeContext)` to get `theme` and `toggleTheme`.

---

### Exercise 23

📝 **Task:** Render a button that shows the current theme and calls `toggleTheme` on click.

---

### Exercise 24

📝 **Task:** Expected Outcome:**

---

### Exercise 25

📝 **Task:** Hints:**

---

### Exercise 26

📝 **Task:** Remember to wrap your entire app (or at least the part using the theme) with the `ThemeProvider`.

---

### Exercise 27

📝 **Task:** Use a conditional to set the button label based on the current theme.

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

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 33

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 34

📝 **Task:** Objective:** Apply the theme to multiple components, demonstrating state sharing across the app.

---

### Exercise 35

📝 **Task:** Description:**

---

### Exercise 36

📝 **Task:** Instructions:**

---

### Exercise 37

📝 **Task:** Gets the current theme from context.

---

### Exercise 38

📝 **Task:** Changes its background and text color based on the theme.

---

### Exercise 39

📝 **Task:** Also uses the theme from context for its styling.

---

### Exercise 40

📝 **Task:** Shows some sample text.

---

### Exercise 41

📝 **Task:** Expected Outcome:**

---

### Exercise 42

📝 **Task:** Hints:**

---

### Exercise 43

📝 **Task:** Use inline styles or CSS classes that react to the theme value.

---

### Exercise 44

📝 **Task:** Each component should call `useContext(ThemeContext)` separately.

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

📝 **Task:** 

---

### Exercise 49

📝 **Task:** Difficulty:** Challenge

---

### Exercise 50

📝 **Task:** Estimated Time:** 30+ minutes

---

### Exercise 51

📝 **Task:** Objective:** Extend the theme toggler to remember the user’s preference using localStorage, so the theme persists across reloads.

---

### Exercise 52

📝 **Task:** Description:**

---

### Exercise 53

📝 **Task:** Instructions:**

---

### Exercise 54

📝 **Task:** Check if a theme is saved when the component mounts.

---

### Exercise 55

📝 **Task:** If yes, use it as the initial theme; if not, default to `'light'`.

---

### Exercise 56

📝 **Task:** Expected Outcome:**

---

### Exercise 57

📝 **Task:** Hints:**

---

### Exercise 58

📝 **Task:** Use `useEffect` to read from localStorage on mount.

---

### Exercise 59

📝 **Task:** Remember to stringify and parse data correctly when using localStorage.

---

### Exercise 60

📝 **Task:** `useEffect` can also be used to save the theme whenever it changes.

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

📝 **Task:** Next Steps:**

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- 
- [React Documentation: Context](https://react.dev/reference/react/useContext)
- [React Documentation: useState](https://react.dev/reference/react/useState)
- [React Docs: Context Advanced Guide](https://react.dev/learn/passing-data-deeply-with-context)
- [MDN Web Docs: localStorage](https://developer.mozilla.org/en-US/docs/Web/API/Window/localStorage)
- [Building a Theme Switcher in React (freeCodeCamp)](https://www.freecodecamp.org/news/how-to-build-a-dark-mode-switcher-in-react/)
- [React Patterns – Context](https://reactpatterns.com/#context)
- 
- **useState** is used to manage state within a component, such as the current theme.
- **useContext** allows sharing state and functions across many components without prop drilling.
- By combining useState and useContext, you can centralize state management and make your app scalable and maintainable.
- Building a theme toggler is a practical, real-world example of how these hooks work together.
- Context is ideal for global state like themes, authentication, or user settings.
- Enhancing your theme toggler with persistent storage (like localStorage) creates a better user experience.
- Applying these concepts prepares you to handle more complex state sharing and management in React applications.
- 

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
