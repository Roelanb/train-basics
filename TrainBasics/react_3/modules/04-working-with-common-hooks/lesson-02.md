# Lesson 02: State Sharing with useContext

**Module:** Working with Common Hooks  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Explain context and its uses
- Implement useContext to share state

## 📚 Lesson Content

# Module: Working with Common Hooks  
## Lesson: State Sharing with useContext  
### Topic: React Hooks  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of Concepts

### What is Context in React?

React is designed to make building interactive user interfaces easy by breaking down UI into independent, reusable components. However, as your application grows, you may find that some data needs to be accessible by many different components at various levels of the component tree. Examples include the current authenticated user, UI theme (light/dark), or language settings.

Normally, React data flows downwards from parent to child via props. But when you need to pass data through many layers, it can become cumbersome and lead to what’s known as “prop drilling.” This is where **Context** comes in.

**Context** is a feature in React that allows you to share values (like state or functions) between components _without_ having to explicitly pass props through every level of the tree. Context provides a way to make certain data “global” for a tree of React components.

### How Does Context Work?

Context works in two steps:

1. **Create a Context**: Using `React.createContext()`, you create a Context object.
2. **Provide and Consume**:  
    - **Provider**: The `<Context.Provider>` component wraps part of your component tree and provides a value.
    - **Consumer**: Components inside this tree can access the context value using the `useContext` hook (or the older `<Context.Consumer>` component).

### What is useContext?

The `useContext` hook is a built-in React Hook introduced in React 16.8. It allows you to access the value of a context directly in your functional components. It’s much simpler and more readable than the older Consumer pattern.

**Syntax:**
```jsx
const value = useContext(MyContext);
```

- `MyContext` is the context object you created with `React.createContext()`.
- `value` is the current value supplied to the nearest `<MyContext.Provider>` above this component in the tree.

### Why Use useContext for State Sharing?

- **Avoids Prop Drilling**: Share data easily with any component, no matter how deep.
- **Centralizes State**: Useful for global state, such as user authentication, themes, or language.
- **Improves Maintainability**: Reduces boilerplate code and makes your codebase cleaner.

### Common Use Cases for useContext

- Theming (dark/light mode)
- User authentication (current user info)
- Language/localization
- Settings/preferences
- Shopping cart state in e-commerce
- Centralized error or notification handling

### How to Implement useContext

**Step 1: Create a context**
```jsx
const MyContext = React.createContext(defaultValue);
```

**Step 2: Provide the context value**
```jsx
<MyContext.Provider value={/* your value */}>
  {/* children */}
</MyContext.Provider>
```

**Step 3: Consume the context in a child component**
```jsx
const value = useContext(MyContext);
```

This allows the child component to access whatever value is provided by the nearest Provider.

### Example Flow

Suppose you want to share a theme (light/dark) throughout your app:

1. Create a ThemeContext.
2. Place a ThemeProvider at the top of your app, providing the current theme and a function to toggle it.
3. In any component (even deeply nested), use `useContext(ThemeContext)` to read or update the theme.

**Note:** If no Provider is found above, the context returns the default value.

### Limitations and Best Practices

- Context is best for **global state**. For component-specific state, keep using `useState`.
- Avoid overusing context for every piece of state — it can lead to unnecessary re-renders.
- For complex state logic or large apps, consider combining context with reducers (`useReducer`) or using state management libraries.

---

## 2. Step-by-Step Example

Let’s walk through a simple example: **A theme toggler**.

### 1. Create the Context

```jsx
import React, { createContext, useState, useContext } from 'react';

// 1. Create a context object
const ThemeContext = createContext();
```

### 2. Create a Provider Component

```jsx
// 2. Create a provider component
function ThemeProvider({ children }) {
  const [theme, setTheme] = useState('light');

  const toggleTheme = () =>
    setTheme((curr) => (curr === 'light' ? 'dark' : 'light'));

  // The value can be any data: object, array, primitive, etc.
  return (
    <ThemeContext.Provider value={{ theme, toggleTheme }}>
      {children}
    </ThemeContext.Provider>
  );
}
```

### 3. Use the Provider in Your App

```jsx
function App() {
  return (
    <ThemeProvider>
      <Toolbar />
    </ThemeProvider>
  );
}
```

### 4. Consume Context in Child Components

```jsx
function Toolbar() {
  return (
    <div>
      <ThemeButton />
    </div>
  );
}

function ThemeButton() {
  // 3. Consume the context
  const { theme, toggleTheme } = useContext(ThemeContext);

  return (
    <button
      onClick={toggleTheme}
      style={{
        background: theme === 'light' ? '#fff' : '#222',
        color: theme === 'light' ? '#222' : '#fff',
      }}
    >
      Current theme: {theme}
    </button>
  );
}
```

**How it works:**  
- The `ThemeProvider` wraps the app and provides the `theme` state and `toggleTheme` function.
- Any component inside (like `ThemeButton`) can use `useContext(ThemeContext)` to access and change the theme.

---

## 3. Detailed Exercises Section

---

### Exercise 1: Creating and Using a Simple Context

**Difficulty:** Beginner  
**Estimated Time:** 15 minutes  
**Objective:** Understand how to create a context, provide a value, and consume it in a child component.

**Description:**  
You’ll create a simple context to store a user’s name. You’ll then use this context to display the user’s name in a nested child component, without passing it through props. This exercise demonstrates the basic steps of context usage.

**Instructions:**
1. Create a new context called `UserContext` using `React.createContext()`.
2. Create a `UserProvider` component that uses `useState` to store a username (e.g., "Alice") and provides it via `UserContext.Provider`.
3. In your main `App` component, wrap its children with `UserProvider`.
4. Inside a nested component (e.g., `Profile`), use the `useContext` hook to access the username and display it (e.g., "Welcome, Alice!").

**Expected Outcome:**  
The page shows “Welcome, Alice!” without passing the username as a prop to the `Profile` component.

**Hints:**
- Remember to import `useContext` from React in your child component.
- The `value` prop of the Provider can be an object, so you can provide more than just the username if needed.

**Sample Solution/Approach:**
```jsx
// UserContext.js
import React, { createContext, useState, useContext } from 'react';

const UserContext = createContext();

function UserProvider({ children }) {
  const [username] = useState('Alice');
  return (
    <UserContext.Provider value={{ username }}>
      {children}
    </UserContext.Provider>
  );
}

function Profile() {
  const { username } = useContext(UserContext);
  return <h2>Welcome, {username}!</h2>;
}

function App() {
  return (
    <UserProvider>
      <Profile />
    </UserProvider>
  );
}

export default App;
```

**Real-World Application:**  
User information (e.g., profile name or email) is often needed throughout an app for personalized greetings or account management.

**Extension Challenge:**  
Add a button to change the username and show that the change is reflected app-wide.

---

### Exercise 2: Sharing and Updating State via Context

**Difficulty:** Intermediate  
**Estimated Time:** 20 minutes  
**Objective:** Learn how to share and update state across components using context and the `useContext` hook.

**Description:**  
You’ll extend the previous example to allow updating the shared state. Build a “Counter” app where multiple components can display and update the same counter value, demonstrating real-time state sharing.

**Instructions:**
1. Create a new context called `CounterContext`.
2. Build a `CounterProvider` component that holds a `count` state and a function to increment it.
3. Create two components: `DisplayCounter` (shows the current count) and `IncrementButton` (button to add 1).
4. Both components should use the `useContext(CounterContext)` hook to access and use the shared state.
5. Wrap both components in `CounterProvider` in `App`.

**Expected Outcome:**  
When the button is clicked, the displayed count updates instantly in all components using the context.

**Hints:**
- The context value should be an object with both `count` and `increment` function.
- You can use `useState` inside the provider.

**Sample Solution/Approach:**
```jsx
const CounterContext = React.createContext();

function CounterProvider({ children }) {
  const [count, setCount] = React.useState(0);
  const increment = () => setCount(c => c + 1);

  return (
    <CounterContext.Provider value={{ count, increment }}>
      {children}
    </CounterContext.Provider>
  );
}

function DisplayCounter() {
  const { count } = React.useContext(CounterContext);
  return <p>Current count: {count}</p>;
}

function IncrementButton() {
  const { increment } = React.useContext(CounterContext);
  return <button onClick={increment}>Add 1</button>;
}

function App() {
  return (
    <CounterProvider>
      <DisplayCounter />
      <IncrementButton />
    </CounterProvider>
  );
}
```

**Real-World Application:**  
Shopping cart totals, notification counts, or any shared value that needs to be updated from different places.

**Extension Challenge:**  
Add a “Reset” button that sets the counter back to 0.

---

### Exercise 3: Building a Theme Switcher with useContext

**Difficulty:** Intermediate  
**Estimated Time:** 25 minutes  
**Objective:** Apply context to manage application-wide themes and update components dynamically.

**Description:**  
You’ll create a simple theme switcher (light/dark mode) using context. This will involve toggling the theme and updating the UI colors across different components.

**Instructions:**
1. Create a `ThemeContext` and a `ThemeProvider` that holds a theme state (`'light'` or `'dark'`) and a function to toggle it.
2. Build two components: `ThemeStatus` (displays current theme) and `ThemeToggleButton` (button to switch themes).
3. Both components should consume the theme context.
4. Apply different background or text colors based on the current theme.
5. Wrap your components with `ThemeProvider` in `App`.

**Expected Outcome:**  
Clicking the toggle button switches the theme and updates the UI colors accordingly in all components.

**Hints:**
- Use a simple ternary operator to switch between ‘light’ and ‘dark’.
- Use inline styles or CSS classes to change colors based on the theme.

**Sample Solution/Approach:**
```jsx
const ThemeContext = React.createContext();

function ThemeProvider({ children }) {
  const [theme, setTheme] = React.useState('light');
  const toggleTheme = () =>
    setTheme((curr) => (curr === 'light' ? 'dark' : 'light'));
  return (
    <ThemeContext.Provider value={{ theme, toggleTheme }}>
      {children}
    </ThemeContext.Provider>
  );
}

function ThemeStatus() {
  const { theme } = React.useContext(ThemeContext);
  return <div>Current theme: {theme}</div>;
}

function ThemeToggleButton() {
  const { toggleTheme, theme } = React.useContext(ThemeContext);
  return (
    <button
      onClick={toggleTheme}
      style={{
        background: theme === 'light' ? '#fff' : '#222',
        color: theme === 'light' ? '#222' : '#fff',
      }}
    >
      Toggle Theme
    </button>
  );
}

function App() {
  return (
    <ThemeProvider>
      <ThemeStatus />
      <ThemeToggleButton />
    </ThemeProvider>
  );
}
```

**Real-World Application:**  
Most modern apps allow users to switch between light and dark modes for accessibility and user preference.

**Extension Challenge:**  
Add a third theme (e.g., ‘solarized’) and update the provider and components to support it.

---

### Exercise 4: Consuming Context Deeply Nested in the Component Tree

**Difficulty:** Challenge  
**Estimated Time:** 30 minutes  
**Objective:** Demonstrate how context allows access to shared state from deeply nested components, eliminating the need for prop drilling.

**Description:**  
You’ll create a “language selector” app that allows users to choose an app language (English or Spanish). The current language will be displayed and used in a component that’s several levels deep in the component tree.

**Instructions:**
1. Create a `LanguageContext` and a `LanguageProvider` with a `language` state and a function to update it.
2. In the top-level component, add a language selector UI (e.g., dropdown or buttons) to change the language using the provider.
3. Create several nested components (e.g., `Parent` -> `Child` -> `Grandchild`).
4. In the deepest component (`Grandchild`), consume the language context and display a greeting in the selected language (“Hello” or “Hola”).
5. Ensure that changing the language at the top updates all relevant components.

**Expected Outcome:**  
Selecting a different language updates the greeting in the deeply nested component.

**Hints:**
- Pass context value as `{ language, setLanguage }` for flexibility.
- Use a select or button group for the language picker.

**Sample Solution/Approach:**
```jsx
const LanguageContext = React.createContext();

function LanguageProvider({ children }) {
  const [language, setLanguage] = React.useState('en');
  return (
    <LanguageContext.Provider value={{ language, setLanguage }}>
      {children}
    </LanguageContext.Provider>
  );
}

function LanguageSelector() {
  const { language, setLanguage } = React.useContext(LanguageContext);
  return (
    <select value={language} onChange={e => setLanguage(e.target.value)}>
      <option value="en">English</option>
      <option value="es">Spanish</option>
    </select>
  );
}

function Grandchild() {
  const { language } = React.useContext(LanguageContext);
  return <p>{language === 'en' ? 'Hello' : 'Hola'}</p>;
}

function Child() {
  return <Grandchild />;
}

function Parent() {
  return <Child />;
}

function App() {
  return (
    <LanguageProvider>
      <LanguageSelector />
      <Parent />
    </LanguageProvider>
  );
}
```

**Real-World Application:**  
Internationalization/localization, where UI text must adapt to the user’s preferred language, often requiring deep state access.

**Extension Challenge:**  
Add a third language (e.g., French) and update the greetings accordingly.

---

## 4. Additional Resources for Further Learning

- [React Official Docs: Context](https://reactjs.org/docs/context.html)
- [React Official Docs: useContext](https://reactjs.org/docs/hooks-reference.html#usecontext)
- [Kent C. Dodds: How to Use React Context Effectively](https://kentcdodds.com/blog/how-to-use-react-context-effectively)
- [Blog: When to Use Context in React](https://medium.com/swlh/when-to-use-react-context-898c9e5e1f07)
- [YouTube: React useContext Hook Tutorial](https://www.youtube.com/watch?v=5LrDIWkK_Bc)
- [React Patterns: Context](https://reactpatterns.com/#context)

---

## 5. Key Takeaways and Summary

- **Context** is a powerful React feature for sharing state/data globally without prop drilling.
- The `useContext` hook makes it easy to access context values in functional components.
- Context is ideal for sharing global data such as themes, authentication, and language settings.
- To use context:
  1. Create a context with `React.createContext()`
  2. Provide a value using a Provider at a high level
  3. Consume it in any child component with `useContext`
- Overusing context for all state is not recommended; use it for truly global needs.
- Context and `useContext` simplify code, improve maintainability, and enhance scalability in React apps.

**Practice and experimentation are key to mastering context and `useContext`. Use the exercises to build your confidence and refer to additional resources for deeper learning.**

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Skill Level:** Beginner

---

### 🎯 Exercise 2

<details>
<summary><strong>Click to view exercise details</strong></summary>

Context** is a feature in React that allows you to share values (like state or functions) between components _without_ having to explicitly pass props through every level of the tree. Context provides a way to make certain data “global” for a tree of React components.

</details>

---

### Exercise 3

📝 **Task:** Syntax:**

---

### Exercise 4

📝 **Task:** Step 1: Create a context**

---

### Exercise 5

📝 **Task:** Step 2: Provide the context value**

---

### Exercise 6

📝 **Task:** Step 3: Consume the context in a child component**

---

### Exercise 7

📝 **Task:** Note:** If no Provider is found above, the context returns the default value.

---

### Exercise 8

📝 **Task:** Context is best for **global state**. For component-specific state, keep using `useState`.

---

### Exercise 9

📝 **Task:** Avoid overusing context for every piece of state — it can lead to unnecessary re-renders.

---

### Exercise 10

📝 **Task:** For complex state logic or large apps, consider combining context with reducers (`useReducer`) or using state management libraries.

---

### Exercise 11

📝 **Task:** 

---

### Exercise 12

📝 **Task:** How it works:**

---

### Exercise 13

📝 **Task:** The `ThemeProvider` wraps the app and provides the `theme` state and `toggleTheme` function.

---

### Exercise 14

📝 **Task:** Any component inside (like `ThemeButton`) can use `useContext(ThemeContext)` to access and change the theme.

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

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 19

📝 **Task:** Objective:** Understand how to create a context, provide a value, and consume it in a child component.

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

📝 **Task:** Remember to import `useContext` from React in your child component.

---

### Exercise 25

📝 **Task:** The `value` prop of the Provider can be an object, so you can provide more than just the username if needed.

---

### Exercise 26

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 27

📝 **Task:** Real-World Application:**

---

### Exercise 28

📝 **Task:** Extension Challenge:**

---

### Exercise 29

📝 **Task:** 

---

### Exercise 30

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 31

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 32

📝 **Task:** Objective:** Learn how to share and update state across components using context and the `useContext` hook.

---

### Exercise 33

📝 **Task:** Description:**

---

### Exercise 34

📝 **Task:** Instructions:**

---

### Exercise 35

📝 **Task:** Expected Outcome:**

---

### Exercise 36

📝 **Task:** Hints:**

---

### Exercise 37

📝 **Task:** The context value should be an object with both `count` and `increment` function.

---

### Exercise 38

📝 **Task:** You can use `useState` inside the provider.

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

📝 **Task:** Estimated Time:** 25 minutes

---

### Exercise 45

📝 **Task:** Objective:** Apply context to manage application-wide themes and update components dynamically.

---

### Exercise 46

📝 **Task:** Description:**

---

### Exercise 47

📝 **Task:** Instructions:**

---

### Exercise 48

📝 **Task:** Expected Outcome:**

---

### Exercise 49

📝 **Task:** Hints:**

---

### Exercise 50

📝 **Task:** Use a simple ternary operator to switch between ‘light’ and ‘dark’.

---

### Exercise 51

📝 **Task:** Use inline styles or CSS classes to change colors based on the theme.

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

📝 **Task:** Difficulty:** Challenge

---

### Exercise 56

📝 **Task:** Estimated Time:** 30 minutes

---

### Exercise 57

📝 **Task:** Objective:** Demonstrate how context allows access to shared state from deeply nested components, eliminating the need for prop drilling.

---

### Exercise 58

📝 **Task:** Description:**

---

### Exercise 59

📝 **Task:** Instructions:**

---

### Exercise 60

📝 **Task:** Expected Outcome:**

---

### Exercise 61

📝 **Task:** Hints:**

---

### Exercise 62

📝 **Task:** Pass context value as `{ language, setLanguage }` for flexibility.

---

### Exercise 63

📝 **Task:** Use a select or button group for the language picker.

---

### Exercise 64

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 65

📝 **Task:** Real-World Application:**

---

### Exercise 66

📝 **Task:** Extension Challenge:**

---

### Exercise 67

📝 **Task:** 

---

### Exercise 68

📝 **Task:** Practice and experimentation are key to mastering context and `useContext`. Use the exercises to build your confidence and refer to additional resources for deeper learning.**

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- Settings/preferences
- Shopping cart state in e-commerce
- Centralized error or notification handling
- 
- [React Official Docs: Context](https://reactjs.org/docs/context.html)
- [React Official Docs: useContext](https://reactjs.org/docs/hooks-reference.html#usecontext)
- [Kent C. Dodds: How to Use React Context Effectively](https://kentcdodds.com/blog/how-to-use-react-context-effectively)
- [Blog: When to Use Context in React](https://medium.com/swlh/when-to-use-react-context-898c9e5e1f07)
- [YouTube: React useContext Hook Tutorial](https://www.youtube.com/watch?v=5LrDIWkK_Bc)
- [React Patterns: Context](https://reactpatterns.com/#context)
- 
- **Context** is a powerful React feature for sharing state/data globally without prop drilling.
- The `useContext` hook makes it easy to access context values in functional components.
- Context is ideal for sharing global data such as themes, authentication, and language settings.
- To use context:
- Overusing context for all state is not recommended; use it for truly global needs.
- Context and `useContext` simplify code, improve maintainability, and enhance scalability in React apps.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
