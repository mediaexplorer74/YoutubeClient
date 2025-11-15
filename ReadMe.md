# YouTubeClient v1.0-pre-pre-alpha - ветка main
![Logo](Images/logo.png)


UWP порт WP7 YouTube-клиента (7tube/YouTubeClient). Цель — максимально сохранить поведение оригинала (настройки, избранное, сообщения), но запустить на Windows 10 Mobile / Desktop (UWP, SDK 19041, min 10240) c сборкой через MSBuild.

## Предисловие 
Товарищ chockingnetdude, как я понял, портировал под wp7 проект YouTube-uwp разработчика zemonkamin. Заинтересовался этой работой, так как человек при портировании наверняка много чего упростил. Мне YouTube-uwp нравится, я тоже форкал его и парился над тем-сем, но для меня штука довольно сложновата (та же авторизация в Гугле че-т не взбодрила). Видел на reddit фразу, что wp7-варик может не пахать на смартах с или W10M. И вот я взял декомпилято, отреверсил xap, ну и с помощью AI IDE WindSurf быстренько сваял UWP-вариант сего проекта!   

## Скрины (снимки экрана)
![](Images/sshot01.png)
![](Images/sshot02.png)

## Статус
- Начальная фаза. Что-то весь UI поломан. Топ видео не отобразился, поиск не пашет.

## Цели
- Собрать проект YouTubeClient как UWP-приложение (MSBuild, SDK 10.0.19041.0, min 10.0.10240.0).
- Сохранить структуру страниц и логику оригинального WP7 клиента.
- Заменить IsolatedStorageSettings на UWP-хранилище (ApplicationData.LocalSettings) через LegacyIsolatedStorageSettings.
- Заменить MessageBox на UWP ContentDialog через UiMessage/MessageBox-обёртку.
- Убрать все WP7-артефакты (NavigationService, SystemTray, SupportedPageOrientation и т.п.).

## Прогресс
- App.xaml / App.xaml.cs: переписаны под стандартный UWP Application с Frame и OnLaunched.
- MainPage.xaml / *.cs: порт под UWP (Page, Pivot, Frame.Navigate, HttpClient, KeyRoutedEventArgs), убраны ручные InitializeComponent и поля; добавлена работа через LegacyIsolatedStorageSettings и MessageBox-обёртку.
- Settings.xaml / *.cs: порт под UWP Page, навигация через Frame, настройки читаются/пишутся через LegacyIsolatedStorageSettings, MessageBox используется через обёртку.
- VideoPlayerPage.xaml / *.cs: порт под UWP Page, заменены WP7-события на UWP (Manipulation*, RangeBaseValueChanged, NavigationEventArgs), убраны SystemTray/SupportedPageOrientation, навигация через Frame, логика плеера сохранена.
- ApiKeyPage.xaml / *.cs: порт под UWP, сохранена логика чтения/записи ключа API через LegacyIsolatedStorageSettings, навигация через Frame.
- Добавлен LegacyPlatform.cs с LegacyIsolatedStorageSettings, UiMessage и MessageBox (+ enum MessageBoxButton) для совместимости.

## Не сделано (тодушки)
- Ава (ассеты) еще не добавлены
- Финальная проверка всех сценариев UI (поиск, тренды, избранное, полноэкранный режим, настройки, редактирование API-ключа) не проведена
- В настройках не добавлено поле инстанса-посредника, через который происходит обращение к api youtube 
- Ручной прогон на устройстве с Windows (тагрет x86 или x64) и смартах с Windows 10 Mobile (таргет ARM, сборки от Astoria до 15063).

## Ссылки
- https://droidjacks4.helioho.st/ Место, где лежат разные креативные XAP-пакеты приложенек от чела chockingnetdude, который мне известен как разраб браузера MetroSurf
- https://4pda.to/forum/index.php?showtopic=1105191 Тема про оригинальный W10M-совместимый проект от zemonkamin на сайте 4PDA

## ..
Как есть. Без поддержки с моей стороны. Доработки делайте сами.

## .
[m][e] 2025

![](Images/footer.png)
