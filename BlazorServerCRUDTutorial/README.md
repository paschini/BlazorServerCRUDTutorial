# Blazor + Entitity Framework CRUD Tutorial

This project has been created using the Blazor Serever template and enriched by following the tutorial by [Patrick
God](https://www.youtube.com/watch?v=ii6QzWudZ6E).

The app is a kinda boring videogame database. The important parts of it is that it uses Entity Framework Core to store
the data in a database inmemory and that it uses Blazor Server to render the UI.

## Caveats

- The tutorial was originally created for .NET version 6.0 so not everything applies directly
- The video also uses Window as the Platform and Visual Studio as the IDE.
- Things like installing libraries have to be done "manuaally" by usign the dotnet CLI

### Running the thing...

You obviously will need to have .NET 9 SDK installed. You also need to make sure you have the dotnet CLI installed.
Should come with the .NET SDK, but double check.

In the TodoAppFE folder, run:

```bash
> dotnet watch run
```

This is run the app in development mode and if you make changes to the code, it will automatically reload the page.
Sort of like a hot reload.

Some changes will still require a full page reload or a full app restart.

### Why Bootstrap?

Bootstrap is the default CSS framework out of the box with the template. For this tutorial, we don't want to worry 
about the CSS, we want to worry and think about everything else.

### Adding more icons...

Even though we do use Bootstrap here, we don't use the Bootstrap Icons straight out of the box, with the ```<i>``` tags.
Instead, we convert the Bootstrap icons SVGs into ```data/image``` encode urls to be used as ```background-image``` in
the app.

Use the following bash script to easily convert a SVG file into a class you can pop in the CSS file directly:

```bash
#!/bin/bash
# Usage: ./svg2css.sh icon-name < input.svg

CLASS_NAME="${1:-icon}" # class name will be the parameter $1 or "icon" if no parameter is passed
SVG=$(cat)              # grabs the whole file

# URL encode the contents of the svg file
ENCODED=$(echo "$SVG" |
  sed "s/\"/'/g" |
  sed 's/%/%25/g' |
  sed 's/#/%23/g' |
  sed 's/</%3C/g' |
  sed 's/>/%3E/g' |
  sed 's/  */ /g')

cat <<EOF
.bi-${CLASS_NAME}-nav-menu {  
    background-image: url("data:image/svg+xml,${ENCODED}");
}  
EOF
```

Just create a file with the contents of the script above, and make sure it is executable by running
```chmod +x svg2css.sh```  
Run it like this: ```./svg2css.sh alarm-fill < alarm-fill.svg```

The result will look like this:

```bash
  ~/svg2css.sh alarm-fill < alarm-fill.svg 
.bi-alarm-fill-nav-menu {
  background-image: url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='16' height='16' fill='currentColor' class='bi bi-alarm-fill' viewBox='0 0 16 16'%3E%3Cpath d='M6 .5a.5.5 0 0 1 .5-.5h3a.5.5 0 0 1 0 1H9v1.07a7.001 7.001 0 0 1 3.274 12.474l.601.602a.5.5 0 0 1-.707.708l-.746-.746A6.97 6.97 0 0 1 8 16a6.97 6.97 0 0 1-3.422-.892l-.746.746a.5.5 0 0 1-.707-.708l.602-.602A7.001 7.001 0 0 1 7 2.07V1h-.5A.5.5 0 0 1 6 .5m2.5 5a.5.5 0 0 0-1 0v3.362l-1.429 2.38a.5.5 0 1 0 .858.515l1.5-2.5A.5.5 0 0 0 8.5 9zM.86 5.387A2.5 2.5 0 1 1 4.387 1.86 8.04 8.04 0 0 0 .86 5.387M11.613 1.86a2.5 2.5 0 1 1 3.527 3.527 8.04 8.04 0 0 0-3.527-3.527'/%3E%3C/svg%3E");
}
```

... and can be copied and pasted into the CSS file. May need some reformating or tweaking, but it will work.

Hey, you own the script now, right? if you want to change the resulting class name, or add a default color instead of
```currentColor```
you can do that. Go ahead :)

Why though? because by hard coding the icons like this we avoid unexpected appareance changes when the Bootstrap Icons
are updated.
We can also drop Bootstrap if we want without having to give up the icons. We also dont import all icons into the bundle
when we only need like 5.

### Look Ma! No NPM!

No ```npm install``` or ```npm run build``` or ```npm run watch```.  
No fuzz. Just C# and Blazor.

### NuGet Packages without Visual Studio?

Use dotnet CLI to add them. Works even on a Mac! Good to know you don't need to rely on the Visual Studio IDE.

```bash
  dotnet add package <package-name>

  # Exemple:
  dotnet add package Microsoft.AspNetCore.Components.WebAssembly.Authentication
  dotnet add package Microsoft.EntityFrameworkCore.InMemory
```