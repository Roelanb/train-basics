# Lesson 04: Basic Hooks: useEffect

**Module:** Introduction to Hooks  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Understand how to use effects in your component
- Learn to run side effects in functional components

## 📚 Lesson Content

## Module: Introduction to Hooks
### Lesson: Basic Hooks: useEffect
#### Topic: React hooks
#### Skill Level: Beginner
#### Language: English

---

### Learning Objectives:
- Understand how to use effects in your component.
- Learn to run side effects in functional components.

---

### 1. Comprehensive Explanation of the Concepts

In React, hooks are functions that let you "hook into" React state and lifecycle features from function components. One of the most frequently used built-in hooks is `useEffect`. This hook allows you to perform side effects in your function components. It serves the same purpose as `componentDidMount`, `componentDidUpdate`, and `componentWillUnmount` in React class lifecycle methods, but unified into a single API.

**Understanding `useEffect`**

The `useEffect` hook lets you handle side effects in functional components. A side effect is any application logic that interacts with the outside world, which could be anything from fetching data from an API, setting up a subscription, or manually changing the DOM in React components.

**Syntax of `useEffect`:**

```javascript
useEffect(() => {
  // Code for the side effect
}, [dependencies]);
```

- The first argument is a function that React will run after the DOM has been updated. Think of this function as the "effect" itself.
- The second argument is an array of dependencies. React will only re-run the effect if one of the dependencies has changed. If this array is omitted, the effect will run after every rendering. If the array is empty (`[]`), the effect will run once after the initial rendering.

**Use Cases for `useEffect`:**

- **Fetching data:** You can use useEffect to fetch data when a component is mounted.
- **Setting up a subscription:** Useful for listening to data or events from an external source.
- **Manual DOM manipulations:** Any DOM manipulations that need to be done after a component renders.

### 2. Step-by-Step Examples with Code

**Example 1: Fetching Data on Component Mount**

Here’s how you might use `useEffect` to fetch user data from an API once a component is mounted:

```javascript
import React, { useState, useEffect } from 'react';

function UserProfile() {
  const [user, setUser] = useState(null);

  useEffect(() => {
    fetch('https://api.example.com/user')
      .then(response => response.json())
      .then(data => {
        setUser(data);
      });
  }, []); // The empty array causes this effect to only run once

  if (!user) {
    return <div>Loading...</div>;
  }

  return (
    <div>
      <h1>{user.name}</h1>
      <p>{user.email}</p>
    </div>
  );
}
```

In this example, the `useEffect` hook is used to perform the data fetch operation when the component is first rendered. The empty dependency array `[]` ensures that the effect runs only once.

### 3. Hands-On Exercises

**Exercise 1: Basic Data Fetching**
- Create a component that fetches and displays a list of items from a public API.

**Exercise 2: Dependency Effect**
- Modify the above component to re-fetch data whenever a user clicks a button to change the API's query parameters.

**Exercise 3: Cleanup Function**
- Implement an effect that sets up an interval to count up every second. Also, ensure to clear this interval when the component is unmounted to prevent memory leaks.

### 4. Additional Resources for Further Learning

- [React Official Documentation on Hooks](https://reactjs.org/docs/hooks-intro.html)
- [useHooks - Easy to understand React Hook recipes](https://usehooks.com/)
- [Video Tutorials on React Hooks by ReactTraining](https://reacttraining.com/blog/hooks-intro/)

### 5. Key Takeaways and Summary

- `useEffect` is used to handle side effects in functional components, similar to lifecycle methods in class components.
- It takes two parameters: a function where the side effect occurs, and an optional array of dependencies to control the effect’s re-execution.
- Understanding how and when effects are run is key to effectively using `useEffect` and avoiding performance issues in React applications.

This lesson introduced you to the basics of using `useEffect` in React functional components. By now, you should be comfortable setting up effects, managing dependencies, and understanding when and why effects are executed. Continue practicing with the exercises and explore further with the provided resources. Happy coding!


## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Understanding `useEffect`**

### Exercise 2

Syntax of `useEffect`:**

### Exercise 3

Use Cases for `useEffect`:**

### Exercise 4

Example 1: Fetching Data on Component Mount**

### Exercise 5

Exercise 1: Basic Data Fetching**

### Exercise 6

Create a component that fetches and displays a list of items from a public API.

### Exercise 7

Exercise 2: Dependency Effect**

### Exercise 8

Modify the above component to re-fetch data whenever a user clicks a button to change the API's query parameters.

### Exercise 9

Exercise 3: Cleanup Function**

### Exercise 10

Implement an effect that sets up an interval to count up every second. Also, ensure to clear this interval when the component is unmounted to prevent memory leaks.

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React Official Documentation on Hooks](https://reactjs.org/docs/hooks-intro.html)
- [useHooks - Easy to understand React Hook recipes](https://usehooks.com/)
- [Video Tutorials on React Hooks by ReactTraining](https://reacttraining.com/blog/hooks-intro/)
- `useEffect` is used to handle side effects in functional components, similar to lifecycle methods in class components.
- It takes two parameters: a function where the side effect occurs, and an optional array of dependencies to control the effect’s re-execution.
- Understanding how and when effects are run is key to effectively using `useEffect` and avoiding performance issues in React applications.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
