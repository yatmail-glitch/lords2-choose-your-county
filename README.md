# Lords of the Realm II - Choose Your County

**A free, unofficial Windows mod by YaT** · [Download / Скачать](https://github.com/yatmail-glitch/lords2-choose-your-county/releases/latest) · [Report a problem / Сообщить об ошибке](https://github.com/yatmail-glitch/lords2-choose-your-county/issues)

Ever restarted England hoping for Yorkshire? England has 14 counties, but only five are marked as starting positions. Yorkshire isn't one of them.

In a single-player **Custom Game**, click a county on the small map in the upper right. Click it again to clear your choice. Changing the map also clears it. Leave the map untouched for a random start.

Every county is in the draw. Each computer opponent gets a different county from the remaining pool. You may start right next to a rival. Campaign and multiplayer keep their original starting rules.

## Check compatibility before installing

Version 1.1 supports the clean Windows Steam build 866678 and the executable supported by 1.0. Language and audio files are irrelevant. Installation and rollback were tested on both files. In-game testing so far covers the original supported build only.

1. Close the game. Download **Choose-Your-County-1.1.zip** from Releases and extract it to a separate folder.
2. Run **County.exe**. This unsigned installer uses English or Russian based on Windows language. Check the game path before confirming. If prompted, select Lords2.exe in the game folder.
3. Launch through Steam as usual. Start a new Custom Game. Existing saves are not edited.
4. To uninstall, close the game and run County.exe again. Keep **Lords2.exe.county-steam-original** (clean Steam) or **Lords2.exe.county-original** (previous build) beside the game. It is your pre-mod backup.

Versions 0.2 and 1.0 already has the same gameplay code. Running this installer on 0.2 offers **removal**. Version 0.1 can upgrade directly with its backup.

If the installer declines your build, please post its SHA-256, game language, other mods and store in Issues. Please do not upload the game executable. For gameplay reports include the map, opponent count, chosen or random start and what happened. Early game testing only. A complete playthrough has not been tested.

## Выбор стартового графства

В Англии 14 графств, а для старта в оригинале отмечены только пять. Йоркшира среди них нет. Теперь можно выбрать любое графство или доверить жеребьёвке всю карту.

В одиночной игре **Custom Game** нажмите на графство на мини-карте справа вверху. Повторный клик или смена карты снимет выбор. Без клика старт случайный у всех. Компьютерные соперники получают разные графства из числа оставшихся. Соседи могут оказаться совсем рядом. Для кампании и сетевой игры предусмотрена штатная расстановка.

**Совместимость.** Версия 1.1 поддерживает чистую версию Steam для Windows (сборка 866678) и файл из версии 1.0. Язык и озвучка значения не имеют. Установка и откат проверены на обоих файлах. Игровая проверка пока проводилась только на ранее поддерживаемой сборке.

1. Закройте игру. Скачайте **Choose-Your-County-1.1.zip** в разделе Releases. Распакуйте в отдельную папку.
2. Запустите **County.exe** и проверьте путь к игре. Если автоматический поиск не сработал, укажите Lords2.exe вручную. Установщик без цифровой подписи.
3. Запустите игру через Steam и начните новую одиночную партию. Установщик не меняет сохранения.
4. Для удаления закройте игру и снова запустите County.exe. Сохраните резервную копию **Lords2.exe.county-steam-original** (чистая Steam) или **Lords2.exe.county-original** (прежняя сборка) в папке игры.

Версия 0.1 обновляется при наличии резервной копии. В 0.2 и 1.0 уже тот же игровой код, поэтому установщик предложит его удалить.

Если сборка не подошла, сообщите в Issues контрольную сумму из окна программы, язык игры, магазин и установленные моды. Сам файл игры присылать не нужно. При ошибке в партии укажите карту, число противников, способ выбора и результат. Полное прохождение не проверялось.

## Source and verification

The installer checks SHA-256 before and after applying a local binary patch. It does not download anything. The patch generator is in **patch.py**. Run it with Python 3 and the path to your supported, unmodified-by-County Lords2.exe in a separate working directory. It writes a local test copy only. Never distribute that copy.

Build the installer in a Windows Developer Command Prompt with `csc /target:winexe /out:County.exe County.cs`.

| Lords2.exe | SHA-256 |
| --- | --- |
| Steam 866678 | `6fec043e59ed3d7ad5de5b313093b8e2ee2d7832ccc224705e010bfe164d004a` |
| Steam patched | `88641edfee2ff369080fff05f08df4c1d4e2eb068546129e964dd2169d61e229` |
| Previous input | `b077d0fb97b34590e031880b311269ed21645c9c479d67caa85d54eceb73ca37` |
| Previous build patched | `f708dfb62a612cd766b6c97183ca92e04a83fc5cd2e6ab0ff239cf0652e5ec4a` |
