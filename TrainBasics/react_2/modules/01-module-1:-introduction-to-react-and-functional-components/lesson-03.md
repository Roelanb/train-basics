# Lesson 03: Setting Up a React Project

**Module:** Module 1: Introduction to React and Functional Components  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Create a new React application using Create React App
- Structure a React project for hooks usage

## 📚 Lesson Content

# Module 1: Introduction to React and Functional Components  
## Lesson: Setting Up a React Project  
### Topic: React Hooks  
#### Skill Level: Beginner

---

## 1. Comprehensive Explanation of the Concepts

### What is React?

React is a popular JavaScript library for building user interfaces, especially single-page applications where you need a fast and interactive experience. Created by Facebook, React lets you create reusable UI components that manage their own state.

### What are Functional Components?

In React, you build your UI using components. Components can be *class components* or *functional components*. In modern React development, functional components are preferred because they are simpler and easier to read. A functional component is just a JavaScript function that returns some JSX (a syntax that looks like HTML but works in JavaScript).

**Example:**
```jsx
function Welcome(props) {
  return <h1>Hello, {props.name}!</h1>;
}
```

### Introduction to React Hooks

Hooks are special functions introduced in React 16.8 that enable you to use state and other React features in functional components. Before hooks, only class components could have a local state or perform certain "lifecycle" operations. Now, hooks let you "hook into" React features without writing classes.

The most common hooks include:
- `useState`: To add state to functional components.
- `useEffect`: To perform side effects (like fetching data or updating the DOM).

### Why are Hooks Important?

Hooks allow you to:
- Keep your code simple and more readable.
- Reuse logic across components.
- Share stateful logic without changing your component hierarchy.

### Setting Up a React Project with Hooks

To use hooks, you need to set up a modern React project. The easiest way for beginners is to use **Create React App**—a tool maintained by the React team that sets up everything you need automatically.

#### Create React App

Create React App (CRA) is a command-line tool that helps you create a new React application with a good default configuration. It supports hooks out of the box.

#### Project Structure for Hooks Usage

When you set up a React project, it's helpful to organize your files so that your components (and their hooks) are easy to find and maintain. A typical project structure might look like this:

```
my-react-app/
├── src/
│   ├── components/
│   ├── hooks/
│   ├── App.js
│   └── index.js
├── public/
├── package.json
└── ...
```

- **components/**: Contains your React components.
- **hooks/**: (optional but recommended) Custom hooks you create.
- **App.js**: The root component.
- **index.js**: Entry point for the app.

This setup helps you keep your hooks organized and your project scalable as it grows.

---

## 2. Step-by-Step Examples with Code or Practical Demonstrations

### Step 1: Install Node.js and npm

Before you begin, make sure you have Node.js and npm (Node Package Manager) installed. You can download them from [nodejs.org](https://nodejs.org/).

### Step 2: Create a New React App

Open your terminal and run:

```bash
npx create-react-app my-react-app
cd my-react-app
npm start
```

- `npx` runs the package without installing it globally.
- `create-react-app my-react-app` creates a new folder named `my-react-app` with all necessary files.
- `npm start` starts the development server and opens your app in the browser.

### Step 3: Explore the Folder Structure

After running the above commands, your folder will look like this:

```
my-react-app/
├── node_modules/
├── public/
├── src/
│   ├── App.css
│   ├── App.js
│   ├── App.test.js
│   ├── index.css
│   ├── index.js
│   └── logo.svg
├── package.json
└── ...
```

> **Tip:** You can create subfolders like `components/` and `hooks/` inside `src/` for better organization.

### Step 4: Using a React Hook (`useState`) in a Functional Component

Let’s create a simple counter using the `useState` hook.

**Edit `src/App.js` as follows:**

```jsx
import React, { useState } from 'react';

function App() {
  // Declare a new state variable, "count", and a function to update it
  const [count, setCount] = useState(0);

  return (
    <div style={{ textAlign: 'center', marginTop: '50px' }}>
      <h1>Counter Example Using Hooks</h1>
      <p>You clicked {count} times</p>
      <button onClick={() => setCount(count + 1)}>
        Click me
      </button>
    </div>
  );
}

export default App;
```

- `useState(0)` creates a state variable `count` initialized to `0`.
- `setCount` is a function we use to update `count`.
- Clicking the button increases the count.

### Step 5: Organizing Hooks

If you want to create custom hooks, you can create a folder:

```
src/
  hooks/
    useCustomHook.js
```

For now, just know that built-in hooks like `useState` and `useEffect` are used directly in your components, as shown above.

---

## 3. Hands-On Exercises

### Exercise 1: Create Your First React App (Beginner)

- Use Create React App to set up a new project called `my-first-hooks-app`.
- Run the development server and open your app in the browser.
- Find the `App.js` file and change the text to "Hello, React Hooks!".

### Exercise 2: Add a State Variable with `useState` (Beginner)

- In your `App.js`, add a state variable called `name` using the `useState` hook.
- Create an input field that updates the `name` state as the user types.
- Display the current value of `name` below the input field.

### Exercise 3: Organize Components and Hooks (Intermediate)

- Create a folder called `components` inside `src/`.
- Move your main functional component into a new file inside `components/`, e.g., `src/components/Counter.js`.
- Import and use your `Counter` component in `App.js`.

### Exercise 4: (Challenge) Create a Custom Hook (Intermediate)

- Create a folder called `hooks` inside `src/`.
- Inside `hooks/`, create a file `useCounter.js`.
- Write a custom hook that manages a counter (with increment and decrement).
- Use this hook in a component and display increment/decrement buttons.

---

## 4. Additional Resources for Further Learning

- [React Official Documentation: Introducing Hooks](https://react.dev/learn/state-a-components-memory)
- [Create React App Documentation](https://create-react-app.dev/docs/getting-started/)
- [React Hooks API Reference](https://react.dev/reference/react)
- [FreeCodeCamp: React Hooks for Beginners](https://www.freecodecamp.org/news/react-hooks-explained/)
- [Codecademy: Learn React](https://www.codecademy.com/learn/react-101)

---

## 5. Key Takeaways and Summary

- React is a JavaScript library for building interactive user interfaces using components.
- Functional components are the modern, preferred way to write React components.
- Hooks, like `useState`, let you use state and other React features in functional components.
- Create React App is the easiest way to set up a modern React project with hooks support.
- Organizing your project structure (with `components/` and `hooks/` folders) makes your codebase scalable and maintainable.
- Practicing with simple examples and hands-on exercises builds strong foundational skills.

**Next Steps:**  
Continue building small projects and experimenting with built-in hooks like `useState` and `useEffect`. As you become comfortable, start exploring custom hooks and more advanced React features!

---

*Happy coding with React and Hooks!*

## 💪 Exercises

Complete the following exercises to reinforce your learning:

### Exercise 1

Example:**

### Exercise 2

Edit `src/App.js` as follows:**

### Exercise 3

Use Create React App to set up a new project called `my-first-hooks-app`.

### Exercise 4

Run the development server and open your app in the browser.

### Exercise 5

Find the `App.js` file and change the text to "Hello, React Hooks!".

### Exercise 6

In your `App.js`, add a state variable called `name` using the `useState` hook.

### Exercise 7

Create an input field that updates the `name` state as the user types.

### Exercise 8

Display the current value of `name` below the input field.

### Exercise 9

Create a folder called `components` inside `src/`.

### Exercise 10

Move your main functional component into a new file inside `components/`, e.g., `src/components/Counter.js`.

### Exercise 11

Import and use your `Counter` component in `App.js`.

### Exercise 12

Create a folder called `hooks` inside `src/`.

### Exercise 13

Inside `hooks/`, create a file `useCounter.js`.

### Exercise 14

Write a custom hook that manages a counter (with increment and decrement).

### Exercise 15

Use this hook in a component and display increment/decrement buttons.

### Exercise 16



### Exercise 17

Practicing with simple examples and hands-on exercises builds strong foundational skills.

### Exercise 18

Next Steps:**

### Exercise 19



### Exercise 20

Happy coding with React and Hooks!*

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [React Official Documentation: Introducing Hooks](https://react.dev/learn/state-a-components-memory)
- [Create React App Documentation](https://create-react-app.dev/docs/getting-started/)
- [React Hooks API Reference](https://react.dev/reference/react)
- [FreeCodeCamp: React Hooks for Beginners](https://www.freecodecamp.org/news/react-hooks-explained/)
- [Codecademy: Learn React](https://www.codecademy.com/learn/react-101)
- 
- React is a JavaScript library for building interactive user interfaces using components.
- Functional components are the modern, preferred way to write React components.
- Hooks, like `useState`, let you use state and other React features in functional components.
- Create React App is the easiest way to set up a modern React project with hooks support.
- Organizing your project structure (with `components/` and `hooks/` folders) makes your codebase scalable and maintainable.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
