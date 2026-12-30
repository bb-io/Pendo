# Blackbird.io Pendo

Blackbird is the new automation backbone for the language technology industry. Blackbird provides enterprise-scale automation and orchestration with a simple no-code/low-code platform. Blackbird enables ambitious organizations to identify, vet and automate as many processes as possible. Not just localization workflows, but any business and IT process. This repository represents an application that is deployable on Blackbird and usable inside the workflow editor.

## Introduction

<!-- begin docs -->

Pendo is a software experience management (SXM) platform designed to help teams understand how users and agents use software, both in mobile and web apps. It is primarily used for helping users understand how your product works, getting users through onboarding, collecting feedback without sending users elsewhere, seeing what users are actually doing inside the product, and helping users without giving more work to your team.

## Before setting up

Before connecting, make sure you have an active Pendo integration key. Follow [this guide](https://support.pendo.io/hc/en-us/articles/9491198203547-Pendo-integration-keys) to create your new key.

## Connecting

1. Navigate to apps and search for Pendo.
2. Click _Add connection_ and name your connection for future reference e.g. 'My connection'.
3. Select the base URL of your Pendo instance. It's the one you see in the address bar when you're logged in, e.g. app.pendo.io or app.eu.pendo.io.
4. Input your integration key.
5. Click _Connect_.

![Connecting using user credentials](image/README/connecting.png)

## Actions

### Guides

- **Search guides** Search guides in a subscription
- **Get guide** Get details for a specific guide
- **Download guide** Download guide content as XLIFF
- **Download guides** Download content of multiple guides as XLIFF, up to 15 guides per file
- **Upload guide** Upload content of a specific guide
- **Upload guides** Upload multiple guide files

## Events

### Guides

- **On guide created or updated** Triggered when a guide is created or its content is updated
- **On guide published** Triggered when a guide is published

## Feedback

Do you want to use this app or do you have feedback on our implementation? Reach out to us using the [established channels](https://www.blackbird.io/) or create an issue.

<!-- end docs -->
