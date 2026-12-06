
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_UpdateProcedure(undefined4 param_1,char *param_2)

{
  char cVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  longlong lVar6;
  undefined1 auStack_a8 [32];
  undefined4 local_88;
  undefined8 *local_80;
  char *local_78;
  uint local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  undefined1 local_48;
  undefined7 uStack_47;
  undefined8 local_38;
  ulonglong local_30;
  ulonglong local_28;
  
                    /* 0x138800  243  VM_M_UpdateProcedure */
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  if (param_2 == (char *)0x0) {
    uVar3 = 0xe0000001;
  }
  else {
    cVar2 = param_2[0x40];
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar4 = FUN_18001db50();
      local_70 = (uint)(cVar2 != '\0');
      local_80 = (undefined8 *)CONCAT44(local_80._4_4_,param_1);
      local_88 = 299;
      local_78 = param_2;
      FUN_180015b40(uVar4,2,"[%s@%d] VM_M_UpdateProcedure(Id=%d, name=%s, exclude=%d)",
                    "VM_M_UpdateProcedure");
    }
    lVar6 = 0;
    local_30 = 0xf;
    local_38 = 0;
    local_48 = 0;
    if (*param_2 != '\0') {
      lVar6 = -1;
      do {
        lVar6 = lVar6 + 1;
      } while (param_2[lVar6] != '\0');
    }
    FUN_180006300(&local_48,param_2,lVar6);
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    local_50 = 0xf;
    local_58 = 0;
    local_68 = 0;
    FUN_180006470(&local_68,&local_48,0,0xffffffffffffffff);
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    uVar3 = FUN_180108d30(&DAT_1802b2890,param_1,&local_68,cVar2 != '\0');
    if (0xf < local_30) {
      operator_delete((void *)CONCAT71(uStack_47,local_48));
    }
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      puVar5 = (undefined8 *)FUN_18008f870(&local_68,uVar3);
      if (0xf < (ulonglong)puVar5[3]) {
        puVar5 = (undefined8 *)*puVar5;
      }
      uVar4 = FUN_18001db50();
      local_88 = 0x12f;
      local_80 = puVar5;
      FUN_180015b40(uVar4,2,"[%s@%d] return code: %s","VM_M_UpdateProcedure");
      if (0xf < local_50) {
        operator_delete((void *)CONCAT71(uStack_67,local_68));
      }
    }
  }
  return uVar3;
}

