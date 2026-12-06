
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_180127b50(int *param_1,char *param_2,undefined4 param_3,longlong param_4,undefined4 param_5,
             undefined8 param_6,undefined8 param_7)

{
  int iVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined1 auStack_b8 [32];
  longlong local_98;
  undefined4 local_90;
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
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if (param_2 == (char *)0x0) {
    uVar3 = 0xe0000001;
  }
  else {
    if ((DAT_1802b3ac8 & 1) == 0) {
      DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
      FUN_1800b5450();
      atexit((_func_5014 *)&LAB_180202e80);
    }
    iVar1 = *param_1;
    if (iVar1 == -1) {
      cVar2 = FUN_18001dbc0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18001db50();
        local_98 = CONCAT44(local_98._4_4_,0xab4);
        FUN_180015b40(uVar4,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::GetGlobalVarString");
      }
      uVar3 = 0xe0000006;
    }
    else {
      local_78 = &DAT_1802b2208;
      FUN_1801e56b0(&DAT_1802b2208);
      local_50 = 0xf;
      local_58 = 0;
      local_68 = 0;
      if (*param_2 != '\0') {
        lVar5 = -1;
        do {
          lVar5 = lVar5 + 1;
        } while (param_2[lVar5] != '\0');
      }
      FUN_180006300(&local_68,param_2);
      uVar4 = FUN_18008ea30();
      if (param_4 == 0) {
        uVar3 = 0xe0000001;
      }
      else {
        local_80 = param_7;
        local_88 = param_6;
        local_90 = param_5;
        local_98 = param_4;
        uVar3 = FUN_1800ca390(uVar4,iVar1,&local_68,param_3);
      }
      if (0xf < local_50) {
        operator_delete((void *)CONCAT71(uStack_67,local_68));
      }
      FUN_1801e5770(&DAT_1802b2208);
    }
  }
  return uVar3;
}

