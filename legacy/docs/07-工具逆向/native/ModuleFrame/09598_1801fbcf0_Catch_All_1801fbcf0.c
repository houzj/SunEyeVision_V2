
undefined * Catch_All_1801fbcf0(undefined8 param_1,longlong param_2)

{
  char cVar1;
  undefined8 uVar2;
  
  cVar1 = FUN_18001dbc0(4);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    FUN_180015b40(uVar2,4,"[%s@%d] Allocate memory failed, array size=%d","VM_M_BatchAddModuleNode",
                  0x24e,*(undefined4 *)(param_2 + 0x58));
  }
  return &DAT_18013a892;
}

