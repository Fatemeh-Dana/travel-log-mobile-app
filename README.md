# TravelLog

Author: Fatemeh Dana

TravelLog is the app I made for my mobile app assessment using .NET MAUI.  
It is a travel journal app where the user can save travel memories in one place by adding notes, location, photos, date, and a voice note.

## What the app does

The user can:

- create a new travel entry
- edit an existing entry
- delete an entry
- add a title, location, date, and notes
- use current location from the device
- take a photo with the camera
- choose a photo from the gallery
- preview and delete photos
- record, play, and delete a voice note
- use text-to-speech to read an entry aloud

## Pages in the app

- Home page
- New Entry / Edit Entry page
- Entry Detail page
- Photo Preview page
- Settings and Help page

## Data saved in each entry

Each travel entry can include:

- title
- location
- date
- notes
- photos
- one voice note

## Mobile hardware used

This app uses:

- camera
- location / geolocation
- microphone
- text-to-speech
- haptic feedback / vibration

## Accessibility features

I added some accessibility features to make the app easier to use:

- light and dark theme support
- text size options
- clear headings
- larger touch-friendly buttons
- labels and descriptions for important actions
- help/instructions page inside the app

## Validation and error handling

The app includes validation and error handling, for example:

- the title cannot be left empty
- the location cannot be left empty
- permission problems are handled for camera, location, photos, and microphone
- if a hardware feature fails, the app shows a message instead of crashing
- short or failed voice recordings are handled with an error message

## Technology used

- .NET 9
- .NET MAUI
- C#
- XAML
- SQLite

## Project structure

- `Pages` for the app screens
- `ViewModels` for app logic
- `Services` for navigation, hardware features, dialogs, settings, and feedback
- `Repositories` for saving and loading data
- `Models` for travel entry data

## Devices used for this project

This project is being shown on:

- Android Pixel 7
- Windows laptop

I am not presenting this project for iOS.

## How to run the app

1. Open `assessment2526.sln`
2. Select an Android emulator or connected Android device
3. Choose `net9.0-android`
4. Build and run

Terminal command:

```bash
dotnet build assessment2526.sln -f net9.0-android
```

## Notes

- entries are stored locally using SQLite
- voice note recording and playback are currently for Android
- hardware features depend on device support and permissions

