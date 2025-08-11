# Lesson 03: Practical Exercise: Build a Todo List with useReducer

**Module:** Module 4: Advanced State and Performance with useReducer and useMemo  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Create a todo list managing state with useReducer
- Optimize calculations (e.g., completed count) with useMemo

## 📚 Lesson Content

---
# Module 4: Advanced State and Performance with useReducer and useMemo  
## Lesson: Practical Exercise – Build a Todo List with useReducer  
**Topic:** React Hooks  
**Skill Level:** Beginner  

---

## 1. Comprehensive Explanation of the Concepts

### Introduction

State management is a fundamental aspect of building interactive React applications. As your component state grows in complexity, managing it with the standard `useState` hook can become cumbersome. This is where the `useReducer` hook shines—providing a more structured approach to handling state transitions, especially when actions are complex or multiple state variables depend on each other.

Additionally, as your app grows, performance can become an issue. React re-renders components whenever state or props change, which can lead to inefficient calculations if not managed properly. The `useMemo` hook helps optimize performance by memoizing expensive computations, ensuring they're only recalculated when necessary.

In this lesson, you'll learn how to:
- Use `useReducer` to manage the state of a todo list
- Use `useMemo` to optimize derived computations such as counting completed todos

Let's dive deeper into each concept.

---

### useReducer Hook

`useReducer` is a React hook that provides an alternative to `useState` for managing complex state logic. It is inspired by the Redux pattern and is suitable when:
- State has multiple sub-values
- Next state depends on the previous state
- State transitions are triggered by actions

**Syntax:**

```javascript
const [state, dispatch] = useReducer(reducer, initialState);
```

- `reducer` is a function that receives the current state and an action, then returns a new state.
- `initialState` is the initial value for the state.
- `dispatch` is a function you call to send actions to the reducer.

**Example:**

```javascript
function reducer(state, action) {
  switch (action.type) {
    case 'increment':
      return { count: state.count + 1 };
    default:
      return state;
  }
}
const [state, dispatch] = useReducer(reducer, { count: 0 });
```

---

### useMemo Hook

`useMemo` is a React hook that optimizes performance by memoizing the result of a computation. If the dependencies haven’t changed between renders, React skips re-executing the computation and returns the cached result.

**Syntax:**

```javascript
const memoizedValue = useMemo(() => computeExpensiveValue(a, b), [a, b]);
```

- The first parameter is a function returning the computed value.
- The second parameter is an array of dependencies. The computation runs again only if any dependency changes.

**Use Cases:**
- Expensive calculations (e.g., filtering, mapping large lists)
- Derived state that shouldn’t recompute unnecessarily

---

### Building a Todo List: Why useReducer and useMemo?

A Todo List app is a great example to practice these hooks:
- **useReducer** will manage todos (adding, toggling completion, deleting).
- **useMemo** can efficiently compute the number of completed todos without recalculating on every render.

By combining these hooks, you’ll create a well-structured, efficient React component.

---

## 2. Step-by-Step Examples with Code

### Step 1: Set Up the Reducer

Define the actions that can happen to your todo list:
- Add a todo
- Toggle a todo’s completion
- Delete a todo

```javascript
// reducer.js
function todoReducer(state, action) {
  switch (action.type) {
    case 'ADD_TODO':
      return [
        ...state,
        { id: Date.now(), text: action.text, completed: false }
      ];
    case 'TOGGLE_TODO':
      return state.map(todo =>
        todo.id === action.id ? { ...todo, completed: !todo.completed } : todo
      );
    case 'DELETE_TODO':
      return state.filter(todo => todo.id !== action.id);
    default:
      return state;
  }
}
```

### Step 2: Build the TodoList Component

```javascript
import React, { useReducer, useState, useMemo } from 'react';

// Import your reducer
// import todoReducer from './reducer';

function todoReducer(state, action) {
  switch (action.type) {
    case 'ADD_TODO':
      return [
        ...state,
        { id: Date.now(), text: action.text, completed: false }
      ];
    case 'TOGGLE_TODO':
      return state.map(todo =>
        todo.id === action.id ? { ...todo, completed: !todo.completed } : todo
      );
    case 'DELETE_TODO':
      return state.filter(todo => todo.id !== action.id);
    default:
      return state;
  }
}

function TodoList() {
  const [todos, dispatch] = useReducer(todoReducer, []);
  const [input, setInput] = useState('');

  // useMemo to count completed todos efficiently
  const completedCount = useMemo(
    () => todos.filter(todo => todo.completed).length,
    [todos]
  );

  const handleAddTodo = () => {
    if (input.trim() !== '') {
      dispatch({ type: 'ADD_TODO', text: input });
      setInput('');
    }
  };

  return (
    <div>
      <h2>Todo List with useReducer and useMemo</h2>
      <input
        value={input}
        onChange={e => setInput(e.target.value)}
        placeholder="Add a new todo"
      />
      <button onClick={handleAddTodo}>Add Todo</button>
      <ul>
        {todos.map(todo => (
          <li key={todo.id} style={{ textDecoration: todo.completed ? 'line-through' : '' }}>
            {todo.text}
            <button onClick={() => dispatch({ type: 'TOGGLE_TODO', id: todo.id })}>
              {todo.completed ? 'Undo' : 'Complete'}
            </button>
            <button onClick={() => dispatch({ type: 'DELETE_TODO', id: todo.id })}>
              Delete
            </button>
          </li>
        ))}
      </ul>
      <div>
        Completed Todos: {completedCount} / {todos.length}
      </div>
    </div>
  );
}

export default TodoList;
```

---

### Step 3: Try It Out

- Type a todo and click **Add Todo**.
- Click **Complete** to toggle completion.
- Click **Undo** to un-complete.
- Click **Delete** to remove a todo.
- Notice how the **Completed Todos** count updates efficiently.

---

## 3. Hands-On Exercises

### Exercise 1 (Beginner):  
**Add Priority to Todos**  
- Update the reducer and component to allow users to set a priority (e.g., "high", "medium", "low") when adding a todo.
- Display the priority next to each todo.

### Exercise 2 (Intermediate):  
**Add a Filter**  
- Add buttons or a dropdown to filter todos by "All", "Completed", or "Incomplete".
- Use `useMemo` to efficiently compute the filtered list.

### Exercise 3 (Intermediate):  
**Edit Todo Text**  
- Allow users to edit the text of a todo.
- Add an action in the reducer for editing.

### Exercise 4 (Advanced):  
**Persistent Storage**  
- Use `useEffect` to save todos to `localStorage` whenever they change, and load them on component mount.

---

## 4. Additional Resources for Further Learning

- [React Docs: useReducer](https://react.dev/reference/react/useReducer)
- [React Docs: useMemo](https://react.dev/reference/react/useMemo)
- [Building a Todo App with useReducer (Blog)](https://kentcdodds.com/blog/how-to-use-react-useReducer-hook)
- [useReducer vs useState (Video)](https://www.youtube.com/watch?v=kK_Wqx3RnHk)
- [React Patterns: State Management](https://reactpatterns.com/)

---

## 5. Key Takeaways and Summary

- **useReducer** is ideal for complex state logic and provides a clear structure for handling different actions.
- **useMemo** optimizes performance by preventing unnecessary recalculations of derived values.
- Combining `useReducer` and `useMemo` leads to clean, efficient, and maintainable React components.
- Practical exercises like building a todo list help solidify your understanding of these hooks.
- Always analyze your app’s needs and choose the appropriate hooks to ensure both simplicity and performance.

**Congratulations!** You’ve learned how to manage advanced component state and optimize performance in React using `useReducer` and `useMemo`. Practice these concepts in your own projects to reinforce your knowledge and build more efficient React apps!

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Topic:** React Hooks

### Exercise 2

Skill Level:** Beginner

### Exercise 3



### Exercise 4

Use `useReducer` to manage the state of a todo list

### Exercise 5

Use `useMemo` to optimize derived computations such as counting completed todos

### Exercise 6



### Exercise 7

State has multiple sub-values

### Exercise 8

Next state depends on the previous state

### Exercise 9

State transitions are triggered by actions

### Exercise 10

Syntax:**

### Exercise 11

`reducer` is a function that receives the current state and an action, then returns a new state.

### Exercise 12

`initialState` is the initial value for the state.

### Exercise 13

`dispatch` is a function you call to send actions to the reducer.

### Exercise 14

Example:**

### Exercise 15



### Exercise 16

Syntax:**

### Exercise 17

The first parameter is a function returning the computed value.

### Exercise 18

The second parameter is an array of dependencies. The computation runs again only if any dependency changes.

### Exercise 19

Use Cases:**

### Exercise 20

Expensive calculations (e.g., filtering, mapping large lists)

### Exercise 21

Derived state that shouldn’t recompute unnecessarily

### Exercise 22



### Exercise 23

**useReducer** will manage todos (adding, toggling completion, deleting).

### Exercise 24

**useMemo** can efficiently compute the number of completed todos without recalculating on every render.

### Exercise 25



### Exercise 26

Add a todo

### Exercise 27

Toggle a todo’s completion

### Exercise 28

Delete a todo

### Exercise 29



### Exercise 30

Type a todo and click **Add Todo**.

### Exercise 31

Click **Complete** to toggle completion.

### Exercise 32

Click **Undo** to un-complete.

### Exercise 33

Click **Delete** to remove a todo.

### Exercise 34

Notice how the **Completed Todos** count updates efficiently.

### Exercise 35



### Exercise 36

Add Priority to Todos**

### Exercise 37

Update the reducer and component to allow users to set a priority (e.g., "high", "medium", "low") when adding a todo.

### Exercise 38

Display the priority next to each todo.

### Exercise 39

Add a Filter**

### Exercise 40

Add buttons or a dropdown to filter todos by "All", "Completed", or "Incomplete".

### Exercise 41

Use `useMemo` to efficiently compute the filtered list.

### Exercise 42

Edit Todo Text**

### Exercise 43

Allow users to edit the text of a todo.

### Exercise 44

Add an action in the reducer for editing.

### Exercise 45

Persistent Storage**

### Exercise 46

Use `useEffect` to save todos to `localStorage` whenever they change, and load them on component mount.

### Exercise 47



### Exercise 48

Practical exercises like building a todo list help solidify your understanding of these hooks.

### Exercise 49

Always analyze your app’s needs and choose the appropriate hooks to ensure both simplicity and performance.

### Exercise 50

Congratulations!** You’ve learned how to manage advanced component state and optimize performance in React using `useReducer` and `useMemo`. Practice these concepts in your own projects to reinforce your knowledge and build more efficient React apps!

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React Docs: useReducer](https://react.dev/reference/react/useReducer)
- [React Docs: useMemo](https://react.dev/reference/react/useMemo)
- [Building a Todo App with useReducer (Blog)](https://kentcdodds.com/blog/how-to-use-react-useReducer-hook)
- [useReducer vs useState (Video)](https://www.youtube.com/watch?v=kK_Wqx3RnHk)
- [React Patterns: State Management](https://reactpatterns.com/)
- 
- **useReducer** is ideal for complex state logic and provides a clear structure for handling different actions.
- **useMemo** optimizes performance by preventing unnecessary recalculations of derived values.
- Combining `useReducer` and `useMemo` leads to clean, efficient, and maintainable React components.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
