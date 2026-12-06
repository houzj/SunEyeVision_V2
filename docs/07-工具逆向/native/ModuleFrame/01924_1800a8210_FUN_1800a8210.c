
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800a8210(longlong param_1,undefined4 param_2,undefined8 param_3,longlong *param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  int iVar4;
  longlong lVar5;
  char cVar6;
  char *pcVar7;
  undefined8 uVar8;
  longlong lVar9;
  void *pvVar10;
  int iVar11;
  undefined4 uVar12;
  undefined1 auStack_f8 [32];
  undefined4 local_d8;
  longlong *local_d0;
  char *local_c8;
  undefined1 local_b8;
  undefined4 local_b4;
  undefined8 local_b0;
  longlong *plStack_a8;
  undefined4 local_a0;
  undefined8 local_98;
  undefined1 local_90 [8];
  longlong *local_88;
  undefined1 local_80 [8];
  longlong *local_78;
  undefined **local_70;
  undefined8 local_68;
  undefined8 local_60;
  undefined8 local_58;
  undefined8 local_50;
  undefined8 local_48;
  ulonglong local_40;
  
  local_98 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  iVar11 = 0;
  local_a0 = 0;
  local_b4 = param_2;
  if ((*(char *)(param_1 + 0x80) == '\0') || (pcVar7 = (char *)FUN_18008ec00(), *pcVar7 == '\0')) {
LAB_1800a869e:
    cVar6 = FUN_18001dbc0(0);
    if (cVar6 != '\0') {
      pcVar7 = "false";
      if (*(char *)(param_1 + 0x80) != '\0') {
        pcVar7 = "true";
      }
      uVar8 = FUN_18001db50();
      local_d0 = (longlong *)CONCAT44(local_d0._4_4_,*(undefined4 *)(param_1 + 0x2c));
      local_d8 = 0x64c;
      local_c8 = pcVar7;
      FUN_180015b40(uVar8,0,"[%s@%d] Module[%d] pointset result is not uploaded, module upload=%s",
                    "CGroupNode::ReportPointSetResultWhenLoop");
    }
    return;
  }
  uVar8 = FUN_18008ec00();
  cVar6 = FUN_1800ec9a0(uVar8,*(undefined4 *)(param_1 + 0x2c));
  if (cVar6 == '\0') goto LAB_1800a869e;
  local_70 = vm::ModuleResultPack::vftable;
  local_68 = 0;
  local_58 = 0;
  local_50 = 0;
  local_48 = 0;
  local_60 = 0;
  lVar9 = param_4[8];
  if (0 < (int)lVar9) {
    lVar5 = param_4[9];
    do {
      (**(code **)(**(longlong **)(lVar5 + 8 + (longlong)iVar11 * 8) + 0x30))();
      iVar11 = iVar11 + 1;
    } while (iVar11 < (int)lVar9);
    *(undefined4 *)(param_4 + 8) = 0;
    param_2 = local_b4;
  }
  uVar12 = FUN_18008e7e0(*(undefined8 *)(param_1 + 0xf8));
  iVar11 = FUN_1800cc520(uVar12,param_3,param_4);
  if (iVar11 != 0) {
    local_70 = vm::ModuleResultPack::vftable;
    FUN_180006b00(&local_58);
    FUN_180001b70(&local_68);
    return;
  }
  lVar9 = FUN_180007510(param_4);
  FUN_18003fbe0(lVar9,"StartIndex");
  FUN_18003fca0(lVar9,&DAT_180225d84);
  uVar12 = *(undefined4 *)(param_1 + 0x21c);
  if (*(int *)(lVar9 + 0x68) == *(int *)(lVar9 + 0x6c)) {
    FUN_18000ee00(lVar9 + 0x68,*(int *)(lVar9 + 0x6c) + 1);
  }
  *(undefined4 *)(*(longlong *)(lVar9 + 0x70) + 8 + (longlong)*(int *)(lVar9 + 0x68) * 4) = uVar12;
  *(int *)(lVar9 + 0x68) = *(int *)(lVar9 + 0x68) + 1;
  lVar9 = FUN_180007510(param_4);
  FUN_18003fbe0(lVar9,"EndIndex");
  FUN_18003fca0(lVar9,&DAT_180225d84);
  uVar12 = *(undefined4 *)(param_1 + 0x220);
  if (*(int *)(lVar9 + 0x68) == *(int *)(lVar9 + 0x6c)) {
    FUN_18000ee00(lVar9 + 0x68,*(int *)(lVar9 + 0x6c) + 1);
  }
  *(undefined4 *)(*(longlong *)(lVar9 + 0x70) + 8 + (longlong)*(int *)(lVar9 + 0x68) * 4) = uVar12;
  *(int *)(lVar9 + 0x68) = *(int *)(lVar9 + 0x68) + 1;
  lVar9 = FUN_180007510(param_4);
  FUN_18003fbe0(lVar9,"LoopIndex");
  FUN_18003fca0(lVar9,&DAT_180225d84);
  if (*(int *)(lVar9 + 0x68) == *(int *)(lVar9 + 0x6c)) {
    FUN_18000ee00(lVar9 + 0x68,*(int *)(lVar9 + 0x6c) + 1);
  }
  *(undefined4 *)(*(longlong *)(lVar9 + 0x70) + 8 + (longlong)*(int *)(lVar9 + 0x68) * 4) = param_2;
  *(int *)(lVar9 + 0x68) = *(int *)(lVar9 + 0x68) + 1;
  if (DAT_1802b22a0 == 0) {
    iVar11 = (**(code **)(*param_4 + 0x58))(param_4);
    if (*(int *)(param_1 + 0x218) < iVar11) {
      pvVar10 = operator_new((longlong)iVar11);
      local_b0 = 0;
      plStack_a8 = (longlong *)0x0;
      FUN_180071f20(&local_b0,pvVar10,local_b8);
      FUN_18001d870(param_1 + 0x208,&local_b0);
      plVar3 = plStack_a8;
      if (plStack_a8 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_a8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_a8)(plStack_a8);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_a8 + 8))();
          }
        }
      }
      *(int *)(param_1 + 0x218) = iVar11;
    }
    cVar6 = FUN_1801a4930(param_4,*(undefined8 *)(param_1 + 0x208),*(undefined4 *)(param_1 + 0x218))
    ;
    param_2 = local_b4;
    if (cVar6 == '\0') {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 != '\0') {
        uVar8 = FUN_18001db50();
        local_d8 = 0x678;
        FUN_180015b40(uVar8,4,"[%s@%d] SerializeToString fail.",
                      "CGroupNode::ReportPointSetResultWhenLoop");
      }
      goto LAB_1800a8678;
    }
  }
  uVar12 = FUN_1800d3740(local_80);
  local_d8 = *(undefined4 *)(param_1 + 0x218);
  local_d0 = param_4;
  iVar11 = FUN_1800d60b0(uVar12,&local_70,*(undefined4 *)(param_1 + 0x2c),
                         *(undefined8 *)(param_1 + 0x208));
  if (local_78 != (longlong *)0x0) {
    LOCK();
    plVar3 = local_78 + 1;
    lVar9 = *plVar3;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)lVar9 == 1) {
      (**(code **)*local_78)(local_78);
      LOCK();
      piVar2 = (int *)((longlong)local_78 + 0xc);
      iVar4 = *piVar2;
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (iVar4 == 1) {
        (**(code **)(*local_78 + 8))(local_78);
      }
    }
  }
  if (iVar11 == 0) {
    cVar6 = FUN_18001dbc0(1);
    if (cVar6 != '\0') {
      uVar8 = FUN_18001db50();
      local_c8 = (char *)CONCAT44(local_c8._4_4_,param_2);
      local_d0 = (longlong *)CONCAT44(local_d0._4_4_,*(undefined4 *)(param_1 + 0x2c));
      local_d8 = 0x685;
      FUN_180015b40(uVar8,1,"[%s@%d] ##[Group %d]##, report pointset for index %d",
                    "CGroupNode::ReportPointSetResultWhenLoop");
    }
    uVar12 = FUN_1800d3740(local_90);
    FUN_1800d63a0(uVar12,&local_70,param_1 + 0x1f0,param_1 + 0x200);
    if (local_88 != (longlong *)0x0) {
      LOCK();
      plVar3 = local_88 + 1;
      lVar9 = *plVar3;
      *(int *)plVar3 = (int)*plVar3 + -1;
      UNLOCK();
      if ((int)lVar9 == 1) {
        (**(code **)*local_88)(local_88);
        LOCK();
        piVar2 = (int *)((longlong)local_88 + 0xc);
        iVar11 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar11 == 1) {
          (**(code **)(*local_88 + 8))(local_88);
        }
      }
    }
  }
  else {
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18001db50();
      local_d8 = 0x681;
      FUN_180015b40(uVar8,4,"[%s@%d] AddPbData2Pack fail.",
                    "CGroupNode::ReportPointSetResultWhenLoop");
    }
  }
LAB_1800a8678:
  local_70 = vm::ModuleResultPack::vftable;
  FUN_180006b00(&local_58);
  FUN_180001b70(&local_68);
  return;
}

