var l1 = new Node(2, new Node(4, new Node(3)));
var l2 = new Node(5, new Node(6, new Node(4)));

var result = AddTwoNumbers(l1, l2);

while (result != null)
{
    Console.Write(result.Value);
    Console.Write(",");
    result = result.Next;
}

Console.ReadLine();


static Node AddTwoNumbers(Node l1, Node l2)
{
    int remainder = 0;

    Node? emptyHead = new Node();

    Node? current = emptyHead;

    while(l1 != null || l2 != null || remainder != 0)
    {
        int sum = remainder;

        if (l1 != null)
        {
            sum += l1.Value;
            l1 = l1.Next;
        }
        if (l2 != null)
        {
            sum += l2.Value;
            l2 = l2.Next;
        }

        remainder = sum / 10;

        int intermediateResult = sum % 10;

        current.Next = new Node(intermediateResult);
        current = current.Next;
    }

    return emptyHead.Next;
}



class Node
{
    public int Value { get; set; }

    public Node? Next { get; set; }

    public Node(int value = 0, Node? next = null)
    {
        Value = value;
        Next = next;
    }
}





