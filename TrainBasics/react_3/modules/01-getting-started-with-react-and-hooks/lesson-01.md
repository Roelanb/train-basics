# Lesson 01: Introduction to React and Functional Components

**Module:** Getting Started with React and Hooks  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Understand what React is and how it works
- Set up a simple React project

## 📚 Lesson Content

# Module: Getting Started with React and Hooks  
## Lesson: Introduction to React and Functional Components  
### Topic: React Hooks  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of the Concepts

### What is React?

**React** is a popular open-source JavaScript library for building user interfaces, particularly single-page applications where you need a fast and interactive experience. Created by Facebook, React helps developers build web apps that update and render efficiently as data changes. Instead of directly manipulating the browser’s Document Object Model (DOM), React uses a virtual DOM—a lightweight copy—to enhance performance.

### How Does React Work?

- **Component-Based Architecture**: React apps are built using components. A component is a reusable, independent piece of UI, like a button, a form, or an entire page.
- **Declarative UI**: With React, you describe what the UI should look like for different application states, and React updates the UI when your data changes.
- **Virtual DOM**: React keeps a virtual copy of the actual DOM. When something changes, React updates only the changed part, making updates fast and efficient.

### Functional Components

React allows you to write components as either *class components* or *functional components*. Modern React development strongly encourages the use of **functional components**, which are JavaScript functions that return JSX (a syntax extension that looks like HTML).

Example of a basic functional component:
```jsx
function Welcome() {
  return <h1>Hello, world!</h1>;
}
```

### What are React Hooks?

**Hooks** are special functions introduced in React 16.8 that let you “hook into” React features from functional components. Before hooks, only class components could manage state and use lifecycle methods. With hooks, you can use state and other React features directly in functional components, making your code simpler and easier to reuse.

The most common React hook is **useState**, which allows you to add local state to functional components.

#### Why Use Hooks?

- **Simplify Code**: No need for classes; write less boilerplate.
- **Reusability**: Extract and reuse stateful logic across components.
- **Clearer Logic**: Co-locate stateful logic with UI rendering.

### Setting Up a Simple React Project

To start using React, the easiest way is to use [Create React App](https://create-react-app.dev/), a tool that sets up a new React project with sensible defaults.

**Steps:**
1. Install Node.js and npm if you haven’t already.
2. Run `npx create-react-app my-first-react-app` in your terminal.
3. Navigate into the folder: `cd my-first-react-app`
4. Start the development server: `npm start`
5. Open http://localhost:3000 in your browser to see your app.

Your project’s main file is `src/App.js`. This is where you’ll write your first functional component and start using hooks.

---

## 2. Step-by-Step Examples with Code

### Example 1: Creating a Functional Component

Let’s create a simple functional component that displays a greeting.

```jsx
// src/App.js
function App() {
  return (
    <div>
      <h1>Welcome to React!</h1>
      <p>This is your first functional component.</p>
    </div>
  );
}

export default App;
```

### Example 2: Using the useState Hook

Now, let’s add interactivity using the `useState` hook.

```jsx
import React, { useState } from 'react';

function App() {
  // Declare a new state variable, "count"
  const [count, setCount] = useState(0);

  return (
    <div>
      <h1>Counter Example</h1>
      <p>You clicked {count} times</p>
      <button onClick={() => setCount(count + 1)}>
        Click Me
      </button>
    </div>
  );
}

export default App;
```
- `useState(0)` sets the initial value of `count` to 0.
- `setCount` is a function that updates `count`.
- Clicking the button increases the count.

### Example 3: Multiple States

You can use multiple `useState` hooks in one component.

```jsx
import React, { useState } from 'react';

function UserProfile() {
  const [name, setName] = useState('Jane');
  const [age, setAge] = useState(25);

  return (
    <div>
      <h2>{name}'s Profile</h2>
      <p>Age: {age}</p>
      <button onClick={() => setAge(age + 1)}>
        Increase Age
      </button>
    </div>
  );
}
```
---

## 3. Detailed Exercises Section

---

### Exercise 1: Creating Your First React Functional Component  
**Difficulty:** Beginner  
**Estimated Time:** 15 minutes  
**Objective:** Learn to create and render a basic functional component in React.

**Description:**  
You’ll create a new React functional component called `Greeting` that displays a personalized welcome message. This exercise will help you understand the structure of a functional component and how to render it in your application.

**Instructions:**
1. Open your React project in your code editor (e.g., VSCode).
2. Inside the `src` directory, create a new file called `Greeting.js`.
3. Write a functional component named `Greeting` that returns a `<div>` containing an `<h1>` element with the text: “Hello, React Learner!”.
4. Import the `Greeting` component into `App.js`.
5. Render the `Greeting` component inside the main return statement of `App.js`, below any existing content.
6. Save your files and view the result in your browser.

**Expected Outcome:**  
You should see your custom greeting message displayed on the page, confirming that your component is properly created and rendered.

**Hints:**
- Remember to use `export default Greeting;` at the end of `Greeting.js`.
- Use import syntax: `import Greeting from './Greeting';` in `App.js`.

**Sample Solution/Approach:**
```jsx
// Greeting.js
function Greeting() {
  return (
    <div>
      <h1>Hello, React Learner!</h1>
    </div>
  );
}

export default Greeting;

// In App.js
import Greeting from './Greeting';

function App() {
  return (
    <div>
      {/* Existing content */}
      <Greeting />
    </div>
  );
}
```

**Real-World Application:**  
Building reusable components is foundational in React. This is how you’ll structure and organize your app’s UI.

**Extension Challenge:**  
Modify `Greeting` to accept a `name` prop and display “Hello, [name]!” instead.

---

### Exercise 2: Adding Interactivity with useState  
**Difficulty:** Beginner  
**Estimated Time:** 20 minutes  
**Objective:** Use the `useState` hook to add state and interactivity to a component.

**Description:**  
You will create a simple `LikeButton` component that tracks how many times it has been clicked. This will give you hands-on experience with state management using the `useState` hook.

**Instructions:**
1. In your `src` folder, create a new file called `LikeButton.js`.
2. Import `React` and the `useState` hook.
3. Create a functional component called `LikeButton`.
4. Inside, use `useState` to keep track of the number of likes (start at 0).
5. Render a button displaying “Likes: X”, where X is the current count.
6. When the button is clicked, increment the count by 1.
7. Import and render `LikeButton` in `App.js`.

**Expected Outcome:**  
Clicking the “Like” button should increment and display the updated number of likes.

**Hints:**
- The `useState` hook returns an array: `[state, setState]`.
- Use the `onClick` event on the button to update the state.

**Sample Solution/Approach:**
```jsx
import React, { useState } from 'react';

function LikeButton() {
  const [likes, setLikes] = useState(0);

  return (
    <button onClick={() => setLikes(likes + 1)}>
      Likes: {likes}
    </button>
  );
}

export default LikeButton;
```
```jsx
// App.js
import LikeButton from './LikeButton';

function App() {
  return (
    <div>
      <LikeButton />
    </div>
  );
}
```

**Real-World Application:**  
This mirrors real “Like” buttons on social platforms. State management like this is crucial for dynamic interfaces.

**Extension Challenge:**  
Add a “Reset” button to set likes back to zero.

---

### Exercise 3: Building a Simple Toggle Component  
**Difficulty:** Intermediate  
**Estimated Time:** 25 minutes  
**Objective:** Practice using `useState` to toggle UI elements on and off.

**Description:**  
Create a component called `ShowHide` that displays or hides a message when a button is clicked. This exercise helps you understand conditional rendering and state toggling.

**Instructions:**
1. In `src`, create `ShowHide.js`.
2. Import `React` and `useState`.
3. Create a `ShowHide` functional component.
4. Use `useState` to manage a boolean state variable, e.g., `isVisible` (initially `true`).
5. Render a button labeled “Hide” if the message is visible, or “Show” if it’s hidden.
6. Clicking the button should toggle the message visibility.
7. Below the button, conditionally render a paragraph: “Now you see me!” only if `isVisible` is `true`.
8. Import and render `ShowHide` in `App.js`.

**Expected Outcome:**  
The button toggles between “Show” and “Hide,” and the message appears or disappears accordingly.

**Hints:**
- Use a ternary operator to change the button label.
- Use conditional rendering for the message (e.g., `{isVisible && <p>...</p>}`).

**Sample Solution/Approach:**
```jsx
import React, { useState } from 'react';

function ShowHide() {
  const [isVisible, setIsVisible] = useState(true);

  return (
    <div>
      <button onClick={() => setIsVisible(!isVisible)}>
        {isVisible ? 'Hide' : 'Show'}
      </button>
      {isVisible && <p>Now you see me!</p>}
    </div>
  );
}

export default ShowHide;
```
```jsx
// App.js
import ShowHide from './ShowHide';

function App() {
  return (
    <div>
      <ShowHide />
    </div>
  );
}
```

**Real-World Application:**  
Toggle components are used in modals, dropdowns, and feature reveal/hide scenarios.

**Extension Challenge:**  
Change the message to “Now you don’t!” when the message is hidden.

---

### Exercise 4: Building a Simple Form with State  
**Difficulty:** Challenge  
**Estimated Time:** 30 minutes  
**Objective:** Use `useState` to manage user input in a form.

**Description:**  
Create a component called `NameForm` with an input field and a submit button. When the user enters their name and submits, display a greeting message. This exercise demonstrates how to control form elements and manage input state.

**Instructions:**
1. In your `src` folder, create `NameForm.js`.
2. Import `React` and `useState`.
3. Create a `NameForm` functional component.
4. Use `useState` to manage the input value (e.g., `name`).
5. Render a form with an input (type="text") and a submit button.
6. When the form is submitted, prevent the default behavior and display “Hello, [name]!” below the form.
7. Import and render `NameForm` in `App.js`.

**Expected Outcome:**  
Typing a name and submitting the form displays a personalized greeting.

**Hints:**
- Use `onChange` to update state as the user types.
- Use `onSubmit` on the form and `event.preventDefault()` to stop the page from refreshing.

**Sample Solution/Approach:**
```jsx
import React, { useState } from 'react';

function NameForm() {
  const [name, setName] = useState('');
  const [greeting, setGreeting] = useState('');

  function handleSubmit(e) {
    e.preventDefault();
    setGreeting(`Hello, ${name}!`);
  }

  return (
    <div>
      <form onSubmit={handleSubmit}>
        <input 
          type="text"
          value={name}
          onChange={e => setName(e.target.value)}
          placeholder="Enter your name"
        />
        <button type="submit">Submit</button>
      </form>
      {greeting && <p>{greeting}</p>}
    </div>
  );
}

export default NameForm;
```
```jsx
// App.js
import NameForm from './NameForm';

function App() {
  return (
    <div>
      <NameForm />
    </div>
  );
}
```

**Real-World Application:**  
Managing form state is essential for login forms, search bars, and any user input in web apps.

**Extension Challenge:**  
Clear the input field after displaying the greeting.

---

## 4. Additional Resources for Further Learning

- [Official React Documentation](https://react.dev/learn)
- [React: Getting Started (freeCodeCamp)](https://www.freecodecamp.org/news/learn-react-js-in-5-minutes/)
- [Introducing Hooks (React Blog)](https://react.dev/reference/react/hooks)
- [Scrimba: Learn React for Free](https://scrimba.com/learn/learnreact)
- [Codecademy: Learn React](https://www.codecademy.com/learn/react-101)
- [JSX in Depth](https://react.dev/learn/writing-markup-with-jsx)

---

## 5. Key Takeaways and Summary

- **React** is a flexible library for building modern user interfaces using a component-based approach.
- **Functional components** are JavaScript functions that return JSX, and are now the recommended way to write React components.
- **Hooks** (like `useState`) allow you to use state and other React features in functional components, making code simpler and more reusable.
- **Setting up a React project** is easy with Create React App, which handles configuration for you.
- **useState** is the most basic and commonly used hook, allowing you to add interactivity to your components.
- Practicing with small, interactive components solidifies your understanding of React’s core concepts and prepares you for real-world development.
- Additional resources are available to deepen your knowledge as you progress.

---

**Congratulations on completing this introduction to React, functional components, and hooks! Practice regularly, explore the exercises, and soon you'll build interactive, modern web apps with confidence.**

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Skill Level:** Beginner

---

### 🎯 Exercise 2

<details>
<summary><strong>Click to view exercise details</strong></summary>

React** is a popular open-source JavaScript library for building user interfaces, particularly single-page applications where you need a fast and interactive experience. Created by Facebook, React helps developers build web apps that update and render efficiently as data changes. Instead of directly manipulating the browser’s Document Object Model (DOM), React uses a virtual DOM—a lightweight copy—to enhance performance.

</details>

---

### 🎯 Exercise 3

<details>
<summary><strong>Click to view exercise details</strong></summary>

Hooks** are special functions introduced in React 16.8 that let you “hook into” React features from functional components. Before hooks, only class components could manage state and use lifecycle methods. With hooks, you can use state and other React features directly in functional components, making your code simpler and easier to reuse.

</details>

---

### Exercise 4

📝 **Task:** Steps:**

---

### Exercise 5

📝 **Task:** 

---

### Exercise 6

📝 **Task:** Difficulty:** Beginner

---

### Exercise 7

📝 **Task:** Estimated Time:** 15 minutes

---

### Exercise 8

📝 **Task:** Objective:** Learn to create and render a basic functional component in React.

---

### Exercise 9

📝 **Task:** Description:**

---

### Exercise 10

📝 **Task:** Instructions:**

---

### Exercise 11

📝 **Task:** Expected Outcome:**

---

### Exercise 12

📝 **Task:** Hints:**

---

### Exercise 13

📝 **Task:** Remember to use `export default Greeting;` at the end of `Greeting.js`.

---

### Exercise 14

📝 **Task:** Use import syntax: `import Greeting from './Greeting';` in `App.js`.

---

### Exercise 15

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 16

📝 **Task:** Real-World Application:**

---

### Exercise 17

📝 **Task:** Extension Challenge:**

---

### Exercise 18

📝 **Task:** 

---

### Exercise 19

📝 **Task:** Difficulty:** Beginner

---

### Exercise 20

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 21

📝 **Task:** Objective:** Use the `useState` hook to add state and interactivity to a component.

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

📝 **Task:** The `useState` hook returns an array: `[state, setState]`.

---

### Exercise 27

📝 **Task:** Use the `onClick` event on the button to update the state.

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

📝 **Task:** Estimated Time:** 25 minutes

---

### Exercise 34

📝 **Task:** Objective:** Practice using `useState` to toggle UI elements on and off.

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

📝 **Task:** Use a ternary operator to change the button label.

---

### Exercise 40

📝 **Task:** Use conditional rendering for the message (e.g., `{isVisible && <p>...</p>}`).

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

📝 **Task:** Difficulty:** Challenge

---

### Exercise 46

📝 **Task:** Estimated Time:** 30 minutes

---

### Exercise 47

📝 **Task:** Objective:** Use `useState` to manage user input in a form.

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

📝 **Task:** Use `onChange` to update state as the user types.

---

### Exercise 53

📝 **Task:** Use `onSubmit` on the form and `event.preventDefault()` to stop the page from refreshing.

---

### Exercise 54

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 55

📝 **Task:** Real-World Application:**

---

### Exercise 56

📝 **Task:** Extension Challenge:**

---

### Exercise 57

📝 **Task:** 

---

### 🎯 Exercise 58

<details>
<summary><strong>Click to view exercise details</strong></summary>

Congratulations on completing this introduction to React, functional components, and hooks! Practice regularly, explore the exercises, and soon you'll build interactive, modern web apps with confidence.**

</details>

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- [Official React Documentation](https://react.dev/learn)
- [React: Getting Started (freeCodeCamp)](https://www.freecodecamp.org/news/learn-react-js-in-5-minutes/)
- [Introducing Hooks (React Blog)](https://react.dev/reference/react/hooks)
- [Scrimba: Learn React for Free](https://scrimba.com/learn/learnreact)
- [Codecademy: Learn React](https://www.codecademy.com/learn/react-101)
- [JSX in Depth](https://react.dev/learn/writing-markup-with-jsx)
- 
- **React** is a flexible library for building modern user interfaces using a component-based approach.
- **Functional components** are JavaScript functions that return JSX, and are now the recommended way to write React components.
- **Hooks** (like `useState`) allow you to use state and other React features in functional components, making code simpler and more reusable.
- **Setting up a React project** is easy with Create React App, which handles configuration for you.
- **useState** is the most basic and commonly used hook, allowing you to add interactivity to your components.
- Practicing with small, interactive components solidifies your understanding of React’s core concepts and prepares you for real-world development.
- Additional resources are available to deepen your knowledge as you progress.
- 

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
