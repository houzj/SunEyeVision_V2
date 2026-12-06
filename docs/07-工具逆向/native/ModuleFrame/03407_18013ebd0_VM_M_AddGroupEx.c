
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 VM_M_AddGroupEx(undefined4 *param_1)

{
  char *pcVar1;
  undefined4 uVar2;
  char cVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong lVar7;
  longlong lVar8;
  undefined1 auStack_a8 [32];
  undefined1 *local_88;
  undefined8 *local_80;
  undefined4 local_78;
  undefined4 *local_70;
  undefined4 *local_68;
  undefined1 local_58;
  undefined7 uStack_57;
  undefined8 local_48;
  ulonglong local_40;
  undefined1 local_38;
  undefined7 uStack_37;
  undefined8 local_28;
  ulonglong local_20;
  ulonglong local_18;
  
                    /* 0x13ebd0  12  VM_M_AddGroupEx */
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  if (param_1 == (undefined4 *)0x0) {
    uVar4 = 0xe0000001;
  }
  else {
    cVar3 = FUN_18001dbc0(2);
    if (cVar3 != '\0') {
      uVar5 = FUN_18001db50();
      local_78 = param_1[1];
      local_80 = (undefined8 *)CONCAT44(local_80._4_4_,*param_1);
      local_88 = (undefined1 *)CONCAT44(local_88._4_4_,0x52d);
      local_70 = param_1 + 0xc;
      local_68 = param_1 + 2;
      FUN_180015b40(uVar5,2,
                    "[%s@%d] VM_M_AddGroupEx(procedureId=%d, groupId=%d, gropuName=%s, guid=%s)",
                    "VM_M_AddGroupEx");
    }
    pcVar1 = (char *)(param_1 + 2);
    lVar7 = -1;
    local_20 = 0xf;
    local_28 = 0;
    local_38 = 0;
    if (*pcVar1 == '\0') {
      lVar8 = 0;
    }
    else {
      lVar8 = -1;
      do {
        lVar8 = lVar8 + 1;
      } while (pcVar1[lVar8] != '\0');
    }
    FUN_180006300(&local_38,pcVar1,lVar8);
    local_40 = 0xf;
    local_48 = 0;
    local_58 = 0;
    if (*(char *)(param_1 + 0xc) == '\0') {
      lVar7 = 0;
    }
    else {
      do {
        lVar7 = lVar7 + 1;
      } while (*(char *)((longlong)(param_1 + 0xc) + lVar7) != '\0');
    }
    FUN_180006300(&local_58,param_1 + 0xc,lVar7);
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    uVar4 = param_1[1];
    uVar2 = *param_1;
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    local_88 = &local_38;
    local_80 = (undefined8 *)((ulonglong)local_80 & 0xffffffffffffff00);
    uVar4 = FUN_180110ed0(&DAT_1802b2890,uVar2,uVar4,&local_58);
    if (0xf < local_40) {
      operator_delete((void *)CONCAT71(uStack_57,local_58));
    }
    local_40 = 0xf;
    local_48 = 0;
    local_58 = 0;
    if (0xf < local_20) {
      operator_delete((void *)CONCAT71(uStack_37,local_38));
    }
    cVar3 = FUN_18001dbc0(2);
    if (cVar3 != '\0') {
      puVar6 = (undefined8 *)FUN_18008f870(&local_38,uVar4);
      if (0xf < (ulonglong)puVar6[3]) {
        puVar6 = (undefined8 *)*puVar6;
      }
      uVar5 = FUN_18001db50();
      local_88 = (undefined1 *)CONCAT44(local_88._4_4_,0x531);
      local_80 = puVar6;
      FUN_180015b40(uVar5,2,"[%s@%d] return code: %s","VM_M_AddGroupEx");
      if (0xf < local_20) {
        operator_delete((void *)CONCAT71(uStack_37,local_38));
      }
    }
  }
  return uVar4;
}

