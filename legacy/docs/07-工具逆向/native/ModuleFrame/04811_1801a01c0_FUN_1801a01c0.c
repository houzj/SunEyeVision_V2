
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Type propagation algorithm not settling */

undefined1 FUN_1801a01c0(uint param_1,longlong param_2,longlong *param_3,longlong *param_4)

{
  byte *pbVar1;
  char cVar2;
  undefined1 uVar3;
  undefined4 uVar4;
  int iVar5;
  longlong *plVar6;
  longlong lVar7;
  longlong *plVar8;
  ulonglong uVar9;
  undefined8 uVar10;
  byte bVar11;
  uint uVar12;
  ulonglong uVar13;
  undefined8 *******pppppppuVar14;
  undefined1 auStack_b8 [32];
  ulonglong local_98;
  char local_90;
  undefined8 local_88;
  undefined8 local_78;
  undefined8 *******local_70;
  char local_68;
  ulonglong local_60;
  ulonglong local_58;
  ulonglong local_50;
  
  local_78 = 0xfffffffffffffffe;
  local_50 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  uVar13 = (ulonglong)param_1;
  local_98 = CONCAT44(local_98._4_4_,param_1);
  plVar6 = (longlong *)(**(code **)(*param_3 + 0xa8))(param_3);
  if (param_2 == 0) {
LAB_1801a0f9c:
    uVar10 = (**(code **)(*plVar6 + 0x10))(plVar6,param_3);
    uVar3 = FUN_1801a2980(param_4,uVar13,uVar10);
    return uVar3;
  }
  iVar5 = *(int *)(param_2 + 0x3c);
  if ((param_1 & 7) != *(uint *)(&DAT_180210690 + (longlong)iVar5 * 4)) {
    if (((*(int *)(param_2 + 0x40) != 3) || (iVar5 - 9U < 4)) || ((param_1 & 7) != 2))
    goto LAB_1801a0f9c;
    uVar12 = 0;
    pbVar1 = (byte *)*param_4;
    if ((pbVar1 < (byte *)param_4[1]) && (uVar12 = (uint)*pbVar1, *pbVar1 < 0x80)) {
      *param_4 = (longlong)(pbVar1 + 1);
    }
    else {
      lVar7 = FUN_1801a6560(param_4,uVar12);
      uVar12 = (uint)lVar7;
      if (lVar7 < 0) {
        return 0;
      }
    }
    uVar4 = FUN_1801a6160(param_4,uVar12);
    local_70 = (undefined8 *******)CONCAT44(local_70._4_4_,uVar4);
    switch(*(undefined4 *)(param_2 + 0x3c)) {
    case 1:
      while (iVar5 = FUN_1801a5cd0(param_4), 0 < iVar5) {
        if ((int)param_4[1] - (int)*param_4 < 8) {
          cVar2 = FUN_1801a62b0(param_4,&local_98);
          if (cVar2 == '\0') {
            return 0;
          }
        }
        else {
          local_98 = *(ulonglong *)*param_4;
          *param_4 = (longlong)((ulonglong *)*param_4 + 1);
        }
        local_88 = local_98;
        (**(code **)(*plVar6 + 0x228))(plVar6,param_3,param_2,local_98);
      }
      break;
    case 2:
      while (iVar5 = FUN_1801a5cd0(param_4), 0 < iVar5) {
        if ((int)param_4[1] - (int)*param_4 < 4) {
          cVar2 = FUN_1801a6250(param_4,&local_88);
          if (cVar2 == '\0') {
            return 0;
          }
          uVar4 = (uint)local_88;
        }
        else {
          uVar4 = *(undefined4 *)*param_4;
          local_88 = CONCAT44(local_88._4_4_,uVar4);
          *param_4 = (longlong)((undefined4 *)*param_4 + 1);
        }
        local_98 = CONCAT44(local_98._4_4_,uVar4);
        (**(code **)(*plVar6 + 0x220))(plVar6,param_3,param_2,uVar4);
      }
      break;
    case 3:
      while (iVar5 = FUN_1801a5cd0(param_4), 0 < iVar5) {
        pbVar1 = (byte *)*param_4;
        if ((pbVar1 < (byte *)param_4[1]) && (bVar11 = *pbVar1, bVar11 < 0x80)) {
          *param_4 = (longlong)(pbVar1 + 1);
          uVar13 = (ulonglong)bVar11;
        }
        else {
          FUN_1801a6740(param_4,&local_98);
          uVar13 = local_98;
          if (local_90 == '\0') {
            return 0;
          }
        }
        (**(code **)(*plVar6 + 0x208))(plVar6,param_3,param_2,uVar13);
      }
      break;
    case 4:
      iVar5 = FUN_1801a5cd0(param_4);
      while (0 < iVar5) {
        pbVar1 = (byte *)*param_4;
        if ((pbVar1 < (byte *)param_4[1]) && (bVar11 = *pbVar1, bVar11 < 0x80)) {
          *param_4 = (longlong)(pbVar1 + 1);
          uVar13 = (ulonglong)bVar11;
        }
        else {
          FUN_1801a6740(param_4,&local_98);
          uVar13 = local_98;
          if (local_90 == '\0') {
            return 0;
          }
        }
        (**(code **)(*plVar6 + 0x218))(plVar6,param_3,param_2,uVar13);
        iVar5 = FUN_1801a5cd0(param_4);
      }
      break;
    case 5:
      while (iVar5 = FUN_1801a5cd0(param_4), 0 < iVar5) {
        bVar11 = 0;
        pbVar1 = (byte *)*param_4;
        if (pbVar1 < (byte *)param_4[1]) {
          bVar11 = *pbVar1;
          uVar12 = (uint)bVar11;
          if (0x7f < bVar11) goto LAB_1801a02df;
          *param_4 = (longlong)(pbVar1 + 1);
        }
        else {
LAB_1801a02df:
          lVar7 = FUN_1801a6560(param_4,bVar11);
          uVar12 = (uint)lVar7;
          if (lVar7 < 0) {
            return 0;
          }
        }
        (**(code **)(*plVar6 + 0x200))(plVar6,param_3,param_2,uVar12);
      }
      break;
    case 6:
      iVar5 = FUN_1801a5cd0(param_4);
      while (0 < iVar5) {
        if ((int)param_4[1] - (int)*param_4 < 8) {
          cVar2 = FUN_1801a62b0(param_4,&local_98);
          if (cVar2 == '\0') {
            return 0;
          }
        }
        else {
          local_98 = *(ulonglong *)*param_4;
          *param_4 = (longlong)((ulonglong *)*param_4 + 1);
        }
        (**(code **)(*plVar6 + 0x218))(plVar6,param_3,param_2,local_98);
        iVar5 = FUN_1801a5cd0(param_4);
      }
      break;
    case 7:
      iVar5 = FUN_1801a5cd0(param_4);
      while (0 < iVar5) {
        if ((int)param_4[1] - (int)*param_4 < 4) {
          cVar2 = FUN_1801a6250(param_4,&local_88);
          if (cVar2 == '\0') {
            return 0;
          }
          uVar4 = (uint)local_88;
        }
        else {
          uVar4 = *(undefined4 *)*param_4;
          local_88._4_4_ = (undefined4)(local_88 >> 0x20);
          local_88 = CONCAT44(local_88._4_4_,uVar4);
          *param_4 = (longlong)((undefined4 *)*param_4 + 1);
        }
        (**(code **)(*plVar6 + 0x210))(plVar6,param_3,param_2,uVar4);
        iVar5 = FUN_1801a5cd0(param_4);
      }
      break;
    case 8:
      while (iVar5 = FUN_1801a5cd0(param_4), 0 < iVar5) {
        pbVar1 = (byte *)*param_4;
        if ((pbVar1 < (byte *)param_4[1]) && (bVar11 = *pbVar1, bVar11 < 0x80)) {
          *param_4 = (longlong)(pbVar1 + 1);
          uVar13 = (ulonglong)bVar11;
        }
        else {
          FUN_1801a6740(param_4,&local_98);
          uVar13 = local_98;
          if (local_90 == '\0') {
            return 0;
          }
        }
        (**(code **)(*plVar6 + 0x230))(plVar6,param_3,param_2,uVar13 != 0);
      }
      break;
    case 9:
    case 10:
    case 0xb:
    case 0xc:
      goto switchD_1801a02ae_caseD_9;
    case 0xd:
      iVar5 = FUN_1801a5cd0(param_4);
      while (0 < iVar5) {
        bVar11 = 0;
        pbVar1 = (byte *)*param_4;
        if (pbVar1 < (byte *)param_4[1]) {
          bVar11 = *pbVar1;
          uVar12 = (uint)bVar11;
          if (0x7f < bVar11) goto LAB_1801a046f;
          *param_4 = (longlong)(pbVar1 + 1);
        }
        else {
LAB_1801a046f:
          lVar7 = FUN_1801a6560(param_4,bVar11);
          uVar12 = (uint)lVar7;
          if (lVar7 < 0) {
            return 0;
          }
        }
        (**(code **)(*plVar6 + 0x210))(plVar6,param_3,param_2,uVar12);
        iVar5 = FUN_1801a5cd0(param_4);
      }
      break;
    case 0xe:
      while (iVar5 = FUN_1801a5cd0(param_4), 0 < iVar5) {
        bVar11 = 0;
        pbVar1 = (byte *)*param_4;
        if (pbVar1 < (byte *)param_4[1]) {
          bVar11 = *pbVar1;
          uVar12 = (uint)bVar11;
          if (0x7f < bVar11) goto LAB_1801a07fa;
          *param_4 = (longlong)(pbVar1 + 1);
        }
        else {
LAB_1801a07fa:
          lVar7 = FUN_1801a6560(param_4,bVar11);
          uVar12 = (uint)lVar7;
          if (lVar7 < 0) {
            return 0;
          }
        }
        plVar8 = (longlong *)(**(code **)(*param_3 + 0xb0))(param_3,&local_88);
        if (*(int *)(*(longlong *)(*plVar8 + 0x10) + 0x7c) == 3) {
          (**(code **)(*plVar6 + 0x248))(plVar6,param_3,param_2,uVar12);
        }
        else {
          lVar7 = FUN_180183f40(*(undefined8 *)(param_2 + 0x70),uVar12);
          if (lVar7 == 0) {
            uVar10 = (**(code **)(*plVar6 + 0x10))(plVar6,param_3);
            FUN_1801a5010(uVar10,uVar13 >> 3,(longlong)(int)uVar12);
            uVar13 = local_98 & 0xffffffff;
          }
          else {
            (**(code **)(*plVar6 + 0x240))(plVar6,param_3,param_2,lVar7);
          }
        }
      }
      break;
    case 0xf:
      while (iVar5 = FUN_1801a5cd0(param_4), 0 < iVar5) {
        if ((int)param_4[1] - (int)*param_4 < 4) {
          cVar2 = FUN_1801a6250(param_4,&local_88);
          if (cVar2 == '\0') {
            return 0;
          }
          uVar4 = (uint)local_88;
        }
        else {
          uVar4 = *(undefined4 *)*param_4;
          local_88 = CONCAT44(local_88._4_4_,uVar4);
          *param_4 = (longlong)((undefined4 *)*param_4 + 1);
        }
        (**(code **)(*plVar6 + 0x200))(plVar6,param_3,param_2,uVar4);
      }
      break;
    case 0x10:
      while (iVar5 = FUN_1801a5cd0(param_4), 0 < iVar5) {
        if ((int)param_4[1] - (int)*param_4 < 8) {
          cVar2 = FUN_1801a62b0(param_4,&local_98);
          if (cVar2 == '\0') {
            return 0;
          }
        }
        else {
          local_98 = *(ulonglong *)*param_4;
          *param_4 = (longlong)((ulonglong *)*param_4 + 1);
        }
        (**(code **)(*plVar6 + 0x208))(plVar6,param_3,param_2,local_98);
      }
      break;
    case 0x11:
      while (iVar5 = FUN_1801a5cd0(param_4), 0 < iVar5) {
        uVar12 = 0;
        pbVar1 = (byte *)*param_4;
        if ((pbVar1 < (byte *)param_4[1]) && (uVar12 = (uint)*pbVar1, *pbVar1 < 0x80)) {
          *param_4 = (longlong)(pbVar1 + 1);
        }
        else {
          lVar7 = FUN_1801a6560(param_4,uVar12);
          uVar12 = (uint)lVar7;
          if (lVar7 < 0) {
            return 0;
          }
        }
        (**(code **)(*plVar6 + 0x200))(plVar6,param_3,param_2,uVar12 >> 1 ^ -(uVar12 & 1));
      }
      break;
    case 0x12:
      while (iVar5 = FUN_1801a5cd0(param_4), 0 < iVar5) {
        pbVar1 = (byte *)*param_4;
        if ((pbVar1 < (byte *)param_4[1]) && (bVar11 = *pbVar1, bVar11 < 0x80)) {
          *param_4 = (longlong)(pbVar1 + 1);
          uVar13 = (ulonglong)bVar11;
        }
        else {
          FUN_1801a6740(param_4,&local_98);
          uVar13 = local_98;
          if (local_90 == '\0') {
            return 0;
          }
        }
        (**(code **)(*plVar6 + 0x208))
                  (plVar6,param_3,param_2,uVar13 >> 1 ^ -(ulonglong)((uint)uVar13 & 1));
      }
    }
    FUN_1801a6080(param_4,(ulonglong)local_70 & 0xffffffff);
    return 1;
  }
  switch(iVar5) {
  case 1:
    if ((int)param_4[1] - (int)*param_4 < 8) {
      cVar2 = FUN_1801a62b0(param_4,&local_70);
      if (cVar2 == '\0') {
        return 0;
      }
    }
    else {
      local_70 = *(undefined8 ********)*param_4;
      *param_4 = (longlong)((ulonglong *)*param_4 + 1);
    }
    if (*(int *)(param_2 + 0x40) == 3) {
      (**(code **)(*plVar6 + 0x228))();
    }
    else {
      (**(code **)(*plVar6 + 0x108))(plVar6,param_3,param_2,local_70);
    }
    break;
  case 2:
    if ((int)param_4[1] - (int)*param_4 < 4) {
      cVar2 = FUN_1801a6250(param_4,&local_70);
      if (cVar2 == '\0') {
        return 0;
      }
    }
    else {
      local_70._0_4_ = *(undefined4 *)*param_4;
      *param_4 = (longlong)((undefined4 *)*param_4 + 1);
    }
    local_88 = CONCAT44(local_88._4_4_,local_70._0_4_);
    if (*(int *)(param_2 + 0x40) == 3) {
      (**(code **)(*plVar6 + 0x220))();
    }
    else {
      (**(code **)(*plVar6 + 0x100))(plVar6,param_3,param_2,local_70._0_4_);
    }
    break;
  case 3:
    pbVar1 = (byte *)*param_4;
    if ((pbVar1 < (byte *)param_4[1]) && (*pbVar1 < 0x80)) {
      local_70 = (undefined8 *******)(ulonglong)*pbVar1;
      *param_4 = (longlong)(pbVar1 + 1);
    }
    else {
      FUN_1801a6740(param_4,&local_70);
joined_r0x0001801a0bf5:
      if (local_68 == '\0') {
switchD_1801a02ae_caseD_9:
        return 0;
      }
    }
    goto LAB_1801a0a12;
  case 4:
    pbVar1 = (byte *)*param_4;
    if ((pbVar1 < (byte *)param_4[1]) && (bVar11 = *pbVar1, bVar11 < 0x80)) {
      *param_4 = (longlong)(pbVar1 + 1);
      pppppppuVar14 = (undefined8 *******)(ulonglong)bVar11;
    }
    else {
      FUN_1801a6740(param_4,&local_70);
      pppppppuVar14 = local_70;
      if (local_68 == '\0') {
        return 0;
      }
    }
    goto LAB_1801a0b70;
  case 5:
    uVar13 = 0;
    pbVar1 = (byte *)*param_4;
    if ((pbVar1 < (byte *)param_4[1]) && (uVar13 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
      *param_4 = (longlong)(pbVar1 + 1);
    }
    else {
      uVar9 = FUN_1801a6560(param_4,uVar13);
      uVar13 = uVar9 & 0xffffffff;
      if ((longlong)uVar9 < 0) {
        return 0;
      }
    }
    lVar7 = *plVar6;
    if (*(int *)(param_2 + 0x40) == 3) {
      (**(code **)(lVar7 + 0x200))();
      return 1;
    }
    goto LAB_1801a0910;
  case 6:
    if ((int)param_4[1] - (int)*param_4 < 8) {
      cVar2 = FUN_1801a62b0(param_4,&local_70);
      pppppppuVar14 = local_70;
      if (cVar2 == '\0') {
        return 0;
      }
    }
    else {
      local_70 = *(undefined8 ********)*param_4;
      *param_4 = (longlong)((ulonglong *)*param_4 + 1);
      pppppppuVar14 = local_70;
    }
LAB_1801a0b70:
    if (*(int *)(param_2 + 0x40) == 3) {
      (**(code **)(*plVar6 + 0x218))();
    }
    else {
      (**(code **)(*plVar6 + 0xf8))(plVar6,param_3,param_2,pppppppuVar14);
    }
    break;
  case 7:
    if ((int)param_4[1] - (int)*param_4 < 4) {
      cVar2 = FUN_1801a6250(param_4,&local_88);
      if (cVar2 == '\0') {
        return 0;
      }
      uVar12 = (uint)local_88;
    }
    else {
      uVar12 = *(uint *)*param_4;
      local_88 = CONCAT44(local_88._4_4_,uVar12);
      *param_4 = (longlong)((uint *)*param_4 + 1);
    }
    uVar13 = (ulonglong)uVar12;
    lVar7 = *plVar6;
    if (*(int *)(param_2 + 0x40) == 3) {
      (**(code **)(lVar7 + 0x210))();
      return 1;
    }
    goto LAB_1801a0a8d;
  case 8:
    pbVar1 = (byte *)*param_4;
    if ((pbVar1 < (byte *)param_4[1]) && (*pbVar1 < 0x80)) {
      local_70 = (undefined8 *******)(ulonglong)*pbVar1;
      *param_4 = (longlong)(pbVar1 + 1);
    }
    else {
      FUN_1801a6740(param_4,&local_70);
      if (local_68 == '\0') {
        return 0;
      }
    }
    if (*(int *)(param_2 + 0x40) == 3) {
      (**(code **)(*plVar6 + 0x230))();
    }
    else {
      (**(code **)(*plVar6 + 0x110))(plVar6,param_3,param_2,local_70 != (undefined8 *******)0x0);
    }
    break;
  case 9:
    iVar5 = *(int *)(*(longlong *)(param_2 + 0x30) + 0x7c);
    local_58 = 0xf;
    local_60 = 0;
    local_70 = (undefined8 *******)((ulonglong)local_70._1_7_ << 8);
    cVar2 = FUN_18019dfe0(param_4,&local_70);
    if (cVar2 == '\0') {
LAB_1801a0e96:
      if (local_58 < 0x10) {
        return 0;
      }
      operator_delete(local_70);
      return 0;
    }
    if (iVar5 == 3) {
      plVar8 = *(longlong **)(param_2 + 8);
      if (0xf < (ulonglong)plVar8[3]) {
        plVar8 = (longlong *)*plVar8;
      }
      pppppppuVar14 = &local_70;
      if (0xf < local_58) {
        pppppppuVar14 = local_70;
      }
      cVar2 = FUN_18019e290(pppppppuVar14,local_60 & 0xffffffff,0,plVar8);
      if (cVar2 == '\0') goto LAB_1801a0e96;
    }
    if (*(int *)(param_2 + 0x40) == 3) {
      (**(code **)(*plVar6 + 0x238))();
    }
    else {
      (**(code **)(*plVar6 + 0x118))(plVar6,param_3,param_2,&local_70);
    }
    goto LAB_1801a0f88;
  case 10:
    if (*(int *)(param_2 + 0x40) == 3) {
      uVar10 = (**(code **)(*plVar6 + 0x250))();
    }
    else {
      uVar10 = (**(code **)(*plVar6 + 0x130))(plVar6,param_3,param_2,param_4[9]);
    }
    cVar2 = FUN_1801a1630(param_1 >> 3,param_4,uVar10);
    goto joined_r0x0001801a0f84;
  case 0xb:
    if (*(int *)(param_2 + 0x40) == 3) {
      uVar10 = (**(code **)(*plVar6 + 0x250))();
    }
    else {
      uVar10 = (**(code **)(*plVar6 + 0x130))(plVar6,param_3,param_2,param_4[9]);
    }
    cVar2 = FUN_1801a1690(param_4,uVar10);
joined_r0x0001801a0f84:
    if (cVar2 == '\0') {
      return 0;
    }
    break;
  case 0xc:
    local_58 = 0xf;
    local_60 = 0;
    local_70 = (undefined8 *******)((ulonglong)local_70._1_7_ << 8);
    cVar2 = FUN_18019dfe0(param_4,&local_70);
    if (cVar2 == '\0') {
      if (local_58 < 0x10) {
        return 0;
      }
      operator_delete(local_70);
      return 0;
    }
    if (*(int *)(param_2 + 0x40) == 3) {
      (**(code **)(*plVar6 + 0x238))();
    }
    else {
      (**(code **)(*plVar6 + 0x118))(plVar6,param_3,param_2,&local_70);
    }
LAB_1801a0f88:
    if (0xf < local_58) {
      operator_delete(local_70);
    }
    break;
  case 0xd:
    uVar13 = 0;
    pbVar1 = (byte *)*param_4;
    if ((pbVar1 < (byte *)param_4[1]) && (uVar13 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
      *param_4 = (longlong)(pbVar1 + 1);
    }
    else {
      uVar9 = FUN_1801a6560(param_4,uVar13);
      uVar13 = uVar9 & 0xffffffff;
      if ((longlong)uVar9 < 0) {
        return 0;
      }
    }
    lVar7 = *plVar6;
    if (*(int *)(param_2 + 0x40) == 3) {
      (**(code **)(lVar7 + 0x210))(plVar6,param_3,param_2,uVar13);
      return 1;
    }
LAB_1801a0a8d:
    (**(code **)(lVar7 + 0xf0))(plVar6,param_3,param_2,uVar13);
    break;
  case 0xe:
    uVar13 = 0;
    pbVar1 = (byte *)*param_4;
    if ((pbVar1 < (byte *)param_4[1]) && (uVar13 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
      *param_4 = (longlong)(pbVar1 + 1);
    }
    else {
      uVar9 = FUN_1801a6560(param_4,uVar13);
      uVar13 = uVar9 & 0xffffffff;
      if ((longlong)uVar9 < 0) {
        return 0;
      }
    }
    plVar8 = (longlong *)(**(code **)(*param_3 + 0xb0))(param_3,&local_70);
    if (*(int *)(*(longlong *)(*plVar8 + 0x10) + 0x7c) == 3) {
      if (*(int *)(param_2 + 0x40) == 3) {
        (**(code **)(*plVar6 + 0x248))();
      }
      else {
        (**(code **)(*plVar6 + 0x128))(plVar6,param_3,param_2,uVar13);
      }
    }
    else {
      lVar7 = FUN_180183f40(*(undefined8 *)(param_2 + 0x70),uVar13);
      if (lVar7 == 0) {
        uVar10 = (**(code **)(*plVar6 + 0x10))(plVar6,param_3);
        FUN_1801a5010(uVar10,param_1 >> 3,(longlong)(int)uVar13);
      }
      else if (*(int *)(param_2 + 0x40) == 3) {
        (**(code **)(*plVar6 + 0x240))();
      }
      else {
        (**(code **)(*plVar6 + 0x120))(plVar6,param_3,param_2);
      }
    }
    break;
  case 0xf:
    if ((int)param_4[1] - (int)*param_4 < 4) {
      cVar2 = FUN_1801a6250(param_4,&local_70);
      if (cVar2 == '\0') {
        return 0;
      }
      uVar13 = (ulonglong)local_70 & 0xffffffff;
    }
    else {
      uVar13 = (ulonglong)*(uint *)*param_4;
      *param_4 = (longlong)((uint *)*param_4 + 1);
    }
    goto LAB_1801a09ab;
  case 0x10:
    if ((int)param_4[1] - (int)*param_4 < 8) {
      local_68 = FUN_1801a62b0(param_4,&local_70);
      goto joined_r0x0001801a0bf5;
    }
    local_70 = *(undefined8 ********)*param_4;
    *param_4 = (longlong)((ulonglong *)*param_4 + 1);
    goto LAB_1801a0a12;
  case 0x11:
    uVar13 = 0;
    pbVar1 = (byte *)*param_4;
    if ((pbVar1 < (byte *)param_4[1]) && (uVar13 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
      *param_4 = (longlong)(pbVar1 + 1);
    }
    else {
      uVar9 = FUN_1801a6560(param_4,uVar13);
      uVar13 = uVar9 & 0xffffffff;
      if ((longlong)uVar9 < 0) {
        return 0;
      }
    }
    uVar13 = (ulonglong)((uint)(uVar13 >> 1) ^ -((uint)uVar13 & 1));
LAB_1801a09ab:
    lVar7 = *plVar6;
    if (*(int *)(param_2 + 0x40) == 3) {
      (**(code **)(lVar7 + 0x200))(plVar6,param_3,param_2,uVar13);
    }
    else {
LAB_1801a0910:
      (**(code **)(lVar7 + 0xe0))(plVar6,param_3,param_2,uVar13);
    }
    break;
  case 0x12:
    pbVar1 = (byte *)*param_4;
    if ((pbVar1 < (byte *)param_4[1]) && (*pbVar1 < 0x80)) {
      local_70 = (undefined8 *******)(ulonglong)*pbVar1;
      *param_4 = (longlong)(pbVar1 + 1);
    }
    else {
      FUN_1801a6740(param_4,&local_70);
      if (local_68 == '\0') {
        return 0;
      }
    }
    local_70 = (undefined8 *******)((ulonglong)local_70 >> 1 ^ -(ulonglong)((uint)local_70 & 1));
LAB_1801a0a12:
    if (*(int *)(param_2 + 0x40) == 3) {
      (**(code **)(*plVar6 + 0x208))();
    }
    else {
      (**(code **)(*plVar6 + 0xe8))(plVar6,param_3,param_2,local_70);
    }
  }
  return 1;
}

