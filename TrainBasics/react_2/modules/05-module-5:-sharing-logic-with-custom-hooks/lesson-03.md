# Lesson 03: Practical Exercise: Build a useLocalStorage Hook

**Module:** Module 5: Sharing Logic with Custom Hooks  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Create a custom hook for localStorage access
- Persist component state with useLocalStorage

## 📚 Lesson Content

---
# Module 5: Sharing Logic with Custom Hooks  
## Lesson: Practical Exercise – Build a `useLocalStorage` Hook  
**Topic:** React Hooks  
**Skill Level:** Beginner  

---

## 1. Comprehensive Explanation of the Concepts

### Introduction to Custom Hooks and `localStorage`
React hooks are special functions that let you “hook into” React features, such as state and lifecycle methods, inside functional components. While React provides built-in hooks like `useState` and `useEffect`, you can also create your own **custom hooks** to extract and share reusable logic across multiple components.

One common need in modern web applications is to **persist data** across page reloads. For example, you might want a user’s theme preference to remain the same even after they refresh the page. The browser’s **localStorage** is a built-in API that allows you to store key-value pairs in a persistent way.

However, using `localStorage` directly in React components can become repetitive, error-prone, and difficult to maintain. That’s where custom hooks come in! By encapsulating logic for interacting with `localStorage` inside a custom hook, you make your code cleaner, more reusable, and easier to test.

### Why Create a `useLocalStorage` Hook?
- **Code Reuse:** You can use the same hook in any component that needs localStorage, avoiding duplication.
- **Separation of Concerns:** The hook handles the logic for getting, setting, and syncing data, so components can focus on UI.
- **Sync with State:** The hook can manage state internally, making it easy to use with React’s rendering system.

### How Should a `useLocalStorage` Hook Work?
- **Get:** On initial render, the hook should check if there’s an item for a given key in `localStorage`. If yes, use that as the state’s initial value. If not, use a provided default value.
- **Set:** When you update the state via the hook, it should update both the React state and `localStorage`, keeping them in sync.
- **Return:** The hook returns a stateful value and a setter function, just like `useState`.

### Example Use Case
Imagine you have a text input where users can type their name. If you use `useLocalStorage`, their input will stay even if they reload the page, since it’s saved in the browser.

### Custom Hook Syntax
A custom hook in React is simply a function whose name starts with `use` and may call other hooks. Here’s a basic pattern:

```javascript
function useCustomLogic() {
  // Use other hooks or logic
  return something;
}
```

### Best Practices
- Prefix your custom hook with `use` so that React knows it follows hook rules.
- Store only serializable data in `localStorage` (strings; for objects, use `JSON.stringify` and `JSON.parse`).
- Handle cases where `localStorage` might not be available (e.g. server rendering).

---

## 2. Step-by-Step Examples with Code

### Step 1: Basic Setup
Let’s build a simple hook called `useLocalStorage` that works just like `useState`, but also persists to `localStorage`.

#### 1. Import React Hooks
```javascript
import { useState } from 'react';
```

#### 2. Define the Hook
```javascript
function useLocalStorage(key, initialValue) {
  // Read from localStorage or use initialValue
  const [storedValue, setStoredValue] = useState(() => {
    try {
      const item = window.localStorage.getItem(key);
      return item ? JSON.parse(item) : initialValue;
    } catch (error) {
      console.log(error);
      return initialValue;
    }
  });

  // Setter that also writes to localStorage
  const setValue = value => {
    try {
      const valueToStore = value instanceof Function ? value(storedValue) : value;
      setStoredValue(valueToStore);
      window.localStorage.setItem(key, JSON.stringify(valueToStore));
    } catch (error) {
      console.log(error);
    }
  };

  return [storedValue, setValue];
}
```

#### 3. Use the Hook in a Component
```javascript
function NameInput() {
  const [name, setName] = useLocalStorage('name', '');

  return (
    <div>
      <input
        value={name}
        onChange={e => setName(e.target.value)}
        placeholder="Enter your name"
      />
      <p>Hello, {name}!</p>
    </div>
  );
}
```

### Step 2: Explanation
- On first render, the hook checks if there is already a value saved for `key` in `localStorage`.
- If there is, it uses that value; otherwise, it uses `initialValue`.
- The setter function updates both React state and `localStorage`.
- The hook returns a value and a setter, just like `useState`.

### Step 3: Handling Complex Data
You can use this hook with strings, numbers, arrays, or objects:

```javascript
const [todos, setTodos] = useLocalStorage('todos', []);
```

---

## 3. Hands-on Exercises

### Exercise 1: Basic Usage (Easy)
**Task:**  
Use the provided `useLocalStorage` hook to store and display a user’s favorite color.  
**Steps:**  
1. Create a component with an input for the color.
2. Use `useLocalStorage('color', '')`.
3. Display the current color below the input.

---

### Exercise 2: To-Do List (Medium)
**Task:**  
Build a simple to-do list where tasks persist using `useLocalStorage`.  
**Steps:**  
1. Use `useLocalStorage('tasks', [])` to store tasks.
2. Allow users to add a new task.
3. Display the list of tasks.
4. Ensure tasks remain after a page refresh.

---

### Exercise 3: Counter with Reset (Medium)
**Task:**  
Create a counter component using `useLocalStorage('count', 0)`.  
**Steps:**  
1. Provide buttons to increment and decrement the count.
2. Add a button to reset the counter (set to 0 and clear from `localStorage`).
3. Ensure the count persists across reloads.

---

### Exercise 4: Custom Hook Improvement (Challenging)
**Task:**  
Enhance the `useLocalStorage` hook to support removing the value from `localStorage`.  
**Steps:**  
1. Add a third function to the hook: `remove()`.
2. Use it in a component to clear a value on button click.

---

## 4. Additional Resources for Further Learning

- [React Docs – Custom Hooks](https://react.dev/reference/react/hooks#using-the-state-hook)
- [MDN Web Docs – Window.localStorage](https://developer.mozilla.org/en-US/docs/Web/API/Window/localStorage)
- [Kent C. Dodds – Blog: How to write a custom useLocalStorage Hook](https://kentcdodds.com/blog/how-to-use-react-context-effectively)
- [usehooks.com – useLocalStorage Example](https://usehooks.com/useLocalStorage/)
- [Deep Dive: Making React Hooks Reusable](https://www.smashingmagazine.com/2020/06/custom-react-hooks/)

---

## 5. Key Takeaways and Summary

- **Custom hooks** let you encapsulate and reuse logic across React components.
- A `useLocalStorage` hook synchronizes state with the browser’s `localStorage`, enabling persistent data storage.
- The hook typically returns a value and a setter, just like `useState`, but also reads/writes to `localStorage`.
- Using this pattern helps keep your components clean and focused on UI, while the hook manages persistence logic.
- You can extend the hook for more advanced scenarios, such as removing items or handling storage events.
- Practice using and improving custom hooks to become more proficient in React development.

---

**Now try building your own `useLocalStorage` hook and integrating it into your next React project!**

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Topic:** React Hooks

### Exercise 2

Skill Level:** Beginner

### Exercise 3



### Exercise 4

Prefix your custom hook with `use` so that React knows it follows hook rules.

### Exercise 5

Store only serializable data in `localStorage` (strings; for objects, use `JSON.stringify` and `JSON.parse`).

### Exercise 6

Handle cases where `localStorage` might not be available (e.g. server rendering).

### Exercise 7



### Exercise 8

On first render, the hook checks if there is already a value saved for `key` in `localStorage`.

### Exercise 9

If there is, it uses that value; otherwise, it uses `initialValue`.

### Exercise 10

The setter function updates both React state and `localStorage`.

### Exercise 11

The hook returns a value and a setter, just like `useState`.

### Exercise 12



### Exercise 13

Task:**

### Exercise 14

Steps:**

### Exercise 15



### Exercise 16

Task:**

### Exercise 17

Steps:**

### Exercise 18



### Exercise 19

Task:**

### Exercise 20

Steps:**

### Exercise 21



### Exercise 22

Task:**

### Exercise 23

Steps:**

### Exercise 24



### Exercise 25

Practice using and improving custom hooks to become more proficient in React development.

### Exercise 26



### Exercise 27

Now try building your own `useLocalStorage` hook and integrating it into your next React project!**

## 📖 Additional Resources

Explore these resources for deeper understanding:

- **Code Reuse:** You can use the same hook in any component that needs localStorage, avoiding duplication.
- **Separation of Concerns:** The hook handles the logic for getting, setting, and syncing data, so components can focus on UI.
- **Sync with State:** The hook can manage state internally, making it easy to use with React’s rendering system.
- **Get:** On initial render, the hook should check if there’s an item for a given key in `localStorage`. If yes, use that as the state’s initial value. If not, use a provided default value.
- **Set:** When you update the state via the hook, it should update both the React state and `localStorage`, keeping them in sync.
- **Return:** The hook returns a stateful value and a setter function, just like `useState`.
- [React Docs – Custom Hooks](https://react.dev/reference/react/hooks#using-the-state-hook)
- [MDN Web Docs – Window.localStorage](https://developer.mozilla.org/en-US/docs/Web/API/Window/localStorage)
- [Kent C. Dodds – Blog: How to write a custom useLocalStorage Hook](https://kentcdodds.com/blog/how-to-use-react-context-effectively)
- [usehooks.com – useLocalStorage Example](https://usehooks.com/useLocalStorage/)
- [Deep Dive: Making React Hooks Reusable](https://www.smashingmagazine.com/2020/06/custom-react-hooks/)
- 
- **Custom hooks** let you encapsulate and reuse logic across React components.
- A `useLocalStorage` hook synchronizes state with the browser’s `localStorage`, enabling persistent data storage.
- The hook typically returns a value and a setter, just like `useState`, but also reads/writes to `localStorage`.
- Using this pattern helps keep your components clean and focused on UI, while the hook manages persistence logic.
- You can extend the hook for more advanced scenarios, such as removing items or handling storage events.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
