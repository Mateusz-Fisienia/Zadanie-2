class Activity:
    def __init__(self, name, time):
        self.name = name
        self.time = time

class Destination:
    def __init__(self, city):
        self.city = city
        self.activities = []

    def add_activity(self, name, time):
        self.activities.append(Activity(name, time))

class Trip:
    def __init__(self, name):
        self.name = name
        self.destinations = []

    def add_destination(self, dest):
        self.destinations.append(dest)

# Użycie
trip = Trip("Wakacje 2026")
turkey = Destination("Turcja")
turkey.add_activity("Zamek w Alanyi", "17:00")

trip.add_destination(turkey)
print(f"Wycieczka: {trip.name}, Cel: {trip.destinations[0].city}")