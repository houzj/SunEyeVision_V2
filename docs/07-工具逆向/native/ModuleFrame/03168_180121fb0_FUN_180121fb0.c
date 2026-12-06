
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_180121fb0(undefined8 param_1,int *param_2,longlong *param_3,int param_4,
                       longlong *param_5,longlong *param_6,longlong *param_7)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  char cVar5;
  uint uVar6;
  undefined4 uVar7;
  int iVar8;
  undefined8 uVar9;
  undefined1 *puVar10;
  ulonglong uVar11;
  ulonglong uVar12;
  undefined1 auStack_128 [32];
  longlong *local_108;
  longlong *local_100;
  longlong *local_f8;
  undefined4 *local_f0;
  undefined8 local_e8;
  int local_e0;
  undefined *local_d8;
  longlong *local_d0;
  longlong *local_c8;
  longlong *local_c0;
  int *local_b8;
  longlong *local_b0;
  undefined8 local_a8;
  undefined1 local_a0;
  undefined7 uStack_9f;
  undefined8 local_90;
  ulonglong local_88;
  undefined1 local_80;
  undefined7 uStack_7f;
  undefined8 local_70;
  ulonglong local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_a8 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_128;
  local_d0 = param_5;
  local_c8 = param_6;
  local_c0 = param_7;
  local_e8._4_4_ = param_4;
  if ((((param_2 == (int *)0x0) || (param_3 == (longlong *)0x0)) || (param_5 == (longlong *)0x0)) ||
     (param_6 == (longlong *)0x0)) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar9 = FUN_18001db50();
      local_108 = (longlong *)CONCAT44(local_108._4_4_,0x52a);
      FUN_180015b40(uVar9,4,"[%s@%d] Param value is null","CUserModuleDelegate::GetPointset");
    }
    return 0xe0000001;
  }
  iVar3 = *param_2;
  local_d8 = *(undefined **)(param_2 + 2);
  if (iVar3 == -1) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar9 = FUN_18001db50();
      local_108 = (longlong *)CONCAT44(local_108._4_4_,0x533);
      local_100 = param_3;
      FUN_180015b40(uVar9,4,
                    "[%s@%d] Invalid input handle, can not find any module from it, szName=%s",
                    "CUserModuleDelegate::GetPointset");
    }
    return 0xe0000006;
  }
  local_68 = 0xf;
  uVar11 = 0;
  local_70 = 0;
  local_80 = 0;
  uVar7 = 0;
  uVar12 = uVar11;
  if ((char)*param_3 != '\0') {
    uVar12 = 0xffffffffffffffff;
    do {
      uVar12 = uVar12 + 1;
    } while (*(char *)((longlong)param_3 + uVar12) != '\0');
  }
  FUN_180006300(&local_80,param_3,uVar12);
  cVar5 = FUN_18012d130();
  if (cVar5 != '\0') {
    uVar9 = FUN_18008ea80();
    local_f8 = local_c0;
    local_100 = param_6;
    local_108 = param_5;
    uVar6 = FUN_1800caf30(uVar9,iVar3,&local_80,local_e8._4_4_);
    uVar11 = (ulonglong)uVar6;
    goto LAB_1801223cf;
  }
  uVar9 = FUN_18008eac0();
  FUN_1800fb3d0(uVar9,&local_b8,iVar3,&local_80);
  if (local_b8 == (int *)0x0) {
    cVar5 = FUN_18001dbc0(0);
    if (cVar5 != '\0') {
      local_100 = (longlong *)FUN_18008f870(local_60,param_2);
      if (0xf < (ulonglong)local_100[3]) {
        local_100 = (longlong *)*local_100;
      }
      uVar9 = FUN_18001db50();
      local_108 = (longlong *)CONCAT44(local_108._4_4_,0x540);
      local_f8 = param_3;
      FUN_180015b40(uVar9,0,"[%s@%d] Can not find any subscribe record, hInput=%s, szName=%s",
                    "CUserModuleDelegate::GetPointset");
      if (0xf < local_48) {
        operator_delete(local_60[0]);
      }
    }
    uVar11 = 0xe000031b;
  }
  else {
    local_e8._0_4_ = 0;
    if (*local_b8 == 3) {
      iVar8 = local_b8[0x23];
      piVar2 = local_b8 + 0x24;
      local_88 = 0xf;
      local_90 = 0;
      local_a0 = 0;
      uVar12 = uVar11;
      if ((char)*piVar2 != '\0') {
        uVar12 = 0xffffffffffffffff;
        do {
          uVar12 = uVar12 + 1;
        } while (*(char *)((longlong)piVar2 + uVar12) != '\0');
      }
      local_e0 = iVar8;
      FUN_180006300(&local_a0,piVar2,uVar12);
      uVar7 = FUN_180125150();
      local_e8._4_4_ = local_b8[1];
      cVar5 = FUN_180125450();
      if (cVar5 == '\0') {
        uVar9 = FUN_18008e6f0();
        cVar5 = FUN_180108eb0(uVar9,iVar8);
        if (cVar5 != '\0') goto LAB_1801222bb;
        uVar9 = FUN_18008e7e0(local_d8);
        local_f8 = &local_e8;
        local_100 = local_c8;
        local_108 = local_d0;
        uVar6 = FUN_1800caf30(uVar9,iVar8,&local_a0,uVar7);
        uVar11 = (ulonglong)uVar6;
        uVar7 = (undefined4)local_e8;
        if (uVar6 == 0) goto LAB_180122330;
      }
      else {
LAB_1801222bb:
        iVar8 = FUN_18012fc40();
        if (iVar8 == 0) {
          uVar11 = 0xe0000316;
          cVar5 = FUN_18001dbc0(4);
          uVar7 = 0;
          if (cVar5 != '\0') {
            uVar9 = FUN_18001db50();
            local_100 = (longlong *)CONCAT44(local_100._4_4_,iVar3);
            local_108 = (longlong *)CONCAT44(local_108._4_4_,0x55e);
            FUN_180015b40(uVar9,4,"[%s@%d] Get procedure id of id[%d] fail",
                          "CUserModuleDelegate::GetPointset");
            uVar7 = 0;
          }
        }
        else {
          local_d8 = &DAT_1802b2208;
          FUN_1801e56b0(&DAT_1802b2208);
          puVar10 = &local_a0;
          if (0xf < local_88) {
            puVar10 = (undefined1 *)CONCAT71(uStack_9f,local_a0);
          }
          uVar9 = FUN_18008f160();
          local_f0 = (undefined4 *)&local_e8;
          local_f8 = local_c8;
          local_100 = local_d0;
          local_108 = (longlong *)CONCAT44(local_108._4_4_,uVar7);
          FUN_1800eeea0(uVar9,local_e0,puVar10,iVar8);
          FUN_1801e5770(&DAT_1802b2208);
LAB_180122330:
          uVar7 = (undefined4)local_e8;
          if (local_e8._4_4_ != 1) {
            uVar7 = 1;
            local_e8._0_4_ = 1;
          }
        }
      }
      if (0xf < local_88) {
        operator_delete((void *)CONCAT71(uStack_9f,local_a0));
      }
    }
    else {
      cVar5 = FUN_18001dbc0(4);
      if (cVar5 != '\0') {
        uVar9 = FUN_18001db50();
        local_108 = (longlong *)CONCAT44(local_108._4_4_,0x570);
        local_100 = param_3;
        FUN_180015b40(uVar9,4,"[%s@%d] Subscribe parameter error, can not find any match, szName=%s"
                      ,"CUserModuleDelegate::GetPointset");
      }
      local_e8._0_4_ = 0;
      uVar11 = 0xe000031c;
    }
    if (local_c0 != (longlong *)0x0) {
      *(undefined4 *)local_c0 = uVar7;
    }
  }
  plVar4 = local_b0;
  if (local_b0 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_b0 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_b0)(local_b0);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_b0 + 8))();
      }
    }
  }
LAB_1801223cf:
  if (0xf < local_68) {
    operator_delete((void *)CONCAT71(uStack_7f,local_80));
  }
  return uVar11;
}

