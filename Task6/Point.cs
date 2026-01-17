public struct Point {
    private int _n;
    private int _b;
    public Point(int n,int b){
        _n=n;
        _b=b;
    }
    public int DistanceTo (Point other){
        int cnt =0;
        int sum=0;
        for (int i=_n+1;i<other._n; i++)
        {
            cnt+=1;
        }
        for (int i=_b+1;i<other._b; i++)
        {
            sum+=1;
        }
        return cnt+sum;
    }
}