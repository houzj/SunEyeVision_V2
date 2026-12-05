
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180125bb0(undefined8 param_1,int *param_2,longlong param_3,int *param_4)

{
  longlong *plVar1;
  ulonglong *puVar2;
  longlong lVar3;
  ulonglong uVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  longlong lVar8;
  undefined2 *puVar9;
  longlong lVar10;
  longlong *plVar11;
  int *piVar12;
  ushort *puVar13;
  ushort *puVar14;
  ulonglong *puVar15;
  ulonglong *puVar16;
  ulonglong uVar17;
  uint uVar18;
  longlong lVar19;
  ulonglong *puVar20;
  uint uVar21;
  int iVar22;
  undefined1 auStack_1f8 [32];
  ulonglong *local_1d8;
  int *local_1d0;
  int *local_1c8;
  int *local_1c0;
  longlong local_1b8;
  longlong *local_1b0;
  ulonglong *local_1a8;
  ulonglong *puStack_1a0;
  undefined8 local_198;
  undefined4 local_190 [2];
  longlong local_188;
  int *local_180;
  longlong local_178;
  longlong local_170;
  int *local_168;
  ushort *local_160;
  undefined8 local_158;
  longlong local_150;
  undefined1 local_148 [32];
  ushort local_128;
  undefined6 uStack_126;
  ulonglong local_118;
  ulonglong local_110;
  undefined2 local_108;
  undefined6 uStack_106;
  undefined8 local_f8;
  ulonglong local_f0;
  undefined2 local_e8;
  undefined6 uStack_e6;
  undefined8 local_d8;
  ulonglong local_d0;
  undefined2 local_c8;
  undefined6 uStack_c6;
  undefined8 local_b8;
  ulonglong local_b0;
  undefined2 local_a8;
  undefined6 uStack_a6;
  undefined8 local_98;
  ulonglong local_90;
  void *local_88 [3];
  ulonglong local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_158 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_1f8;
  local_180 = param_4;
  if (((param_2 == (int *)0x0) || (param_3 == 0)) || (param_4 == (int *)0x0)) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18001db50();
      local_1d8 = (ulonglong *)CONCAT44(local_1d8._4_4_,0x907);
      FUN_180015b40(uVar7,4,"[%s@%d] Param value is null",
                    "CUserModuleDelegate::GetCurrentAlgConfigFromXmlFile");
    }
    return -0x1fffffff;
  }
  FUN_18008e770();
  iVar22 = *param_2;
  if (iVar22 == -1) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18001db50();
      local_1d8 = (ulonglong *)CONCAT44(local_1d8._4_4_,0x90e);
      FUN_180015b40(uVar7,4,"[%s@%d] Invalid module handle, can not find any module from it",
                    "CUserModuleDelegate::GetCurrentAlgConfigFromXmlFile");
    }
    return -0x1ffffffa;
  }
  uVar7 = FUN_18008e6f0();
  FUN_18010aa90(uVar7,&local_1b8,iVar22);
  lVar19 = local_1b8;
  if (local_1b8 == 0) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18001db50();
      local_1d0 = (int *)CONCAT44(local_1d0._4_4_,iVar22);
      local_1d8 = (ulonglong *)CONCAT44(local_1d8._4_4_,0x915);
      FUN_180015b40(uVar7,4,"[%s@%d] Can not find any module from the module Id %d",
                    "CUserModuleDelegate::GetCurrentAlgConfigFromXmlFile");
    }
    plVar1 = local_1b0;
    if (local_1b0 != (longlong *)0x0) {
      LOCK();
      plVar11 = local_1b0 + 1;
      *(int *)plVar11 = (int)*plVar11 + -1;
      UNLOCK();
      if ((int)*plVar11 == 0) {
        (**(code **)*local_1b0)(local_1b0);
        LOCK();
        piVar12 = (int *)((longlong)plVar1 + 0xc);
        *piVar12 = *piVar12 + -1;
        UNLOCK();
        if (*piVar12 == 0) {
          (**(code **)(*local_1b0 + 8))();
        }
      }
    }
    return -0x1ffffcfe;
  }
  FUN_1800daac0(&local_e8,param_3,DAT_1802a66c4 == 1);
  local_f0 = 7;
  local_f8 = 0;
  local_108 = 0;
  FUN_18003f2e0(&local_108,&DAT_18021eee0,0);
  uVar7 = FUN_18001ec50(lVar19,local_148);
  FUN_1800daaf0(&local_128,uVar7,DAT_1802a66c4 == 1);
  lVar8 = FUN_18012fdb0(&local_e8,0x5c);
  if ((lVar8 == -1) && (lVar8 = FUN_18012fdb0(&local_e8,0x2f), lVar8 == -1)) {
    uVar7 = FUN_18008ee00();
    uVar7 = FUN_1800c4210(uVar7,local_68,&local_128);
    uVar7 = FUN_18003e9c0(&local_c8,uVar7,&DAT_18021dc58);
    puVar9 = (undefined2 *)FUN_1800ab5d0(&local_a8,uVar7,&local_e8);
    if (&local_108 != puVar9) {
      if (7 < local_f0) {
        operator_delete((void *)CONCAT62(uStack_106,local_108));
      }
      local_f0 = 7;
      local_f8 = 0;
      local_108 = 0;
      FUN_18003ee10(&local_108);
    }
    if (7 < local_90) {
      operator_delete((void *)CONCAT62(uStack_a6,local_a8));
    }
    local_90 = 7;
    local_98 = 0;
    local_a8 = 0;
    if (7 < local_b0) {
      operator_delete((void *)CONCAT62(uStack_c6,local_c8));
    }
    local_b0 = 7;
    local_b8 = 0;
    local_c8 = 0;
    if (7 < local_50) {
      operator_delete(local_68[0]);
    }
  }
  else {
    FUN_18003efa0(&local_108,&local_e8,0,0xffffffffffffffff);
  }
  memset(param_4,0,0x58484);
  local_1a8 = (ulonglong *)0x0;
  puStack_1a0 = (ulonglong *)0x0;
  local_198 = 0;
  lVar8 = FUN_18008ee00();
  plVar1 = (longlong *)(lVar8 + 0x60);
  lVar8 = *plVar1;
  lVar10 = FUN_1800ab0c0(plVar1,&local_128);
  lVar3 = *plVar1;
  uVar21 = 0;
  if (lVar10 == lVar3) {
LAB_180125f34:
    local_188 = lVar3;
    plVar11 = &local_188;
  }
  else {
    puVar13 = (ushort *)(lVar10 + 0x20);
    uVar4 = *(ulonglong *)(lVar10 + 0x30);
    if (7 < *(ulonglong *)(lVar10 + 0x38)) {
      puVar13 = *(ushort **)puVar13;
    }
    puVar14 = &local_128;
    if (7 < local_110) {
      puVar14 = (ushort *)CONCAT62(uStack_126,local_128);
    }
    uVar17 = uVar4;
    if (local_118 < uVar4) {
      uVar17 = local_118;
    }
    for (; uVar18 = uVar21, uVar17 != 0; uVar17 = uVar17 - 1) {
      if (*puVar14 != *puVar13) {
        uVar18 = 1;
        if (*puVar14 < *puVar13) {
          uVar18 = 0xffffffff;
        }
        break;
      }
      puVar14 = puVar14 + 1;
      puVar13 = puVar13 + 1;
    }
    if (uVar18 == 0) {
      if (local_118 < uVar4) {
        uVar18 = 0xffffffff;
      }
      else {
        uVar18 = (uint)(local_118 != uVar4);
      }
    }
    if ((int)uVar18 < 0) goto LAB_180125f34;
    local_170 = lVar10;
    plVar11 = &local_170;
  }
  local_150 = *plVar11;
  if (local_150 == lVar8) {
    iVar22 = FUN_1800e6040(lVar3,&local_108,&local_1a8);
    puVar20 = puStack_1a0;
    puVar16 = local_1a8;
    if (iVar22 != 0) {
      if (local_1a8 != (ulonglong *)0x0) {
        if (local_1a8 != puStack_1a0) {
          puVar15 = local_1a8 + 7;
          do {
            if (0xf < *puVar15) {
              operator_delete((void *)puVar15[-3]);
            }
            *puVar15 = 0xf;
            puVar15[-1] = 0;
            *(undefined1 *)(puVar15 + -3) = 0;
            if (0xf < puVar15[-4]) {
              operator_delete((void *)puVar15[-7]);
            }
            puVar15[-4] = 0xf;
            puVar15[-5] = 0;
            *(undefined1 *)(puVar15 + -7) = 0;
            puVar2 = puVar15 + 1;
            puVar15 = puVar15 + 8;
          } while (puVar2 != puVar20);
        }
        operator_delete(puVar16);
      }
      if (7 < local_110) {
        operator_delete((void *)CONCAT62(uStack_126,local_128));
      }
      local_110 = 7;
      local_118 = 0;
      local_128 = 0;
      if (7 < local_f0) {
        operator_delete((void *)CONCAT62(uStack_106,local_108));
      }
      local_f0 = 7;
      local_f8 = 0;
      local_108 = 0;
      if (7 < local_d0) {
        operator_delete((void *)CONCAT62(uStack_e6,local_e8));
      }
      plVar1 = local_1b0;
      local_d0 = 7;
      local_d8 = 0;
      local_e8 = 0;
      if (local_1b0 == (longlong *)0x0) {
        return iVar22;
      }
      LOCK();
      plVar11 = local_1b0 + 1;
      *(int *)plVar11 = (int)*plVar11 + -1;
      UNLOCK();
      if ((int)*plVar11 != 0) {
        return iVar22;
      }
      (**(code **)*local_1b0)(local_1b0);
      LOCK();
      piVar12 = (int *)((longlong)plVar1 + 0xc);
      *piVar12 = *piVar12 + -1;
      UNLOCK();
      if (*piVar12 != 0) {
        return iVar22;
      }
      (**(code **)(*local_1b0 + 8))();
      return iVar22;
    }
    goto LAB_180126148;
  }
  lVar8 = FUN_1800ab0c0(plVar1,&local_128);
  if (lVar8 == *plVar1) {
LAB_180125fdc:
    local_160 = &local_128;
    local_1d8 = (ulonglong *)FUN_1800c7830(plVar1);
    FUN_1800c78c0(plVar1,&local_178,lVar8,local_1d8 + 4);
    lVar8 = local_178;
  }
  else {
    puVar13 = (ushort *)(lVar8 + 0x20);
    uVar4 = *(ulonglong *)(lVar8 + 0x30);
    if (7 < *(ulonglong *)(lVar8 + 0x38)) {
      puVar13 = *(ushort **)puVar13;
    }
    puVar14 = &local_128;
    if (7 < local_110) {
      puVar14 = (ushort *)CONCAT62(uStack_126,local_128);
    }
    uVar17 = uVar4;
    if (local_118 < uVar4) {
      uVar17 = local_118;
    }
    for (; uVar17 != 0; uVar17 = uVar17 - 1) {
      if (*puVar14 != *puVar13) {
        uVar21 = 1;
        if (*puVar14 < *puVar13) {
          uVar21 = 0xffffffff;
        }
        break;
      }
      puVar14 = puVar14 + 1;
      puVar13 = puVar13 + 1;
    }
    if (uVar21 == 0) {
      if (local_118 < uVar4) {
        uVar21 = 0xffffffff;
      }
      else {
        uVar21 = (uint)(local_118 != uVar4);
      }
    }
    if ((int)uVar21 < 0) goto LAB_180125fdc;
  }
  FUN_1800c5aa0(&local_1a8,lVar8 + 0x40);
LAB_180126148:
  iVar22 = 0;
  cVar5 = FUN_18001dbc0(0);
  puVar20 = puStack_1a0;
  puVar16 = local_1a8;
  if (cVar5 != '\0') {
    lVar8 = (longlong)puStack_1a0 - (longlong)local_1a8;
    uVar7 = FUN_18001db50();
    local_1d8 = (ulonglong *)CONCAT44(local_1d8._4_4_,0x939);
    local_1d0 = (int *)(lVar8 >> 6);
    FUN_180015b40(uVar7,0,"[%s@%d] Totally %d parameters, detail:",
                  "CUserModuleDelegate::GetCurrentAlgConfigFromXmlFile");
  }
  puVar15 = puVar16;
  if (puVar16 != puVar20) {
    do {
      if (0xff < iVar22) {
        cVar5 = FUN_18001dbc0(4);
        puVar15 = local_1a8;
        if (cVar5 != '\0') {
          uVar7 = FUN_18001db50();
          local_1d8 = (ulonglong *)CONCAT44(local_1d8._4_4_,0x941);
          FUN_180015b40(uVar7,4,"[%s@%d] Index out of boundary",
                        "CUserModuleDelegate::GetCurrentAlgConfigFromXmlFile");
          puVar15 = local_1a8;
        }
        break;
      }
      param_4 = param_4 + (longlong)iVar22 * 0x161 + 1;
      local_1d8 = puVar16;
      if (0xf < puVar16[3]) {
        local_1d8 = (ulonglong *)*puVar16;
      }
      _snprintf_s((char *)param_4,0x104,0xffffffffffffffff,"%s");
      local_190[0] = 0;
      plVar1 = *(longlong **)(lVar19 + 0x128);
      if (plVar1 == (longlong *)0x0) {
        iVar6 = -0x1ffffce8;
LAB_180126255:
        cVar5 = FUN_18001dbc0(4);
        if (cVar5 != '\0') {
          piVar12 = (int *)FUN_18008f870(local_88,iVar6);
          if (0xf < *(ulonglong *)(piVar12 + 6)) {
            piVar12 = *(int **)piVar12;
          }
          uVar7 = FUN_18001db50();
          local_1d8 = (ulonglong *)CONCAT44(local_1d8._4_4_,0x94d);
          local_1d0 = param_4;
          local_1c8 = piVar12;
          FUN_180015b40(uVar7,4,"[%s@%d] GetParam failed, param nam=%s, error code=%s",
                        "CUserModuleDelegate::GetCurrentAlgConfigFromXmlFile");
          if (0xf < local_70) {
            operator_delete(local_88[0]);
          }
        }
      }
      else {
        local_168 = (int *)(lVar19 + 0x140);
        LOCK();
        *local_168 = *local_168 + 1;
        UNLOCK();
        local_1d8 = (ulonglong *)local_190;
        iVar6 = (**(code **)(*plVar1 + 0x10))(plVar1,param_4,param_4 + 0x41,0x400);
        LOCK();
        *local_168 = *local_168 + -1;
        UNLOCK();
        lVar19 = local_1b8;
        puVar20 = puStack_1a0;
        if (iVar6 != 0) goto LAB_180126255;
      }
      cVar5 = FUN_18001dbc0(0);
      if (cVar5 != '\0') {
        uVar7 = FUN_18001db50();
        local_1d0 = (int *)CONCAT44(local_1d0._4_4_,iVar22);
        local_1d8 = (ulonglong *)CONCAT44(local_1d8._4_4_,0x951);
        local_1c8 = param_4;
        local_1c0 = param_4 + 0x41;
        FUN_180015b40(uVar7,0,"[%s@%d] [%d]: %s --> %s",
                      "CUserModuleDelegate::GetCurrentAlgConfigFromXmlFile");
      }
      *local_180 = *local_180 + 1;
      iVar22 = iVar22 + 1;
      puVar16 = puVar16 + 8;
      puVar15 = local_1a8;
      param_4 = local_180;
    } while (puVar16 != puVar20);
  }
  if (puVar15 != (ulonglong *)0x0) {
    if (puVar15 != puVar20) {
      puVar16 = puVar15 + 7;
      do {
        if (0xf < *puVar16) {
          operator_delete((void *)puVar16[-3]);
        }
        *puVar16 = 0xf;
        puVar16[-1] = 0;
        *(undefined1 *)(puVar16 + -3) = 0;
        if (0xf < puVar16[-4]) {
          operator_delete((void *)puVar16[-7]);
        }
        puVar16[-4] = 0xf;
        puVar16[-5] = 0;
        *(undefined1 *)(puVar16 + -7) = 0;
        puVar2 = puVar16 + 1;
        puVar16 = puVar16 + 8;
      } while (puVar2 != puVar20);
    }
    operator_delete(puVar15);
  }
  if (7 < local_110) {
    operator_delete((void *)CONCAT62(uStack_126,local_128));
  }
  local_110 = 7;
  local_118 = 0;
  local_128 = 0;
  if (7 < local_f0) {
    operator_delete((void *)CONCAT62(uStack_106,local_108));
  }
  local_f0 = 7;
  local_f8 = 0;
  local_108 = 0;
  if (7 < local_d0) {
    operator_delete((void *)CONCAT62(uStack_e6,local_e8));
  }
  plVar1 = local_1b0;
  local_d0 = 7;
  local_d8 = 0;
  local_e8 = 0;
  if (local_1b0 != (longlong *)0x0) {
    LOCK();
    plVar11 = local_1b0 + 1;
    *(int *)plVar11 = (int)*plVar11 + -1;
    UNLOCK();
    if ((int)*plVar11 == 0) {
      (**(code **)*local_1b0)(local_1b0);
      LOCK();
      piVar12 = (int *)((longlong)plVar1 + 0xc);
      *piVar12 = *piVar12 + -1;
      UNLOCK();
      if (*piVar12 == 0) {
        (**(code **)(*local_1b0 + 8))();
      }
    }
  }
  return 0;
}

