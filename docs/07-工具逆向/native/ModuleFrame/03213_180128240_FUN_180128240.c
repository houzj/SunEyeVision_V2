
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180128240(undefined8 param_1,int *param_2,char *param_3)

{
  int iVar1;
  char cVar2;
  undefined8 uVar3;
  longlong lVar4;
  longlong lVar5;
  undefined1 auStack_88 [32];
  undefined4 local_68;
  undefined *local_58;
  undefined8 local_50;
  undefined1 local_48;
  undefined7 uStack_47;
  undefined8 local_38;
  ulonglong local_30;
  ulonglong local_28;
  
  local_50 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_88;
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
        uVar3 = FUN_18001db50();
        local_68 = 0xb24;
        FUN_180015b40(uVar3,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::DelGlobalVar");
      }
      uVar3 = 0xe0000006;
    }
    else {
      local_58 = &DAT_1802b2208;
      FUN_1801e5810(&DAT_1802b2208);
      local_30 = 0xf;
      lVar4 = 0;
      local_38 = 0;
      local_48 = 0;
      lVar5 = lVar4;
      if (*param_3 != '\0') {
        lVar5 = -1;
        do {
          lVar5 = lVar5 + 1;
        } while (param_3[lVar5] != '\0');
      }
      FUN_180006300(&local_48,param_3,lVar5);
      uVar3 = FUN_18008ea30();
      FUN_1800cbbb0(uVar3,iVar1,1,&local_48);
      if (0xf < local_30) {
        operator_delete((void *)CONCAT71(uStack_47,local_48));
      }
      local_30 = 0xf;
      local_38 = 0;
      local_48 = 0;
      lVar5 = lVar4;
      if (*param_3 != '\0') {
        lVar5 = -1;
        do {
          lVar5 = lVar5 + 1;
        } while (param_3[lVar5] != '\0');
      }
      FUN_180006300(&local_48,param_3,lVar5);
      uVar3 = FUN_18008ea30();
      FUN_1800cbbb0(uVar3,iVar1,2,&local_48);
      if (0xf < local_30) {
        operator_delete((void *)CONCAT71(uStack_47,local_48));
      }
      local_30 = 0xf;
      local_38 = 0;
      local_48 = 0;
      lVar5 = lVar4;
      if (*param_3 != '\0') {
        lVar5 = -1;
        do {
          lVar5 = lVar5 + 1;
        } while (param_3[lVar5] != '\0');
      }
      FUN_180006300(&local_48,param_3,lVar5);
      uVar3 = FUN_18008ea30();
      FUN_1800cbbb0(uVar3,iVar1,7,&local_48);
      if (0xf < local_30) {
        operator_delete((void *)CONCAT71(uStack_47,local_48));
      }
      local_30 = 0xf;
      local_38 = 0;
      local_48 = 0;
      lVar5 = lVar4;
      if (*param_3 != '\0') {
        lVar5 = -1;
        do {
          lVar5 = lVar5 + 1;
        } while (param_3[lVar5] != '\0');
      }
      FUN_180006300(&local_48,param_3,lVar5);
      uVar3 = FUN_18008ea30();
      FUN_1800cbbb0(uVar3,iVar1,3,&local_48);
      if (0xf < local_30) {
        operator_delete((void *)CONCAT71(uStack_47,local_48));
      }
      local_30 = 0xf;
      local_38 = 0;
      local_48 = 0;
      lVar5 = lVar4;
      if (*param_3 != '\0') {
        lVar5 = -1;
        do {
          lVar5 = lVar5 + 1;
        } while (param_3[lVar5] != '\0');
      }
      FUN_180006300(&local_48,param_3,lVar5);
      uVar3 = FUN_18008ea30();
      FUN_1800cbbb0(uVar3,iVar1,4,&local_48);
      if (0xf < local_30) {
        operator_delete((void *)CONCAT71(uStack_47,local_48));
      }
      local_30 = 0xf;
      local_38 = 0;
      local_48 = 0;
      lVar5 = lVar4;
      if (*param_3 != '\0') {
        lVar5 = -1;
        do {
          lVar5 = lVar5 + 1;
        } while (param_3[lVar5] != '\0');
      }
      FUN_180006300(&local_48,param_3,lVar5);
      uVar3 = FUN_18008ea30();
      FUN_1800cbbb0(uVar3,iVar1,5,&local_48);
      if (0xf < local_30) {
        operator_delete((void *)CONCAT71(uStack_47,local_48));
      }
      local_30 = 0xf;
      local_38 = 0;
      local_48 = 0;
      if (*param_3 != '\0') {
        lVar4 = -1;
        do {
          lVar4 = lVar4 + 1;
        } while (param_3[lVar4] != '\0');
      }
      FUN_180006300(&local_48,param_3,lVar4);
      uVar3 = FUN_18008ea30();
      FUN_1800cbbb0(uVar3,iVar1,6,&local_48);
      if (0xf < local_30) {
        operator_delete((void *)CONCAT71(uStack_47,local_48));
      }
      FUN_1801e5770(&DAT_1802b2208);
      uVar3 = 0;
    }
  }
  return uVar3;
}

