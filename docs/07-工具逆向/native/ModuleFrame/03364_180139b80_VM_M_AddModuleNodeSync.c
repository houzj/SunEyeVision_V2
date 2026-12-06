
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_AddModuleNodeSync(undefined4 *param_1)

{
  char *pcVar1;
  undefined4 uVar2;
  char cVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong lVar7;
  longlong lVar8;
  undefined1 auStack_138 [32];
  undefined1 *local_118;
  undefined8 *local_110;
  undefined4 local_108;
  undefined4 *local_100;
  undefined4 *local_f8;
  undefined4 *local_f0;
  undefined1 local_e8 [16];
  undefined8 local_d8;
  undefined8 local_d0;
  undefined1 local_c8 [16];
  undefined8 local_b8;
  undefined8 local_b0;
  undefined1 local_a8;
  undefined7 uStack_a7;
  undefined8 local_98;
  ulonglong local_90;
  undefined1 local_88;
  undefined7 uStack_87;
  undefined8 local_78;
  ulonglong local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  undefined1 local_48;
  undefined7 uStack_47;
  undefined8 local_38;
  ulonglong local_30;
  ulonglong local_28;
  
                    /* 0x139b80  18  VM_M_AddModuleNodeSync */
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_138;
  if (param_1 == (undefined4 *)0x0) {
    uVar4 = 0xe0000001;
  }
  else {
    cVar3 = FUN_18001dbc0(2);
    if (cVar3 != '\0') {
      uVar5 = FUN_18001db50();
      local_108 = param_1[1];
      local_110 = (undefined8 *)CONCAT44(local_110._4_4_,*param_1);
      local_118 = (undefined1 *)CONCAT44(local_118._4_4_,0x1d6);
      local_100 = param_1 + 2;
      local_f8 = param_1 + 0x1c;
      local_f0 = param_1 + 0x12;
      FUN_180015b40(uVar5,2,
                    "[%s@%d] VM_M_AddModuleNodeSync(procedureId=%d, moduleId=%d, moduleName=%s, displayName=%s, guid=%s)"
                    ,"VM_M_AddModuleNodeSync");
    }
    lVar8 = 0;
    local_30 = 0xf;
    local_38 = 0;
    local_48 = 0;
    if (*(char *)(param_1 + 0x12) != '\0') {
      lVar7 = -1;
      do {
        lVar7 = lVar7 + 1;
      } while (*(char *)((longlong)(param_1 + 0x12) + lVar7) != '\0');
    }
    FUN_180006300(&local_48);
    local_70 = 0xf;
    local_78 = 0;
    local_88 = 0;
    if (*(char *)(param_1 + 0x1c) != '\0') {
      lVar7 = -1;
      do {
        lVar7 = lVar7 + 1;
      } while (*(char *)((longlong)(param_1 + 0x1c) + lVar7) != '\0');
    }
    FUN_180006300(&local_88);
    pcVar1 = (char *)(param_1 + 2);
    local_90 = 0xf;
    local_98 = 0;
    local_a8 = 0;
    if (*pcVar1 != '\0') {
      lVar8 = -1;
      do {
        lVar8 = lVar8 + 1;
      } while (pcVar1[lVar8] != '\0');
    }
    FUN_180006300(&local_a8,pcVar1,lVar8);
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    uVar4 = param_1[1];
    uVar2 = *param_1;
    local_b0 = 0xf;
    local_b8 = 0;
    local_c8[0] = 0;
    FUN_180006470(local_c8,&local_48,0,0xffffffffffffffff);
    local_d0 = 0xf;
    local_d8 = 0;
    local_e8[0] = 0;
    FUN_180006470(local_e8,&local_88,0,0xffffffffffffffff);
    local_50 = 0xf;
    local_58 = 0;
    local_68 = 0;
    FUN_180006470(&local_68,&local_a8,0,0xffffffffffffffff);
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    local_110 = (undefined8 *)local_c8;
    local_108 = CONCAT31(local_108._1_3_,1);
    local_118 = local_e8;
    uVar4 = FUN_180109fa0(&DAT_1802b2890,uVar2,uVar4,&local_68);
    if (0xf < local_90) {
      operator_delete((void *)CONCAT71(uStack_a7,local_a8));
    }
    local_90 = 0xf;
    local_98 = 0;
    local_a8 = 0;
    if (0xf < local_70) {
      operator_delete((void *)CONCAT71(uStack_87,local_88));
    }
    local_78 = 0;
    local_88 = 0;
    local_70 = 0xf;
    if (0xf < local_30) {
      operator_delete((void *)CONCAT71(uStack_47,local_48));
    }
    cVar3 = FUN_18001dbc0(2);
    if (cVar3 != '\0') {
      puVar6 = (undefined8 *)FUN_18008f870(&local_68,uVar4);
      if (0xf < (ulonglong)puVar6[3]) {
        puVar6 = (undefined8 *)*puVar6;
      }
      uVar5 = FUN_18001db50();
      local_118 = (undefined1 *)CONCAT44(local_118._4_4_,0x1db);
      local_110 = puVar6;
      FUN_180015b40(uVar5,2,"[%s@%d] return code: %s","VM_M_AddModuleNodeSync");
      if (0xf < local_50) {
        operator_delete((void *)CONCAT71(uStack_67,local_68));
      }
    }
  }
  return uVar4;
}

