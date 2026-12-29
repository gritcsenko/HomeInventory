#!/usr/bin/env -S dotnet --
#:property NoWarn=$(NoWarn);CA1707
#:property PublishAot=false
#:property UseMicrosoftTestingPlatformRunner=true
#:package AwesomeAssertions
#:package coverlet.MTP
#:package xunit.v3
#:include Reports/*.cs
#:include Tests/*.cs
