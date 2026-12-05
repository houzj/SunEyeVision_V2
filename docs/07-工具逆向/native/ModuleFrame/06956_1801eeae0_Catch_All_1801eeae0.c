
undefined * Catch_All_1801eeae0(undefined8 param_1,longlong param_2)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  
  *(undefined4 *)(param_2 + 0xb0) = 0xe0000003;
  cVar1 = FUN_18001dbc0(4);
  if (cVar1 != '\0') {
    uVar2 = FUN_180006450(*(undefined8 *)(param_2 + 0xc0));
    uVar3 = FUN_18001db50();
    FUN_180015b40(uVar3,4,"[%s@%d] %s Allocate memory failed, size=%d",
                  "CControlDelegate::ImportModuleDataFromMem",0x16f7,uVar2,
                  *(undefined4 *)(param_2 + 0xa0));
  }
  return &DAT_18005f4e4;
}

