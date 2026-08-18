using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// 1. 统一接口
interface INode
{
    int GetSize();
    void Display(int indent);
}

// 2. 叶子节点
class File : INode
{
    string name; int size;
    public File(string n, int s) { name = n; size = s; }
    public int GetSize() => size;
    public void Display(int indent) => Debug.Log($"{new string(' ', indent)}📄 {name} ({size}KB)");
}

// 3. 组合节点
class Folder : INode
{
    string name;
    List<INode> children = new List<INode>();  // ✅ 可以包含文件和文件夹

    public Folder(string n) { name = n; }
    public void Add(INode child) => children.Add(child);
    public int GetSize() { int total = 0; foreach (var c in children) total += c.GetSize(); return total; }
    public void Display(int indent)
    {
        Debug.Log($"{new string(' ', indent)}📁 {name} ({GetSize()}KB)");
        foreach (var c in children) c.Display(indent + 2);
    }
}

public class CompositeDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Folder root = new Folder("MyDocs");
        Folder pics = new Folder("Pictures");
        pics.Add(new File("photo.jpg", 1024));
        pics.Add(new File("icon.png", 50));
        root.Add(pics);
        root.Add(new File("readme.txt", 2));

        root.Display(0);  // 统一显示整个树
        Debug.Log($"总大小: {root.GetSize()}KB");
    }

    // Update is called once per frame
    void Update()
    {

    }
}
