
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180121b30(undefined8 param_1,int *param_2,char *param_3,undefined4 param_4,char *param_5,
                 char *param_6,undefined4 *param_7,undefined4 *param_8,undefined4 *param_9)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined4 uVar7;
  undefined8 uVar8;
  longlong lVar9;
  undefined1 *puVar10;
  longlong lVar11;
  undefined1 auStack_138 [32];
  char *local_118;
  char *local_110;
  char *local_108;
  undefined4 *local_100;
  undefined4 *local_f8;
  undefined4 *local_f0;
  undefined4 local_e8;
  undefined4 local_e4;
  undefined4 *local_e0;
  int *local_d8;
  longlong *local_d0;
  char *local_c8;
  undefined8 local_c0;
  undefined4 *local_b8;
  undefined8 local_b0;
  undefined1 local_a8;
  undefined7 uStack_a7;
  undefined8 local_98;
  ulonglong local_90;
  undefined1 local_88;
  undefined7 uStack_87;
  undefined8 local_78;
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_b0 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_138;
  local_c8 = param_5;
  local_b8 = param_7;
  local_e0 = param_8;
  if (((param_3 == (char *)0x0) || (param_6 == (char *)0x0)) || (param_7 == (undefined4 *)0x0)) {
    return -0x1fffffff;
  }
  iVar6 = *param_2;
  local_c0 = *(undefined8 *)(param_2 + 2);
  local_e4 = param_4;
  if (iVar6 == -1) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar8 = FUN_18001db50();
      local_118 = (char *)CONCAT44(local_118._4_4_,0x4df);
      local_110 = param_3;
      FUN_180015b40(uVar8,4,
                    "[%s@%d] Invalid input handle, can not find any module from it, szName=%s",
                    "CUserModuleDelegate::GetImage");
    }
    return -0x1ffffffa;
  }
  local_90 = 0xf;
  lVar9 = 0;
  local_98 = 0;
  local_a8 = 0;
  uVar7 = 0;
  lVar11 = lVar9;
  if (*param_3 != '\0') {
    lVar11 = -1;
    do {
      lVar11 = lVar11 + 1;
    } while (param_3[lVar11] != '\0');
  }
  FUN_180006300(&local_a8,param_3,lVar11);
  cVar5 = FUN_18012d130();
  if (cVar5 != '\0') {
    uVar8 = FUN_18008ea80();
    local_f8 = param_9;
    local_100 = local_e0;
    local_108 = (char *)param_7;
    local_110 = param_6;
    local_118 = local_c8;
    iVar6 = FUN_1800cadf0(uVar8,iVar6,&local_a8,local_e4);
    if (local_90 < 0x10) {
      return iVar6;
    }
    operator_delete((void *)CONCAT71(uStack_a7,local_a8));
    return iVar6;
  }
  uVar8 = FUN_18008eac0();
  FUN_1800fb3d0(uVar8,&local_d8,iVar6,&local_a8);
  if (local_d8 == (int *)0x0) {
    cVar5 = FUN_18001dbc0(0);
    if (cVar5 != '\0') {
      local_110 = (char *)FUN_18008f870(local_68,param_2);
      if (0xf < *(ulonglong *)(local_110 + 0x18)) {
        local_110 = *(char **)local_110;
      }
      uVar8 = FUN_18001db50();
      local_118 = (char *)CONCAT44(local_118._4_4_,0x4ec);
      local_108 = param_3;
      FUN_180015b40(uVar8,0,"[%s@%d] Can not find any subscribe record, hInput=%s, szName=%s",
                    "CUserModuleDelegate::GetImage");
      if (0xf < local_50) {
        operator_delete(local_68[0]);
      }
    }
    plVar4 = local_d0;
    if (local_d0 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_d0 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_d0)(local_d0);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_d0 + 8))();
        }
      }
    }
    if (0xf < local_90) {
      operator_delete((void *)CONCAT71(uStack_a7,local_a8));
    }
    return -0x1ffffce5;
  }
  local_e8 = 0;
  if (*local_d8 != 3) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar8 = FUN_18001db50();
      local_118 = (char *)CONCAT44(local_118._4_4_,0x515);
      local_110 = param_3;
      FUN_180015b40(uVar8,4,"[%s@%d] Subscribe parameter error, can not find any match, szName=%s",
                    "CUserModuleDelegate::GetImage");
    }
    local_e8 = 0;
    iVar6 = -0x1ffffce4;
    goto LAB_180121f2e;
  }
  iVar6 = local_d8[0x23];
  piVar2 = local_d8 + 0x24;
  local_70 = 0xf;
  local_78 = 0;
  local_88 = 0;
  if ((char)*piVar2 != '\0') {
    lVar9 = -1;
    do {
      lVar9 = lVar9 + 1;
    } while (*(char *)((longlong)piVar2 + lVar9) != '\0');
  }
  FUN_180006300(&local_88,piVar2,lVar9);
  uVar7 = FUN_180125150();
  iVar3 = local_d8[1];
  local_e4 = uVar7;
  cVar5 = FUN_180125450();
  if (cVar5 == '\0') {
    uVar8 = FUN_18008e6f0();
    cVar5 = FUN_180108eb0(uVar8,iVar6);
    if (cVar5 != '\0') goto LAB_180121e97;
    uVar8 = FUN_18008e7e0(local_c0);
    local_f8 = param_9;
    local_100 = local_e0;
    local_108 = (char *)&local_e8;
    local_110 = param_6;
    local_118 = local_c8;
    iVar6 = FUN_1800cadf0(uVar8,iVar6,&local_88,uVar7);
  }
  else {
LAB_180121e97:
    uVar7 = FUN_18012fc40();
    puVar10 = &local_88;
    if (0xf < local_70) {
      puVar10 = (undefined1 *)CONCAT71(uStack_87,local_88);
    }
    uVar8 = FUN_18008f160();
    local_f0 = param_9;
    local_f8 = local_e0;
    local_100 = &local_e8;
    local_108 = param_6;
    local_110 = local_c8;
    local_118 = (char *)CONCAT44(local_118._4_4_,local_e4);
    iVar6 = FUN_1800ef7a0(uVar8,iVar6,puVar10,uVar7);
  }
  if ((iVar6 == 0) && (iVar3 != 1)) {
    local_e8 = 1;
  }
  uVar7 = local_e8;
  if (0xf < local_70) {
    operator_delete((void *)CONCAT71(uStack_87,local_88));
  }
LAB_180121f2e:
  plVar4 = local_d0;
  *local_b8 = uVar7;
  if (local_d0 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_d0 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_d0)(local_d0);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_d0 + 8))();
      }
    }
  }
  if (0xf < local_90) {
    operator_delete((void *)CONCAT71(uStack_a7,local_a8));
  }
  return iVar6;
}

