# Design of the desktop app

Moodle's layout, built the way Apple would: calm surfaces, grouped lists, one accent colour.

- **Layout rule:** a sidebar (search, pages, courses, settings) and one scrolling page. Lists are cards with
  inset separators, never tables.
- **Memorable thing:** every course has its own colour and monogram, on the overview, in the sidebar and in grades.
- **Colour:** light and dark palette in `src/MoodleHub.Desktop/Themes/Light.xaml` and `Dark.xaml` with the same keys.
  Always use them through `DynamicResource`. Blue means "you can click this", red only what is urgent or late,
  green only what is done.
- **Type:** Segoe UI Variable (Display for titles, Text for the rest). Sizes: 30 page title, 18 group title, 14 text, 12.5 caption.
- **Icons:** Segoe Fluent Icons, part of Windows.
- **Motion:** a page fades in and rises 10 px in 220 ms. Nothing else moves, and it is off when Windows animations are off.
- **Text:** Slovak and English, informal, short. All texts are in `src/MoodleHub.Desktop/Languages`.
