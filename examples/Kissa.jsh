今日は
Kissaです

// A receipt keeps the original price even if the menu changes.
classのCafe{
    公開 classのReceipt{
        公開 intのNumberです
        公開 intのTotalです

        公開 stringのFormat(){
            ("Receipt #" + Numberさん + " - " + Totalさん + " JPY")を返します
        }
    }

    非公開 intのpriceです
    非公開 intのcounterは0です
    公開 intのRevenueは0です

    公開 Cafeの初期化(intのprice){
        お時間を頂戴し、申し訳ございません
        自分でpriceはpriceさんです
    }

    公開 ReceiptのSell(intのcups){
        (cupsさん <= 0)だったら{
            新しい引数例外("Order at least one cup")を投げます
        }
        counterさん++です
        varのreceiptは新しいReceipt()です
        receiptさんでNumberはcounterさんです
        receiptさんでTotalはpriceさん * cupsさんです
        Revenueさん += receiptさんでTotalです
        receiptさんを返します
    }
}

varのcafeは新しいCafe(450)です
帰りに コンソールで一行出力("Daily revenue: " + cafeさんでRevenue + " JPY")ます

お時間を頂戴し、申し訳ございません
voidのOrder(intのcups){
    試します{
        CafeでReceiptのbillはcafeさんでSell(cupsさん)です
        コンソールで一行出力(billさんでFormat())ます
    }失敗したら(引数例外のerror){
        コンソールで一行出力(errorさんでメッセージ)ます
    }
}

Order(2)ます
Order(0)ます
Order(1)ます
ありがとうございました
