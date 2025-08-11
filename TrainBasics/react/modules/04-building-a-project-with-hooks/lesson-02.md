# Lesson 02: Implementing Features Using Hooks

**Module:** Building a Project with Hooks  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Develop functional components using useState and useEffect
- Integrate useContext and useReducer for advanced state management

## 📚 Lesson Content

## Module: Building a Project with Hooks
### Lesson: Implementing Features Using Hooks

### Introduction to React Hooks
React Hooks are functions that let you use state and other React features without writing a class. Introduced in React 16.8, hooks have revolutionized the way React applications are developed, allowing for cleaner code with functional components instead of classes. This lesson will focus on the fundamental hooks, `useState` and `useEffect`, as well as more advanced hooks like `useContext` and `useReducer`.

#### Learning Objectives:
- Develop functional components using `useState` and `useEffect`.
- Integrate `useContext` and `useReducer` for advanced state management.

### 1. Comprehensive Explanation of the Concepts

**useState**  
The `useState` hook allows you to add state to functional components. In classes, the state is always an object, but with `useState` you can work with any type. It returns an array containing the state value and a function to update it.

**Syntax and Example:**
```javascript
const [state, setState] = useState(initialState);
```

**useEffect**  
The `useEffect` hook lets you perform side effects in functional components. It's a close replacement for `componentDidMount`, `componentDidUpdate`, and `componentWillUnmount` in React classes. The hook runs after every render by default but can be configured to run when certain values have changed.

**Syntax and Example:**
```javascript
useEffect(() => {
  // Code here will run after component mounts and after every update
  return () => {
    // Cleanup code here
  };
}, [dependencies]);
```

**useContext**  
`useContext` lets you subscribe to React context without introducing nesting. It's a simpler way to consume the context value in your function components.

**Syntax and Example:**
```javascript
const value = useContext(MyContext);
```

**useReducer**  
This hook is usually preferable over `useState` when you have complex state logic that involves multiple sub-values or when the next state depends on the previous one. `useReducer` also makes it easier to manage state that is tied to the transition of other states.

**Syntax and Example:**
```javascript
const [state, dispatch] = useReducer(reducer, initialArg, init);
```

### 2. Step-by-Step Examples with Code

**Example using useState:**
```javascript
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

**Example using useEffect:**
```javascript
function Timer() {
  const [seconds, setSeconds] = useState(0);

  useEffect(() => {
    const interval = setInterval(() => {
      setSeconds(seconds => seconds + 1);
    }, 1000);

    return () => clearInterval(interval);
  }, []);

  return <p>{seconds} seconds have passed since mounting.</p>;
}
```

### 3. Hands-On Exercises

**Exercise 1: Basic useState**  
Create a component that manages an input field with React's `useState`. The state should store the input's current value, and display it in real-time on the page.

**Exercise 2: Using useEffect to Fetch Data**  
Create a component that fetches data from any public API of your choice on component mount and stores it in state using `useState`. Use `useEffect` to handle the API call.

**Exercise 3: Implement useContext**  
Given a context that provides a color theme, use `useContext` to consume this context in a function component and apply the color theme to your component's style.

**Exercise 4: Complex State with useReducer**  
Implement a state management for a user login form using `useReducer`. The form should handle inputs for username and password and have actions for handling input changes and resetting the form.

### 4. Additional Resources for Further Learning

- [React Official Documentation on Hooks](https://reactjs.org/docs/hooks-intro.html)
- [React Hooks Tutorial on YouTube](https://www.youtube.com/watch?v=f687hBjwFcM)
- [UseHooks – Easy to understand React Hook recipes](https://usehooks.com/)

### 5. Key Takeaways and Summary

In this lesson, you learned how to:
- Utilize `useState` to add state to functional components.
- Use `useEffect` for handling side effects.
- Employ `useContext` for easier context management.
- Manage complex state logic with `useReducer`.

Remember, hooks are a powerful feature in React that allows you to write more readable and maintainable components. They can be used in place of many patterns that required classes in the past and are now the recommended approach in modern React development.

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

useState**

### Exercise 2

Syntax and Example:**

### Exercise 3

useEffect**

### Exercise 4

Syntax and Example:**

### Exercise 5

useContext**

### Exercise 6

Syntax and Example:**

### Exercise 7

useReducer**

### Exercise 8

Syntax and Example:**

### Exercise 9

Example using useState:**

### Exercise 10

Example using useEffect:**

### Exercise 11

Exercise 1: Basic useState**

### Exercise 12

Exercise 2: Using useEffect to Fetch Data**

### Exercise 13

Exercise 3: Implement useContext**

### Exercise 14

Exercise 4: Complex State with useReducer**

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React Official Documentation on Hooks](https://reactjs.org/docs/hooks-intro.html)
- [React Hooks Tutorial on YouTube](https://www.youtube.com/watch?v=f687hBjwFcM)
- [UseHooks – Easy to understand React Hook recipes](https://usehooks.com/)
- Utilize `useState` to add state to functional components.
- Use `useEffect` for handling side effects.
- Employ `useContext` for easier context management.
- Manage complex state logic with `useReducer`.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
