// Programa de aumentos salariales

bool salida = true;
string nombre = "";
string cedula = "";
string tipoEmpleado = "";

float horasLaboradas = 0;
float precioHora = 0;

byte totalOperarios = 0;
float acumuladoNetoOperarios = 0;

byte totalTecnicos = 0;
float acumuladoNetoTecnicos = 0;

byte totalProfesionales = 0;
float acumuladoNetoProfesionales = 0;

float salarioOrdinario = 0;
float salarioBruto = 0;
float salarioNeto = 0;
float salarioAumentado = 0;

float aumentoOperario = 0.15f;
float aumentoTecnico = 0.10f;
float aumentoProfesional = 0.05f;

float deducciones = 0.0917f;

byte tipoEmpleados()
{
    Console.WriteLine("\nSeleccione el tipo de empleado escribiendo el numero correspondiente: 1-Operario 2-Tecnico  3-Profesional ");
    return byte.Parse(Console.ReadLine());
}

void nombreEmpleado()
{
    Console.WriteLine("Escriba el nombre del empleado: ");
    nombre = Console.ReadLine();
}

void numeroCedula()
{
    Console.WriteLine("Escriba el numero de cedula del empleado: ");
    cedula = Console.ReadLine();
}

void horasLaboradasEmpleado()
{
    Console.WriteLine("Ingrese la cantidad de horas laboradas por el empleado");
    horasLaboradas = float.Parse(Console.ReadLine());
}

void precioHoraEmpleado()
{
    Console.WriteLine("Ingrese el precio por hora del empleado");
    precioHora = float.Parse(Console.ReadLine());
}

float calcularSalarioOrdinario()
{
    salarioOrdinario = horasLaboradas * precioHora;
    return salarioOrdinario;
}

float calcularSalarioBruto()
{
    salarioBruto = salarioOrdinario + salarioAumentado;
    return salarioBruto;
}

float calcularSalarioNeto()
{
    salarioNeto = salarioBruto - (salarioBruto * deducciones);
    return salarioNeto;
}

float promedioNetoOperarios()
{
    if (totalOperarios > 0)
    {
        return acumuladoNetoOperarios / totalOperarios;
    }
    else
    {
        return 0;
    }
}

float promedioNetoTecnicos()
{
    if (totalTecnicos > 0)
    {
        return acumuladoNetoTecnicos / totalTecnicos;
    }
    else
    {
        return 0;
    }
}

float promedioNetoProfesionales()
{
    if (totalProfesionales > 0)
    {
        return acumuladoNetoProfesionales / totalProfesionales;
    }
    else
    {
        return 0;
    }
}

float salarioAumentadoOperario()
{
    salarioAumentado = salarioOrdinario * aumentoOperario;
    return salarioAumentado;
}

float salarioAumentadoTecnico()
{
    salarioAumentado = salarioOrdinario * aumentoTecnico;
    return salarioAumentado;
}

float salarioAumentadoProfesional()
{
    salarioAumentado = salarioOrdinario * aumentoProfesional;
    return salarioAumentado;
}

do
{
    byte opcion = tipoEmpleados();
    nombreEmpleado();
    numeroCedula();
    horasLaboradasEmpleado();
    precioHoraEmpleado();
    calcularSalarioOrdinario();

    switch (opcion)
    {
        case 1:
            tipoEmpleado = "Operario";
            salarioAumentadoOperario();
            calcularSalarioBruto();
            calcularSalarioNeto();
            totalOperarios++;
            acumuladoNetoOperarios += salarioNeto;
            break;

        case 2:
            tipoEmpleado = "Tecnico";
            salarioAumentadoTecnico();
            calcularSalarioBruto();
            calcularSalarioNeto();
            totalTecnicos++;
            acumuladoNetoTecnicos += salarioNeto;
            break;

        case 3:
            tipoEmpleado = "Profesional";
            salarioAumentadoProfesional();
            calcularSalarioBruto();
            calcularSalarioNeto();
            totalProfesionales++;
            acumuladoNetoProfesionales += salarioNeto;
            break;

        default:
            Console.WriteLine("Opcion no valida");
            break;
    }

    Console.WriteLine($"\n Cedula: {cedula} \n Nombre: {nombre} \n Tipo de Empleado: {tipoEmpleado} \n Salario por hora: {precioHora} \n Cantidad de Horas: {horasLaboradas} \n Salario Ordinario: {salarioOrdinario} \n Aumento: {salarioAumentado} \n Salario Bruto: {salarioBruto} \n Deducciones: {deducciones} \n Salario Neto: {salarioNeto}\n");

    Console.WriteLine("¿Desea ingresar otro empleado? (s/n) \n");
    string respuesta = Console.ReadLine();
    if (respuesta.ToLower() == "n")
        salida = false;

}
while (salida);

Console.WriteLine($"\nTotal de Empleados tipo Operarios: {totalOperarios} \nAcumulado de Salario Neto para Operarios: {acumuladoNetoOperarios} \nPromedio Salario Neto para Ope rarios: {promedioNetoOperarios()}");
Console.WriteLine($"\nTotal de Empleados tipo Tecnicos: {totalTecnicos} \nAcumulado de Salario Neto para Tecnicos: {acumuladoNetoTecnicos} \n Promedio Salario Neto para Tecnicos: {promedioNetoTecnicos()}");
Console.WriteLine($"\nTotal de Empleados tipo Profesionales: {totalProfesionales} \nAcumulado de Salario Neto para Profesionales: {acumuladoNetoProfesionales} \nPromedio Salario Neto para Profesionales: {promedioNetoProfesionales()}");
