
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_180126f00(undefined8 param_1,int *param_2,char *param_3,undefined4 param_4,longlong param_5,
             undefined8 param_6,undefined8 param_7,undefined8 param_8,undefined1 param_9)

{
  int iVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined1 auStack_a8 [32];
  longlong local_88;
  undefined8 local_80;
  undefined8 local_68;
  undefined1 local_60;
  undefined8 local_58;
  undefined1 local_50;
  undefined7 uStack_4f;
  undefined8 local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_58 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  if (((param_2 == (int *)0x0) || (param_3 == (char *)0x0)) || (param_5 == 0)) {
    uVar3 = 0xe0000001;
  }
  else {
    FUN_18008e770();
    iVar1 = *param_2;
    if (iVar1 == -1) {
      cVar2 = FUN_18001dbc0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18001db50();
        local_88 = CONCAT44(local_88._4_4_,0xa0f);
        FUN_180015b40(uVar4,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::SetGlobalVarImage");
      }
      uVar3 = 0xe0000006;
    }
    else {
      local_38 = 0xf;
      local_40 = 0;
      local_50 = 0;
      if (*param_3 != '\0') {
        lVar5 = -1;
        do {
          lVar5 = lVar5 + 1;
        } while (param_3[lVar5] != '\0');
      }
      FUN_180006300(&local_50,param_3);
      uVar4 = FUN_18008edc0();
      local_60 = param_9;
      local_68 = param_8;
      local_80 = param_6;
      local_88 = param_5;
      uVar3 = FUN_180098c00(uVar4,iVar1,&local_50,param_4);
      if (0xf < local_38) {
        operator_delete((void *)CONCAT71(uStack_4f,local_50));
      }
    }
  }
  return uVar3;
}

