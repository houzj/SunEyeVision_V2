
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_180127ee0(undefined8 param_1,int *param_2,int param_3,char *param_4,undefined4 param_5,
             longlong param_6,longlong param_7,undefined8 param_8)

{
  int iVar1;
  char cVar2;
  int iVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  longlong lVar6;
  undefined1 auStack_a8 [32];
  longlong local_88;
  longlong local_80;
  longlong local_78;
  undefined8 local_70;
  undefined *local_68;
  undefined8 local_60;
  undefined1 local_58;
  undefined7 uStack_57;
  undefined8 local_48;
  ulonglong local_40;
  ulonglong local_38;
  
  local_60 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  if ((((param_2 == (int *)0x0) || (param_4 == (char *)0x0)) || (param_6 == 0)) || (param_7 == 0)) {
    uVar4 = 0xe0000001;
  }
  else {
    FUN_18008e770();
    iVar1 = *param_2;
    if (iVar1 == -1) {
      cVar2 = FUN_18001dbc0(4);
      if (cVar2 != '\0') {
        uVar5 = FUN_18001db50();
        local_88 = CONCAT44(local_88._4_4_,0xaed);
        FUN_180015b40(uVar5,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::GetGlobalVarPointset");
      }
      uVar4 = 0xe0000006;
    }
    else if (param_3 == -1) {
      local_68 = &DAT_1802b2208;
      FUN_1801e56b0(&DAT_1802b2208);
      local_40 = 0xf;
      local_48 = 0;
      local_58 = 0;
      if (*param_4 != '\0') {
        lVar6 = -1;
        do {
          lVar6 = lVar6 + 1;
        } while (param_4[lVar6] != '\0');
      }
      FUN_180006300(&local_58,param_4);
      uVar5 = FUN_18008ea30();
      local_78 = param_8;
      local_80 = param_7;
      local_88 = param_6;
      uVar4 = FUN_1800caf30(uVar5,iVar1,&local_58,param_5);
      if (0xf < local_40) {
        operator_delete((void *)CONCAT71(uStack_57,local_58));
      }
      FUN_1801e5770(&DAT_1802b2208);
    }
    else {
      iVar3 = FUN_18012fc40();
      if (iVar3 == 0) {
        uVar4 = 0xe0000302;
      }
      else {
        uVar5 = FUN_18008f160();
        local_70 = param_8;
        local_78 = param_7;
        local_80 = param_6;
        local_88 = CONCAT44(local_88._4_4_,param_5);
        uVar4 = FUN_1800eeea0(uVar5,iVar1,param_4,iVar3);
      }
    }
  }
  return uVar4;
}

