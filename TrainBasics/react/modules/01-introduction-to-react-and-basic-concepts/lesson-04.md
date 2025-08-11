# Lesson 04: State and Props in React

**Module:** Introduction to React and Basic Concepts  

## 🎯 Learning Objectives

By the end of this lesson, you will be able to:

- Learn how to manage state in class components
- Understand the role of props in component communication

## 📚 Lesson Content

# Module: Introduction to React and Basic Concepts
## Lesson: State and Props in React
### Topic: React Hooks

---

### Learning Objectives:
- Learn how to manage state in class components
- Understand the role of props in component communication

---

### 1. Comprehensive Explanation of the Concepts

In React, managing state and handling component communication are foundational concepts that ensure dynamic and responsive web applications. Understanding state in class components and the role of props are crucial for both new and experienced developers.

#### State in Class Components
In React, "state" refers to the data that determines the behavior and rendering of components. In class components, state is managed within the component itself using `this.state` and is updated using `this.setState()`. Here’s what you need to know:

- **Initialization**: State in class components is typically initialized in the constructor of the component class.
- **Usage**: State can be accessed using `this.state.propertyName` within the component.
- **Update**: To update state, use `this.setState()`, passing an object with updated values. React will automatically merge provided states with the current state and re-render the component.

#### Props
Props (short for properties) are a way of passing data from parent components to child components. They are read-only and help in creating reusable components. Here’s how props work:

- **Passing Props**: Data is passed down the component tree via props. For instance, `<ChildComponent propName={value} />` passes the value to the child component.
- **Accessing Props**: In class components, props can be accessed via `this.props.propName`.
- **Read-Only**: Props should not be modified inside the component. They are immutable from within the component that receives them.

### 2. Step-by-Step Examples with Code

#### Example 1: Managing State in Class Component
```javascript
import React, { Component } from 'react';

class Counter extends Component {
  constructor(props) {
    super(props);
    this.state = {
      count: 0
    };
  }

  incrementCount = () => {
    this.setState(prevState => ({
      count: prevState.count + 1
    }));
  };

  render() {
    return (
      <div>
        <h1>Count: {this.state.count}</h1>
        <button onClick={this.incrementCount}>Increment</button>
      </div>
    );
  }
}

export default Counter;
```

#### Example 2: Using Props in Component
```javascript
import React, { Component } from 'react';

class Welcome extends Component {
  render() {
    return <h1>Hello, {this.props.name}!</h1>;
  }
}

function App() {
  return <Welcome name="React Learner" />;
}

export default App;
```

### 3. Hands-On Exercises

#### Exercise 1: Basic State Management
Create a class component that manages an `isToggleOn` state, which toggles between true and false on button click.

#### Exercise 2: Passing and Displaying Props
Modify the `Welcome` component to accept and display a `greeting` prop alongside the name.

#### Exercise 3: Complex State Handling
Develop a class component that manages an array of items. Implement functionalities to add and remove items from the array using state.

### 4. Additional Resources for Further Learning

- **React Official Documentation**: [React Docs](https://reactjs.org/docs/getting-started.html)
- **Video Tutorials**: React Crash Course on [YouTube](https://youtube.com)
- **Interactive Learning**: [Codecademy’s React Course](https://codecademy.com/learn/react-101)

### 5. Key Takeaways and Summary

- **State** is internal and local to the component; it can be updated using `this.setState()`.
- **Props** are used to pass data and event handlers down to child components.
- Both state and props are essential for dynamic and interactive React applications.

By grasping these concepts, you'll be well-equipped to build more complex and dynamic web applications using React.

## 📖 Additional Resources

Explore these resources for deeper understanding:

- **React Official Documentation**: [React Docs](https://reactjs.org/docs/getting-started.html)
- **Video Tutorials**: React Crash Course on [YouTube](https://youtube.com)
- **Interactive Learning**: [Codecademy’s React Course](https://codecademy.com/learn/react-101)
- **State** is internal and local to the component; it can be updated using `this.setState()`.
- **Props** are used to pass data and event handlers down to child components.
- Both state and props are essential for dynamic and interactive React applications.

## ✅ Lesson Summary

In this lesson, you've learned about the key concepts covered above. Make sure to:

- Review the main concepts
- Complete all exercises
- Explore the additional resources
- Take notes for future reference

---

[← Back to Module](README.md) | [Next Lesson →](#)
