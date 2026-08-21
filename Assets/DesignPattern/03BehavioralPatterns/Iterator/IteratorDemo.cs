using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 1. 迭代器接口
interface IIterator<T>
{
    bool HasNext();
    T Next();
}

// 2. 聚合对象
class MyCollection<T>
{
    private List<T> _items = new List<T>();

    public void Add(T item) => _items.Add(item);

    // 创建迭代器
    public IIterator<T> GetIterator()
    {
        return new MyIterator(_items);
    }

    // 内部迭代器类
    private class MyIterator : IIterator<T>
    {
        private List<T> _items;
        private int _position = -1;

        public MyIterator(List<T> items) => _items = items;

        public bool HasNext() => _position + 1 < _items.Count;

        public T Next()
        {
            if (HasNext())
            {
                _position++;
                return _items[_position];
            }
            return default(T);
        }
    }
}

public class IteratorDemo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        // 使用迭代器其实就是封装遍历方法
        // 这样可以自定义遍历顺序，避免在客户端完成这些工作

        // 3. 使用
        var collection = new MyCollection<string>();
        collection.Add("A");
        collection.Add("B");
        collection.Add("C");

        var iter = collection.GetIterator();
        while (iter.HasNext())
        {
            Debug.Log(iter.Next());  // A, B, C
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
