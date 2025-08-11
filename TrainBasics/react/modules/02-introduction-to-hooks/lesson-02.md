# Lesson 02: Rules of Hooks

**Module:** Introduction to Hooks  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Learn the essential rules for using hooks
- Understand common mistakes when using hooks

## 📚 Lesson Content

### Module: Introduction to Hooks
### Lesson: Rules of Hooks
### Topic: React Hooks
### Skill Level: Beginner
### Language: English

---

#### Learning Objectives:
- Learn the essential rules for using hooks.
- Understand common mistakes when using hooks.

---

### 1. Comprehensive Explanation of the Concepts

React Hooks, introduced in React 16.8, allow you to use state and other React features without writing a class. Hooks are functions that let you “hook into” React state and lifecycle features from function components. They do not work inside classes — they let you use React without classes.

**Why Hooks?** They simplify the organization of logic in your application. Traditional class components require you to split your component logic across lifecycle methods like `componentDidMount`, `componentDidUpdate`, and `componentWillUnmount`. Hooks allow you to use this logic in a more cohesive and readable manner.

#### Key Rules of Hooks:
1. **Only Call Hooks at the Top Level**: Do not call Hooks inside loops, conditions, or nested functions. Instead, always use Hooks at the top level of your React function. This ensures that Hooks are called in the same order each time a component renders, which is critical for React to correctly preserve the state of Hooks between multiple `useState` and `useEffect` calls.

2. **Only Call Hooks from React Functions**: Call them from within React functional components, not regular JavaScript functions. This rule ensures that all stateful logic in components is clearly visible and helps maintain clean and readable code.

3. **Use the ESLint Plugin**: This is a practical tool for enforcing Hooks rules. When setting up your development environment, include the ESLint plugin that ships with Create React App, or manually install it in your project to help catch violations of these rules.

#### Common Mistakes When Using Hooks:
- **Conditional Calls of Hooks**: Using hooks inside conditions or loops may seem intuitive but can lead to bugs because hooks must be executed in the exact same order between renders.
- **Overlooking Dependency Arrays in `useEffect`**: The dependency array in the `useEffect` hook should include all values from the component scope (such as props and state) that change over time and are used by the effect. If not, the effect might not rerun when needed, or it might run too often, which can lead to performance issues.

### 2. Step-by-Step Examples with Code

**Example 1: Basic `useState` Hook**
```javascript
import React, { useState } from 'react';

function Counter() {
  const [count, setCount] = useState(0);

  return (
    <div>
      <p>You clicked {count} times</p>
      <button onClick={() => setCount(count + 1)}>
        Click me
      </button>
    </div>
  );
}
```

**Example 2: `useEffect` Hook**
```javascript
import React, { useState, useEffect } from 'react';

function Profile({ userId }) {
  const [user, setUser] = useState(null);

  useEffect(() => {
    fetch(`https://api.example.com/users/${userId}`)
      .then(response => response.json())
      .then(setUser);
  }, [userId]);

  return (
    <div>
      {user ? <p>Profile: {user.name}</p> : <p>Loading...</p>}
    </div>
  );
}
```

### 3. Hands-on Exercises

**Exercise 1: Basic Counter**  
Create a simple counter application using the `useState` hook to manage the counter state.

**Exercise 2: Conditional Rendering with Hooks**  
Use `useState` and `useEffect` to fetch user data from an API and display it, but only if the user ID is not null.

**Exercise 3: Cleanup in `useEffect`**  
Modify the Profile component to include a cleanup function in `useEffect` that cancels the API request if the component unmounts before the request completes.

### 4. Additional Resources for Further Learning

- [React Official Documentation on Hooks](https://reactjs.org/docs/hooks-intro.html)
- [Hooks at a Glance - React](https://reactjs.org/docs/hooks-overview.html)
- [The Beginner's Guide to React by Kent C. Dodds](https://egghead.io/courses/the-beginner-s-guide-to-react)

### 5. Key Takeaways and Summary

- Hooks allow you to use state, lifecycle methods, and other React features in functional components.
- Remember to follow the two main rules: only call Hooks at the top level and only from within React function components.
- Using the ESLint plugin is highly recommended to help enforce these rules.
- Practice using Hooks in various scenarios to become comfortable with their syntax and capabilities.

By understanding and adhering to these rules, you'll be able to leverage Hooks effectively in your React applications, leading to cleaner and more maintainable components.

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Why Hooks?** They simplify the organization of logic in your application. Traditional class components require you to split your component logic across lifecycle methods like `componentDidMount`, `componentDidUpdate`, and `componentWillUnmount`. Hooks allow you to use this logic in a more cohesive and readable manner.

### Exercise 2

Example 1: Basic `useState` Hook**

### Exercise 3

Example 2: `useEffect` Hook**

### Exercise 4

Exercise 1: Basic Counter**

### Exercise 5

Exercise 2: Conditional Rendering with Hooks**

### Exercise 6

Exercise 3: Cleanup in `useEffect`**

### Exercise 7

Practice using Hooks in various scenarios to become comfortable with their syntax and capabilities.

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React Official Documentation on Hooks](https://reactjs.org/docs/hooks-intro.html)
- [Hooks at a Glance - React](https://reactjs.org/docs/hooks-overview.html)
- [The Beginner's Guide to React by Kent C. Dodds](https://egghead.io/courses/the-beginner-s-guide-to-react)
- Hooks allow you to use state, lifecycle methods, and other React features in functional components.
- Remember to follow the two main rules: only call Hooks at the top level and only from within React function components.
- Using the ESLint plugin is highly recommended to help enforce these rules.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
