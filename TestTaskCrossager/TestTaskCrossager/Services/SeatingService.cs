using TestTaskCrossager.Entities;

namespace TestTaskCrossager.Services
{
    public sealed class SeatingService
    {
        public IList<GuestGroup> SelectGroupsForTable(IEnumerable<GuestGroup> waitingGroups, RestaurantTable table, int freePlaces)
        {
            var selectedGroups = new List<GuestGroup>();
            var remainingPlaces = freePlaces;

            foreach (var group in waitingGroups)
            {
                if (group.Size > remainingPlaces)
                {
                    continue;
                }

                group.Status = GuestGroupStatus.Seated;
                group.Table = table;

                selectedGroups.Add(group);
                remainingPlaces -= group.Size;

                if (remainingPlaces == 0)
                {
                    break;
                }
            }

            return selectedGroups;
        }

        public RestaurantTable? GetProperTable(IEnumerable<RestaurantTable> tables)
        {
            if(tables is null)
            {
                return default;
            }
            
            var emptyTable = tables
                            .Where(table => table.GuestGroups.Count == 0)
                            .OrderBy(table => table.Capacity)
                            .FirstOrDefault();


            if (emptyTable is not null)
            {
                return emptyTable;
            }

            var tableStates = tables
                .Select(table =>
                {
                    int availableSeats = table.Capacity - table.GuestGroups.Sum(group => group.Size);

                    return new
                    {
                        Table = table,
                        AvailableSeats = availableSeats
                    };
                })
                .ToArray();

            return tableStates
                .OrderBy(state => state.AvailableSeats)
                .Select(state => state.Table)
                .FirstOrDefault();
        }

    }
}
