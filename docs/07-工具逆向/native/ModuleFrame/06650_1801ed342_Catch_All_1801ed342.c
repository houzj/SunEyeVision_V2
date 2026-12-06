
undefined * Catch_All_1801ed342(undefined8 param_1,longlong param_2)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18001dbc0(4);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,4,"[%s@%d] [Save Solution] Allocate memory failed, total count=%d",
                  "CControlDelegate::AsyncSaveSolutionToFile",0x8e8,*(undefined4 *)(param_2 + 0x70))
    ;
  }
  *(undefined4 *)(param_2 + 0x80) = 0xe0000003;
  return &DAT_18004a8b6;
}

