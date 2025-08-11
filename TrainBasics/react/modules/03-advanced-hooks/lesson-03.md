# Lesson 03: Custom Hooks

**Module:** Advanced Hooks  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Learn to create custom hooks for reusable logic
- Explore examples of custom hooks

## 📚 Lesson Content

## Module: Advanced Hooks
### Lesson: Custom Hooks
#### Topic: React Hooks
#### Skill Level: Beginner
#### Language: English

---

### Learning Objectives:
- Learn to create custom hooks for reusable logic.
- Explore examples of custom hooks.

---

### 1. Comprehensive Explanation of Concepts

React hooks are functions that let you use state and other React features in functional components. Introduced in React 16.8, hooks have become an essential part of the React ecosystem. While built-in hooks like `useState`, `useEffect`, and `useContext` cover many scenarios developers face, sometimes you need to encapsulate and reuse logic across different components. This is where custom hooks come in.

**Custom hooks** allow you to create your own hooks that can use other built-in hooks and provide a mechanism to extract component logic into reusable functions. This makes your React applications cleaner and more modular.

Imagine you have several components that need to perform the same complex logic, such as subscribing to a data source or managing an animation. Without custom hooks, you would need to duplicate your logic in each component. With custom hooks, you can write the logic once and share it across multiple components.

Creating a custom hook is similar to writing a regular function. The only difference is that it can also use other hooks. By convention, custom hooks names start with `use`, such as `useDataApi` or `useFormInput`.

#### Why Use Custom Hooks?
- **Reusability**: Write the logic once, and use it in multiple components.
- **Simplicity**: Simplify complex logic by breaking it into smaller, manageable hooks.
- **Separation of Concerns**: Keep the logic separate from the UI, making the components cleaner and easier to maintain.

### 2. Step-by-Step Examples with Code

**Example 1: `useNetworkStatus` Custom Hook**
This hook lets you track the network status of the user's browser.

```javascript
import { useState, useEffect } from 'react';

function useNetworkStatus() {
  const [isOnline, setIsOnline] = useState(navigator.onLine);

  useEffect(() => {
    const handleOnline = () => setIsOnline(true);
    const handleOffline = () => setIsOnline(false);

    window.addEventListener('online', handleOnline);
    window.addEventListener('offline', handleOffline);

    return () => {
      window.removeEventListener('online', handleOnline);
      window.removeEventListener('offline', handleOffline);
    };
  }, []);

  return isOnline;
}
```

**Example 2: `useLocalStorage` Custom Hook**
This hook synchronizes a state to the local storage so that it persists across sessions.

```javascript
import { useState, useEffect } from 'react';

function useLocalStorage(key, initialValue) {
  const [storedValue, setStoredValue] = useState(() => {
    try {
      const item = window.localStorage.getItem(key);
      return item ? JSON.parse(item) : initialValue;
    } catch (error) {
      console.error('Error reading from local storage', error);
      return initialValue;
    }
  });

  useEffect(() => {
    try {
      window.localStorage.setItem(key, JSON.stringify(storedValue));
    } catch (error) {
      console.error('Error writing to local storage', error);
    }
  }, [key, storedValue]);

  return [storedValue, setStoredValue];
}
```

### 3. Hands-On Exercises

**Exercise 1: Basic**  
Create a custom hook called `useDocumentTitle` that sets the document title. Test it by creating a component that updates the title based on user input.

**Exercise 2: Intermediate**  
Build a custom hook `useFetch` that abstracts the fetching of data from an API. Use it in a component to display fetched data.

**Exercise 3: Advanced**  
Develop a custom hook `useDebounce` that takes a value and a delay as parameters and provides a debounced value in return. Use this hook for implementing a search feature where API calls are made after the user has stopped typing for a specified duration.

### 4. Additional Resources for Further Learning

- React Official Documentation on Hooks: [Reactjs.org](https://reactjs.org/docs/hooks-intro.html)
- “React Hooks in Action” by John Larsen (Book)
- Hook Recipes on [useHooks.com](https://usehooks.com/)

### 5. Key Takeaways and Summary

- Custom hooks are powerful tools for extracting reusable logic in React applications, allowing for cleaner and more maintainable components.
- They can utilize other React hooks and are defined like regular JavaScript functions but follow the naming convention with `use`.
- Practicing with custom hooks by creating them for different purposes, like managing subscriptions, handling forms, or any stateful logic, is essential for mastering their use in real-world applications.

By understanding and utilizing custom hooks, you can significantly enhance your React applications' modularity and reusability.

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Custom hooks** allow you to create your own hooks that can use other built-in hooks and provide a mechanism to extract component logic into reusable functions. This makes your React applications cleaner and more modular.

### Exercise 2

Example 1: `useNetworkStatus` Custom Hook**

### Exercise 3

Example 2: `useLocalStorage` Custom Hook**

### Exercise 4

Exercise 1: Basic**

### Exercise 5

Exercise 2: Intermediate**

### Exercise 6

Exercise 3: Advanced**

## 📖 Additional Resources

Explore these resources for deeper understanding:

- React Official Documentation on Hooks: [Reactjs.org](https://reactjs.org/docs/hooks-intro.html)
- “React Hooks in Action” by John Larsen (Book)
- Hook Recipes on [useHooks.com](https://usehooks.com/)
- Custom hooks are powerful tools for extracting reusable logic in React applications, allowing for cleaner and more maintainable components.
- They can utilize other React hooks and are defined like regular JavaScript functions but follow the naming convention with `use`.
- Practicing with custom hooks by creating them for different purposes, like managing subscriptions, handling forms, or any stateful logic, is essential for mastering their use in real-world applications.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
