今日は
AccessDemoです
ファイル限定 classのBase{
    非公開 intのseedは1です
    保護 intのStepは2です
    内部 intのOffsetは3です
    保護 内部 intのFactorは4です
    非公開 保護 intのBonusは5です
    公開 intのRead(){
        seedさんを返します
    }
}
ファイル限定 classのChild : Base{
    公開 intのTotal(){
        (Read() + Stepさん + Offsetさん + Factorさん + Bonusさん)を返します
    }
}
コンソールで一行出力(新しいChild()でTotal())ます
ありがとうございました
