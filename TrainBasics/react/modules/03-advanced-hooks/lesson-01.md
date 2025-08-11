# Lesson 01: useContext Hook

**Module:** Advanced Hooks  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Learn to manage and access global state using useContext
- Understand how context can simplify component structure

## 📚 Lesson Content

# Module: Advanced Hooks
## Lesson: useContext Hook

### Learning Objectives:
- Learn to manage and access global state using `useContext`.
- Understand how context can simplify component structure.

---

### 1. Comprehensive Explanation of Concepts

In React, managing state and passing data through a component tree can often become cumbersome, especially when you have deeply nested components. Traditionally, this problem was solved using "prop drilling" — passing props from a parent to a distant child through intermediaries that do not need the data. However, this method tends to be verbose and makes the components tightly coupled.

React introduced Context as a way to share values like these between components without having to explicitly pass a prop through every level of the tree. The `useContext` Hook makes it easier to access the data from the Context API, making your code cleaner and more maintainable.

#### What is Context?
Context provides a way to pass data through the component tree without having to pass props down manually at every level. In a typical React application, data is passed top-down (parent to child) via props, but such usage can be cumbersome for certain types of props (e.g., locale preference, UI theme) that are required by many components within an application.

#### The useContext Hook
`useContext` is a Hook that lets you subscribe to React context without introducing nesting in your component tree. It returns the current context value for that context. The context value is determined by the `value` prop of the nearest `<MyContext.Provider>` above the calling component in the tree.

#### Basic Usage of useContext
To see `useContext` in action, you first need a Context object. This is created by using `React.createContext()` and can be exported from a module to be used across your application.

```javascript
import React, { createContext, useContext } from 'react';

const ThemeContext = createContext('light');

const App = () => {
  return (
    <ThemeContext.Provider value="dark">
      <Toolbar />
    </ThemeContext.Provider>
  );
};

const Toolbar = () => {
  const theme = useContext(ThemeContext);
  return <div style={{ background: theme === 'dark' ? 'black' : 'white' }}>...</div>;
};
```

In this example, `ThemeContext.Provider` wraps the `Toolbar` component. Inside `Toolbar`, `useContext` is used to access the theme. The value of `theme` will be `"dark"` as provided by the nearest `Provider`.

### 2. Step-by-Step Examples with Code

**Example 1: Theme Switcher**

Let's build a simple theme switcher using `useContext`.

1. **Create a Context and Provider Component**
    ```javascript
    const ThemeContext = createContext();

    function ThemeProvider({ children }) {
        const [theme, setTheme] = useState('light');

        const toggleTheme = () => {
            setTheme((prevTheme) => (prevTheme === 'light' ? 'dark' : 'light'));
        };

        return (
            <ThemeContext.Provider value={{ theme, toggleTheme }}>
                {children}
            </ThemeContext.Provider>
        );
    }
    ```

2. **Using useContext in a Nested Component**
    ```javascript
    function ThemeButton() {
        const { theme, toggleTheme } = useContext(ThemeContext);

        return (
            <button onClick={toggleTheme}>
                Switch to {theme === 'light' ? 'dark' : 'light'} mode
            </button>
        );
    }

    function App() {
        return (
            <ThemeProvider>
                <div>
                    <ThemeButton />
                </div>
            </ThemeProvider>
        );
    }
    ```

### 3. Hands-On Exercises

**Exercise 1: Basic Usage**
- Create a context for user language preference and use `useContext` to access and display it in a component.

**Exercise 2: Updating Context**
- Extend the first exercise by adding the ability to change the language preference using `useContext`.

**Exercise 3: Complex Context Structure**
- Create a context to manage a user's profile information, including name and email. Provide functions within the context to update these values.

### 4. Additional Resources for Further Learning

- [React Official Documentation on Context](https://reactjs.org/docs/context.html)
- [useHooks - Easy to understand React Hook recipes](https://usehooks.com/)
- [Kent C. Dodds - How to use React Context effectively](https://kentcdodds.com/blog/how-to-use-react-context-effectively)

### 5. Key Takeaways and Summary

- `useContext` is a powerful hook in React that allows you to access React context without much boilerplate.
- It helps prevent "prop drilling" and keeps your component tree cleaner.
- Remember that context is not optimized for high frequency updates; in such cases, consider other state management solutions like Redux or MobX.

By mastering `useContext`, you can make your React apps more maintainable and easier to scale.

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Example 1: Theme Switcher**

### Exercise 2

Exercise 1: Basic Usage**

### Exercise 3

Exercise 2: Updating Context**

### Exercise 4

Extend the first exercise by adding the ability to change the language preference using `useContext`.

### Exercise 5

Exercise 3: Complex Context Structure**

### Exercise 6

Create a context to manage a user's profile information, including name and email. Provide functions within the context to update these values.

## 📖 Additional Resources

Explore these resources for deeper understanding:

- Create a context for user language preference and use `useContext` to access and display it in a component.
- [React Official Documentation on Context](https://reactjs.org/docs/context.html)
- [useHooks - Easy to understand React Hook recipes](https://usehooks.com/)
- [Kent C. Dodds - How to use React Context effectively](https://kentcdodds.com/blog/how-to-use-react-context-effectively)
- `useContext` is a powerful hook in React that allows you to access React context without much boilerplate.
- It helps prevent "prop drilling" and keeps your component tree cleaner.
- Remember that context is not optimized for high frequency updates; in such cases, consider other state management solutions like Redux or MobX.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
