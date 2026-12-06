
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_180127ce0(undefined8 param_1,int *param_2,int param_3,char *param_4,undefined4 param_5,
             undefined8 param_6,longlong param_7,undefined8 param_8,undefined8 param_9)

{
  int iVar1;
  char cVar2;
  int iVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  longlong lVar6;
  undefined1 auStack_c8 [32];
  undefined8 local_a8;
  longlong local_a0;
  longlong local_98;
  undefined8 local_90;
  undefined8 local_88;
  undefined8 local_80;
  undefined *local_78;
  undefined8 local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_48;
  
  local_70 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  if ((param_4 == (char *)0x0) || (param_7 == 0)) {
    uVar4 = 0xe0000001;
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
        uVar5 = FUN_18001db50();
        local_a8 = CONCAT44(local_a8._4_4_,0xaca);
        FUN_180015b40(uVar5,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::GetGlobalVarImage");
      }
      uVar4 = 0xe0000006;
    }
    else if (param_3 == -1) {
      local_78 = &DAT_1802b2208;
      FUN_1801e56b0(&DAT_1802b2208);
      local_50 = 0xf;
      local_58 = 0;
      local_68 = 0;
      if (*param_4 != '\0') {
        lVar6 = -1;
        do {
          lVar6 = lVar6 + 1;
        } while (param_4[lVar6] != '\0');
      }
      FUN_180006300(&local_68,param_4);
      uVar5 = FUN_18008ea30();
      local_88 = 0x40;
      local_90 = param_9;
      local_98 = param_8;
      local_a0 = param_7;
      local_a8 = param_6;
      uVar4 = FUN_1800cadf0(uVar5,iVar1,&local_68,param_5);
      if (0xf < local_50) {
        operator_delete((void *)CONCAT71(uStack_67,local_68));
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
        local_80 = 0x40;
        local_88 = param_9;
        local_90 = param_8;
        local_98 = param_7;
        local_a0 = param_6;
        local_a8 = CONCAT44(local_a8._4_4_,param_5);
        uVar4 = FUN_1800ef7a0(uVar5,iVar1,param_4,iVar3);
      }
    }
  }
  return uVar4;
}

