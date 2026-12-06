
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_180126c90(undefined8 param_1,int *param_2,char *param_3,undefined4 param_4,undefined8 param_5)

{
  int iVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined1 auStack_78 [32];
  undefined8 local_58;
  undefined8 local_48;
  undefined1 local_40;
  undefined7 uStack_3f;
  undefined8 local_30;
  ulonglong local_28;
  ulonglong local_20;
  
  local_48 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  if ((param_2 == (int *)0x0) || (param_3 == (char *)0x0)) {
    uVar3 = 0xe0000001;
  }
  else {
    if ((DAT_1802b3ac8 & 1) == 0) {
      DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
      FUN_1800b5450();
      atexit((_func_5014 *)&LAB_180202e80);
    }
    iVar1 = *param_2;
    if (iVar1 == -1) {
      cVar2 = FUN_18001dbc0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18001db50();
        local_58 = CONCAT44(local_58._4_4_,0x9ed);
        FUN_180015b40(uVar4,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::SetGlobalVarDouble");
      }
      uVar3 = 0xe0000006;
    }
    else {
      local_28 = 0xf;
      local_30 = 0;
      local_40 = 0;
      if (*param_3 != '\0') {
        lVar5 = -1;
        do {
          lVar5 = lVar5 + 1;
        } while (param_3[lVar5] != '\0');
      }
      FUN_180006300(&local_40,param_3);
      uVar4 = FUN_18008ea30();
      local_58 = param_5;
      uVar3 = FUN_1800c9ce0(uVar4,iVar1,&local_40,param_4);
      if (0xf < local_28) {
        operator_delete((void *)CONCAT71(uStack_3f,local_40));
      }
    }
  }
  return uVar3;
}

