let map;
let markers = [];
let geocoder;
let allFestivals = [];

function myMap() {
    const myCenter = new google.maps.LatLng(51.4416, 5.4697);
    const mapProp = {
        center: myCenter,
        zoom: 13,
        scrollwheel: true,
        draggable: true,
        mapTypeId: google.maps.MapTypeId.ROADMAP
    };

    map = new google.maps.Map(document.getElementById("googleMap"), mapProp);
    geocoder = new google.maps.Geocoder();

    const trafficLayer = new google.maps.TrafficLayer();
    trafficLayer.setMap(map);

    allFestivals = window.festivalsData;
    displayFestivals(allFestivals);

    const locationInput = document.getElementById("location-input");
    const button = document.getElementById("searchid");
    const searchBox = new google.maps.places.Autocomplete(locationInput);

    map.controls[google.maps.ControlPosition.TOP_CENTER].push(document.getElementById("fordragging"));

    button.onclick = function () {
        filterAndDisplayFestivals();
    };

    searchBox.addListener("place_changed", function () {
        const place = searchBox.getPlace();
        if (!place.geometry) {
            filterAndDisplayFestivals(); // Fallback to text-based filtering if no geometry
            return;
        }

        markers.forEach(marker => marker.setMap(null));
        markers = [];

        const bounds = new google.maps.LatLngBounds();

        const marker = new google.maps.Marker({
            map: map,
            title: place.name,
            position: place.geometry.location
        });

        markers.push(marker);

        const infoWindow = new google.maps.InfoWindow({
            content: `<strong>${place.name}</strong><br>${place.formatted_address}`
        });

        marker.addListener('click', function () {
            infoWindow.open(map, marker);
        });

        if (place.geometry.viewport) {
            bounds.union(place.geometry.viewport);
        } else {
            bounds.extend(place.geometry.location);
        }

        map.fitBounds(bounds);
        filterAndDisplayFestivals();
    });

    map.addListener("click", function (event) {
        addCustomMarker(event.latLng);
    });
}

function displayFestivals(festivals) {
    markers.forEach(marker => marker.setMap(null));
    markers = [];

    const bounds = new google.maps.LatLngBounds();

    festivals.forEach(festival => {
        if (festival.Address && festival.Address.Latitude && festival.Address.Longitude) {
            const latitude = parseFloat(festival.Address.Latitude);
            const longitude = parseFloat(festival.Address.Longitude);

            if (!isNaN(latitude) && !isNaN(longitude)) {
                const location = new google.maps.LatLng(latitude, longitude);
                const marker = new google.maps.Marker({
                    position: location,
                    map: map,
                    title: festival.FestivalName
                });

                const infoWindow = new google.maps.InfoWindow({
                    content: `<strong>${festival.FestivalName}</strong><br>${festival.Address.City}, ${festival.Address.Country}`
                });

                marker.addListener('click', function () {
                    infoWindow.open(map, marker);
                });

                markers.push(marker);
                bounds.extend(location); // Extend bounds to include this marker
            }
        }
    });

    if (festivals.length > 0) {
        map.fitBounds(bounds); 
    }
}

function filterAndDisplayFestivals() {
    const locationFilter = document.getElementById("location-input").value.toLowerCase().trim();
    let filteredFestivals = allFestivals;

    if (locationFilter) {
        filteredFestivals = filteredFestivals.filter(festival =>
            festival.Address && festival.Address.City &&
            festival.Address.City.toLowerCase().includes(locationFilter)
        );
    }

    if (filteredFestivals.length === 0) {
        alert("No festivals found in " + locationFilter);
    }

    displayFestivals(filteredFestivals);
}

function addCustomMarker(location) {
    geocoder.geocode({ location: location }, function (results, status) {
        let address = "Unknown address";
        if (status === "OK" && results[0]) {
            address = results[0].formatted_address;
        }

        const marker = new google.maps.Marker({
            position: location,
            map: map,
            animation: google.maps.Animation.DROP,
            title: "You clicked here!",
            draggable: true
        });

        const infoWindow = new google.maps.InfoWindow({
            content: `
<div class="info-window">
    <img src="https://randomuser.me/api/portraits/men/${Math.floor(Math.random() * 90)}.jpg" alt="Profile">
    <div>
        <strong>User Name</strong><br>
        ${address}
    </div>
</div>
                `
        });

        marker.addListener("click", function () {
            infoWindow.open(map, marker);
        });

        markers.push(marker);
    });
}

jQuery(document).ready(function ($) {
    $("#festivalSearch").keypress(function (e) {
        if (e.which == 13) {
            searchFestival();
            return false;
        }
    });

    $("#festivalSearch").autocomplete({
        source: function (request, response) {
            $.ajax({
                url: window.searchFestivalsUrl,
                dataType: "json",
                data: { term: request.term },
                success: function (data) {
                    response($.map(data, function (item) {
                        return {
                            label: item.label,
                            value: item.value,
                            id: item.id,
                            location: item.location
                        };
                    }));
                },
                error: function (xhr, status, error) {
                    console.error("AJAX error:", error);
                    response([]);
                }
            });
        },
        minLength: 1,
        select: function (event, ui) {
            $("#festivalSearch").val(ui.item.value);
            window.location.href = window.festivalDetailUrl + '/' + ui.item.id;
        }
    }).data("ui-autocomplete")._renderItem = function (ul, item) {
        return $("<li>")
            .append("<div class='suggestion-item'>" +
                "<span class='suggestion-icon'></span>" +
                "<span class='suggestion-name'>" + item.label + "</span>" +
                "<span class='suggestion-location'>" + item.location + "</span>" +
                "</div>")
            .appendTo(ul);
    };
});