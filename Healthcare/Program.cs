using System;
using System.Collections.Generic;
using System.Linq;

namespace Healthcare
{
    internal class Program
    {
        public class Repository<T>
        {
            private readonly List<T> items = new List<T>();

            public void Add(T item) => items.Add(item);
            public List<T> GetAll() => new List<T>(items);

            public T GetById(Func<T, bool> predicate) => items.FirstOrDefault(predicate);

            public bool Remove(Func<T, bool> predicate)
            {
                var item = items.FirstOrDefault(predicate);
                return item != null && items.Remove(item);
            }
        }

        public class Patient
        {
            public int Id { get; }
            public string Name { get; }
            public int Age { get; }
            public string Gender { get; }

            public Patient(int id, string name, int age, string gender)
            {
                Id = id;
                Name = name;
                Age = age;
                Gender = gender;
            }

            public override string ToString() =>
                $"[{Id}] {Name}, {Age}, {Gender}";
        }

        public class Prescription
        {
            public int Id { get; }
            public int PatientId { get; }
            public string MedicationName { get; }
            public DateTime DateIssued { get; }

            public Prescription(int id, int patientId, string medicationName, DateTime dateIssued)
            {
                Id = id;
                PatientId = patientId;
                MedicationName = medicationName;
                DateIssued = dateIssued;
            }

            public override string ToString() =>
                $"{DateIssued:d}: {MedicationName}";
        }

        public class HealthSystemApp
        {
            private readonly Repository<Patient> _patientRepo = new Repository<Patient>();
            private readonly Repository<Prescription> _prescriptionRepo = new Repository<Prescription>();
            private readonly Dictionary<int, List<Prescription>> _prescriptionMap = new Dictionary<int, List<Prescription>>();

            public void SeedData()
            {
                _patientRepo.Add(new Patient(1, "Kofi Mensah", 35, "Male"));
                _patientRepo.Add(new Patient(2, "Ama Darko", 28, "Female"));
                _patientRepo.Add(new Patient(3, "Kwame Asare", 42, "Male"));

                _prescriptionRepo.Add(new Prescription(101, 1, "Paracetamol", new DateTime(2023, 1, 10)));
                _prescriptionRepo.Add(new Prescription(102, 1, "Vitamin C", new DateTime(2023, 2, 15)));
                _prescriptionRepo.Add(new Prescription(103, 2, "Amoxicillin", new DateTime(2023, 3, 20)));
                _prescriptionRepo.Add(new Prescription(104, 3, "Ibuprofen", new DateTime(2023, 4, 25)));
                _prescriptionRepo.Add(new Prescription(105, 3, "Cough Syrup", new DateTime(2023, 5, 30)));
            }

            public void BuildPrescriptionMap()
            {
                var prescriptions = _prescriptionRepo.GetAll();
                foreach (var prescription in prescriptions)
                {
                    if (!_prescriptionMap.ContainsKey(prescription.PatientId))
                    {
                        _prescriptionMap[prescription.PatientId] = new List<Prescription>();
                    }
                    _prescriptionMap[prescription.PatientId].Add(prescription);
                }
            }

            public void PrintAllPatients()
            {
                Console.WriteLine("\n--- PATIENTS ---");
                foreach (var patient in _patientRepo.GetAll())
                {
                    Console.WriteLine(patient);
                }
            }

            public void PrintPrescriptionsForPatient(int id)
            {
                Console.WriteLine($"\n--- PRESCRIPTIONS FOR PATIENT {id} ---");
                if (_prescriptionMap.TryGetValue(id, out var prescriptions))
                {
                    foreach (var prescription in prescriptions)
                    {
                        Console.WriteLine(prescription);
                    }
                }
                else
                {
                    Console.WriteLine("No prescriptions found");
                }
            }

        }

        static void Main(string[] args)
        {
            var app = new HealthSystemApp();
            app.SeedData();
            app.BuildPrescriptionMap();
            app.PrintAllPatients();
            app.PrintPrescriptionsForPatient(1);
        }
    }
}
