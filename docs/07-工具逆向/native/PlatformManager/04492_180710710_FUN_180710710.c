
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180710710(longlong *param_1,longlong *param_2)

{
  longlong lVar1;
  longlong lVar2;
  ulonglong uVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  longlong *plVar7;
  longlong *plVar8;
  ulonglong uVar9;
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
    puStack_40 = &UNK_180710736;
    FUN_1806ef600(&UNK_18076dfe0,0x344e);
  }
  puStack_40 = &UNK_180710756;
  plVar10 = (longlong *)func_0x00018074661c(param_2,0,0x18085abb0,0x18085a128);
  if (plVar10 == (longlong *)0x0) {
    uStack_b8 = 0xfffffffffffffffe;
    puStack_40 = (undefined *)(_DAT_1808559e0 ^ (ulonglong)auStack_128);
    uStack_f0 = 0;
    bVar14 = param_2 == param_1;
    plStack_e8 = param_1;
    if (bVar14) {
      auStack_f8[0] = 0;
      uVar4 = func_0x0001806e5510(auStack_b0,3,&UNK_1807698f0,0x37);
      uStack_f0 = 1;
      uVar4 = FUN_1806e5700(uVar4,&UNK_180769938);
      func_0x0001806e5630(auStack_f8,uVar4);
    }
    uVar12 = (uint)bVar14;
    if (bVar14) {
      uVar12 = 0;
      FUN_1806e55d0(auStack_b0);
    }
    plVar10 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,alStack_c8);
    lVar1 = *plVar10;
    plVar10 = (longlong *)(**(code **)(*param_1 + 0xb0))(param_1,auStack_b0);
    if (*plVar10 != lVar1) {
      auStack_f8[0] = 0;
      uVar5 = func_0x0001806e5510(auStack_78,3,&UNK_1807698f0,0x3a);
      uVar12 = uVar12 | 2;
      uStack_f0 = uVar12;
      plVar10 = (longlong *)(**(code **)(*plStack_e8 + 0xb0))(plStack_e8,auStack_b0);
      uVar4 = *(undefined8 *)(*plVar10 + 8);
      uVar6 = *(undefined8 *)(lVar1 + 8);
      uVar5 = FUN_1806e5700(uVar5,&UNK_180769958);
      uVar5 = FUN_1806e5700(uVar5,&UNK_180769990);
      uVar5 = FUN_1806e5700(uVar5,&UNK_1807699c0);
      uVar6 = FUN_1806e5640(uVar5,uVar6);
      uVar6 = FUN_1806e5700(uVar6,&UNK_1807e4364);
      uVar4 = FUN_1806e5640(uVar6,uVar4);
      uVar4 = FUN_1806e5700(uVar4,&UNK_180765800);
      func_0x0001806e5630(auStack_f8,uVar4);
      param_1 = plStack_e8;
    }
    if ((uVar12 & 2) != 0) {
      FUN_1806e55d0(auStack_78);
    }
    plVar10 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
    plVar7 = (longlong *)(**(code **)(*param_1 + 0xa8))(param_1);
    lStack_e0 = 0;
    lStack_d8 = 0;
    uStack_d0 = 0;
    (**(code **)(*plVar10 + 0x78))(plVar10,param_2,&lStack_e0);
    uStack_f0 = 0;
    if (lStack_d8 - lStack_e0 >> 3 != 0) {
      alStack_c8[0] = 0;
      do {
        uVar12 = uStack_f0;
        lVar1 = *(longlong *)(alStack_c8[0] + lStack_e0);
        if (*(int *)(lVar1 + 0x40) == 3) {
          iStack_f4 = (**(code **)(*plVar10 + 0x28))(plVar10,param_2,lVar1);
          iVar13 = 0;
          uVar12 = uStack_f0;
          iVar11 = iStack_f4;
          if (0 < iStack_f4) {
            do {
              switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar1 + 0x3c) * 4)) {
              case 1:
                lVar2 = *plVar7;
                (**(code **)(*plVar10 + 0x148))(plVar10,param_2,lVar1,iVar13);
                (**(code **)(lVar2 + 0x200))(plVar7,param_1,lVar1);
                iVar11 = iStack_f4;
                break;
              case 2:
                lVar2 = *plVar7;
                (**(code **)(*plVar10 + 0x150))(plVar10,param_2,lVar1,iVar13);
                (**(code **)(lVar2 + 0x208))(plVar7,param_1,lVar1);
                iVar11 = iStack_f4;
                break;
              case 3:
                lVar2 = *plVar7;
                (**(code **)(*plVar10 + 0x158))(plVar10,param_2,lVar1,iVar13);
                (**(code **)(lVar2 + 0x210))(plVar7,param_1,lVar1);
                iVar11 = iStack_f4;
                break;
              case 4:
                lVar2 = *plVar7;
                (**(code **)(*plVar10 + 0x160))(plVar10,param_2,lVar1,iVar13);
                (**(code **)(lVar2 + 0x218))(plVar7,param_1,lVar1);
                iVar11 = iStack_f4;
                break;
              case 5:
                lVar2 = *plVar7;
                uVar15 = (**(code **)(*plVar10 + 0x170))(plVar10,param_2,lVar1);
                (**(code **)(lVar2 + 0x228))(plVar7,param_1,lVar1,uVar15);
                iVar11 = iStack_f4;
                break;
              case 6:
                lVar2 = *plVar7;
                uVar15 = (**(code **)(*plVar10 + 0x168))(plVar10,param_2,lVar1);
                (**(code **)(lVar2 + 0x220))(plVar7,param_1,lVar1,uVar15);
                iVar11 = iStack_f4;
                break;
              case 7:
                lVar2 = *plVar7;
                (**(code **)(*plVar10 + 0x178))(plVar10,param_2,lVar1,iVar13);
                (**(code **)(lVar2 + 0x230))(plVar7,param_1,lVar1);
                iVar11 = iStack_f4;
                break;
              case 8:
                lVar2 = *plVar7;
                (**(code **)(*plVar10 + 0x188))(plVar10,param_2,lVar1,iVar13);
                (**(code **)(lVar2 + 0x240))(plVar7,param_1,lVar1);
                iVar11 = iStack_f4;
                break;
              case 9:
                iStack_108 = iVar13;
                (**(code **)(*plVar10 + 0x180))(plVar10,auStack_b0,param_2,lVar1);
                (**(code **)(*plVar7 + 0x238))(plVar7,param_1,lVar1);
                iVar11 = iStack_f4;
                if (0xf < uStack_98) {
                  func_0x000180745cac(auStack_b0[0]);
                  iVar11 = iStack_f4;
                }
                break;
              case 10:
                plVar8 = (longlong *)(**(code **)(*plVar7 + 0x250))(plVar7,param_1,lVar1,0);
                lVar2 = *plVar8;
                uVar4 = (**(code **)(*plVar10 + 0x198))(plVar10,param_2,lVar1);
                (**(code **)(lVar2 + 0x88))(plVar8,uVar4);
                param_1 = plStack_e8;
                iVar11 = iStack_f4;
              }
              iVar13 = iVar13 + 1;
              uVar12 = uStack_f0;
            } while (iVar13 < iVar11);
          }
        }
        else {
          switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar1 + 0x3c) * 4)) {
          case 1:
            lVar2 = *plVar7;
            (**(code **)(*plVar10 + 0x80))(plVar10,param_2,lVar1);
            (**(code **)(lVar2 + 0xe0))(plVar7,param_1,lVar1);
            break;
          case 2:
            lVar2 = *plVar7;
            (**(code **)(*plVar10 + 0x88))(plVar10,param_2,lVar1);
            (**(code **)(lVar2 + 0xe8))(plVar7,param_1,lVar1);
            break;
          case 3:
            lVar2 = *plVar7;
            (**(code **)(*plVar10 + 0x90))(plVar10,param_2,lVar1);
            (**(code **)(lVar2 + 0xf0))(plVar7,param_1,lVar1);
            break;
          case 4:
            lVar2 = *plVar7;
            (**(code **)(*plVar10 + 0x98))(plVar10,param_2,lVar1);
            (**(code **)(lVar2 + 0xf8))(plVar7,param_1,lVar1);
            break;
          case 5:
            lVar2 = *plVar7;
            uVar15 = (**(code **)(*plVar10 + 0xa8))(plVar10,param_2,lVar1);
            (**(code **)(lVar2 + 0x108))(plVar7,param_1,lVar1,uVar15);
            break;
          case 6:
            lVar2 = *plVar7;
            uVar15 = (**(code **)(*plVar10 + 0xa0))(plVar10,param_2,lVar1);
            (**(code **)(lVar2 + 0x100))(plVar7,param_1,lVar1,uVar15);
            break;
          case 7:
            lVar2 = *plVar7;
            (**(code **)(*plVar10 + 0xb0))(plVar10,param_2,lVar1);
            (**(code **)(lVar2 + 0x110))(plVar7,param_1,lVar1);
            break;
          case 8:
            lVar2 = *plVar7;
            (**(code **)(*plVar10 + 0xc0))(plVar10,param_2,lVar1);
            (**(code **)(lVar2 + 0x120))(plVar7,param_1,lVar1);
            break;
          case 9:
            (**(code **)(*plVar10 + 0xb8))(plVar10,auStack_b0,param_2,lVar1);
            (**(code **)(*plVar7 + 0x118))(plVar7,param_1,lVar1);
            if (0xf < uStack_98) {
              func_0x000180745cac(auStack_b0[0]);
            }
            break;
          case 10:
            plVar8 = (longlong *)(**(code **)(*plVar7 + 0x130))(plVar7,param_1,lVar1,0);
            lVar2 = *plVar8;
            uVar4 = (**(code **)(*plVar10 + 0xd0))(plVar10,param_2,lVar1);
            (**(code **)(lVar2 + 0x88))(plVar8,uVar4);
          }
        }
        uStack_f0 = uVar12 + 1;
        alStack_c8[0] = alStack_c8[0] + 8;
        param_1 = plStack_e8;
      } while ((ulonglong)(longlong)(int)uStack_f0 < (ulonglong)(lStack_d8 - lStack_e0 >> 3));
    }
    uVar4 = (**(code **)(*plVar10 + 8))(plVar10,param_2);
    uVar6 = (**(code **)(*plVar7 + 0x10))(plVar7,param_1);
    FUN_1806f6d10(uVar6,uVar4);
    if (lStack_e0 != 0) {
      func_0x000180745cac();
    }
    FUN_180745b60((ulonglong)puStack_40 ^ (ulonglong)auStack_128);
    return;
  }
  if (plVar10 == param_1) {
    puStack_60 = &UNK_1807105c5;
    FUN_1806ef600(&UNK_18076dfe0,0x345f);
  }
  iVar11 = (int)plVar10[4];
  if (iVar11 != 0) {
    lVar1 = plVar10[5];
    puStack_60 = &UNK_1807105e3;
    uVar4 = FUN_1806f55c0(param_1 + 3,iVar11);
    puStack_60 = &UNK_180710603;
    FUN_180706170(param_1 + 3,uVar4,lVar1 + 8,iVar11);
    iVar11 = (int)param_1[4] + iVar11;
    *(int *)(param_1 + 4) = iVar11;
    if (*(int *)param_1[5] < iVar11) {
      *(int *)param_1[5] = iVar11;
    }
  }
  if ((*(uint *)(plVar10 + 2) & 0x1fe) != 0) {
    if ((*(uint *)(plVar10 + 2) >> 1 & 1) != 0) {
      *(uint *)(param_1 + 2) = *(uint *)(param_1 + 2) | 2;
      puStack_60 = &UNK_18071064c;
      FUN_1806e6190(param_1 + 6,uRam000000018085ce30,plVar10[6]);
    }
    if ((*(uint *)(plVar10 + 2) >> 2 & 1) != 0) {
      lVar1 = plVar10[7];
      *(uint *)(param_1 + 2) = *(uint *)(param_1 + 2) | 4;
      param_1[7] = lVar1;
    }
    if ((*(uint *)(plVar10 + 2) >> 3 & 1) != 0) {
      lVar1 = plVar10[8];
      *(uint *)(param_1 + 2) = *(uint *)(param_1 + 2) | 8;
      param_1[8] = lVar1;
    }
    if ((*(uint *)(plVar10 + 2) >> 4 & 1) != 0) {
      lVar1 = plVar10[9];
      *(uint *)(param_1 + 2) = *(uint *)(param_1 + 2) | 0x10;
      param_1[9] = lVar1;
    }
    if ((*(uint *)(plVar10 + 2) >> 5 & 1) != 0) {
      *(uint *)(param_1 + 2) = *(uint *)(param_1 + 2) | 0x20;
      puStack_60 = &UNK_1807106b2;
      FUN_1806e6190(param_1 + 10,uRam000000018085ce30,plVar10[10]);
    }
    if ((*(uint *)(plVar10 + 2) >> 6 & 1) != 0) {
      *(uint *)(param_1 + 2) = *(uint *)(param_1 + 2) | 0x40;
      puStack_60 = &UNK_1807106d4;
      FUN_1806e6190(param_1 + 0xb,uRam000000018085ce30,plVar10[0xb]);
    }
  }
  if ((*(byte *)(plVar10 + 1) & 1) != 0) {
    uVar3 = plVar10[1];
    if ((param_1[1] & 1U) == 0) {
      puStack_60 = &UNK_1807106f9;
      uVar9 = FUN_180571530();
    }
    else {
      uVar9 = param_1[1] & 0xfffffffffffffffe;
    }
    puStack_60 = &UNK_180710704;
    FUN_1806f6d10(uVar9,uVar3 & 0xfffffffffffffffe);
  }
  return;
}

