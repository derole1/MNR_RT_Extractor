# MNR_RT_Extractor

Very work in progress tool to extract hdr/dat files used in MNR RT

[Source Code](https://github.com/derole1/MNR_RT_Extractor/)

__The tool currently cannot decode folder heirachies, every file is extracted into the same folder, please PR if you are able to implement this (Please do not blindly vibecode your PR as it will be rejected, I must be able to read and understand the code and it must have sensible variable names, formatting etc)__

## How to download

You will need to clone the repository and build yourself, using the .NET 8 SDK. Precompiled binaries are currently not available.

## How to use

Start the program and enter the file path of either the hdr or dat file. The utility will create an "out" folder in the same path and write the contents out to that folder.
