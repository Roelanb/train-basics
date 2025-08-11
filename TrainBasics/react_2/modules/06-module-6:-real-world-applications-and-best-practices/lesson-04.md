# Lesson 04: Capstone Project: Build a Small React App Using Hooks

**Module:** Module 6: Real-World Applications and Best Practices  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Design, build, and deploy a React app using hooks
- Demonstrate mastery of beginner React hooks concepts

## 📚 Lesson Content

---
# Module 6: Real-World Applications and Best Practices  
## Lesson: Capstone Project – Build a Small React App Using Hooks  
### Topic: React Hooks  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of the Concepts

### What Are React Hooks?

React Hooks are special functions introduced in React 16.8 that allow you to “hook into” React’s features from function components. Before hooks, certain features like state and lifecycle methods were only available in class components. Hooks allow you to use these features in functional components, making your code more readable, reusable, and easier to test.

#### Why Use Hooks?
- **Simpler Code:** No need for class components for state or side effects.
- **Reusability:** Create custom hooks to extract and share logic.
- **Better Organization:** Keep related logic together in a function.

### Key Beginner Hooks

#### 1. `useState`
- Lets you add state to function components.
- Returns a state variable and a function to update it.
- Syntax:  
  ```js
  const [state, setState] = useState(initialValue);
  ```

#### 2. `useEffect`
- Lets you perform side effects in function components (e.g., data fetching, updating the DOM, timers).
- Runs after the render.
- Syntax:
  ```js
  useEffect(() => {
    // side effect code
    return () => {
      // cleanup code (optional)
    };
  }, [dependencies]);
  ```

#### 3. `useRef`
- Lets you persist values across renders without causing a re-render.
- Often used to reference DOM elements directly or store mutable values.
- Syntax:
  ```js
  const myRef = useRef(initialValue);
  ```

### Building a React App with Hooks

You’ll use hooks to build an interactive, stateful application using function components. The typical process is:
1. **Design the UI:** Decide what the app does and what components you need.
2. **Manage State:** Use `useState` to track data like user input, lists, toggles, etc.
3. **Handle Side Effects:** Use `useEffect` to fetch data, set up subscriptions, or interact with the browser.
4. **Ref and DOM Access:** Use `useRef` to reference DOM nodes (such as focusing an input).

### Example App: To-Do List

A classic example is a simple To-Do List app. Users can:
- Add tasks,
- Mark tasks as completed,
- Remove tasks.

This app will demonstrate how to use `useState` (for managing the list) and `useEffect` (for saving/loading tasks).

---

## 2. Step-by-Step Examples with Code

### Step 1: Set Up Your React App

If you don’t have a React app, use [Create React App](https://create-react-app.dev/):
```bash
npx create-react-app react-hooks-todo
cd react-hooks-todo
npm start
```

### Step 2: Create a To-Do List Component

**`src/App.js`:**
```jsx
import React, { useState, useEffect, useRef } from 'react';

function App() {
  // State for the list and input
  const [tasks, setTasks] = useState([]);
  const [input, setInput] = useState('');
  const inputRef = useRef(null);

  // Load tasks from localStorage on mount
  useEffect(() => {
    const savedTasks = JSON.parse(localStorage.getItem('tasks')) || [];
    setTasks(savedTasks);
  }, []);

  // Save tasks to localStorage whenever they change
  useEffect(() => {
    localStorage.setItem('tasks', JSON.stringify(tasks));
  }, [tasks]);

  // Handle adding a new task
  const handleAddTask = () => {
    if (input.trim() === '') return; // prevent empty tasks
    setTasks([...tasks, { text: input, completed: false }]);
    setInput('');
    inputRef.current.focus();
  };

  // Handle toggling task completion
  const toggleTask = index => {
    setTasks(tasks.map((task, i) =>
      i === index ? { ...task, completed: !task.completed } : task
    ));
  };

  // Handle deleting a task
  const deleteTask = index => {
    setTasks(tasks.filter((_, i) => i !== index));
  };

  return (
    <div style={{ maxWidth: 400, margin: 'auto' }}>
      <h1>To-Do List</h1>
      <input
        ref={inputRef}
        value={input}
        onChange={e => setInput(e.target.value)}
        onKeyDown={e => e.key === 'Enter' && handleAddTask()}
        placeholder="Add a new task"
      />
      <button onClick={handleAddTask}>Add</button>
      <ul>
        {tasks.map((task, idx) => (
          <li
            key={idx}
            style={{
              textDecoration: task.completed ? 'line-through' : 'none'
            }}
          >
            <input
              type="checkbox"
              checked={task.completed}
              onChange={() => toggleTask(idx)}
            />
            {task.text}
            <button onClick={() => deleteTask(idx)} style={{ marginLeft: 8 }}>
              Delete
            </button>
          </li>
        ))}
      </ul>
    </div>
  );
}

export default App;
```

**Highlights:**
- `useState` manages the list and input.
- `useEffect` loads and saves tasks to localStorage.
- `useRef` focuses the input field after adding.

---

## 3. Hands-On Exercises

### Exercise 1: Basic – Add a "Clear All" Button  
**Task:**  
Add a button that clears all tasks from the list.

**Hint:**  
Add a button and set state:  
```jsx
<button onClick={() => setTasks([])}>Clear All</button>
```

---

### Exercise 2: Intermediate – Highlight the Input Field  
**Task:**  
When the "Add" button is clicked, automatically focus the input so the user can type the next task.

**Hint:**  
Use the `inputRef.current.focus()` method after adding a task.

---

### Exercise 3: Intermediate – Persist Completion Status  
**Task:**  
Make sure that when you reload the page, completed tasks remain completed.

**Hint:**  
Check that you’re saving the entire task object (with `completed` property) to localStorage, not just the text.

---

### Exercise 4: Advanced – Add Edit Functionality  
**Task:**  
Allow users to edit an existing task’s text.

**Hint:**  
- Add an “Edit” button next to each task.
- When clicked, show an input field for editing.
- Use another state variable to track which task is being edited.

---

## 4. Additional Resources for Further Learning

- [React Official Documentation: Hooks](https://react.dev/reference/react)
- [React Hooks API Reference](https://react.dev/reference/react/hooks)
- [useEffect Explained (freeCodeCamp)](https://www.freecodecamp.org/news/react-useeffect-hook-examples/)
- [Learn React Hooks by Building 10 Projects (YouTube)](https://www.youtube.com/watch?v=TNhaISOUy6Q)
- [Beta React Docs: Hooks at a Glance](https://beta.reactjs.org/learn/state-a-components-memory)

---

## 5. Key Takeaways and Summary

- **Hooks** make it possible to use state, side effects, and other features in function components.
- `useState` is used to add and manage component state.
- `useEffect` is used for performing side effects, such as fetching data or interacting with localStorage.
- `useRef` allows you to persist values between renders and interact with DOM elements.
- Building a small app with hooks gives hands-on experience and deepens your understanding.
- Mastering these hooks forms the foundation for more advanced React development.

---

**Congratulations!** By completing this capstone project, you have demonstrated your ability to design, build, and deploy a React app using hooks, showcasing your understanding of core beginner React hooks concepts. Continue practicing and exploring more complex hooks and real-world projects to solidify your knowledge.

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Skill Level:** Beginner

### Exercise 2



### Exercise 3

**Simpler Code:** No need for class components for state or side effects.

### Exercise 4

**Reusability:** Create custom hooks to extract and share logic.

### Exercise 5

**Better Organization:** Keep related logic together in a function.

### Exercise 6

Lets you add state to function components.

### Exercise 7

Returns a state variable and a function to update it.

### Exercise 8

Syntax:

### Exercise 9

Lets you perform side effects in function components (e.g., data fetching, updating the DOM, timers).

### Exercise 10

Runs after the render.

### Exercise 11

Syntax:

### Exercise 12

Lets you persist values across renders without causing a re-render.

### Exercise 13

`src/App.js`:**

### Exercise 14

Highlights:**

### Exercise 15

Task:**

### Exercise 16

Hint:**

### Exercise 17



### Exercise 18

Task:**

### Exercise 19

Hint:**

### Exercise 20



### Exercise 21

Task:**

### Exercise 22

Hint:**

### Exercise 23



### Exercise 24

Task:**

### Exercise 25

Hint:**

### Exercise 26

Add an “Edit” button next to each task.

### Exercise 27

When clicked, show an input field for editing.

### Exercise 28

Use another state variable to track which task is being edited.

### Exercise 29



### Exercise 30

Congratulations!** By completing this capstone project, you have demonstrated your ability to design, build, and deploy a React app using hooks, showcasing your understanding of core beginner React hooks concepts. Continue practicing and exploring more complex hooks and real-world projects to solidify your knowledge.

## 📖 Additional Resources

Explore these resources for deeper understanding:

- Often used to reference DOM elements directly or store mutable values.
- Syntax:
- Add tasks,
- Mark tasks as completed,
- Remove tasks.
- 
- `useState` manages the list and input.
- `useEffect` loads and saves tasks to localStorage.
- `useRef` focuses the input field after adding.
- 
- [React Official Documentation: Hooks](https://react.dev/reference/react)
- [React Hooks API Reference](https://react.dev/reference/react/hooks)
- [useEffect Explained (freeCodeCamp)](https://www.freecodecamp.org/news/react-useeffect-hook-examples/)
- [Learn React Hooks by Building 10 Projects (YouTube)](https://www.youtube.com/watch?v=TNhaISOUy6Q)
- [Beta React Docs: Hooks at a Glance](https://beta.reactjs.org/learn/state-a-components-memory)
- 
- **Hooks** make it possible to use state, side effects, and other features in function components.
- `useState` is used to add and manage component state.
- `useEffect` is used for performing side effects, such as fetching data or interacting with localStorage.
- `useRef` allows you to persist values between renders and interact with DOM elements.
- Building a small app with hooks gives hands-on experience and deepens your understanding.
- Mastering these hooks forms the foundation for more advanced React development.
- 

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
