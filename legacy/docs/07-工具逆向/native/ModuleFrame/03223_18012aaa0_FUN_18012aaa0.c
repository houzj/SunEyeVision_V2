
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_18012aaa0(undefined8 param_1,int *param_2,char *param_3,undefined4 param_4,longlong param_5,
             undefined4 param_6,undefined8 param_7,undefined4 *param_8)

{
  int iVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined4 uVar5;
  longlong lVar6;
  undefined1 auStack_b8 [32];
  longlong local_98;
  undefined4 local_90;
  undefined8 local_88;
  undefined4 *local_80;
  undefined4 local_78 [2];
  undefined8 local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_48;
  
  local_70 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if (param_2 == (int *)0x0) {
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18001db50();
      local_98 = CONCAT44(local_98._4_4_,0xd34);
      FUN_180015b40(uVar4,4,"[%s@%d] Param value is null","CUserModuleDelegate::GetOutputString");
    }
    uVar3 = 0xe0000001;
  }
  else {
    if ((DAT_1802b3ac8 & 1) == 0) {
      DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
      FUN_1800b5450();
      atexit((_func_5014 *)&LAB_180202e80);
    }
    iVar1 = *param_2;
    if ((DAT_1802b3ac8 & 1) == 0) {
      DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
      FUN_1800b5450();
      atexit((_func_5014 *)&LAB_180202e80);
    }
    uVar4 = *(undefined8 *)(param_2 + 4);
    if (iVar1 == -1) {
      cVar2 = FUN_18001dbc0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18001db50();
        local_98 = CONCAT44(local_98._4_4_,0xd3c);
        FUN_180015b40(uVar4,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::GetOutputString");
      }
      uVar3 = 0xe0000006;
    }
    else {
      lVar6 = 0;
      uVar5 = 0;
      local_78[0] = 0;
      local_50 = 0xf;
      local_58 = 0;
      local_68 = 0;
      if (*param_3 != '\0') {
        lVar6 = -1;
        do {
          lVar6 = lVar6 + 1;
        } while (param_3[lVar6] != '\0');
      }
      FUN_180006300(&local_68,param_3,lVar6);
      uVar4 = FUN_18008e7e0(uVar4);
      if (param_5 == 0) {
        uVar3 = 0xe0000001;
      }
      else {
        local_80 = local_78;
        local_88 = param_7;
        local_90 = param_6;
        local_98 = param_5;
        uVar3 = FUN_1800ca390(uVar4,iVar1,&local_68,param_4);
        uVar5 = local_78[0];
      }
      if (0xf < local_50) {
        operator_delete((void *)CONCAT71(uStack_67,local_68));
      }
      if (param_8 != (undefined4 *)0x0) {
        *param_8 = uVar5;
      }
    }
  }
  return uVar3;
}

