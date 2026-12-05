
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180577900(longlong *param_1,longlong *param_2)

{
  ulonglong uVar1;
  longlong lVar2;
  longlong lVar3;
  longlong *plVar4;
  ulonglong uVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  undefined8 uVar8;
  longlong *plVar9;
  longlong *plVar10;
  int iVar11;
  uint uVar12;
  int iVar13;
  bool bVar14;
  undefined4 uVar15;
  undefined1 auStack_128 [32];
  int iStack_108;
  undefined1 auStack_f8 [4];
  int iStack_f4;
  uint uStack_f0;
  longlong *plStack_e8;
  longlong lStack_e0;
  longlong lStack_d8;
  undefined8 uStack_d0;
  longlong alStack_c8 [2];
  undefined8 uStack_b8;
  undefined8 auStack_b0 [3];
  ulonglong uStack_98;
  undefined1 auStack_78 [24];
  undefined *puStack_60;
  undefined *puStack_40;
  
  if (param_2 == param_1) {
    puStack_40 = &UNK_180577926;
    FUN_1806ef600(&UNK_1807c5460,0x11ea);
  }
  puStack_40 = &UNK_180577946;
  plVar4 = (longlong *)func_0x00018074661c(param_2,0,0x18085abb0,0x18085aa20);
  if (plVar4 == (longlong *)0x0) {
    uStack_b8 = 0xfffffffffffffffe;
    puStack_40 = (undefined *)(_DAT_1808559e0 ^ (ulonglong)auStack_128);
    uStack_f0 = 0;
    bVar14 = param_2 == param_1;
    plStack_e8 = param_1;
    if (bVar14) {
      auStack_f8[0] = 0;
      uVar6 = func_0x0001806e5510(auStack_b0,3,&UNK_1807698f0,0x37);
      uStack_f0 = 1;
      uVar6 = FUN_1806e5700(uVar6,&UNK_180769938);
      func_0x0001806e5630(auStack_f8,uVar6);
    }
    uVar12 = (uint)bVar14;
    if (bVar14) {
      uVar12 = 0;
      FUN_1806e55d0(auStack_b0);
    }
    plVar4 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,alStack_c8);
    lVar2 = *plVar4;
    plVar4 = (longlong *)(**(code **)(*param_1 + 0xb0))(param_1,auStack_b0);
    if (*plVar4 != lVar2) {
      auStack_f8[0] = 0;
      uVar7 = func_0x0001806e5510(auStack_78,3,&UNK_1807698f0,0x3a);
      uVar12 = uVar12 | 2;
      uStack_f0 = uVar12;
      plVar4 = (longlong *)(**(code **)(*plStack_e8 + 0xb0))(plStack_e8,auStack_b0);
      uVar6 = *(undefined8 *)(*plVar4 + 8);
      uVar8 = *(undefined8 *)(lVar2 + 8);
      uVar7 = FUN_1806e5700(uVar7,&UNK_180769958);
      uVar7 = FUN_1806e5700(uVar7,&UNK_180769990);
      uVar7 = FUN_1806e5700(uVar7,&UNK_1807699c0);
      uVar8 = FUN_1806e5640(uVar7,uVar8);
      uVar8 = FUN_1806e5700(uVar8,&UNK_1807e4364);
      uVar6 = FUN_1806e5640(uVar8,uVar6);
      uVar6 = FUN_1806e5700(uVar6,&UNK_180765800);
      func_0x0001806e5630(auStack_f8,uVar6);
      param_1 = plStack_e8;
    }
    if ((uVar12 & 2) != 0) {
      FUN_1806e55d0(auStack_78);
    }
    plVar4 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
    plVar9 = (longlong *)(**(code **)(*param_1 + 0xa8))(param_1);
    lStack_e0 = 0;
    lStack_d8 = 0;
    uStack_d0 = 0;
    (**(code **)(*plVar4 + 0x78))(plVar4,param_2,&lStack_e0);
    uStack_f0 = 0;
    if (lStack_d8 - lStack_e0 >> 3 != 0) {
      alStack_c8[0] = 0;
      do {
        uVar12 = uStack_f0;
        lVar2 = *(longlong *)(alStack_c8[0] + lStack_e0);
        if (*(int *)(lVar2 + 0x40) == 3) {
          iStack_f4 = (**(code **)(*plVar4 + 0x28))(plVar4,param_2,lVar2);
          iVar13 = 0;
          uVar12 = uStack_f0;
          iVar11 = iStack_f4;
          if (0 < iStack_f4) {
            do {
              switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar2 + 0x3c) * 4)) {
              case 1:
                lVar3 = *plVar9;
                (**(code **)(*plVar4 + 0x148))(plVar4,param_2,lVar2,iVar13);
                (**(code **)(lVar3 + 0x200))(plVar9,param_1,lVar2);
                iVar11 = iStack_f4;
                break;
              case 2:
                lVar3 = *plVar9;
                (**(code **)(*plVar4 + 0x150))(plVar4,param_2,lVar2,iVar13);
                (**(code **)(lVar3 + 0x208))(plVar9,param_1,lVar2);
                iVar11 = iStack_f4;
                break;
              case 3:
                lVar3 = *plVar9;
                (**(code **)(*plVar4 + 0x158))(plVar4,param_2,lVar2,iVar13);
                (**(code **)(lVar3 + 0x210))(plVar9,param_1,lVar2);
                iVar11 = iStack_f4;
                break;
              case 4:
                lVar3 = *plVar9;
                (**(code **)(*plVar4 + 0x160))(plVar4,param_2,lVar2,iVar13);
                (**(code **)(lVar3 + 0x218))(plVar9,param_1,lVar2);
                iVar11 = iStack_f4;
                break;
              case 5:
                lVar3 = *plVar9;
                uVar15 = (**(code **)(*plVar4 + 0x170))(plVar4,param_2,lVar2);
                (**(code **)(lVar3 + 0x228))(plVar9,param_1,lVar2,uVar15);
                iVar11 = iStack_f4;
                break;
              case 6:
                lVar3 = *plVar9;
                uVar15 = (**(code **)(*plVar4 + 0x168))(plVar4,param_2,lVar2);
                (**(code **)(lVar3 + 0x220))(plVar9,param_1,lVar2,uVar15);
                iVar11 = iStack_f4;
                break;
              case 7:
                lVar3 = *plVar9;
                (**(code **)(*plVar4 + 0x178))(plVar4,param_2,lVar2,iVar13);
                (**(code **)(lVar3 + 0x230))(plVar9,param_1,lVar2);
                iVar11 = iStack_f4;
                break;
              case 8:
                lVar3 = *plVar9;
                (**(code **)(*plVar4 + 0x188))(plVar4,param_2,lVar2,iVar13);
                (**(code **)(lVar3 + 0x240))(plVar9,param_1,lVar2);
                iVar11 = iStack_f4;
                break;
              case 9:
                iStack_108 = iVar13;
                (**(code **)(*plVar4 + 0x180))(plVar4,auStack_b0,param_2,lVar2);
                (**(code **)(*plVar9 + 0x238))(plVar9,param_1,lVar2);
                iVar11 = iStack_f4;
                if (0xf < uStack_98) {
                  func_0x000180745cac(auStack_b0[0]);
                  iVar11 = iStack_f4;
                }
                break;
              case 10:
                plVar10 = (longlong *)(**(code **)(*plVar9 + 0x250))(plVar9,param_1,lVar2,0);
                lVar3 = *plVar10;
                uVar6 = (**(code **)(*plVar4 + 0x198))(plVar4,param_2,lVar2);
                (**(code **)(lVar3 + 0x88))(plVar10,uVar6);
                param_1 = plStack_e8;
                iVar11 = iStack_f4;
              }
              iVar13 = iVar13 + 1;
              uVar12 = uStack_f0;
            } while (iVar13 < iVar11);
          }
        }
        else {
          switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar2 + 0x3c) * 4)) {
          case 1:
            lVar3 = *plVar9;
            (**(code **)(*plVar4 + 0x80))(plVar4,param_2,lVar2);
            (**(code **)(lVar3 + 0xe0))(plVar9,param_1,lVar2);
            break;
          case 2:
            lVar3 = *plVar9;
            (**(code **)(*plVar4 + 0x88))(plVar4,param_2,lVar2);
            (**(code **)(lVar3 + 0xe8))(plVar9,param_1,lVar2);
            break;
          case 3:
            lVar3 = *plVar9;
            (**(code **)(*plVar4 + 0x90))(plVar4,param_2,lVar2);
            (**(code **)(lVar3 + 0xf0))(plVar9,param_1,lVar2);
            break;
          case 4:
            lVar3 = *plVar9;
            (**(code **)(*plVar4 + 0x98))(plVar4,param_2,lVar2);
            (**(code **)(lVar3 + 0xf8))(plVar9,param_1,lVar2);
            break;
          case 5:
            lVar3 = *plVar9;
            uVar15 = (**(code **)(*plVar4 + 0xa8))(plVar4,param_2,lVar2);
            (**(code **)(lVar3 + 0x108))(plVar9,param_1,lVar2,uVar15);
            break;
          case 6:
            lVar3 = *plVar9;
            uVar15 = (**(code **)(*plVar4 + 0xa0))(plVar4,param_2,lVar2);
            (**(code **)(lVar3 + 0x100))(plVar9,param_1,lVar2,uVar15);
            break;
          case 7:
            lVar3 = *plVar9;
            (**(code **)(*plVar4 + 0xb0))(plVar4,param_2,lVar2);
            (**(code **)(lVar3 + 0x110))(plVar9,param_1,lVar2);
            break;
          case 8:
            lVar3 = *plVar9;
            (**(code **)(*plVar4 + 0xc0))(plVar4,param_2,lVar2);
            (**(code **)(lVar3 + 0x120))(plVar9,param_1,lVar2);
            break;
          case 9:
            (**(code **)(*plVar4 + 0xb8))(plVar4,auStack_b0,param_2,lVar2);
            (**(code **)(*plVar9 + 0x118))(plVar9,param_1,lVar2);
            if (0xf < uStack_98) {
              func_0x000180745cac(auStack_b0[0]);
            }
            break;
          case 10:
            plVar10 = (longlong *)(**(code **)(*plVar9 + 0x130))(plVar9,param_1,lVar2,0);
            lVar3 = *plVar10;
            uVar6 = (**(code **)(*plVar4 + 0xd0))(plVar4,param_2,lVar2);
            (**(code **)(lVar3 + 0x88))(plVar10,uVar6);
          }
        }
        uStack_f0 = uVar12 + 1;
        alStack_c8[0] = alStack_c8[0] + 8;
        param_1 = plStack_e8;
      } while ((ulonglong)(longlong)(int)uStack_f0 < (ulonglong)(lStack_d8 - lStack_e0 >> 3));
    }
    uVar6 = (**(code **)(*plVar4 + 8))(plVar4,param_2);
    uVar8 = (**(code **)(*plVar9 + 0x10))(plVar9,param_1);
    FUN_1806f6d10(uVar8,uVar6);
    if (lStack_e0 != 0) {
      func_0x000180745cac();
    }
    FUN_180745b60((ulonglong)puStack_40 ^ (ulonglong)auStack_128);
    return;
  }
  if (plVar4 == param_1) {
    puStack_60 = &UNK_1805779b5;
    FUN_1806ef600(&UNK_1807c5460,0x11fb);
  }
  iVar11 = (int)plVar4[4];
  if (iVar11 != 0) {
    lVar2 = plVar4[5];
    puStack_60 = &UNK_1805779d3;
    uVar6 = FUN_1806f55c0(param_1 + 3,iVar11);
    puStack_60 = &UNK_1805779f3;
    FUN_180579360(param_1 + 3,uVar6,lVar2 + 8,iVar11);
    iVar11 = (int)param_1[4] + iVar11;
    *(int *)(param_1 + 4) = iVar11;
    if (*(int *)param_1[5] < iVar11) {
      *(int *)param_1[5] = iVar11;
    }
  }
  iVar11 = (int)plVar4[7];
  if (iVar11 != 0) {
    lVar2 = plVar4[8];
    puStack_60 = &UNK_180577a1f;
    uVar6 = FUN_1806f55c0(param_1 + 6,iVar11);
    puStack_60 = &UNK_180577a3f;
    FUN_180579440(param_1 + 6,uVar6,lVar2 + 8,iVar11);
    iVar11 = (int)param_1[7] + iVar11;
    *(int *)(param_1 + 7) = iVar11;
    if (*(int *)param_1[8] < iVar11) {
      *(int *)param_1[8] = iVar11;
    }
  }
  iVar11 = (int)plVar4[10];
  if (iVar11 != 0) {
    lVar2 = plVar4[0xb];
    puStack_60 = &UNK_180577a6b;
    uVar6 = FUN_1806f55c0(param_1 + 9,iVar11);
    puStack_60 = &UNK_180577a8b;
    FUN_180579520(param_1 + 9,uVar6,lVar2 + 8,iVar11);
    iVar11 = (int)param_1[10] + iVar11;
    *(int *)(param_1 + 10) = iVar11;
    if (*(int *)param_1[0xb] < iVar11) {
      *(int *)param_1[0xb] = iVar11;
    }
  }
  iVar11 = (int)plVar4[0xd];
  if (iVar11 != 0) {
    lVar2 = plVar4[0xe];
    puStack_60 = &UNK_180577ab7;
    uVar6 = FUN_1806f55c0(param_1 + 0xc,iVar11);
    puStack_60 = &UNK_180577ad7;
    FUN_180579600(param_1 + 0xc,uVar6,lVar2 + 8,iVar11);
    iVar11 = (int)param_1[0xd] + iVar11;
    *(int *)(param_1 + 0xd) = iVar11;
    if (*(int *)param_1[0xe] < iVar11) {
      *(int *)param_1[0xe] = iVar11;
    }
  }
  if (((*(uint *)(plVar4 + 2) & 0xff0) != 0) && ((*(uint *)(plVar4 + 2) >> 4 & 1) != 0)) {
    *(uint *)(param_1 + 2) = *(uint *)(param_1 + 2) | 0x10;
    puStack_60 = &UNK_180577b1d;
    FUN_1806e6190(param_1 + 0xf,uRam000000018085ce30,plVar4[0xf]);
  }
  if ((*(byte *)(plVar4 + 1) & 1) != 0) {
    uVar1 = plVar4[1];
    if ((param_1[1] & 1U) == 0) {
      puStack_60 = &UNK_180577b42;
      uVar5 = FUN_180571530();
    }
    else {
      uVar5 = param_1[1] & 0xfffffffffffffffe;
    }
    puStack_60 = &UNK_180577b4d;
    FUN_1806f6d10(uVar5,uVar1 & 0xfffffffffffffffe);
  }
  return;
}

