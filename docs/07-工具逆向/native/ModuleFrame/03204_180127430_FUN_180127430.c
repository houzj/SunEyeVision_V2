
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_180127430(undefined8 param_1,int *param_2,char *param_3,longlong param_4,undefined4 param_5,
             undefined1 param_6)

{
  int iVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  undefined1 local_40;
  undefined8 local_38;
  undefined1 local_30;
  undefined7 uStack_2f;
  undefined8 local_20;
  ulonglong local_18;
  ulonglong local_10;
  
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  if (((param_2 == (int *)0x0) || (param_3 == (char *)0x0)) || (param_4 == 0)) {
    uVar3 = 0xe0000001;
  }
  else {
    FUN_18008e770();
    iVar1 = *param_2;
    if (iVar1 == -1) {
      cVar2 = FUN_18001dbc0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18001db50();
        local_48 = 0xa53;
        FUN_180015b40(uVar4,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::BatchSetGlobalVarFloat");
      }
      uVar3 = 0xe0000006;
    }
    else {
      local_18 = 0xf;
      local_20 = 0;
      local_30 = 0;
      if (*param_3 != '\0') {
        lVar5 = -1;
        do {
          lVar5 = lVar5 + 1;
        } while (param_3[lVar5] != '\0');
      }
      FUN_180006300(&local_30,param_3);
      uVar4 = FUN_18008edc0();
      local_40 = param_6;
      local_48 = param_5;
      uVar3 = FUN_180099670(uVar4,iVar1,&local_30,param_4);
      if (0xf < local_18) {
        operator_delete((void *)CONCAT71(uStack_2f,local_30));
      }
    }
  }
  return uVar3;
}

