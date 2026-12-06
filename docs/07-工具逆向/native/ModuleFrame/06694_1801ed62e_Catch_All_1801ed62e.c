
undefined * Catch_All_1801ed62e(undefined8 param_1,longlong param_2)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18001dbc0(4);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,4,"[%s@%d] %s Allocate memory failed","CControlDelegate::LoadModuleData",
                  0xa34,param_2 + 0x1c0);
  }
  **(undefined4 **)(param_2 + 0x50) = 0xe0000003;
  return &DAT_18004c7bd;
}

