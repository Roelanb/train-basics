# Lesson 05: Practical Exercise: Todo App with useReducer

**Module:** Working with Common Hooks  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Build a simple todo app using useReducer
- Manage complex state in a real-world scenario

## 📚 Lesson Content

# Module: Working with Common Hooks  
## Lesson: Practical Exercise – Todo App with useReducer  
**Topic:** React hooks  
**Skill Level:** Beginner  

---

## 1. Comprehensive Explanation of the Concepts

### Introduction: Why useReducer?

React applications often require the management of component state. For simple state, `useState` is usually enough. However, as state logic grows more complex — for example, when you have multiple related pieces of state or state transitions depend on actions — `useReducer` can be a better fit.

`useReducer` is a React Hook that provides a way to manage complex state in functional components. It is conceptually similar to Redux (a popular state management library), but is built into React and doesn’t need external libraries.

### How does useReducer work?

At its core, `useReducer` is based on the reducer pattern:  
- You have a **state** (the current state of your component).
- You **dispatch actions** (describe what should change).
- A **reducer function** takes the current state and the action, and returns a *new* state.

The signature looks like this:

```javascript
const [state, dispatch] = useReducer(reducer, initialState);
```
- `reducer`: a function `(state, action) => newState`
- `initialState`: the initial state value

When you want to change the state, you call `dispatch` with an action object (typically with a `type` field, and optionally a `payload`).

### Why use useReducer for a Todo App?

A todo app is a classic example where state can get a bit more complex:
- You need to add new todos.
- You want to mark todos as completed.
- You may want to delete todos.
- Each operation is an *action*.

Managing all these with `useState` leads to multiple state variables and update functions, which can get confusing and error-prone. `useReducer` lets you centralize the logic for updating state, making the code easier to read, scale, and maintain.

### The Reducer Function

The reducer function receives the current state and an action, and returns the new state. For a todo list, actions might look like:

```javascript
{ type: 'ADD_TODO', payload: 'Learn React' }
{ type: 'TOGGLE_TODO', payload: 3 }
{ type: 'DELETE_TODO', payload: 2 }
```
A typical reducer function might look like:

```javascript
function reducer(state, action) {
  switch(action.type) {
    case 'ADD_TODO':
      return [...state, { id: Date.now(), text: action.payload, completed: false }];
    case 'TOGGLE_TODO':
      return state.map(todo =>
        todo.id === action.payload ? { ...todo, completed: !todo.completed } : todo
      );
    case 'DELETE_TODO':
      return state.filter(todo => todo.id !== action.payload);
    default:
      return state;
  }
}
```
Notice how the reducer returns a *new* state based on the type of action.

### Using useReducer in a Component

Here’s a step-by-step to using `useReducer` in a React component:
1. **Define the reducer function** with all possible actions.
2. **Set up initial state** (e.g., an empty array for todos).
3. **Use `useReducer`** to get the current state and the dispatch function.
4. **Dispatch actions** from your UI (like button clicks or form submissions).

### Benefits for Beginners

- Encourages you to think in terms of actions and state transitions.
- Keeps state logic organized and predictable.
- Lays the foundation for advanced state management patterns.

---

## 2. Step-by-Step Examples with Code

Let’s build a simple Todo app using `useReducer` step by step.

### Step 1: Set Up Initial State and Reducer

```javascript
import React, { useReducer, useState } from 'react';

const initialState = [];

function reducer(state, action) {
  switch (action.type) {
    case 'ADD_TODO':
      return [...state, { id: Date.now(), text: action.payload, completed: false }];
    case 'TOGGLE_TODO':
      return state.map(todo =>
        todo.id === action.payload ? { ...todo, completed: !todo.completed } : todo
      );
    case 'DELETE_TODO':
      return state.filter(todo => todo.id !== action.payload);
    default:
      return state;
  }
}
```

### Step 2: Set Up the Component

```javascript
function TodoApp() {
  const [todos, dispatch] = useReducer(reducer, initialState);
  const [input, setInput] = useState('');

  const handleAddTodo = () => {
    if (input.trim()) {
      dispatch({ type: 'ADD_TODO', payload: input });
      setInput('');
    }
  };

  return (
    <div>
      <h2>Todo App with useReducer</h2>
      <input
        value={input}
        onChange={e => setInput(e.target.value)}
        placeholder="Add a todo"
      />
      <button onClick={handleAddTodo}>Add</button>
      <ul>
        {todos.map(todo => (
          <li
            key={todo.id}
            style={{ textDecoration: todo.completed ? 'line-through' : 'none' }}
          >
            {todo.text}
            <button onClick={() => dispatch({ type: 'TOGGLE_TODO', payload: todo.id })}>
              {todo.completed ? 'Undo' : 'Complete'}
            </button>
            <button onClick={() => dispatch({ type: 'DELETE_TODO', payload: todo.id })}>
              Delete
            </button>
          </li>
        ))}
      </ul>
    </div>
  );
}
```

### Step 3: Use in your App

```javascript
function App() {
  return (
    <div>
      <TodoApp />
    </div>
  );
}

export default App;
```

---

## 3. Detailed Exercises Section

---

### Exercise 1: Add and Display Todos

**Difficulty:** Beginner  
**Estimated Time:** 15 minutes  
**Objective:** Learn to add new todos and display them using useReducer.

**Description:**  
In this exercise, you will set up the basic structure of a todo app. You'll use `useReducer` to manage the array of todos and implement functionality to add new todos and display them in a list. This is a foundational step for any todo application and demonstrates how to manage a dynamic list using reducer logic.

**Instructions:**
1. Create a new component called `TodoApp`.
2. Define an initial state as an empty array.
3. Write a reducer function that handles an `'ADD_TODO'` action.
4. Use `useReducer` in your component to get the `todos` state and the `dispatch` function.
5. Add an input field and a button. When the button is clicked, dispatch an `'ADD_TODO'` action with the input value as the payload.
6. Display the list of todos using an unordered list (`<ul>`).

**Expected Outcome:**  
When the user types a todo and clicks "Add", the todo appears in the list.

**Hints:**
- Ensure your reducer returns a new array with the new todo added.
- Use the input’s value as the todo’s `text`.

**Sample Solution/Approach:**
```javascript
const initialState = [];
function reducer(state, action) {
  switch (action.type) {
    case 'ADD_TODO':
      return [...state, { id: Date.now(), text: action.payload }];
    default:
      return state;
  }
}

function TodoApp() {
  const [todos, dispatch] = useReducer(reducer, initialState);
  const [input, setInput] = useState('');

  const handleAdd = () => {
    if (input.trim()) {
      dispatch({ type: 'ADD_TODO', payload: input });
      setInput('');
    }
  };

  return (
    <div>
      <input value={input} onChange={e => setInput(e.target.value)} />
      <button onClick={handleAdd}>Add</button>
      <ul>
        {todos.map(todo => <li key={todo.id}>{todo.text}</li>)}
      </ul>
    </div>
  );
}
```

**Real-World Application:**  
This mirrors how dynamic lists (like shopping carts, notes, or bookmarks) are handled in real web apps.

**Extension Challenge:**  
Add a feature that clears the input field after adding a todo.

---

### Exercise 2: Toggle Todo Completion

**Difficulty:** Intermediate  
**Estimated Time:** 20 minutes  
**Objective:** Learn to update the state of individual items in a state array.

**Description:**  
You'll extend your todo app to allow users to mark todos as "completed". This involves updating a specific todo in the state based on its `id`. Completed todos should appear with a line through them.

**Instructions:**
1. Modify your `reducer` to handle a `'TOGGLE_TODO'` action.
2. Each todo object should have a `completed` property (default to `false`).
3. Render each todo as a list item. Add a button next to each todo labeled "Complete" or "Undo" based on its status.
4. When the button is clicked, dispatch a `'TOGGLE_TODO'` action with the todo’s `id` as the payload.
5. Visually indicate completed todos (e.g., with `textDecoration: 'line-through'`).

**Expected Outcome:**  
Clicking the button toggles the completed status of the todo, visually indicating completion.

**Hints:**
- Use `map()` inside your reducer to update a specific todo.
- Use a conditional style or class in your rendering.

**Sample Solution/Approach:**
```javascript
function reducer(state, action) {
  switch (action.type) {
    // ...add ADD_TODO as before...
    case 'TOGGLE_TODO':
      return state.map(todo =>
        todo.id === action.payload
          ? { ...todo, completed: !todo.completed }
          : todo
      );
    default:
      return state;
  }
}

// In your render:
<ul>
  {todos.map(todo => (
    <li key={todo.id} style={{ textDecoration: todo.completed ? 'line-through' : 'none' }}>
      {todo.text}
      <button onClick={() => dispatch({ type: 'TOGGLE_TODO', payload: todo.id })}>
        {todo.completed ? 'Undo' : 'Complete'}
      </button>
    </li>
  ))}
</ul>
```

**Real-World Application:**  
This pattern is common for toggling states, such as marking messages as read/unread or switching between light/dark modes.

**Extension Challenge:**  
Add a counter at the top showing how many todos are completed.

---

### Exercise 3: Delete a Todo

**Difficulty:** Intermediate  
**Estimated Time:** 15 minutes  
**Objective:** Learn to remove items from state using useReducer.

**Description:**  
Enhance your todo app so that users can delete todos. This exercise helps you practice removing items from a state array and ensures your reducer logic handles deletion correctly.

**Instructions:**
1. Update your reducer to handle a `'DELETE_TODO'` action.
2. In your UI, add a "Delete" button next to each todo.
3. When the button is clicked, dispatch a `'DELETE_TODO'` action with the todo’s `id` as the payload.
4. Ensure the todo is removed from the list.

**Expected Outcome:**  
Clicking "Delete" next to a todo should remove it from the list.

**Hints:**
- Use `filter()` in your reducer to remove a todo by `id`.

**Sample Solution/Approach:**
```javascript
function reducer(state, action) {
  switch (action.type) {
    // ...other actions...
    case 'DELETE_TODO':
      return state.filter(todo => todo.id !== action.payload);
    default:
      return state;
  }
}

// In your render:
<ul>
  {todos.map(todo => (
    <li key={todo.id}>
      {todo.text}
      <button onClick={() => dispatch({ type: 'DELETE_TODO', payload: todo.id })}>Delete</button>
    </li>
  ))}
</ul>
```

**Real-World Application:**  
Deleting items is essential in many real-world apps: removing users, clearing notifications, etc.

**Extension Challenge:**  
Add a confirmation prompt before deleting a todo.

---

### Exercise 4: Persist Todos in Local Storage

**Difficulty:** Challenge  
**Estimated Time:** 25 minutes  
**Objective:** Connect useReducer-managed state with browser local storage to persist data.

**Description:**  
Make your todo app more practical by saving todos in the browser's local storage. This way, todos remain after refreshing the page, introducing you to side effects and data persistence.

**Instructions:**
1. On the initial render, load todos from `localStorage` if available (use `useEffect`).
2. Whenever the `todos` state changes, save it to `localStorage`.
3. Update your `useReducer` initialization to use the loaded value, if any.

**Expected Outcome:**  
Todos should persist even after refreshing or closing the browser tab.

**Hints:**
- Use `useEffect` to synchronize `todos` with `localStorage`.
- Use `JSON.parse()` and `JSON.stringify()` for storing and reading arrays.

**Sample Solution/Approach:**
```javascript
const initialState = JSON.parse(localStorage.getItem('todos')) || [];

const [todos, dispatch] = useReducer(reducer, initialState);

useEffect(() => {
  localStorage.setItem('todos', JSON.stringify(todos));
}, [todos]);
```

**Real-World Application:**  
Persisting user data is crucial for usability in apps like note-taking tools, shopping carts, and more.

**Extension Challenge:**  
Add a "Clear All" button to remove all todos from both state and local storage.

---

### Exercise 5: Filter Todos (All, Active, Completed)

**Difficulty:** Advanced  
**Estimated Time:** 30 minutes  
**Objective:** Implement filtering logic based on todo status.

**Description:**  
Add filter buttons to show all todos, only active ones, or only completed ones. This introduces more complex UI logic and demonstrates how to derive UI from state.

**Instructions:**
1. Add three buttons: "All", "Active", "Completed".
2. Store the selected filter in a `useState` variable.
3. When rendering todos, filter based on the selected status.
   - "All": show all todos.
   - "Active": show todos where `completed` is `false`.
   - "Completed": show todos where `completed` is `true`.

**Expected Outcome:**  
Clicking each filter button shows the corresponding todos.

**Hints:**
- Use a function to filter `todos` before mapping them in the UI.

**Sample Solution/Approach:**
```javascript
const [filter, setFilter] = useState('ALL');

const filteredTodos = todos.filter(todo => {
  if (filter === 'ALL') return true;
  if (filter === 'ACTIVE') return !todo.completed;
  if (filter === 'COMPLETED') return todo.completed;
  return true;
});

// Render filter buttons
<button onClick={() => setFilter('ALL')}>All</button>
<button onClick={() => setFilter('ACTIVE')}>Active</button>
<button onClick={() => setFilter('COMPLETED')}>Completed</button>

// Render filteredTodos
<ul>
  {filteredTodos.map(/* ... */)}
</ul>
```

**Real-World Application:**  
Filtering is essential in applications with large data sets, such as task managers or inventory systems.

**Extension Challenge:**  
Show the count of todos for each filter.

---

## 4. Additional Resources for Further Learning

- [React Official Documentation: useReducer](https://react.dev/reference/react/useReducer)
- [React Docs: State Management](https://react.dev/learn/state-a-components-memory)
- [Blog: When to use useReducer vs useState](https://kentcdodds.com/blog/useReducer-vs-useState)
- [MDN Web Docs: Array methods (map, filter, etc.)](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Array)
- [Codecademy: React Hooks Course](https://www.codecademy.com/learn/react-101/modules/react-hooks)

---

## 5. Key Takeaways and Summary

- `useReducer` is a powerful hook for managing complex or interrelated state in React functional components.
- By using actions and a reducer function, you can keep state transitions predictable and organized.
- Building a todo app with `useReducer` is a practical way to learn how to structure actions, manage an array of objects as state, and update UI based on actions.
- Exercises like adding, toggling, deleting, persisting, and filtering todos help solidify your understanding of reducer patterns and real-world state management.
- Mastering `useReducer` prepares you for larger-scale projects and introduces key concepts used in external libraries like Redux.

---

**Congratulations!** You’ve built a functional, extensible todo app using `useReducer` and learned how to manage complex state in a React application. Continue experimenting with more actions and features to deepen your understanding!

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Topic:** React hooks

---

### Exercise 2

📝 **Task:** Skill Level:** Beginner

---

### Exercise 3

📝 **Task:** 

---

### Exercise 4

📝 **Task:** You have a **state** (the current state of your component).

---

### Exercise 5

📝 **Task:** You **dispatch actions** (describe what should change).

---

### Exercise 6

📝 **Task:** A **reducer function** takes the current state and the action, and returns a *new* state.

---

### Exercise 7

📝 **Task:** `reducer`: a function `(state, action) => newState`

---

### Exercise 8

📝 **Task:** `initialState`: the initial state value

---

### Exercise 9

📝 **Task:** You need to add new todos.

---

### Exercise 10

📝 **Task:** You want to mark todos as completed.

---

### Exercise 11

📝 **Task:** You may want to delete todos.

---

### Exercise 12

📝 **Task:** Each operation is an *action*.

---

### Exercise 13

📝 **Task:** Encourages you to think in terms of actions and state transitions.

---

### Exercise 14

📝 **Task:** Keeps state logic organized and predictable.

---

### Exercise 15

📝 **Task:** Lays the foundation for advanced state management patterns.

---

### Exercise 16

📝 **Task:** 

---

### Exercise 17

📝 **Task:** 

---

### Exercise 18

📝 **Task:** 

---

### Exercise 19

📝 **Task:** Difficulty:** Beginner

---

### Exercise 20

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 21

📝 **Task:** Objective:** Learn to add new todos and display them using useReducer.

---

### Exercise 22

📝 **Task:** Description:**

---

### Exercise 23

📝 **Task:** Instructions:**

---

### Exercise 24

📝 **Task:** Expected Outcome:**

---

### Exercise 25

📝 **Task:** Hints:**

---

### Exercise 26

📝 **Task:** Ensure your reducer returns a new array with the new todo added.

---

### Exercise 27

📝 **Task:** Use the input’s value as the todo’s `text`.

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

📝 **Task:** Objective:** Learn to update the state of individual items in a state array.

---

### Exercise 35

📝 **Task:** Description:**

---

### Exercise 36

📝 **Task:** Instructions:**

---

### Exercise 37

📝 **Task:** Expected Outcome:**

---

### Exercise 38

📝 **Task:** Hints:**

---

### Exercise 39

📝 **Task:** Use `map()` inside your reducer to update a specific todo.

---

### Exercise 40

📝 **Task:** Use a conditional style or class in your rendering.

---

### Exercise 41

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 42

📝 **Task:** Real-World Application:**

---

### Exercise 43

📝 **Task:** Extension Challenge:**

---

### Exercise 44

📝 **Task:** 

---

### Exercise 45

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 46

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 47

📝 **Task:** Objective:** Learn to remove items from state using useReducer.

---

### Exercise 48

📝 **Task:** Description:**

---

### Exercise 49

📝 **Task:** Instructions:**

---

### Exercise 50

📝 **Task:** Expected Outcome:**

---

### Exercise 51

📝 **Task:** Hints:**

---

### Exercise 52

📝 **Task:** Use `filter()` in your reducer to remove a todo by `id`.

---

### Exercise 53

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 54

📝 **Task:** Real-World Application:**

---

### Exercise 55

📝 **Task:** Extension Challenge:**

---

### Exercise 56

📝 **Task:** 

---

### Exercise 57

📝 **Task:** Difficulty:** Challenge

---

### Exercise 58

📝 **Task:** Estimated Time:** 25 minutes

---

### Exercise 59

📝 **Task:** Objective:** Connect useReducer-managed state with browser local storage to persist data.

---

### Exercise 60

📝 **Task:** Description:**

---

### Exercise 61

📝 **Task:** Instructions:**

---

### Exercise 62

📝 **Task:** Expected Outcome:**

---

### Exercise 63

📝 **Task:** Hints:**

---

### Exercise 64

📝 **Task:** Use `useEffect` to synchronize `todos` with `localStorage`.

---

### Exercise 65

📝 **Task:** Use `JSON.parse()` and `JSON.stringify()` for storing and reading arrays.

---

### Exercise 66

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 67

📝 **Task:** Real-World Application:**

---

### Exercise 68

📝 **Task:** Extension Challenge:**

---

### Exercise 69

📝 **Task:** 

---

### Exercise 70

📝 **Task:** Difficulty:** Advanced

---

### Exercise 71

📝 **Task:** Estimated Time:** 30 minutes

---

### Exercise 72

📝 **Task:** Objective:** Implement filtering logic based on todo status.

---

### Exercise 73

📝 **Task:** Description:**

---

### Exercise 74

📝 **Task:** Instructions:**

---

### Exercise 75

📝 **Task:** "All": show all todos.

---

### Exercise 76

📝 **Task:** "Active": show todos where `completed` is `false`.

---

### Exercise 77

📝 **Task:** "Completed": show todos where `completed` is `true`.

---

### Exercise 78

📝 **Task:** Expected Outcome:**

---

### Exercise 79

📝 **Task:** Hints:**

---

### Exercise 80

📝 **Task:** Use a function to filter `todos` before mapping them in the UI.

---

### Exercise 81

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 82

📝 **Task:** Real-World Application:**

---

### Exercise 83

📝 **Task:** Extension Challenge:**

---

### Exercise 84

📝 **Task:** 

---

### Exercise 85

📝 **Task:** Exercises like adding, toggling, deleting, persisting, and filtering todos help solidify your understanding of reducer patterns and real-world state management.

---

### Exercise 86

📝 **Task:** Mastering `useReducer` prepares you for larger-scale projects and introduces key concepts used in external libraries like Redux.

---

### Exercise 87

📝 **Task:** 

---

### 🎯 Exercise 88

<details>
<summary><strong>Click to view exercise details</strong></summary>

Congratulations!** You’ve built a functional, extensible todo app using `useReducer` and learned how to manage complex state in a React application. Continue experimenting with more actions and features to deepen your understanding!

</details>

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React Official Documentation: useReducer](https://react.dev/reference/react/useReducer)
- [React Docs: State Management](https://react.dev/learn/state-a-components-memory)
- [Blog: When to use useReducer vs useState](https://kentcdodds.com/blog/useReducer-vs-useState)
- [MDN Web Docs: Array methods (map, filter, etc.)](https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Array)
- [Codecademy: React Hooks Course](https://www.codecademy.com/learn/react-101/modules/react-hooks)
- 
- `useReducer` is a powerful hook for managing complex or interrelated state in React functional components.
- By using actions and a reducer function, you can keep state transitions predictable and organized.
- Building a todo app with `useReducer` is a practical way to learn how to structure actions, manage an array of objects as state, and update UI based on actions.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
