class Server
{   
    private static int nextId = 0;
    private int id = nextId++;
    private Customer? customer;

    public Server(){}

    public ServerStatus getStatus()
    {
        if (customer == null){
            return ServerStatus.IDLE;
        }
        return ServerStatus.BUSY;
    }

    public int getID()
    {
        return id;
    }

    public void setCustomer(Customer? customer)
    {
        this.customer = customer;
    }

    public Customer? getCustomer()
    {
        return customer;
    }

}