Example Scene açıklaması:

*******************
Level Generator:

-PathCreatoru atayın.

-Dizilmesini istediğiniz elemanları listeye ekleyin.

-Eklediğiniz prefabın pivotu altta olmalı.(Prefabları inceleyin)

-Objenin Z pozisyonunu ekleyin. Yan yana olmasını istedikleriniz aynı değerde olmalı.
Eğer yol yetmezse son elemanları üst üste koyar. Yolu uzatmalısınız.

-Dizdiğiniz objeler yola göre kısa kalırsa "Object Offset" değerini artırarak aralarını açabilirsiniz. 

-Objelerin X ekseni pozisyonunu X Offset değeriyle belirleyebilirsiniz.


*******************
Swerve:

-Canvas içine SwervePanel prefabını atın.

-"PlayerTransform" değerine karakteri atayın.

-"SwerveFactor" değeri x ekseni hareket hızını değiştirir.

-"SwerveRange" değeri x ekseni genişliğini ayarlar.

-Bezierle kullanmak için swerve atamasını child objeye, ileri hareketi PathFollower'da parenta verin.