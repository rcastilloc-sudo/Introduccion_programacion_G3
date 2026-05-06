#include <iostream>
#include <cmath>

using namespace std;

int main()
{
    float num, rqd2;
    cout << "Dime un numero \n";
    cin >> num;

    rqd2 = sqrt(num);

    cout << "El resultado es: " << rqd2 << endl;
    
    return 0;
}