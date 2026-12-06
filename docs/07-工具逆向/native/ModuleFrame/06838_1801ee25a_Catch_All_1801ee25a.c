
undefined * Catch_All_1801ee25a(undefined8 param_1,longlong param_2)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18001dbc0(4);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,4,"[%s@%d] [Import Group] Allocate memory failed, total count=%d",
                  "CControlDelegate::AsyncImportGroupDataFromFile",0x12f5,
                  *(undefined4 *)(param_2 + 100));
  }
  *(undefined4 *)(param_2 + 0x60) = 0xe0000003;
  return &DAT_180059e2b;
}

