using System;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        string cuentaCorrecta = "100200300";
        string pinCorrecto = "2580";
        string nombreCliente = "Juan Perez";
        double saldoDisponible = 2750.50;
        double limiteDiario = 1200.00;
        double montoRetiradoHoy = 350.00;

        Console.WriteLine("==================================================");
        Console.WriteLine("                  BANCO TECH                      ");
        Console.WriteLine("         Sistema de Cajero Automatico             ");
        Console.WriteLine("==================================================");
        Console.Write("\nIngrese su numero de cuenta: ");
        string cuentaIngresada = Console.ReadLine();

        if (cuentaIngresada != cuentaCorrecta)
        {
            Console.WriteLine("\n[Error] Cuenta no encontrada.");
            Console.WriteLine("==================================================");
            return;
        }

        Console.Write("Ingrese su PIN: ");
        string pinIngresado = Console.ReadLine();

        if (pinIngresado != pinCorrecto)
        {
            Console.WriteLine("\n[Error] PIN incorrecto.");
            Console.WriteLine("=================================================");
            return;
        }

        bool salir = false;

        while (!salir)
        {
            Console.WriteLine("\n==================================================");
            Console.WriteLine("                   BANCO TECH                     ");
            Console.WriteLine("==================================================");
            Console.WriteLine(" Bienvenido: " + nombreCliente);
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine(" Seleccione una opcion:                           ");
            Console.WriteLine("   1. Consultar saldo                             ");
            Console.WriteLine("   2. Retirar dinero                              ");
            Console.WriteLine("   3. Depositar dinero                            ");
            Console.WriteLine("   4. Transferir dinero                           ");
            Console.WriteLine("   5. Cambiar PIN                                 ");
            Console.WriteLine("   6. Simular prestamo                            ");
            Console.WriteLine("   7. Ver resumen de cuenta                       ");
            Console.WriteLine("   8. Salir                                       ");
            Console.WriteLine("==================================================");
            Console.Write(" Opcion: ");

            string opcionStr = Console.ReadLine();

            if (int.TryParse(opcionStr, out int opcion))
            {
                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("\n--------------------------------------------------");
                        Console.WriteLine("              --- CONSULTA DE SALDO ---           ");
                        Console.WriteLine("--------------------------------------------------");
                        Console.WriteLine(" Saldo actual:               $ " + saldoDisponible.ToString("F2"));
                        Console.WriteLine(" Saldo disponible para retiro: $ " + saldoDisponible.ToString("F2"));
                        double limiteRestanteConsulta = limiteDiario - montoRetiradoHoy;
                        Console.WriteLine(" Limite restante del dia:    $ " + limiteRestanteConsulta.ToString("F2"));
                        Console.WriteLine("--------------------------------------------------");
                        break;

                    case 2:
                        Console.WriteLine("\n--------------------------------------------------");
                        Console.WriteLine("               --- RETIRAR DINERO ---             ");
                        Console.WriteLine("--------------------------------------------------");
                        Console.Write(" Ingrese el monto a retirar: $ ");
                        if (double.TryParse(Console.ReadLine(), out double montoRetiro))
                        {
                            double limiteRestanteRetiro = limiteDiario - montoRetiradoHoy;

                            if (montoRetiro <= 0)
                            {
                                Console.WriteLine(" [Error] El monto no puede ser menor o igual a cero.");
                            }
                            else if (montoRetiro > saldoDisponible)
                            {
                                Console.WriteLine(" [Error] No puede retirar mas del saldo disponible.");
                            }
                            else if (montoRetiro > limiteRestanteRetiro)
                            {
                                Console.WriteLine(" [Error] El monto excede el limite diario restante ($ " + limiteRestanteRetiro.ToString("F2") + ").");
                            }
                            else if (montoRetiro > 500.00)
                            {
                                Console.WriteLine(" [Error] No puede retirar mas de $500 en una sola operacion.");
                            }
                            else if (montoRetiro % 10 != 0)
                            {
                                Console.WriteLine(" [Error] Solo se permiten multiplos de $10.");
                            }
                            else
                            {
                                saldoDisponible -= montoRetiro;
                                montoRetiradoHoy += montoRetiro;
                                Console.WriteLine(" ------------------------------------------------");
                                Console.WriteLine(" Retiro realizado exitosamente.");
                                Console.WriteLine(" Nuevo saldo disponible:     $ " + saldoDisponible.ToString("F2"));
                            }
                        }
                        else
                        {
                            Console.WriteLine(" [Error] Ingrese un valor numerico valido.");
                        }
                        Console.WriteLine("--------------------------------------------------");
                        break;

                    case 3:
                        Console.WriteLine("\n--------------------------------------------------");
                        Console.WriteLine("              --- DEPOSITAR DINERO ---            ");
                        Console.WriteLine("--------------------------------------------------");
                        Console.Write(" Ingrese el monto a depositar: $ ");
                        if (double.TryParse(Console.ReadLine(), out double montoDeposito))
                        {
                            if (montoDeposito <= 0)
                            {
                                Console.WriteLine(" [Error] El monto debe ser mayor que cero.");
                            }
                            else if (montoDeposito > 5000.00)
                            {
                                Console.WriteLine(" [Error] El deposito no puede ser mayor de $5,000.");
                            }
                            else
                            {
                                saldoDisponible += montoDeposito;
                                Console.WriteLine(" ------------------------------------------------");
                                Console.WriteLine(" Deposito realizado exitosamente.");
                                if (montoDeposito > 2500.00)
                                {
                                    Console.WriteLine(" [Aviso] Deposito sujeto a revision bancaria.");
                                }
                                Console.WriteLine(" Saldo actualizado:          $ " + saldoDisponible.ToString("F2"));
                            }
                        }
                        else
                        {
                            Console.WriteLine(" [Error] Ingrese un valor numerico valido.");
                        }
                        Console.WriteLine("--------------------------------------------------");
                        break;

                    case 4:
                        Console.WriteLine("\n--------------------------------------------------");
                        Console.WriteLine("              --- TRANSFERIR DINERO ---           ");
                        Console.WriteLine("--------------------------------------------------");
                        Console.Write(" Ingrese la cuenta destino (9 digitos): ");
                        string cuentaDestino = Console.ReadLine();
                        Console.Write(" Ingrese el monto a transferir: $ ");

                        if (double.TryParse(Console.ReadLine(), out double montoTransferencia))
                        {
                            if (cuentaDestino == cuentaCorrecta)
                            {
                                Console.WriteLine(" [Error] La cuenta destino no puede ser igual a la propia.");
                            }
                            else if (cuentaDestino.Length != 9 || !long.TryParse(cuentaDestino, out _))
                            {
                                Console.WriteLine(" [Error] La cuenta destino debe contener exactamente 9 digitos numericos.");
                            }
                            else if (montoTransferencia <= 0)
                            {
                                Console.WriteLine(" [Error] El monto debe ser mayor que cero.");
                            }
                            else
                            {
                                double comision = 0;
                                if (montoTransferencia <= 500.00)
                                {
                                    comision = 2.00;
                                }
                                else if (montoTransferencia <= 1000.00)
                                {
                                    comision = 5.00;
                                }
                                else
                                {
                                    comision = 8.00;
                                }

                                double totalDescuento = montoTransferencia + comision;

                                if (totalDescuento > saldoDisponible)
                                {
                                    Console.WriteLine(" [Error] El monto mas la comision excede el saldo disponible.");
                                }
                                else
                                {
                                    saldoDisponible -= totalDescuento;
                                    Console.WriteLine(" ------------------------------------------------");
                                    Console.WriteLine(" Transferencia realizada exitosamente.");
                                    Console.WriteLine(" Cuenta destino:             " + cuentaDestino);
                                    Console.WriteLine(" Monto transferido:          $ " + montoTransferencia.ToString("F2"));
                                    Console.WriteLine(" Comision aplicada:          $ " + comision.ToString("F2"));
                                    Console.WriteLine(" Saldo restante:             $ " + saldoDisponible.ToString("F2"));
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine(" [Error] Ingrese un monto valido.");
                        }
                        Console.WriteLine("--------------------------------------------------");
                        break;

                    case 5:
                        Console.WriteLine("\n--------------------------------------------------");
                        Console.WriteLine("                --- CAMBIAR PIN ---               ");
                        Console.WriteLine("--------------------------------------------------");
                        Console.Write(" Ingrese su PIN actual: ");
                        string pinActualInput = Console.ReadLine();

                        if (pinActualInput != pinCorrecto)
                        {
                            Console.WriteLine(" [Error] El PIN actual es incorrecto.");
                        }
                        else
                        {
                            Console.Write(" Ingrese el nuevo PIN (4 digitos, no inicia con 0): ");
                            string nuevoPin = Console.ReadLine();
                            Console.Write(" Confirme el nuevo PIN: ");
                            string confirmaPin = Console.ReadLine();

                            if (nuevoPin == pinCorrecto)
                            {
                                Console.WriteLine(" [Error] El nuevo PIN debe ser diferente al anterior.");
                            }
                            else if (nuevoPin.Length != 4 || !int.TryParse(nuevoPin, out _))
                            {
                                Console.WriteLine(" [Error] El nuevo PIN debe tener exactamente 4 digitos.");
                            }
                            else if (nuevoPin.StartsWith("0"))
                            {
                                Console.WriteLine(" [Error] El PIN no puede iniciar con cero.");
                            }
                            else if (nuevoPin != confirmaPin)
                            {
                                Console.WriteLine(" [Error] La confirmacion no coincide con el nuevo PIN.");
                            }
                            else
                            {
                                pinCorrecto = nuevoPin;
                                Console.WriteLine(" ------------------------------------------------");
                                Console.WriteLine(" PIN actualizado correctamente.");
                            }
                        }
                        Console.WriteLine("--------------------------------------------------");
                        break;

                    case 6:
                        Console.WriteLine("\n--------------------------------------------------");
                        Console.WriteLine("              --- SIMULAR PRESTAMO ---            ");
                        Console.WriteLine("--------------------------------------------------");
                        Console.Write(" Ingrese el monto solicitado: $ ");
                        if (double.TryParse(Console.ReadLine(), out double montoPrestamo))
                        {
                            if (montoPrestamo <= 0)
                            {
                                Console.WriteLine(" [Error] El monto debe ser mayor que cero.");
                            }
                            else
                            {
                                Console.Write(" Ingrese el plazo en meses (12, 24 o 36): ");
                                if (int.TryParse(Console.ReadLine(), out int plazo) && (plazo == 12 || plazo == 24 || plazo == 36))
                                {
                                    double tasaAnual = 0;
                                    if (plazo == 12) tasaAnual = 0.08;
                                    else if (plazo == 24) tasaAnual = 0.12;
                                    else if (plazo == 36) tasaAnual = 0.18;

                                    double interesTotal = montoPrestamo * tasaAnual * (plazo / 12.0);
                                    double totalPagar = montoPrestamo + interesTotal;
                                    double cuotaMensual = totalPagar / plazo;

                                    Console.WriteLine(" ------------------------------------------------");
                                    Console.WriteLine("          --- RESULTADO DE LA SIMULACION ---      ");
                                    Console.WriteLine(" ------------------------------------------------");
                                    Console.WriteLine(" Interes total:              $ " + interesTotal.ToString("F2"));
                                    Console.WriteLine(" Total a pagar:              $ " + totalPagar.ToString("F2"));
                                    Console.WriteLine(" Cuota mensual:              $ " + cuotaMensual.ToString("F2"));

                                    if (montoPrestamo > 15000.00)
                                    {
                                        Console.WriteLine(" [Aviso] Requiere aprobacion del gerente.");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine(" [Error] Plazo invalido. Seleccione 12, 24 o 36 meses.");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine(" [Error] Ingrese un monto numerico valido.");
                        }
                        Console.WriteLine("--------------------------------------------------");
                        break;

                    case 7:
                        Console.WriteLine("\n--------------------------------------------------");
                        Console.WriteLine("                 RESUMEN DE CUENTA          ");
                        Console.WriteLine("--------------------------------------------------");
                        Console.WriteLine(" Cliente:                    " + nombreCliente);
                        Console.WriteLine(" Numero de cuenta:           " + cuentaCorrecta);
                        Console.WriteLine(" Saldo actual:               $ " + saldoDisponible.ToString("F2"));
                        Console.WriteLine(" Monto retirado hoy:         $ " + montoRetiradoHoy.ToString("F2"));
                        double limiteRestanteResumen = limiteDiario - montoRetiradoHoy;
                        Console.WriteLine(" Limite restante:            $ " + limiteRestanteResumen.ToString("F2"));

                        string estadoCuenta = "";
                        string mensajeFinanciero = "";

                        if (saldoDisponible > 2000.00)
                        {
                            estadoCuenta = "Cliente Oro";
                        }
                        else if (saldoDisponible >= 1000.00 && saldoDisponible <= 1999.00)
                        {
                            estadoCuenta = "Cliente Plata";
                        }
                        else
                        {
                            estadoCuenta = "Cliente Bronce";
                        }

                        if (saldoDisponible > 5000.00)
                        {
                            mensajeFinanciero = "Excelente capacidad financiera";
                        }
                        else if (saldoDisponible >= 2000.00 && saldoDisponible <= 5000.00)
                        {
                            mensajeFinanciero = "Finanzas saludables";
                        }
                        else if (saldoDisponible >= 1000.00 && saldoDisponible < 2000.00)
                        {
                            mensajeFinanciero = "Controle sus gastos";
                        }
                        else
                        {
                            mensajeFinanciero = "Nivel de saldo bajo";
                        }

                        Console.WriteLine(" Estado de la cuenta:        " + estadoCuenta);
                        Console.WriteLine(" Condicion:                  " + mensajeFinanciero);
                        Console.WriteLine("--------------------------------------------------");
                        break;

                    case 8:
                        Console.WriteLine("\n==================================================");
                        Console.WriteLine("          Gracias por utilizar BancoTech.         ");
                        Console.WriteLine("==================================================");
                        salir = true;
                        break;

                    default:
                        Console.WriteLine("\n[Error] Opcion no valida. Seleccione un numero del 1 al 8.");
                        break;
                }
            }
            else
            {
                Console.WriteLine("\n[Error] Entrada no valida. Ingrese un numero entero.");
            }
        }
    }
}