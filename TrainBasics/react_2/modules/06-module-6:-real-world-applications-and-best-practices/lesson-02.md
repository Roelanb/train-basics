# Lesson 02: Debugging and Testing Hooks

**Module:** Module 6: Real-World Applications and Best Practices  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Debug hook-related issues
- Test components that use hooks

## 📚 Lesson Content

---
# Module 6: Real-World Applications and Best Practices  
## Lesson: Debugging and Testing Hooks  
### Topic: React Hooks  
#### Skill Level: Beginner

---

## 1. Comprehensive Explanation

### Introduction

React Hooks are functions that let you “hook into” React state and lifecycle features from function components. With hooks like `useState`, `useEffect`, and `useContext`, developers can build powerful, reusable logic in functional components. However, as applications grow, debugging and testing components using hooks can become challenging. Understanding how to debug hook-related issues and how to reliably test components using hooks is essential for building robust React apps.

---

### Debugging Hook-Related Issues

#### Common Hook Issues

Hooks are powerful but come with some rules and common pitfalls:

- **Rules of Hooks**:  
  - Only call hooks at the top level of your React function.
  - Only call hooks from React functions (components or custom hooks).
  - Do not call hooks inside loops, conditions, or nested functions.

Breaking these rules can cause subtle bugs, such as state not being preserved or hooks not being called in the expected order.

#### Debugging Techniques

1. **React DevTools**  
   React DevTools is a browser extension that helps you inspect the component tree, including hooks state.  
   - **How to use**:  
     - Install the extension (available for Chrome and Firefox).
     - Open your React app and inspect elements.
     - Look for the "Hooks" section in the right panel to see current hook values.

2. **Console Logging**  
   Adding `console.log` statements inside your components or custom hooks helps track state changes and effect runs.
   ```jsx
   useEffect(() => {
     console.log('Effect ran with value:', value);
   }, [value]);
   ```

3. **Linting**  
   The `eslint-plugin-react-hooks` plugin warns when rules of hooks are broken or when dependencies are missing in effects.

4. **Error Messages**  
   React provides helpful error messages if you break the rules of hooks, such as:
   > "Hooks can only be called inside the body of a function component."

#### Debugging Common Scenarios

- **State Not Updating as Expected**:  
  - Check if you’re using the correct updater function (`setState`).
  - Remember that state updates are asynchronous.
- **Effects Running Too Often or Not At All**:  
  - Check the dependencies array in `useEffect`.
  - Missing dependencies can cause bugs (use the `exhaustive-deps` lint rule).

---

### Testing Components that Use Hooks

Testing is vital for ensuring that components behave as expected. With hooks, you typically test the components *using* the hooks, not the hooks themselves (unless you’ve written custom hooks).

#### Testing Tools

- **Jest**: For running test files and making assertions.
- **React Testing Library (RTL)**: For rendering components and simulating user interactions in a way that resembles real usage.

#### Testing Example: useState and useEffect

Suppose you have a simple counter component:

```jsx
import React, { useState, useEffect } from 'react';

function Counter() {
  const [count, setCount] = useState(0);

  useEffect(() => {
    document.title = `Count: ${count}`;
  }, [count]);

  return (
    <div>
      <p>Count: {count}</p>
      <button onClick={() => setCount(count + 1)}>Increment</button>
    </div>
  );
}

export default Counter;
```

**How to test:**

- Render the component.
- Simulate button clicks.
- Assert that the displayed count and document title update as expected.

#### Testing with React Testing Library

```jsx
import { render, screen, fireEvent } from '@testing-library/react';
import Counter from './Counter';

test('increments count when button is clicked', () => {
  render(<Counter />);
  
  const button = screen.getByText(/Increment/i);
  fireEvent.click(button);
  expect(screen.getByText(/Count: 1/i)).toBeInTheDocument();
});

test('updates document title on count change', () => {
  render(<Counter />);
  const button = screen.getByText(/Increment/i);
  fireEvent.click(button);
  expect(document.title).toBe('Count: 1');
});
```

#### Testing Custom Hooks

For custom hooks, you can use the `@testing-library/react-hooks` library to test the hook logic directly.

---

### Best Practices

- **Keep hooks at the top level**—never inside loops or conditions.
- **Use meaningful effect dependencies**—let the linter help.
- **Keep tests focused on observable behavior** (what users see and interact with).
- **Use React DevTools to inspect hook state during debugging.**

---

## 2. Step-by-Step Examples

### Example 1: Debugging a State Issue

**Scenario**:  
A button should toggle the visibility of a message, but nothing happens when clicked.

```jsx
function MessageToggle() {
  let [visible, setVisible] = useState(false);
  
  function toggle() {
    setVisible(!visible);
  }
  
  return (
    <div>
      <button onClick={toggle}>Toggle Message</button>
      {visible && <p>Hello, world!</p>}
    </div>
  );
}
```
**Problem:**  
The message never appears.

**Debugging Steps:**

1. **Check the hook declaration**:  
   `let [visible, setVisible] = useState(false);`  
   *Should use `const` instead of `let` for hooks.*

2. **Add a console log** in `toggle` to see current `visible` value.

3. **Check for accidental re-renders**:  
   If `toggle` is redefined on every render, the closure might hold a stale value.  
   - Use the functional form: `setVisible(v => !v);`

4. **Corrected code:**
   ```jsx
   function MessageToggle() {
     const [visible, setVisible] = useState(false);

     function toggle() {
       setVisible(v => !v);
     }

     return (
       <div>
         <button onClick={toggle}>Toggle Message</button>
         {visible && <p>Hello, world!</p>}
       </div>
     );
   }
   ```

---

### Example 2: Testing a Component with useEffect

Suppose you fetch data on mount:

```jsx
function DataFetcher({ fetchData }) {
  const [data, setData] = useState(null);

  useEffect(() => {
    fetchData().then(setData);
  }, [fetchData]);

  if (!data) return <p>Loading...</p>;
  return <div>Data: {data}</div>;
}
```

**Test**

```jsx
test('fetches and displays data', async () => {
  const fakeFetch = jest.fn().mockResolvedValue('Hello');
  render(<DataFetcher fetchData={fakeFetch} />);
  expect(screen.getByText(/Loading.../i)).toBeInTheDocument();
  expect(await screen.findByText(/Data: Hello/i)).toBeInTheDocument();
});
```

---

## 3. Hands-On Exercises

### Exercise 1: Fix the Hook Error  
**Difficulty: Beginner**  
The following code throws an error. Fix it.

```jsx
function Example() {
  if (Math.random() > 0.5) {
    useState(0);
  }
  return <div>Hello</div>;
}
```
*Hint: Remember the rules of hooks.*

---

### Exercise 2: Test a Counter Component  
**Difficulty: Beginner**  
Given the following `Counter` component, write a test that checks if the count increments when the button is clicked.

```jsx
function Counter() {
  const [count, setCount] = useState(0);
  return (
    <div>
      <p>Count: {count}</p>
      <button onClick={() => setCount(count + 1)}>Increment</button>
    </div>
  );
}
```

---

### Exercise 3: Debugging useEffect  
**Difficulty: Intermediate**  
This component fetches user data but keeps making requests in a loop. Identify and fix the problem.

```jsx
function User({ userId }) {
  const [user, setUser] = useState(null);

  useEffect(() => {
    fetch(`/api/user/${userId}`)
      .then(res => res.json())
      .then(setUser);
  });
  
  if (!user) return <p>Loading...</p>;
  return <div>{user.name}</div>;
}
```
*Hint: Check useEffect dependencies.*

---

### Exercise 4: Test a Custom Hook  
**Difficulty: Intermediate**  
Suppose you have a custom hook:

```jsx
function useToggle(initial = false) {
  const [on, setOn] = useState(initial);
  const toggle = () => setOn(o => !o);
  return [on, toggle];
}
```
Write a test using `@testing-library/react-hooks` to check that `toggle` switches the value.

---

## 4. Additional Resources

- [Official React Docs: Rules of Hooks](https://reactjs.org/docs/hooks-rules.html)
- [React Testing Library Docs](https://testing-library.com/docs/react-testing-library/intro/)
- [React DevTools Extension](https://react.dev/learn/react-developer-tools)
- [Jest Docs](https://jestjs.io/docs/getting-started)
- [Kent C. Dodds: Testing React Apps](https://kentcdodds.com/blog/testing-react-apps)

---

## 5. Key Takeaways and Summary

- **Hooks** bring state and lifecycle to functional components, but must follow specific rules.
- **Debugging hooks** involves using React DevTools, console logging, and linting to catch and fix common issues.
- **Testing components using hooks** is best done by focusing on user-observable behaviors with tools like React Testing Library.
- **Always declare hooks at the top level**, and ensure dependencies in `useEffect` are accurate.
- **Practicing debugging and testing** ensures your React components are reliable and maintainable.

**In summary:**  
Learning to debug and test hook-based components is crucial for real-world React development. Use the right tools, follow the rules of hooks, and write tests that reflect how users interact with your components.

---

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1



### Exercise 2



### Exercise 3

**Rules of Hooks**:

### Exercise 4

Only call hooks at the top level of your React function.

### Exercise 5

Only call hooks from React functions (components or custom hooks).

### Exercise 6

Do not call hooks inside loops, conditions, or nested functions.

### Exercise 7

**How to use**:

### Exercise 8

Install the extension (available for Chrome and Firefox).

### Exercise 9

Open your React app and inspect elements.

### Exercise 10

Look for the "Hooks" section in the right panel to see current hook values.

### Exercise 11

**State Not Updating as Expected**:

### Exercise 12

Check if you’re using the correct updater function (`setState`).

### Exercise 13

Remember that state updates are asynchronous.

### Exercise 14

**Effects Running Too Often or Not At All**:

### Exercise 15

Check the dependencies array in `useEffect`.

### Exercise 16

Missing dependencies can cause bugs (use the `exhaustive-deps` lint rule).

### Exercise 17



### Exercise 18

**Jest**: For running test files and making assertions.

### Exercise 19

**React Testing Library (RTL)**: For rendering components and simulating user interactions in a way that resembles real usage.

### Exercise 20

How to test:**

### Exercise 21

Render the component.

### Exercise 22

Simulate button clicks.

### Exercise 23

Assert that the displayed count and document title update as expected.

### Exercise 24



### Exercise 25

**Keep hooks at the top level**—never inside loops or conditions.

### Exercise 26

**Use meaningful effect dependencies**—let the linter help.

### Exercise 27

**Keep tests focused on observable behavior** (what users see and interact with).

### Exercise 28

**Use React DevTools to inspect hook state during debugging.**

### Exercise 29



### Exercise 30

Scenario**:

### Exercise 31

Problem:**

### Exercise 32

Debugging Steps:**

### Exercise 33

Should use `const` instead of `let` for hooks.*

### Exercise 34

Use the functional form: `setVisible(v => !v);`

### Exercise 35



### Exercise 36

Test**

### Exercise 37



### Exercise 38

Difficulty: Beginner**

### Exercise 39

Hint: Remember the rules of hooks.*

### Exercise 40



### Exercise 41

Difficulty: Beginner**

### Exercise 42



### Exercise 43

Difficulty: Intermediate**

### Exercise 44

Hint: Check useEffect dependencies.*

### Exercise 45



### Exercise 46

Difficulty: Intermediate**

### Exercise 47



### Exercise 48

In summary:**

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [Official React Docs: Rules of Hooks](https://reactjs.org/docs/hooks-rules.html)
- [React Testing Library Docs](https://testing-library.com/docs/react-testing-library/intro/)
- [React DevTools Extension](https://react.dev/learn/react-developer-tools)
- [Jest Docs](https://jestjs.io/docs/getting-started)
- [Kent C. Dodds: Testing React Apps](https://kentcdodds.com/blog/testing-react-apps)
- 
- **Hooks** bring state and lifecycle to functional components, but must follow specific rules.
- **Debugging hooks** involves using React DevTools, console logging, and linting to catch and fix common issues.
- **Testing components using hooks** is best done by focusing on user-observable behaviors with tools like React Testing Library.
- **Always declare hooks at the top level**, and ensure dependencies in `useEffect` are accurate.
- **Practicing debugging and testing** ensures your React components are reliable and maintainable.
- 

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
