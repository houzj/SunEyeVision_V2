
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 VM_M_SetExcludeModuleName(char *param_1)

{
  char cVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  char *local_50;
  undefined1 local_48 [16];
  undefined1 local_38;
  undefined7 uStack_37;
  undefined8 local_28;
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x147860  188  VM_M_SetExcludeModuleName */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  if ((DAT_1802b3ac8 & 1) == 0) {
    DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
    FUN_1800b5450();
    atexit((_func_5014 *)&LAB_180202e80);
  }
  local_20 = 0xf;
  local_28 = 0;
  local_38 = 0;
  if (*param_1 != '\0') {
    lVar3 = -1;
    do {
      lVar3 = lVar3 + 1;
    } while (param_1[lVar3] != '\0');
  }
  FUN_180006300(&local_38,param_1);
  local_58 = CONCAT31(local_58._1_3_,DAT_1802b2207);
  FUN_180091c70(&DAT_1802b3af8,local_48,0,&local_38);
  if (0xf < local_20) {
    operator_delete((void *)CONCAT71(uStack_37,local_38));
  }
  cVar1 = FUN_18001dbc0(2);
  if (cVar1 != '\0') {
    uVar2 = FUN_18001db50();
    local_58 = 0xb19;
    local_50 = param_1;
    FUN_180015b40(uVar2,2,"[%s@%d] SetExcludeModuleName %s","VM_M_SetExcludeModuleName");
  }
  return 0;
}

