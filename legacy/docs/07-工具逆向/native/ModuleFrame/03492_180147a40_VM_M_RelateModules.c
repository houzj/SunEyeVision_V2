
undefined4 VM_M_RelateModules(undefined4 param_1,undefined4 param_2,undefined4 param_3)

{
  char cVar1;
  undefined4 uVar2;
  undefined8 uVar3;
  
                    /* 0x147a40  159  VM_M_RelateModules */
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    FUN_180015b40(uVar3,2,"[%s@%d] Relate module %d with %d, type = %d","VM_M_RelateModules",0xb31,
                  param_1,param_2,param_3);
  }
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  uVar2 = FUN_180119a20(&DAT_1802b2890,param_1,param_2,param_3);
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_18001db50();
    FUN_180015b40(uVar3,2,"[%s@%d] return code = %x","VM_M_RelateModules",0xb33,uVar2);
  }
  return uVar2;
}

