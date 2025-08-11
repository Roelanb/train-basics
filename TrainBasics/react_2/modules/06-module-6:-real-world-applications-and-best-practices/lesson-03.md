# Lesson 03: Practical Exercise: Refactor a Class Component App to Use Hooks

**Module:** Module 6: Real-World Applications and Best Practices  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Convert a small class-based app to functional components and hooks
- Review and improve code quality

## 📚 Lesson Content

---
# Module 6: Real-World Applications and Best Practices  
## Lesson: Practical Exercise – Refactor a Class Component App to Use Hooks  
### Topic: React Hooks  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of the Concepts

### What Are React Hooks?

React Hooks are functions introduced in React 16.8 that let you “hook into” React features in functional components. Before Hooks, state and lifecycle features were only available in class components. Hooks allow you to use state, lifecycle methods, and other React features in functional components, making your code cleaner and easier to understand.

#### Why Use Hooks?

Hooks encourage writing smaller, reusable pieces of logic and make it easier to share stateful logic between components. They also allow us to avoid the complexity of classes, such as managing `this`, and make components more readable.

#### The Most Common Hooks

- **useState:** Adds local state to functional components.
- **useEffect:** Performs side effects in functional components (similar to `componentDidMount`, `componentDidUpdate`, and `componentWillUnmount` in classes).
- **useContext:** Accesses the value of React Context.

There are others (e.g., `useReducer`, `useRef`), but for beginners, `useState` and `useEffect` are the most important.

### Key Differences: Class Components vs. Functional Components with Hooks

**Class Components:**
```jsx
class Counter extends React.Component {
  constructor(props) {
    super(props);
    this.state = { count: 0 };
  }
  render() {
    return (
      <div>
        <p>You clicked {this.state.count} times</p>
        <button onClick={() => this.setState({ count: this.state.count + 1 })}>
          Click me
        </button>
      </div>
    );
  }
}
```

**Functional Components with Hooks:**
```jsx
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

Notice how hooks remove the need for constructors, the `this` keyword, and make the code more concise.

### Refactoring: Why and How?

Refactoring is improving code without changing what it does. Converting class components to function components using hooks is a common refactor that enhances readability and maintainability. It’s also a best practice as the React team recommends using function components and hooks for new code.

#### Steps to Refactor

1. Identify state and lifecycle methods in the class component.
2. Replace class component with a functional component.
3. Use `useState` to handle state.
4. Use `useEffect` to handle lifecycle methods (like fetching data or setting up subscriptions).
5. Remove `this` references.
6. Test to ensure the component behaves as before.

---

## 2. Step-by-Step Examples with Code

### Example: Refactoring a Simple Class Component

#### Class Component: Counter

```jsx
import React from 'react';

class Counter extends React.Component {
  constructor(props) {
    super(props);
    this.state = { count: 0 };
  }

  componentDidMount() {
    document.title = `Clicked ${this.state.count} times`;
  }

  componentDidUpdate() {
    document.title = `Clicked ${this.state.count} times`;
  }

  increment = () => {
    this.setState({ count: this.state.count + 1 });
  }

  render() {
    return (
      <div>
        <p>You clicked {this.state.count} times</p>
        <button onClick={this.increment}>Click me</button>
      </div>
    );
  }
}

export default Counter;
```

#### Step-by-Step Refactor

**Step 1: Convert to a Functional Component Skeleton**

```jsx
import React from 'react';

function Counter() {
  // logic will go here
  return (
    <div>
      {/* UI code here */}
    </div>
  );
}

export default Counter;
```

**Step 2: Replace State with useState**

```jsx
import React, { useState } from 'react';

function Counter() {
  const [count, setCount] = useState(0);

  return (
    <div>
      <p>You clicked {count} times</p>
      <button onClick={() => setCount(count + 1)}>Click me</button>
    </div>
  );
}

export default Counter;
```

**Step 3: Replace Lifecycle Methods with useEffect**

```jsx
import React, { useState, useEffect } from 'react';

function Counter() {
  const [count, setCount] = useState(0);

  useEffect(() => {
    document.title = `Clicked ${count} times`;
  }, [count]); // Runs whenever 'count' changes

  return (
    <div>
      <p>You clicked {count} times</p>
      <button onClick={() => setCount(count + 1)}>Click me</button>
    </div>
  );
}

export default Counter;
```

**Step 4: Remove Unnecessary Code**

- No need for constructor, `this`, or binding functions.
- All logic is inside the function.

---

## 3. Hands-On Exercises

### Exercise 1 (Beginner):  
**Refactor this class component to use hooks.**

```jsx
class NameDisplay extends React.Component {
  constructor(props) {
    super(props);
    this.state = { name: '' };
  }
  handleChange = (e) => {
    this.setState({ name: e.target.value });
  }
  render() {
    return (
      <div>
        <input
          type="text"
          value={this.state.name}
          onChange={this.handleChange}
        />
        <p>Hello, {this.state.name}</p>
      </div>
    );
  }
}
```

**Task:**  
- Convert to a functional component
- Use `useState` for state management

---

### Exercise 2 (Intermediate):  
**Refactor this component and replace lifecycle methods with useEffect.**

```jsx
class Timer extends React.Component {
  constructor(props) {
    super(props);
    this.state = { seconds: 0 };
  }
  componentDidMount() {
    this.interval = setInterval(() => {
      this.setState((state) => ({ seconds: state.seconds + 1 }));
    }, 1000);
  }
  componentWillUnmount() {
    clearInterval(this.interval);
  }
  render() {
    return <div>Seconds: {this.state.seconds}</div>;
  }
}
```

**Task:**  
- Convert to a functional component
- Use `useState` and `useEffect`
- Cleanup the interval on unmount

---

### Exercise 3 (Challenging):  
**Refactor and improve code quality. Add a reset button.**

```jsx
class ClickCounter extends React.Component {
  constructor(props) {
    super(props);
    this.state = { count: 0 };
  }
  increment = () => {
    this.setState((state) => ({ count: state.count + 1 }));
  };
  render() {
    return (
      <div>
        <h2>Count: {this.state.count}</h2>
        <button onClick={this.increment}>Increment</button>
      </div>
    );
  }
}
```

**Task:**  
- Convert to a functional component using `useState`
- Add a reset button that sets count to zero
- Use best practices: concise function, clear names

---

### Exercise 4 (Optional, for practice):  
**Refactor and use multiple hooks.**

```jsx
class Greeting extends React.Component {
  constructor(props) {
    super(props);
    this.state = { name: '', time: new Date().toLocaleTimeString() };
  }
  componentDidMount() {
    this.timerID = setInterval(() => {
      this.setState({ time: new Date().toLocaleTimeString() });
    }, 1000);
  }
  componentWillUnmount() {
    clearInterval(this.timerID);
  }
  handleNameChange = (e) => {
    this.setState({ name: e.target.value });
  };
  render() {
    return (
      <div>
        <input value={this.state.name} onChange={this.handleNameChange} />
        <p>Hello, {this.state.name || 'stranger'}</p>
        <p>Time: {this.state.time}</p>
      </div>
    );
  }
}
```

**Task:**  
- Use `useState` for both name and time
- Use `useEffect` for the timer
- Clean up the timer on unmount

---

## 4. Additional Resources for Further Learning

- [React Official Hooks Documentation](https://react.dev/reference/react)
- [React – Thinking in Hooks](https://react.dev/learn/state-a-components-memory)
- [useEffect Hook Deep Dive (Blog)](https://overreacted.io/a-complete-guide-to-useeffect/)
- [React Hooks FAQ](https://react.dev/reference/react/Hooks)
- [Egghead.io: Using React Hooks](https://egghead.io/playlists/using-react-hooks-4768d6c8)

---

## 5. Key Takeaways & Summary

- **Hooks** allow you to use React features in functional components, making code cleaner and easier to understand.
- The two most important hooks for beginners are **useState** (for state) and **useEffect** (for side effects).
- Refactoring class components to use hooks is a best practice for modern React projects.
- Hooks eliminate the need for class boilerplate like constructors and `this`, making components more concise.
- **useEffect** can mimic lifecycle methods like `componentDidMount`, `componentDidUpdate`, and `componentWillUnmount`.
- Practice refactoring small class components to build confidence and understanding.
- Use additional resources to deepen your knowledge and explore advanced hooks as you grow.

**Remember:** The best way to master hooks is through hands-on practice. Try refactoring your own small apps and see how the code improves!

---

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Skill Level:** Beginner

### Exercise 2



### Exercise 3

**useState:** Adds local state to functional components.

### Exercise 4

**useEffect:** Performs side effects in functional components (similar to `componentDidMount`, `componentDidUpdate`, and `componentWillUnmount` in classes).

### Exercise 5

**useContext:** Accesses the value of React Context.

### Exercise 6

Class Components:**

### Exercise 7

Functional Components with Hooks:**

### Exercise 8

Step 1: Convert to a Functional Component Skeleton**

### Exercise 9

Step 2: Replace State with useState**

### Exercise 10

Step 3: Replace Lifecycle Methods with useEffect**

### Exercise 11

Step 4: Remove Unnecessary Code**

### Exercise 12

Refactor this class component to use hooks.**

### Exercise 13

Task:**

### Exercise 14

Convert to a functional component

### Exercise 15

Use `useState` for state management

### Exercise 16



### Exercise 17

Refactor this component and replace lifecycle methods with useEffect.**

### Exercise 18

Task:**

### Exercise 19

Convert to a functional component

### Exercise 20

Use `useState` and `useEffect`

### Exercise 21

Cleanup the interval on unmount

### Exercise 22



### Exercise 23

Refactor and improve code quality. Add a reset button.**

### Exercise 24

Task:**

### Exercise 25

Convert to a functional component using `useState`

### Exercise 26

Add a reset button that sets count to zero

### Exercise 27

Use best practices: concise function, clear names

### Exercise 28



### Exercise 29

Refactor and use multiple hooks.**

### Exercise 30

Task:**

### Exercise 31

Use `useState` for both name and time

### Exercise 32

Use `useEffect` for the timer

### Exercise 33

Clean up the timer on unmount

### Exercise 34



### Exercise 35

Refactoring class components to use hooks is a best practice for modern React projects.

### Exercise 36

Hooks eliminate the need for class boilerplate like constructors and `this`, making components more concise.

### Exercise 37

**useEffect** can mimic lifecycle methods like `componentDidMount`, `componentDidUpdate`, and `componentWillUnmount`.

### Exercise 38

Practice refactoring small class components to build confidence and understanding.

### Exercise 39

Remember:** The best way to master hooks is through hands-on practice. Try refactoring your own small apps and see how the code improves!

### Exercise 40



## 📖 Additional Resources

Explore these resources for deeper understanding:

- 
- No need for constructor, `this`, or binding functions.
- All logic is inside the function.
- 
- [React Official Hooks Documentation](https://react.dev/reference/react)
- [React – Thinking in Hooks](https://react.dev/learn/state-a-components-memory)
- [useEffect Hook Deep Dive (Blog)](https://overreacted.io/a-complete-guide-to-useeffect/)
- [React Hooks FAQ](https://react.dev/reference/react/Hooks)
- [Egghead.io: Using React Hooks](https://egghead.io/playlists/using-react-hooks-4768d6c8)
- 
- **Hooks** allow you to use React features in functional components, making code cleaner and easier to understand.
- The two most important hooks for beginners are **useState** (for state) and **useEffect** (for side effects).
- Use additional resources to deepen your knowledge and explore advanced hooks as you grow.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
