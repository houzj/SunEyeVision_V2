
undefined * Catch_All_1801ee56a(undefined8 param_1,longlong param_2)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18001dbc0(4);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,4,"[%s@%d] [Export Group] Allocate memory failed, total count=%d",
                  "CControlDelegate::AsyncExportGroupDataToFile",0x13cc,
                  *(undefined4 *)(param_2 + 0x70));
  }
  *(undefined4 *)(param_2 + 0xb4) = 0xe0000003;
  return &DAT_18005ba62;
}

