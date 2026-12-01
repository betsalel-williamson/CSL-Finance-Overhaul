# Finance Overhaul

**Cities: Skylines I** mod that turns the Financial Districts Stock Exchange into city treasury
management: a city index fund, city bonds, automated orders, a stock monitor and local companies
that go public.

[![Latest release](https://img.shields.io/github/v/release/betsalel-williamson/CSL-Finance-Overhaul?label=latest%20release)](https://github.com/betsalel-williamson/CSL-Finance-Overhaul/releases/latest)

> [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3840721874) ·
> [Player guide](https://betsalel-williamson.github.io/CSL-Finance-Overhaul/) ·
> [What's new](https://betsalel-williamson.github.io/CSL-Finance-Overhaul/whats-new/) ·
> [Release notes](https://github.com/betsalel-williamson/CSL-Finance-Overhaul/releases/latest) ·
> [Community discussion (Discord)](https://discord.com/channels/1024242828114673724/1571077936797192243)
>
> The player guide says what the current release does, feature by feature. What is planned next is
> on the [roadmap](docs/features/roadmap.md).

## Why this exists

Vanilla Financial Districts asks you to babysit thirteen volatile stocks. This mod aims for a
passive treasury layer that still ties returns to how you build the city.

## Play it

Subscribe on the [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3840721874)
together with [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2040656402), enable
both in Content Manager, and load a city with a Stock Exchange. The
[player guide](https://betsalel-williamson.github.io/CSL-Finance-Overhaul/) covers every feature.

## Developing (local build)

Cloud agents can land docs and unit tests. **Building against Cities and loading the mod into the
game requires a local clone** on a machine with the game installed — see
[Local game loop](docs/developer/local-game-loop.md).

1. Clone this repo locally; `npm install` && `npm test`.
2. Subscribe to [Cities Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2040656402).
3. Deploy: `./scripts/install-mod-local.sh --dev` (see
   [local MVP install](docs/developer/local-mvp-install.md)).
4. Enable **Finance Overhaul** in Content Manager.
5. Load a city with a Stock Exchange.

Live reload: rebuild with `--dev` so `AssemblyVersion` changes — see
[Live reload](docs/developer/live-reload.md).

Automated UI tests: scenarios that click, type and check the mod's real UI inside the running game
(no OS permissions needed). How it works, and how to add it to your own mod:
[Game UI test framework](docs/developer/game-ui-test-framework.md).

## Docs

Sharded docs via [Merlon Docs](https://github.com/Merlon-Docs/merlon):

```bash
npm install
npm run docs
npm test
```

| Guide       | Path                                 |
| ----------- | ------------------------------------ |
| Features    | [`docs/features/`](docs/features/)   |
| Player      | [`docs/client/`](docs/client/)       |
| Contributor | [`docs/developer/`](docs/developer/) |
| Glossary    | [`docs/glossary/`](docs/glossary/)   |

Product vision for funds, bonds, automation, and IPOs:
[Market analogs](docs/features/market-analogs.md).

## Guidelines

Repository layout, Harmony separation, and assembly live-reload identity follow
[CSL-TrackpadCameraControl](https://github.com/betsalel-williamson/CSL-TrackpadCameraControl).

## License

MIT — see [LICENSE](LICENSE).

## Disclaimers and trademarks

Unofficial fan project. Not affiliated with Paradox Interactive or Colossal Order. Cities: Skylines
and Financial Districts are trademarks of their respective owners.
