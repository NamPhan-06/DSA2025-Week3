using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.IO;

public class Node
{
    public object data;
    public Node next;
}

public class MyStack
{
    public Node top;

    public bool IsEmpty()
    {
        return top == null;
    }

    public void Push(object newele)
    {
        Node newnode = new Node();
        newnode.data = newele;
        newnode.next = top;
        top = newnode;
    }

    public object Pop()
    {
        if (IsEmpty())
            return null;
        else
        {
            Node result = top;
            top = top.next;
            return result.data;
        }
    }

    public object Peek()
    {
        if (IsEmpty())
            return null;
        else
            return top.data;
    }

    public bool IsExist(object data)
    {
        if (this.IsEmpty())
            return false;

        MyStack tempStack = new MyStack();
        bool found = false;

        while (this.IsEmpty() == false)
        {
            object temp = this.Pop();
            tempStack.Push(temp);
            if (temp.Equals(data))
            {
                found = true;
            }
        }

        while (tempStack.IsEmpty() == false)
            this.Push(tempStack.Pop());

        return found;
    }

    public void Swap(object a, object b)
    {
        if (!this.IsExist(a) || !this.IsExist(b))
        {
            return;
        }

        MyStack tempStack = new MyStack();

        while (this.IsEmpty() == false)
        {
            tempStack.Push(this.Pop());
        }

        while (tempStack.IsEmpty() == false)
        {
            object temp = tempStack.Pop();
            if (temp.Equals(a))
                this.Push(b);
            else if (temp.Equals(b))
                this.Push(a);
            else
                this.Push(temp);
        }
    }
}

public class Node2
{
    public Node2 prev, next;
    public object data;
}

public class MyQueue
{
    Node2 front, rear;

    public bool IsEmpty()
    {
        return front == null; 
    }

    public void Enqueue(object ele)
    {
        Node2 n = new Node2();
        n.data = ele;
        if (IsEmpty()) 
        {
            front = n;
            rear = n;
        }
        else
        {
            rear.next = n; 
            n.prev = rear; 
            rear = n;     
        }
    }

    public object Dequeue() 
    {
        if (IsEmpty()) return null;

        Node2 d = front;
        front = front.next; 

        if (front == null) 
            rear = null;
        else
            front.prev = null; 

        return d.data;
    }

    public object Peek()
    {
        if (IsEmpty())
            return null;
        return front.data; 
    }

    public bool IsExist(object data)
    {
        if (IsEmpty())
            return false;

        Node2 current = front;
        while (current != null)
        {
            if (current.data.Equals(data))
            {
                return true;
            }
            current = current.next;
        }
        return false;
    }

    public void Swap(object a, object b)
    {
        Node2 nodeA = null;
        Node2 nodeB = null;
        Node2 current = front;

        while (current != null)
        {
            if (current.data.Equals(a))
            {
                nodeA = current;
            }
            if (current.data.Equals(b))
            {
                nodeB = current;
            }
            current = current.next;
        }

        if (nodeA != null && nodeB != null)
        {
            object temp = nodeA.data;
            nodeA.data = nodeB.data;
            nodeB.data = temp;
        }
    }
}

public class InfixToPostfixConverter
{
    private static int GetPrecedence(char op)
    {
        switch (op)
        {
            case '+':
            case '-':
                return 1;
            case '*':
            case '/':
                return 2;
            case '^':
                return 3;
        }
        return -1;
    }
    public static string Convert(string infixExpression)
    {
        StringBuilder output = new StringBuilder();
        Stack<char> operatorStack = new Stack<char>();

        string[] tokens = infixExpression.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (string token in tokens)
        {
            if (double.TryParse(token, out _))
            {
                output.Append(token).Append(" ");
            }
            else if (token == "(")
            {
                operatorStack.Push(token[0]);
            }
            else if (token == ")")
            {
                while (operatorStack.Count > 0 && operatorStack.Peek() != '(')
                {
                    output.Append(operatorStack.Pop()).Append(" ");
                }
                operatorStack.Pop();
            }
            else
            {
                char currentOp = token[0];
                while (operatorStack.Count > 0 && GetPrecedence(operatorStack.Peek()) >= GetPrecedence(currentOp))
                {
                    output.Append(operatorStack.Pop()).Append(" ");
                }
                operatorStack.Push(currentOp);
            }
        }

        while (operatorStack.Count > 0)
        {
            output.Append(operatorStack.Pop()).Append(" ");
        }

        return output.ToString().Trim();
    }
}

public class PostfixEvaluator
{
    public static double Evaluate(string postfixExpression)
    {
        Stack<double> operandStack = new Stack<double>();

        string[] tokens = postfixExpression.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (string token in tokens)
        {
            if (double.TryParse(token, out double number))
            {
                operandStack.Push(number);
            }
            else
            {
                if (operandStack.Count < 2)
                {
                    throw new ArgumentException("Biểu thức hậu tố không hợp lệ!");
                }

                double operand2 = operandStack.Pop();
                double operand1 = operandStack.Pop();

                double result = 0;
                switch (token)
                {
                    case "+":
                        result = operand1 + operand2;
                        break;
                    case "-":
                        result = operand1 - operand2;
                        break;
                    case "*":
                        result = operand1 * operand2;
                        break;
                    case "/":
                        if (operand2 == 0)
                        {
                            throw new DivideByZeroException("Lỗi chia cho 0!");
                        }
                        result = operand1 / operand2;
                        break;
                    case "^":
                        result = Math.Pow(operand1, operand2);
                        break;
                    default:
                        throw new ArgumentException($"Toán tử không hợp lệ: {token}");
                }

                operandStack.Push(result);
            }
        }

        if (operandStack.Count != 1)
        {
            throw new ArgumentException("Biểu thức hậu tố không hợp lệ!");
        }

        return operandStack.Pop();
    }
}

public class HtmlValidator
{
    public static bool IsHtmlBalanced(string htmlContent)
    {
        Stack<string> tagStack = new Stack<string>();

        string pattern = @"<(/?)(\w+)[^>]*>";
        MatchCollection matches = Regex.Matches(htmlContent, pattern);

        foreach (Match match in matches)
        {
            string tagName = match.Groups[2].Value.ToLower();

            if (IsSelfClosingTag(tagName))
            {
                continue;
            }

            bool isClosingTag = match.Groups[1].Value == "/";

            if (isClosingTag)
            {
                if (tagStack.Count == 0)
                {
                    Console.WriteLine($"Error: Close tag </{tagName}> do not match a corresponding open tag.");
                    return false;
                }

                string openTag = tagStack.Pop();
                if (openTag != tagName)
                {
                    Console.WriteLine($"Error: </{tagName}> do not match with open tag <{openTag}>.");
                    return false;
                }
            }
            else 
            {
                tagStack.Push(tagName);
            }
        }

        if (tagStack.Count > 0)
        {
            Console.WriteLine($"Error: Tag <{tagStack.Peek()}> was not closed.");
            return false;
        }

        return true;
    }

    private static bool IsSelfClosingTag(string tagName)
    {
        var selfClosingTags = new HashSet<string> { "br", "hr", "img", "input", "meta", "link" };
        return selfClosingTags.Contains(tagName.ToLower());
    }
}
internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Stack Test");
        MyStack stack = new MyStack();
        stack.Push(10);
        stack.Push(20);
        stack.Push(30);
        stack.Push(40);
        stack.Push(50);

        Console.WriteLine("Original Stack (top to bottom): 50, 40, 30, 20, 10");

        stack.Swap(20, 40);
        Console.WriteLine("Stack after swapping 20 and 40:");
        while (!stack.IsEmpty())
        {
            Console.Write(stack.Pop() + " "); 
        }
        Console.WriteLine("\n");

        Console.WriteLine("Queue Test");
        MyQueue queue = new MyQueue();
        queue.Enqueue(10);
        queue.Enqueue(20);
        queue.Enqueue(30);
        queue.Enqueue(40);
        queue.Enqueue(50);

        Console.WriteLine("Original Queue (front to rear): 10, 20, 30, 40, 50");
        Console.WriteLine("Peek(): " + queue.Peek()); 
        Console.WriteLine("Is 30 exist? " + queue.IsExist(30)); 
        Console.WriteLine("Is 99 exist? " + queue.IsExist(99)); 

        queue.Swap(20, 40);
        Console.WriteLine("Queue after swapping 20 and 40:");
        while (!queue.IsEmpty())
        {
            Console.Write(queue.Dequeue() + " "); 
        }
        Console.WriteLine();

        string infix = "( 3 + 4 ) * 5 - 6 / 2";

        string postfix = InfixToPostfixConverter.Convert(infix);
        Console.WriteLine();
        Console.WriteLine("Infix expression:   " + infix);
        Console.WriteLine("Postfix expression:  " + postfix);

        Console.WriteLine();

        try
        {
            double result = PostfixEvaluator.Evaluate(postfix);
            Console.WriteLine("Postfix expression: " + postfix);
            Console.WriteLine("Result: " + result);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }

        Console.WriteLine();
        string filePath = "test.html";

        string validHtml = @"
        <html>
            <body>
                <h1>Welcome</h1>
                <p>This is a paragraph with an image <img src='photo.jpg'>.</p>
            </body>
        </html>";
        File.WriteAllText(filePath, validHtml);

        Console.WriteLine("HTML Valid Test");
        string contentToTest = File.ReadAllText(filePath);
        if (HtmlValidator.IsHtmlBalanced(contentToTest))
        {
            Console.WriteLine("Result: Valid");
        }


        string invalidHtmlOrder = "<html><body><p>Hello</div></body></html>";
        File.WriteAllText(filePath, invalidHtmlOrder);

        Console.WriteLine("HTML Invalid Order Test");
        contentToTest = File.ReadAllText(filePath);
        if (!HtmlValidator.IsHtmlBalanced(contentToTest))
        {
            Console.WriteLine("Result: Invalid Order");
        }


        string missingClosingTagHtml = "<html><body><p>This is not closed.";
        File.WriteAllText(filePath, missingClosingTagHtml);

        Console.WriteLine("HTML Not Closed Test");
        contentToTest = File.ReadAllText(filePath);
        if (!HtmlValidator.IsHtmlBalanced(contentToTest))
        {
            Console.WriteLine("Result: Tag was not closed");
        }
    }
}








