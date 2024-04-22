# Deployment to production

## Deployment on Raspberry Pi

### Prerequisites

- Apache2 server
- Mono (for running .net framework 4.0 sans EF)
- mod_mono (for running asp.net sites on .net framework)
- xsp (mod_mono dependency)

See below for specific distributions.

#### Raspbian

- apache2 (Apache)
- libapache2-mod-mono (mod_mono)
- mono-apache-server (bare necessities for mod_mono, mod_mono configuration)
- mono-complete (or mono-devel) from official repositories (https://www.mono-project.com/download/stable/#download-lin-raspbian - includes msbuild)

### Configuration

On /etc/apache2/sites-available/000-default.conf, add DirectoryIndex LoginPage.aspx

### Building

msbuild
Copy the dependency .dlls to the bin/ folder
sudo chmod a+rw /dev/ttyUSB0

### Deployment

sudo rm -rf /var/www/html/*
sudo cp -r ./* /var/www/html/ 
sudo systemctl restart apache2.service

