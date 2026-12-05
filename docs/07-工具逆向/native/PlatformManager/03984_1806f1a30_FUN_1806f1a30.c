
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f1a30(uint param_1,longlong param_2,longlong *param_3,longlong *param_4)

{
  byte *pbVar1;
  char cVar2;
  undefined4 uVar3;
  int iVar4;
  longlong *plVar5;
  longlong lVar6;
  longlong *plVar7;
  ulonglong uVar8;
  undefined8 uVar9;
  byte bVar10;
  uint uVar11;
  ulonglong uVar12;
  undefined8 ****ppppuVar13;
  undefined1 auStack_b8 [32];
  ulonglong uStack_98;
  char cStack_90;
  undefined8 uStack_88;
  undefined8 uStack_78;
  undefined8 ***pppuStack_70;
  char cStack_68;
  ulonglong uStack_60;
  ulonglong uStack_58;
  ulonglong uStack_50;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_50 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  uVar12 = (ulonglong)param_1;
  uStack_98 = CONCAT44(uStack_98._4_4_,param_1);
  plVar5 = (longlong *)(**(code **)(*param_3 + 0xa8))(param_3);
  if (param_2 == 0) {
code_r0x0001806f280c:
    uVar9 = (**(code **)(*plVar5 + 0x10))(plVar5,param_3);
    FUN_1806f41f0(param_4,uVar12,uVar9);
    goto code_r0x0001806f2825;
  }
  iVar4 = *(int *)(param_2 + 0x3c);
  if ((param_1 & 7) != *(uint *)(&UNK_180769370 + (longlong)iVar4 * 4)) {
    if (((*(int *)(param_2 + 0x40) == 3) && (3 < iVar4 - 9U)) && ((param_1 & 7) == 2)) {
      uVar11 = 0;
      pbVar1 = (byte *)*param_4;
      if ((pbVar1 < (byte *)param_4[1]) && (uVar11 = (uint)*pbVar1, *pbVar1 < 0x80)) {
        *param_4 = (longlong)(pbVar1 + 1);
      }
      else {
        lVar6 = FUN_1806f7de0(param_4,uVar11);
        uVar11 = (uint)lVar6;
        if (lVar6 < 0) goto code_r0x0001806f21c5;
      }
      uVar3 = func_0x0001806f79f0(param_4,uVar11);
      pppuStack_70 = (undefined8 ***)CONCAT44(pppuStack_70._4_4_,uVar3);
      switch(*(undefined4 *)(param_2 + 0x3c)) {
      case 1:
        while (iVar4 = func_0x0001806f7580(param_4), 0 < iVar4) {
          if ((int)param_4[1] - (int)*param_4 < 8) {
            cVar2 = FUN_1806f7b40(param_4,&uStack_98);
            if (cVar2 == '\0') goto code_r0x0001806f21c5;
          }
          else {
            uStack_98 = *(ulonglong *)*param_4;
            *param_4 = (longlong)((ulonglong *)*param_4 + 1);
          }
          uStack_88 = uStack_98;
          (**(code **)(*plVar5 + 0x228))(plVar5,param_3,param_2,uStack_98);
        }
        break;
      case 2:
        while (iVar4 = func_0x0001806f7580(param_4), 0 < iVar4) {
          if ((int)param_4[1] - (int)*param_4 < 4) {
            cVar2 = FUN_1806f7ae0(param_4,&uStack_88);
            if (cVar2 == '\0') goto code_r0x0001806f21c5;
            uVar3 = (uint)uStack_88;
          }
          else {
            uVar3 = *(undefined4 *)*param_4;
            uStack_88 = CONCAT44(uStack_88._4_4_,uVar3);
            *param_4 = (longlong)((undefined4 *)*param_4 + 1);
          }
          uStack_98 = CONCAT44(uStack_98._4_4_,uVar3);
          (**(code **)(*plVar5 + 0x220))(plVar5,param_3,param_2,uVar3);
        }
        break;
      case 3:
        while (iVar4 = func_0x0001806f7580(param_4), 0 < iVar4) {
          pbVar1 = (byte *)*param_4;
          if ((pbVar1 < (byte *)param_4[1]) && (bVar10 = *pbVar1, bVar10 < 0x80)) {
            *param_4 = (longlong)(pbVar1 + 1);
            uVar12 = (ulonglong)bVar10;
          }
          else {
            FUN_1806f7fc0(param_4,&uStack_98);
            uVar12 = uStack_98;
            if (cStack_90 == '\0') goto code_r0x0001806f21c5;
          }
          (**(code **)(*plVar5 + 0x208))(plVar5,param_3,param_2,uVar12);
        }
        break;
      case 4:
        iVar4 = func_0x0001806f7580(param_4);
        while (0 < iVar4) {
          pbVar1 = (byte *)*param_4;
          if ((pbVar1 < (byte *)param_4[1]) && (bVar10 = *pbVar1, bVar10 < 0x80)) {
            *param_4 = (longlong)(pbVar1 + 1);
            uVar12 = (ulonglong)bVar10;
          }
          else {
            FUN_1806f7fc0(param_4,&uStack_98);
            uVar12 = uStack_98;
            if (cStack_90 == '\0') goto code_r0x0001806f21c5;
          }
          (**(code **)(*plVar5 + 0x218))(plVar5,param_3,param_2,uVar12);
          iVar4 = func_0x0001806f7580(param_4);
        }
        break;
      case 5:
        while (iVar4 = func_0x0001806f7580(param_4), 0 < iVar4) {
          bVar10 = 0;
          pbVar1 = (byte *)*param_4;
          if (pbVar1 < (byte *)param_4[1]) {
            bVar10 = *pbVar1;
            uVar11 = (uint)bVar10;
            if (0x7f < bVar10) goto code_r0x0001806f1b4f;
            *param_4 = (longlong)(pbVar1 + 1);
          }
          else {
code_r0x0001806f1b4f:
            lVar6 = FUN_1806f7de0(param_4,bVar10);
            uVar11 = (uint)lVar6;
            if (lVar6 < 0) goto code_r0x0001806f21c5;
          }
          (**(code **)(*plVar5 + 0x200))(plVar5,param_3,param_2,uVar11);
        }
        break;
      case 6:
        iVar4 = func_0x0001806f7580(param_4);
        while (0 < iVar4) {
          if ((int)param_4[1] - (int)*param_4 < 8) {
            cVar2 = FUN_1806f7b40(param_4,&uStack_98);
            if (cVar2 == '\0') goto code_r0x0001806f21c5;
          }
          else {
            uStack_98 = *(ulonglong *)*param_4;
            *param_4 = (longlong)((ulonglong *)*param_4 + 1);
          }
          (**(code **)(*plVar5 + 0x218))(plVar5,param_3,param_2,uStack_98);
          iVar4 = func_0x0001806f7580(param_4);
        }
        break;
      case 7:
        iVar4 = func_0x0001806f7580(param_4);
        while (0 < iVar4) {
          if ((int)param_4[1] - (int)*param_4 < 4) {
            cVar2 = FUN_1806f7ae0(param_4,&uStack_88);
            if (cVar2 == '\0') goto code_r0x0001806f21c5;
            uVar3 = (uint)uStack_88;
          }
          else {
            uVar3 = *(undefined4 *)*param_4;
            uStack_88._4_4_ = (undefined4)(uStack_88 >> 0x20);
            uStack_88 = CONCAT44(uStack_88._4_4_,uVar3);
            *param_4 = (longlong)((undefined4 *)*param_4 + 1);
          }
          (**(code **)(*plVar5 + 0x210))(plVar5,param_3,param_2,uVar3);
          iVar4 = func_0x0001806f7580(param_4);
        }
        break;
      case 8:
        while (iVar4 = func_0x0001806f7580(param_4), 0 < iVar4) {
          pbVar1 = (byte *)*param_4;
          if ((pbVar1 < (byte *)param_4[1]) && (bVar10 = *pbVar1, bVar10 < 0x80)) {
            *param_4 = (longlong)(pbVar1 + 1);
            uVar12 = (ulonglong)bVar10;
          }
          else {
            FUN_1806f7fc0(param_4,&uStack_98);
            uVar12 = uStack_98;
            if (cStack_90 == '\0') goto code_r0x0001806f21c5;
          }
          (**(code **)(*plVar5 + 0x230))(plVar5,param_3,param_2,uVar12 != 0);
        }
        break;
      case 9:
      case 10:
      case 0xb:
      case 0xc:
        goto code_r0x0001806f21c5;
      case 0xd:
        iVar4 = func_0x0001806f7580(param_4);
        while (0 < iVar4) {
          bVar10 = 0;
          pbVar1 = (byte *)*param_4;
          if (pbVar1 < (byte *)param_4[1]) {
            bVar10 = *pbVar1;
            uVar11 = (uint)bVar10;
            if (0x7f < bVar10) goto code_r0x0001806f1cdf;
            *param_4 = (longlong)(pbVar1 + 1);
          }
          else {
code_r0x0001806f1cdf:
            lVar6 = FUN_1806f7de0(param_4,bVar10);
            uVar11 = (uint)lVar6;
            if (lVar6 < 0) goto code_r0x0001806f21c5;
          }
          (**(code **)(*plVar5 + 0x210))(plVar5,param_3,param_2,uVar11);
          iVar4 = func_0x0001806f7580(param_4);
        }
        break;
      case 0xe:
        while (iVar4 = func_0x0001806f7580(param_4), 0 < iVar4) {
          bVar10 = 0;
          pbVar1 = (byte *)*param_4;
          if (pbVar1 < (byte *)param_4[1]) {
            bVar10 = *pbVar1;
            uVar11 = (uint)bVar10;
            if (0x7f < bVar10) goto code_r0x0001806f206a;
            *param_4 = (longlong)(pbVar1 + 1);
          }
          else {
code_r0x0001806f206a:
            lVar6 = FUN_1806f7de0(param_4,bVar10);
            uVar11 = (uint)lVar6;
            if (lVar6 < 0) goto code_r0x0001806f21c5;
          }
          plVar7 = (longlong *)(**(code **)(*param_3 + 0xb0))(param_3,&uStack_88);
          if (*(int *)(*(longlong *)(*plVar7 + 0x10) + 0x7c) == 3) {
            (**(code **)(*plVar5 + 0x248))(plVar5,param_3,param_2,uVar11);
          }
          else {
            lVar6 = func_0x0001806d6200(*(undefined8 *)(param_2 + 0x70),uVar11);
            if (lVar6 == 0) {
              uVar9 = (**(code **)(*plVar5 + 0x10))(plVar5,param_3);
              FUN_1806f68c0(uVar9,uVar12 >> 3,(longlong)(int)uVar11);
              uVar12 = uStack_98 & 0xffffffff;
            }
            else {
              (**(code **)(*plVar5 + 0x240))(plVar5,param_3,param_2,lVar6);
            }
          }
        }
        break;
      case 0xf:
        while (iVar4 = func_0x0001806f7580(param_4), 0 < iVar4) {
          if ((int)param_4[1] - (int)*param_4 < 4) {
            cVar2 = FUN_1806f7ae0(param_4,&uStack_88);
            if (cVar2 == '\0') goto code_r0x0001806f21c5;
            uVar3 = (uint)uStack_88;
          }
          else {
            uVar3 = *(undefined4 *)*param_4;
            uStack_88 = CONCAT44(uStack_88._4_4_,uVar3);
            *param_4 = (longlong)((undefined4 *)*param_4 + 1);
          }
          (**(code **)(*plVar5 + 0x200))(plVar5,param_3,param_2,uVar3);
        }
        break;
      case 0x10:
        while (iVar4 = func_0x0001806f7580(param_4), 0 < iVar4) {
          if ((int)param_4[1] - (int)*param_4 < 8) {
            cVar2 = FUN_1806f7b40(param_4,&uStack_98);
            if (cVar2 == '\0') goto code_r0x0001806f21c5;
          }
          else {
            uStack_98 = *(ulonglong *)*param_4;
            *param_4 = (longlong)((ulonglong *)*param_4 + 1);
          }
          (**(code **)(*plVar5 + 0x208))(plVar5,param_3,param_2,uStack_98);
        }
        break;
      case 0x11:
        while (iVar4 = func_0x0001806f7580(param_4), 0 < iVar4) {
          uVar11 = 0;
          pbVar1 = (byte *)*param_4;
          if ((pbVar1 < (byte *)param_4[1]) && (uVar11 = (uint)*pbVar1, *pbVar1 < 0x80)) {
            *param_4 = (longlong)(pbVar1 + 1);
          }
          else {
            lVar6 = FUN_1806f7de0(param_4,uVar11);
            uVar11 = (uint)lVar6;
            if (lVar6 < 0) goto code_r0x0001806f21c5;
          }
          (**(code **)(*plVar5 + 0x200))(plVar5,param_3,param_2,uVar11 >> 1 ^ -(uVar11 & 1));
        }
        break;
      case 0x12:
        while (iVar4 = func_0x0001806f7580(param_4), 0 < iVar4) {
          pbVar1 = (byte *)*param_4;
          if ((pbVar1 < (byte *)param_4[1]) && (bVar10 = *pbVar1, bVar10 < 0x80)) {
            *param_4 = (longlong)(pbVar1 + 1);
            uVar12 = (ulonglong)bVar10;
          }
          else {
            FUN_1806f7fc0(param_4,&uStack_98);
            uVar12 = uStack_98;
            if (cStack_90 == '\0') goto code_r0x0001806f21c5;
          }
          (**(code **)(*plVar5 + 0x208))
                    (plVar5,param_3,param_2,uVar12 >> 1 ^ -(ulonglong)((uint)uVar12 & 1));
        }
      }
      func_0x0001806f7910(param_4,(ulonglong)pppuStack_70 & 0xffffffff);
      goto code_r0x0001806f2825;
    }
    goto code_r0x0001806f280c;
  }
  switch(iVar4) {
  case 1:
    if ((int)param_4[1] - (int)*param_4 < 8) {
      cVar2 = FUN_1806f7b40(param_4,&pppuStack_70);
      if (cVar2 == '\0') goto code_r0x0001806f21c5;
    }
    else {
      pppuStack_70 = *(undefined8 ****)*param_4;
      *param_4 = (longlong)((ulonglong *)*param_4 + 1);
    }
    if (*(int *)(param_2 + 0x40) == 3) {
      (**(code **)(*plVar5 + 0x228))();
    }
    else {
      (**(code **)(*plVar5 + 0x108))(plVar5,param_3,param_2,pppuStack_70);
    }
    break;
  case 2:
    if ((int)param_4[1] - (int)*param_4 < 4) {
      cVar2 = FUN_1806f7ae0(param_4,&pppuStack_70);
      if (cVar2 == '\0') goto code_r0x0001806f21c5;
      uVar3 = pppuStack_70._0_4_;
    }
    else {
      uVar3 = *(undefined4 *)*param_4;
      *param_4 = (longlong)((undefined4 *)*param_4 + 1);
    }
    uStack_88 = CONCAT44(uStack_88._4_4_,uVar3);
    if (*(int *)(param_2 + 0x40) == 3) {
      (**(code **)(*plVar5 + 0x220))();
    }
    else {
      (**(code **)(*plVar5 + 0x100))(plVar5,param_3,param_2,uVar3);
    }
    break;
  case 3:
    pbVar1 = (byte *)*param_4;
    if ((pbVar1 < (byte *)param_4[1]) && (*pbVar1 < 0x80)) {
      ppppuVar13 = (undefined8 ****)(ulonglong)*pbVar1;
      *param_4 = (longlong)(pbVar1 + 1);
    }
    else {
      FUN_1806f7fc0(param_4,&pppuStack_70);
      ppppuVar13 = (undefined8 ****)pppuStack_70;
joined_r0x0001806f2465:
      pppuStack_70 = ppppuVar13;
      if (cStack_68 == '\0') goto code_r0x0001806f21c5;
    }
    goto code_r0x0001806f2282;
  case 4:
    pbVar1 = (byte *)*param_4;
    if ((pbVar1 < (byte *)param_4[1]) && (bVar10 = *pbVar1, bVar10 < 0x80)) {
      *param_4 = (longlong)(pbVar1 + 1);
      ppppuVar13 = (undefined8 ****)(ulonglong)bVar10;
    }
    else {
      FUN_1806f7fc0(param_4,&pppuStack_70);
      ppppuVar13 = (undefined8 ****)pppuStack_70;
      if (cStack_68 == '\0') break;
    }
    goto code_r0x0001806f23e0;
  case 5:
    uVar12 = 0;
    pbVar1 = (byte *)*param_4;
    if ((pbVar1 < (byte *)param_4[1]) && (uVar12 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
      *param_4 = (longlong)(pbVar1 + 1);
    }
    else {
      uVar8 = FUN_1806f7de0(param_4,uVar12);
      uVar12 = uVar8 & 0xffffffff;
      if ((longlong)uVar8 < 0) goto code_r0x0001806f21c5;
    }
    lVar6 = *plVar5;
    if (*(int *)(param_2 + 0x40) == 3) {
      (**(code **)(lVar6 + 0x200))();
      break;
    }
    goto code_r0x0001806f2180;
  case 6:
    if ((int)param_4[1] - (int)*param_4 < 8) {
      cVar2 = FUN_1806f7b40(param_4,&pppuStack_70);
      ppppuVar13 = (undefined8 ****)pppuStack_70;
      if (cVar2 == '\0') goto code_r0x0001806f21c5;
    }
    else {
      pppuStack_70 = *(undefined8 ****)*param_4;
      *param_4 = (longlong)((ulonglong *)*param_4 + 1);
      ppppuVar13 = (undefined8 ****)pppuStack_70;
    }
code_r0x0001806f23e0:
    if (*(int *)(param_2 + 0x40) == 3) {
      (**(code **)(*plVar5 + 0x218))();
    }
    else {
      (**(code **)(*plVar5 + 0xf8))(plVar5,param_3,param_2,ppppuVar13);
    }
    break;
  case 7:
    if ((int)param_4[1] - (int)*param_4 < 4) {
      cVar2 = FUN_1806f7ae0(param_4,&uStack_88);
      if (cVar2 == '\0') goto code_r0x0001806f21c5;
      uVar11 = (uint)uStack_88;
    }
    else {
      uVar11 = *(uint *)*param_4;
      uStack_88 = CONCAT44(uStack_88._4_4_,uVar11);
      *param_4 = (longlong)((uint *)*param_4 + 1);
    }
    uVar12 = (ulonglong)uVar11;
    lVar6 = *plVar5;
    if (*(int *)(param_2 + 0x40) == 3) {
      (**(code **)(lVar6 + 0x210))();
      break;
    }
    goto code_r0x0001806f22fd;
  case 8:
    pbVar1 = (byte *)*param_4;
    if ((pbVar1 < (byte *)param_4[1]) && (bVar10 = *pbVar1, bVar10 < 0x80)) {
      *param_4 = (longlong)(pbVar1 + 1);
      ppppuVar13 = (undefined8 ****)(ulonglong)bVar10;
    }
    else {
      FUN_1806f7fc0(param_4,&pppuStack_70);
      ppppuVar13 = (undefined8 ****)pppuStack_70;
      if (cStack_68 == '\0') goto code_r0x0001806f21c5;
    }
    if (*(int *)(param_2 + 0x40) == 3) {
      (**(code **)(*plVar5 + 0x230))();
    }
    else {
      (**(code **)(*plVar5 + 0x110))(plVar5,param_3,param_2,ppppuVar13 != (undefined8 ****)0x0);
    }
    break;
  case 9:
    iVar4 = *(int *)(*(longlong *)(param_2 + 0x30) + 0x7c);
    uStack_58 = 0xf;
    uStack_60 = 0;
    pppuStack_70 = (undefined8 ***)((ulonglong)pppuStack_70._1_7_ << 8);
    cVar2 = FUN_1806ef7b0(param_4,&pppuStack_70);
    if (cVar2 != '\0') {
      if (iVar4 == 3) {
        plVar7 = *(longlong **)(param_2 + 8);
        if (0xf < (ulonglong)plVar7[3]) {
          plVar7 = (longlong *)*plVar7;
        }
        ppppuVar13 = &pppuStack_70;
        if (0xf < uStack_58) {
          ppppuVar13 = (undefined8 ****)pppuStack_70;
        }
        cVar2 = FUN_1806efab0(ppppuVar13,uStack_60 & 0xffffffff,0,plVar7);
        if (cVar2 == '\0') goto code_r0x0001806f2706;
      }
      if (*(int *)(param_2 + 0x40) == 3) {
        (**(code **)(*plVar5 + 0x238))();
      }
      else {
        (**(code **)(*plVar5 + 0x118))(plVar5,param_3,param_2,&pppuStack_70);
      }
code_r0x0001806f27f8:
      if (0xf < uStack_58) {
        func_0x000180745cac(pppuStack_70);
      }
      break;
    }
code_r0x0001806f2706:
    if (0xf < uStack_58) {
      func_0x000180745cac(pppuStack_70);
      break;
    }
    goto code_r0x0001806f21c5;
  case 10:
    if (*(int *)(param_2 + 0x40) == 3) {
      uVar9 = (**(code **)(*plVar5 + 0x250))();
    }
    else {
      uVar9 = (**(code **)(*plVar5 + 0x130))(plVar5,param_3,param_2,param_4[9]);
    }
    FUN_1806f2ea0(param_1 >> 3,param_4,uVar9);
    break;
  case 0xb:
    if (*(int *)(param_2 + 0x40) == 3) {
      uVar9 = (**(code **)(*plVar5 + 0x250))();
    }
    else {
      uVar9 = (**(code **)(*plVar5 + 0x130))(plVar5,param_3,param_2,param_4[9]);
    }
    FUN_1806f2f00(param_4,uVar9);
    break;
  case 0xc:
    uStack_58 = 0xf;
    uStack_60 = 0;
    pppuStack_70 = (undefined8 ***)((ulonglong)pppuStack_70._1_7_ << 8);
    cVar2 = FUN_1806ef7b0(param_4,&pppuStack_70);
    if (cVar2 != '\0') {
      if (*(int *)(param_2 + 0x40) == 3) {
        (**(code **)(*plVar5 + 0x238))();
      }
      else {
        (**(code **)(*plVar5 + 0x118))(plVar5,param_3,param_2,&pppuStack_70);
      }
      goto code_r0x0001806f27f8;
    }
    if (0xf < uStack_58) {
      func_0x000180745cac(pppuStack_70);
      break;
    }
code_r0x0001806f21c5:
    break;
  case 0xd:
    uVar12 = 0;
    pbVar1 = (byte *)*param_4;
    if ((pbVar1 < (byte *)param_4[1]) && (uVar12 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
      *param_4 = (longlong)(pbVar1 + 1);
    }
    else {
      uVar8 = FUN_1806f7de0(param_4,uVar12);
      uVar12 = uVar8 & 0xffffffff;
      if ((longlong)uVar8 < 0) goto code_r0x0001806f21c5;
    }
    lVar6 = *plVar5;
    if (*(int *)(param_2 + 0x40) == 3) {
      (**(code **)(lVar6 + 0x210))(plVar5,param_3,param_2,uVar12);
      break;
    }
code_r0x0001806f22fd:
    (**(code **)(lVar6 + 0xf0))(plVar5,param_3,param_2,uVar12);
    break;
  case 0xe:
    uVar12 = 0;
    pbVar1 = (byte *)*param_4;
    if ((pbVar1 < (byte *)param_4[1]) && (uVar12 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
      *param_4 = (longlong)(pbVar1 + 1);
    }
    else {
      uVar8 = FUN_1806f7de0(param_4,uVar12);
      uVar12 = uVar8 & 0xffffffff;
      if ((longlong)uVar8 < 0) goto code_r0x0001806f21c5;
    }
    plVar7 = (longlong *)(**(code **)(*param_3 + 0xb0))(param_3,&pppuStack_70);
    if (*(int *)(*(longlong *)(*plVar7 + 0x10) + 0x7c) == 3) {
      if (*(int *)(param_2 + 0x40) == 3) {
        (**(code **)(*plVar5 + 0x248))();
      }
      else {
        (**(code **)(*plVar5 + 0x128))(plVar5,param_3,param_2,uVar12);
      }
    }
    else {
      lVar6 = func_0x0001806d6200(*(undefined8 *)(param_2 + 0x70),uVar12);
      if (lVar6 == 0) {
        uVar9 = (**(code **)(*plVar5 + 0x10))(plVar5,param_3);
        FUN_1806f68c0(uVar9,param_1 >> 3,(longlong)(int)uVar12);
      }
      else if (*(int *)(param_2 + 0x40) == 3) {
        (**(code **)(*plVar5 + 0x240))();
      }
      else {
        (**(code **)(*plVar5 + 0x120))(plVar5,param_3,param_2);
      }
    }
    break;
  case 0xf:
    if ((int)param_4[1] - (int)*param_4 < 4) {
      cVar2 = FUN_1806f7ae0(param_4,&pppuStack_70);
      if (cVar2 == '\0') goto code_r0x0001806f21c5;
      uVar12 = (ulonglong)pppuStack_70 & 0xffffffff;
    }
    else {
      uVar12 = (ulonglong)*(uint *)*param_4;
      *param_4 = (longlong)((uint *)*param_4 + 1);
    }
    goto code_r0x0001806f221b;
  case 0x10:
    if ((int)param_4[1] - (int)*param_4 < 8) {
      cStack_68 = FUN_1806f7b40(param_4,&pppuStack_70);
      ppppuVar13 = (undefined8 ****)pppuStack_70;
      goto joined_r0x0001806f2465;
    }
    ppppuVar13 = *(undefined8 *****)*param_4;
    *param_4 = (longlong)((ulonglong *)*param_4 + 1);
    goto code_r0x0001806f2282;
  case 0x11:
    uVar12 = 0;
    pbVar1 = (byte *)*param_4;
    if ((pbVar1 < (byte *)param_4[1]) && (uVar12 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
      *param_4 = (longlong)(pbVar1 + 1);
    }
    else {
      uVar8 = FUN_1806f7de0(param_4,uVar12);
      uVar12 = uVar8 & 0xffffffff;
      if ((longlong)uVar8 < 0) goto code_r0x0001806f21c5;
    }
    uVar12 = (ulonglong)((uint)(uVar12 >> 1) ^ -((uint)uVar12 & 1));
code_r0x0001806f221b:
    lVar6 = *plVar5;
    if (*(int *)(param_2 + 0x40) == 3) {
      (**(code **)(lVar6 + 0x200))(plVar5,param_3,param_2,uVar12);
    }
    else {
code_r0x0001806f2180:
      (**(code **)(lVar6 + 0xe0))(plVar5,param_3,param_2,uVar12);
    }
    break;
  case 0x12:
    pbVar1 = (byte *)*param_4;
    if ((pbVar1 < (byte *)param_4[1]) && (bVar10 = *pbVar1, bVar10 < 0x80)) {
      *param_4 = (longlong)(pbVar1 + 1);
      ppppuVar13 = (undefined8 ****)(ulonglong)bVar10;
    }
    else {
      FUN_1806f7fc0(param_4,&pppuStack_70);
      ppppuVar13 = (undefined8 ****)pppuStack_70;
      if (cStack_68 == '\0') goto code_r0x0001806f21c5;
    }
    ppppuVar13 = (undefined8 ****)((ulonglong)ppppuVar13 >> 1 ^ -(ulonglong)((uint)ppppuVar13 & 1));
code_r0x0001806f2282:
    if (*(int *)(param_2 + 0x40) == 3) {
      (**(code **)(*plVar5 + 0x208))();
    }
    else {
      (**(code **)(*plVar5 + 0xe8))(plVar5,param_3,param_2,ppppuVar13);
    }
  }
code_r0x0001806f2825:
  FUN_180745b60(uStack_50 ^ (ulonglong)auStack_b8);
  return;
}

