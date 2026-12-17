public class MyHashSet {
    List<List<int>> buckets = new List<List<int>>();
    public MyHashSet() {
        for(int i=0;i<1000;i++){
            buckets.Add(new List<int>());
        }
    }
    
    public void Add(int key) {
        if(!buckets[GetRemainder(key)].Contains(key)){
            buckets[GetRemainder(key)].Add(key);
        }
    }
    
    public void Remove(int key) {
        buckets[GetRemainder(key)].Remove(key);
    }
    
    public bool Contains(int key) {
        return buckets[GetRemainder(key)].Contains(key);
    }
    public int GetRemainder(int key){
        return  key%1000;
    }
}

/**
 * Your MyHashSet object will be instantiated and called as such:
 * MyHashSet obj = new MyHashSet();
 * obj.Add(key);
 * obj.Remove(key);
 * bool param_3 = obj.Contains(key);
 */