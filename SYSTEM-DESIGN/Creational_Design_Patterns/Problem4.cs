// Shape products are pre-implemented. Do not change them.
using System.Collections;

public static class Shapes {
    public static double Round2(double value) {
        return (long) (value * 100.0 + 0.5) / 100.0;
    }
}

public interface IShape {
    string Name();

    double Area();
}

public class Circle : IShape {
    private readonly double radius;

    public Circle(double radius) {
        this.radius = radius;
    }

    public string Name() {
        return "Circle";
    }

    public double Area() {
        return Shapes.Round2(3.14159265358979 * radius * radius);
    }
}

public class Rectangle : IShape {
    private readonly double width;
    private readonly double height;

    public Rectangle(double width, double height) {
        this.width = width;
        this.height = height;
    }

    public string Name() {
        return "Rectangle";
    }

    public double Area() {
        return width * height;
    }
}

public class Triangle : IShape {
    private readonly double baseLen;
    private readonly double height;

    public Triangle(double baseLen, double height) {
        this.baseLen = baseLen;
        this.height = height;
    }

    public string Name() {
        return "Triangle";
    }

    public double Area() {
        return 0.5 * baseLen * height;
    }
}

// Implement the ShapeCreator abstract class here.
public abstract class ShapeCreator
{
    private IShape shapeInstance = null;
    private int buildCount = 0; 

    public abstract string Kind();
    public abstract IShape CreateShape();

    public IShape Build()
    {
        shapeInstance = CreateShape();
        buildCount++;
        return shapeInstance;
    }

    public double Measure()
    {
        shapeInstance = Build();
        return shapeInstance.Area();
    }

    public string DescribeShape()
    {
        shapeInstance = Build();
        return $"{shapeInstance.Name()} with area: {Shapes.Round2(shapeInstance.Area()).ToString("N2")}";
    }

    public int BuiltCount()
    {
        return buildCount;
    }
}

// Implement the CircleCreator class here.
public class CircleCreator : ShapeCreator
{
    private double radius = 5;

    public override string Kind()
    {
        return "circle";
    }

    public override IShape CreateShape()
    {
        return new Circle(radius);
    }
}

// Implement the RectangleCreator class here.
public class RectangleCreator : ShapeCreator
{
    private double width = 4;
    private double height = 6;

    public override string Kind()
    {
        return "rectangle";
    }

    public override IShape CreateShape()
    {
        return new Rectangle(width, height);
    }
}

// Implement the TriangleCreator class here.
public class TriangleCreator : ShapeCreator
{
    private double height = 8;
    private double baseLen = 3;

    public override string Kind()
    {
        return "triangle";
    }

    public override IShape CreateShape()
    {
        return new Triangle(baseLen, height);
    }
}

// ShapeWorks is pre-implemented. Do not change it.
public class ShapeWorks {
    private readonly ShapeCreator circle = new CircleCreator();
    private readonly ShapeCreator rectangle = new RectangleCreator();
    private readonly ShapeCreator triangle = new TriangleCreator();
    private ShapeCreator active;

    public ShapeWorks() {
        active = circle;
    }

    public bool SetCreator(string kind) {
        if (kind == "circle") {
            active = circle;
            return true;
        }
        if (kind == "rectangle") {
            active = rectangle;
            return true;
        }
        if (kind == "triangle") {
            active = triangle;
            return true;
        }
        return false;
    }

    public string CurrentCreator() {
        return active.Kind();
    }

    public double Area() {
        return active.Measure();
    }

    public string Describe() {
        return active.DescribeShape();
    }

    public int CreatedCount() {
        return circle.BuiltCount() + rectangle.BuiltCount() + triangle.BuiltCount();
    }
}

/**
 * Your ShapeWorks object will be instantiated and called as such:
 * ShapeWorks obj = new ShapeWorks();
 * bool param_1 = obj.SetCreator(kind);
 * string param_2 = obj.CurrentCreator();
 * double param_3 = obj.Area();
 * string param_4 = obj.Describe();
 * int param_5 = obj.CreatedCount();
 */