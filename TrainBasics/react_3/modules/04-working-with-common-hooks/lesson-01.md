# Lesson 01: Managing References with useRef

**Module:** Working with Common Hooks  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Understand the purpose of useRef
- Use useRef to reference DOM elements

## 📚 Lesson Content

# Module: Working with Common Hooks  
## Lesson: Managing References with useRef  
### Topic: React Hooks  
**Skill Level:** Beginner

---

## 1. Comprehensive Explanation of the Concepts

### What is `useRef`?  
In React, managing and interacting with the DOM (Document Object Model) directly is sometimes necessary, even though React prefers a declarative approach. There are cases—such as focusing an input, measuring elements, or integrating with third-party libraries—where you need a direct reference to a DOM node. This is where the `useRef` hook comes in.

`useRef` is a special hook provided by React for function components. It creates a mutable object whose `.current` property you can use to store a value—most commonly a reference to a DOM element. Unlike state with `useState`, changing a `useRef` value does **not** trigger a re-render of the component. This makes `useRef` ideal for managing values that need to persist across renders but shouldn’t cause the UI to update when they change.

### Primary Purposes of `useRef`
1. **Referencing DOM Elements:** The most common use of `useRef` is to directly access or interact with a DOM node rendered by your component. For example, setting focus on an input field or reading its value without making it a controlled component.
2. **Storing Mutable Values:** You can also use `useRef` to keep any mutable value around (like a timer ID or previous prop value) without causing re-renders.
3. **Persisting Values Across Renders:** Unlike local variables, which get reset on every render, the `.current` property of a ref persists for the full lifetime of the component.

### How Does `useRef` Work?
When you call `const myRef = useRef(initialValue)`, React returns an object: `{ current: initialValue }`. This object stays the same between renders—updating `myRef.current` won’t cause a re-render.

### Referencing DOM Elements with `useRef`
To reference a DOM element, assign the ref object returned by `useRef()` to the `ref` attribute of a JSX element. React will then set the `.current` property to the corresponding DOM node after the component is mounted.

For example:
```jsx
const inputRef = useRef(null);

return (
  <input ref={inputRef} />
);
```
Now, `inputRef.current` will point to the actual DOM input element.

### Key Points to Remember
- `useRef` does **not** notify you when the object changes. Mutating `current` won’t cause a re-render.
- The `.current` property is mutable.
- `useRef` is commonly used for **imperative actions** (like focusing, scrolling, or measuring).

### When Should You Use `useRef`?
- When you need to access a DOM element directly.
- When you want to persist values across renders without triggering a re-render.
- When you need to integrate with libraries that require direct DOM access.

### Common Pitfalls
- Don’t use `useRef` as a replacement for state if you want your component to re-render when the value changes.
- Be cautious with refs in lists or dynamic components—ensure each ref is attached to the right element.

---

## 2. Step-by-Step Examples with Code

### Example 1: Focusing an Input Field

Let’s create a component with a text input and a button. Clicking the button should focus the input.

```jsx
import React, { useRef } from "react";

function FocusInput() {
  const inputRef = useRef(null);

  const handleFocus = () => {
    // Access the input DOM node and call focus()
    inputRef.current.focus();
  };

  return (
    <div>
      <input ref={inputRef} type="text" placeholder="Click the button to focus me" />
      <button onClick={handleFocus}>Focus Input</button>
    </div>
  );
}

export default FocusInput;
```

**Step-by-step:**
1. Import `useRef` from React.
2. Call `useRef(null)` to create a ref object.
3. Assign this ref to the input’s `ref` attribute.
4. In the button’s click handler, call `inputRef.current.focus()` to focus the input.

### Example 2: Reading Input Value with useRef (Uncontrolled Component)

```jsx
import React, { useRef } from "react";

function UncontrolledInput() {
  const inputRef = useRef(null);

  const handleShowValue = () => {
    alert(`Input value: ${inputRef.current.value}`);
  };

  return (
    <div>
      <input ref={inputRef} type="text" />
      <button onClick={handleShowValue}>Show Input Value</button>
    </div>
  );
}

export default UncontrolledInput;
```
**Explanation:**  
Here, rather than using state, we directly read the value from the DOM node when needed. This is called an **uncontrolled component**.

### Example 3: Persisting a Mutable Value

```jsx
import React, { useRef, useState } from "react";

function TimerExample() {
  const timerId = useRef(null);
  const [seconds, setSeconds] = useState(0);

  const startTimer = () => {
    if (!timerId.current) {
      timerId.current = setInterval(() => setSeconds(s => s + 1), 1000);
    }
  };

  const stopTimer = () => {
    clearInterval(timerId.current);
    timerId.current = null;
  };

  return (
    <div>
      <p>Seconds: {seconds}</p>
      <button onClick={startTimer}>Start</button>
      <button onClick={stopTimer}>Stop</button>
    </div>
  );
}

export default TimerExample;
```
**Explanation:**  
Here, `useRef` is used to store a timer ID that persists between renders, but changing it doesn’t cause a re-render.

---

## 3. DETAILED EXERCISES SECTION

---

### Exercise 1: Auto-Focus an Input on Mount  
**Difficulty:** Beginner  
**Estimated Time:** 10-15 minutes  
**Objective:** Use `useRef` to automatically focus a text input when the component renders.

**Description:**  
It’s common to auto-focus an input field (like a login form) when a page loads to improve usability. In this exercise, you’ll create a component that automatically focuses an input field as soon as it appears.

**Instructions:**  
1. Create a new React functional component called `AutoFocusInput`.
2. Use the `useRef` hook to create a reference for the input element.
3. Use the `useEffect` hook to focus the input as soon as the component mounts.
4. Render a single text input field.

**Expected Outcome:**  
When the component is rendered, the input field should have focus immediately—so you can start typing without clicking.

**Hints:**  
- Remember, to focus a DOM node, call `.focus()` on it.
- Use `useEffect` with an empty dependency array `[]` to run code _once_ after the component mounts.

**Sample Solution/Approach:**
```jsx
import React, { useRef, useEffect } from "react";

function AutoFocusInput() {
  const inputRef = useRef(null);

  useEffect(() => {
    inputRef.current.focus();
  }, []);

  return (
    <input ref={inputRef} type="text" placeholder="I'm auto-focused!" />
  );
}
```

**Real-World Application:**  
Auto-focusing fields is used in login forms, search bars, or chat apps for a better user experience.

**Extension Challenge:**  
Add a button that, when clicked, blurs (removes focus from) the input field.

---

### Exercise 2: Creating a Simple Uncontrolled Form  
**Difficulty:** Beginner  
**Estimated Time:** 15-20 minutes  
**Objective:** Use `useRef` to retrieve the value of an input on button click, without using state.

**Description:**  
Uncontrolled components allow you to access form values directly from the DOM, rather than syncing with React state. In this exercise, build a form where clicking a button shows the entered name using `alert`, but without using `useState`.

**Instructions:**  
1. Create a component called `ShowNameForm`.
2. Add an input field for the user to enter their name.
3. Use `useRef` to reference the input element.
4. Add a button labeled “Show Name.” When clicked, display the input’s value in an `alert`.
5. (Optional) Clear the input after showing the name.

**Expected Outcome:**  
Entering a name and clicking the button should show an alert with the typed name.

**Hints:**  
- Access the input’s value with `inputRef.current.value`.
- You can clear the input by setting `inputRef.current.value = ''`.

**Sample Solution/Approach:**
```jsx
import React, { useRef } from "react";

function ShowNameForm() {
  const nameRef = useRef(null);

  const handleShowName = () => {
    alert(`Your name is: ${nameRef.current.value}`);
    nameRef.current.value = "";
  };

  return (
    <div>
      <input ref={nameRef} type="text" placeholder="Enter your name" />
      <button onClick={handleShowName}>Show Name</button>
    </div>
  );
}
```

**Real-World Application:**  
This pattern is useful for quick forms, search bars, or when integrating with legacy code.

**Extension Challenge:**  
Add a second input for the user’s email and display both values in the alert.

---

### Exercise 3: Scroll to a Section on Button Click  
**Difficulty:** Intermediate  
**Estimated Time:** 20-25 minutes  
**Objective:** Use `useRef` to scroll to a specific section of a page.

**Description:**  
Long pages often include “Scroll to Section” buttons for navigation. In this exercise, you’ll create a page with two sections and a button that scrolls smoothly to the second section using a ref.

**Instructions:**  
1. Create a component called `ScrollToSection`.
2. Render two vertically spaced sections (divs) with some content.
3. Use `useRef` to reference the second section.
4. Add a button at the top. When clicked, use the DOM API to scroll the referenced section into view.
5. Use `scrollIntoView({ behavior: 'smooth' })` for smooth scrolling.

**Expected Outcome:**  
Clicking the button should smoothly scroll the page to the second section.

**Hints:**  
- Use `sectionRef.current.scrollIntoView({ behavior: 'smooth' })`.
- Make sure your sections are tall enough for scrolling.

**Sample Solution/Approach:**
```jsx
import React, { useRef } from "react";

function ScrollToSection() {
  const sectionRef = useRef(null);

  const handleScroll = () => {
    sectionRef.current.scrollIntoView({ behavior: "smooth" });
  };

  return (
    <div>
      <button onClick={handleScroll}>Go to Section 2</button>
      <div style={{ height: "500px", background: "#eee", margin: "2rem 0" }}>
        <h2>Section 1</h2>
        <p>Some content...</p>
      </div>
      <div
        ref={sectionRef}
        style={{ height: "500px", background: "#cfc", margin: "2rem 0" }}
      >
        <h2>Section 2</h2>
        <p>This is the target section.</p>
      </div>
    </div>
  );
}
```

**Real-World Application:**  
Used in documentation sites, landing pages, or any app where “jump to section” is needed.

**Extension Challenge:**  
Add more sections and a navigation bar that scrolls to each section.

---

### Exercise 4: Tracking Previous Value with useRef  
**Difficulty:** Intermediate  
**Estimated Time:** 20 minutes  
**Objective:** Use `useRef` to persist the previous value of a prop or state variable.

**Description:**  
Sometimes you need to compare the current and previous values of a variable (e.g., for animations or data fetching). In this exercise, track and display the previous count value in a simple counter app.

**Instructions:**  
1. Create a `CounterWithPrev` component with a button to increment a count (using `useState`).
2. Use `useRef` to store the previous count value.
3. Use `useEffect` to update the ref after each render.
4. Display both the current and previous count values.

**Expected Outcome:**  
Clicking the button increments the counter, and the UI shows both the current value and the previous value.

**Hints:**  
- Use `useEffect(() => { prevRef.current = count; }, [count])`.
- Initialize the ref with `useRef()`.

**Sample Solution/Approach:**
```jsx
import React, { useState, useRef, useEffect } from "react";

function CounterWithPrev() {
  const [count, setCount] = useState(0);
  const prevCount = useRef();

  useEffect(() => {
    prevCount.current = count;
  }, [count]);

  return (
    <div>
      <p>Current count: {count}</p>
      <p>Previous count: {prevCount.current}</p>
      <button onClick={() => setCount(count + 1)}>Increment</button>
    </div>
  );
}
```

**Real-World Application:**  
Useful for transitions, analytics (e.g., detecting changes), or custom hooks.

**Extension Challenge:**  
Show a message if the count increases by more than 1 in a single click.

---

### Exercise 5: Integrating with a Third-Party Library  
**Difficulty:** Challenge  
**Estimated Time:** 25-30 minutes  
**Objective:** Use `useRef` to integrate a third-party library that requires direct DOM access (e.g., focusing, measuring, or animations).

**Description:**  
Many third-party JavaScript libraries (for tooltips, charts, or animations) expect a direct DOM node to attach themselves. In this exercise, use `useRef` to integrate the [focus-trap](https://github.com/focus-trap/focus-trap) library, or simulate a simple focus trap for a modal dialog.

**Instructions:**  
1. Create a `Modal` component that displays an input field inside a modal dialog.
2. Use `useRef` to reference the input field.
3. When the modal opens, focus the input automatically.
4. (Optional: Advanced) Trap focus inside the modal using keyboard navigation.

**Expected Outcome:**  
When the modal appears, the input is focused immediately.

**Hints:**  
- Use `useEffect` to focus when the modal opens.
- You can simulate a modal by conditionally rendering a div over the page.

**Sample Solution/Approach:**
```jsx
import React, { useRef, useEffect, useState } from "react";

function SimpleModal({ isOpen, onClose }) {
  const inputRef = useRef(null);

  useEffect(() => {
    if (isOpen) {
      inputRef.current.focus();
    }
  }, [isOpen]);

  if (!isOpen) return null;

  return (
    <div style={{
      position: "fixed", top: 0, left: 0, right: 0, bottom: 0,
      background: "rgba(0,0,0,0.5)", display: "flex", alignItems: "center", justifyContent: "center"
    }}>
      <div style={{ background: "#fff", padding: "2rem" }}>
        <input ref={inputRef} type="text" placeholder="Type in modal" />
        <button onClick={onClose}>Close</button>
      </div>
    </div>
  );
}

function App() {
  const [isModalOpen, setModalOpen] = useState(false);
  return (
    <div>
      <button onClick={() => setModalOpen(true)}>Open Modal</button>
      <SimpleModal isOpen={isModalOpen} onClose={() => setModalOpen(false)} />
    </div>
  );
}
```

**Real-World Application:**  
Essential for accessibility in modals, tooltips, popovers, and integrating with animation libraries.

**Extension Challenge:**  
Implement basic keyboard navigation to trap focus inside the modal.

---

## 4. Additional Resources for Further Learning

- [React Docs: useRef](https://react.dev/reference/react/useRef)
- [React Docs: Refs and the DOM](https://react.dev/learn/referencing-values-with-refs)
- [Blog: When to useRef vs useState](https://kentcdodds.com/blog/understanding-use-ref)
- [MDN: HTMLElement.focus()](https://developer.mozilla.org/en-US/docs/Web/API/HTMLElement/focus)
- [Video: React useRef Hook Tutorial](https://www.youtube.com/watch?v=t2ypzz6gJm0)

---

## 5. Key Takeaways and Summary

- **`useRef` lets you reference DOM elements or persist mutable values across renders.**
- **Changing a `useRef` value does not cause a re-render.**
- **Assign the ref object to the `ref` attribute to access DOM nodes.**
- **Common use cases:** focusing inputs, managing timers, integrating with third-party libraries, storing previous values.
- **Best practices:** Use `useRef` for imperative actions, not for React state management.
- **You can use `useRef` to create accessible, interactive, and dynamic user experiences in React.**

---

By mastering `useRef`, you unlock powerful techniques for handling direct DOM interactions and building more sophisticated React components!

## 💪 Hands-On Exercises

> **Important:** These exercises are designed to reinforce your understanding through practical application. Take your time with each one, and don't hesitate to revisit the lesson content if needed.

### Exercise 1

📝 **Task:** Skill Level:** Beginner

---

### Exercise 2

📝 **Task:** Step-by-step:**

---

### Exercise 3

📝 **Task:** Explanation:**

---

### Exercise 4

📝 **Task:** Explanation:**

---

### Exercise 5

📝 **Task:** 

---

### Exercise 6

📝 **Task:** Difficulty:** Beginner

---

### Exercise 7

📝 **Task:** Estimated Time:** 10-15 minutes

---

### Exercise 8

📝 **Task:** Objective:** Use `useRef` to automatically focus a text input when the component renders.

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

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 14

📝 **Task:** Real-World Application:**

---

### Exercise 15

📝 **Task:** Extension Challenge:**

---

### Exercise 16

📝 **Task:** Difficulty:** Beginner

---

### Exercise 17

📝 **Task:** Estimated Time:** 15-20 minutes

---

### Exercise 18

📝 **Task:** Objective:** Use `useRef` to retrieve the value of an input on button click, without using state.

---

### Exercise 19

📝 **Task:** Description:**

---

### Exercise 20

📝 **Task:** Instructions:**

---

### Exercise 21

📝 **Task:** Expected Outcome:**

---

### Exercise 22

📝 **Task:** Hints:**

---

### Exercise 23

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 24

📝 **Task:** Real-World Application:**

---

### Exercise 25

📝 **Task:** Extension Challenge:**

---

### Exercise 26

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 27

📝 **Task:** Estimated Time:** 20-25 minutes

---

### Exercise 28

📝 **Task:** Objective:** Use `useRef` to scroll to a specific section of a page.

---

### Exercise 29

📝 **Task:** Description:**

---

### Exercise 30

📝 **Task:** Instructions:**

---

### Exercise 31

📝 **Task:** Expected Outcome:**

---

### Exercise 32

📝 **Task:** Hints:**

---

### Exercise 33

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 34

📝 **Task:** Real-World Application:**

---

### Exercise 35

📝 **Task:** Extension Challenge:**

---

### Exercise 36

📝 **Task:** Difficulty:** Intermediate

---

### Exercise 37

📝 **Task:** Estimated Time:** 20 minutes

---

### Exercise 38

📝 **Task:** Objective:** Use `useRef` to persist the previous value of a prop or state variable.

---

### Exercise 39

📝 **Task:** Description:**

---

### Exercise 40

📝 **Task:** Instructions:**

---

### Exercise 41

📝 **Task:** Expected Outcome:**

---

### Exercise 42

📝 **Task:** Hints:**

---

### Exercise 43

📝 **Task:** Use `useEffect(() => { prevRef.current = count; }, [count])`.

---

### Exercise 44

📝 **Task:** Initialize the ref with `useRef()`.

---

### Exercise 45

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 46

📝 **Task:** Real-World Application:**

---

### Exercise 47

📝 **Task:** Extension Challenge:**

---

### Exercise 48

📝 **Task:** 

---

### Exercise 49

📝 **Task:** Difficulty:** Challenge

---

### Exercise 50

📝 **Task:** Estimated Time:** 25-30 minutes

---

### Exercise 51

📝 **Task:** Objective:** Use `useRef` to integrate a third-party library that requires direct DOM access (e.g., focusing, measuring, or animations).

---

### Exercise 52

📝 **Task:** Description:**

---

### Exercise 53

📝 **Task:** Instructions:**

---

### Exercise 54

📝 **Task:** Expected Outcome:**

---

### Exercise 55

📝 **Task:** Hints:**

---

### Exercise 56

📝 **Task:** Sample Solution/Approach:**

---

### Exercise 57

📝 **Task:** Real-World Application:**

---

### Exercise 58

📝 **Task:** Extension Challenge:**

---

### Exercise 59

📝 **Task:** **Best practices:** Use `useRef` for imperative actions, not for React state management.

---

### Exercise 60

📝 **Task:** **You can use `useRef` to create accessible, interactive, and dynamic user experiences in React.**

---

### Exercise 61

📝 **Task:** 

---

### 🏆 Challenge Yourself

After completing all exercises:
- Try combining concepts from multiple exercises
- Modify the exercises to explore edge cases
- Create your own exercise based on the lesson content

## 📖 Additional Resources

Explore these resources for deeper understanding:

- 
- `useRef` does **not** notify you when the object changes. Mutating `current` won’t cause a re-render.
- The `.current` property is mutable.
- `useRef` is commonly used for **imperative actions** (like focusing, scrolling, or measuring).
- When you need to access a DOM element directly.
- When you want to persist values across renders without triggering a re-render.
- When you need to integrate with libraries that require direct DOM access.
- Don’t use `useRef` as a replacement for state if you want your component to re-render when the value changes.
- Be cautious with refs in lists or dynamic components—ensure each ref is attached to the right element.
- 
- 
- Remember, to focus a DOM node, call `.focus()` on it.
- Use `useEffect` with an empty dependency array `[]` to run code _once_ after the component mounts.
- 
- Access the input’s value with `inputRef.current.value`.
- You can clear the input by setting `inputRef.current.value = ''`.
- 
- Use `sectionRef.current.scrollIntoView({ behavior: 'smooth' })`.
- Make sure your sections are tall enough for scrolling.
- 
- Use `useEffect` to focus when the modal opens.
- You can simulate a modal by conditionally rendering a div over the page.
- 
- [React Docs: useRef](https://react.dev/reference/react/useRef)
- [React Docs: Refs and the DOM](https://react.dev/learn/referencing-values-with-refs)
- [Blog: When to useRef vs useState](https://kentcdodds.com/blog/understanding-use-ref)
- [MDN: HTMLElement.focus()](https://developer.mozilla.org/en-US/docs/Web/API/HTMLElement/focus)
- [Video: React useRef Hook Tutorial](https://www.youtube.com/watch?v=t2ypzz6gJm0)
- 
- **`useRef` lets you reference DOM elements or persist mutable values across renders.**
- **Changing a `useRef` value does not cause a re-render.**
- **Assign the ref object to the `ref` attribute to access DOM nodes.**
- **Common use cases:** focusing inputs, managing timers, integrating with third-party libraries, storing previous values.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
