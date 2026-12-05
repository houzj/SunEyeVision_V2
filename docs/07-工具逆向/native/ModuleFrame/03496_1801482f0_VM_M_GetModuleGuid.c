
undefined4 VM_M_GetModuleGuid(void)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  
                    /* 0x1482f0  109  VM_M_GetModuleGuid */
  if ((DAT_1802b3b28 & 1) == 0) {
    DAT_1802b3b28 = DAT_1802b3b28 | 1;
    atexit((_func_5014 *)&DAT_180202e90);
  }
  uVar2 = FUN_18012fa20();
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    FUN_180015b40(uVar3,2,"[%s@%d] return code: %x","VM_M_GetModuleGuid",0xb74,uVar2);
  }
  return uVar2;
}

