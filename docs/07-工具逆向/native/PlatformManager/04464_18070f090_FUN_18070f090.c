
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18070f090(longlong *param_1,longlong *param_2)

{
  longlong lVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  longlong *plVar6;
  longlong *plVar7;
  ulonglong uVar8;
  longlong *plVar9;
  int iVar10;
  longlong lVar11;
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
    puStack_40 = &UNK_18070f0b6;
    FUN_1806ef600(&UNK_18076dfe0,0x741);
  }
  puStack_40 = &UNK_18070f0d6;
  plVar9 = (longlong *)func_0x00018074661c(param_2,0,0x18085abb0,0x180859ed8);
  if (plVar9 == (longlong *)0x0) {
    uStack_b8 = 0xfffffffffffffffe;
    puStack_40 = (undefined *)(_DAT_1808559e0 ^ (ulonglong)auStack_128);
    uStack_f0 = 0;
    bVar14 = param_2 == param_1;
    plStack_e8 = param_1;
    if (bVar14) {
      auStack_f8[0] = 0;
      uVar3 = func_0x0001806e5510(auStack_b0,3,&UNK_1807698f0,0x37);
      uStack_f0 = 1;
      uVar3 = FUN_1806e5700(uVar3,&UNK_180769938);
      func_0x0001806e5630(auStack_f8,uVar3);
    }
    uVar12 = (uint)bVar14;
    if (bVar14) {
      uVar12 = 0;
      FUN_1806e55d0(auStack_b0);
    }
    plVar9 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,alStack_c8);
    lVar11 = *plVar9;
    plVar9 = (longlong *)(**(code **)(*param_1 + 0xb0))(param_1,auStack_b0);
    if (*plVar9 != lVar11) {
      auStack_f8[0] = 0;
      uVar4 = func_0x0001806e5510(auStack_78,3,&UNK_1807698f0,0x3a);
      uVar12 = uVar12 | 2;
      uStack_f0 = uVar12;
      plVar9 = (longlong *)(**(code **)(*plStack_e8 + 0xb0))(plStack_e8,auStack_b0);
      uVar3 = *(undefined8 *)(*plVar9 + 8);
      uVar5 = *(undefined8 *)(lVar11 + 8);
      uVar4 = FUN_1806e5700(uVar4,&UNK_180769958);
      uVar4 = FUN_1806e5700(uVar4,&UNK_180769990);
      uVar4 = FUN_1806e5700(uVar4,&UNK_1807699c0);
      uVar5 = FUN_1806e5640(uVar4,uVar5);
      uVar5 = FUN_1806e5700(uVar5,&UNK_1807e4364);
      uVar3 = FUN_1806e5640(uVar5,uVar3);
      uVar3 = FUN_1806e5700(uVar3,&UNK_180765800);
      func_0x0001806e5630(auStack_f8,uVar3);
      param_1 = plStack_e8;
    }
    if ((uVar12 & 2) != 0) {
      FUN_1806e55d0(auStack_78);
    }
    plVar9 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
    plVar6 = (longlong *)(**(code **)(*param_1 + 0xa8))(param_1);
    lStack_e0 = 0;
    lStack_d8 = 0;
    uStack_d0 = 0;
    (**(code **)(*plVar9 + 0x78))(plVar9,param_2,&lStack_e0);
    uStack_f0 = 0;
    if (lStack_d8 - lStack_e0 >> 3 != 0) {
      alStack_c8[0] = 0;
      do {
        uVar12 = uStack_f0;
        lVar11 = *(longlong *)(alStack_c8[0] + lStack_e0);
        if (*(int *)(lVar11 + 0x40) == 3) {
          iStack_f4 = (**(code **)(*plVar9 + 0x28))(plVar9,param_2,lVar11);
          iVar13 = 0;
          uVar12 = uStack_f0;
          iVar10 = iStack_f4;
          if (0 < iStack_f4) {
            do {
              switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar11 + 0x3c) * 4)) {
              case 1:
                lVar1 = *plVar6;
                (**(code **)(*plVar9 + 0x148))(plVar9,param_2,lVar11,iVar13);
                (**(code **)(lVar1 + 0x200))(plVar6,param_1,lVar11);
                iVar10 = iStack_f4;
                break;
              case 2:
                lVar1 = *plVar6;
                (**(code **)(*plVar9 + 0x150))(plVar9,param_2,lVar11,iVar13);
                (**(code **)(lVar1 + 0x208))(plVar6,param_1,lVar11);
                iVar10 = iStack_f4;
                break;
              case 3:
                lVar1 = *plVar6;
                (**(code **)(*plVar9 + 0x158))(plVar9,param_2,lVar11,iVar13);
                (**(code **)(lVar1 + 0x210))(plVar6,param_1,lVar11);
                iVar10 = iStack_f4;
                break;
              case 4:
                lVar1 = *plVar6;
                (**(code **)(*plVar9 + 0x160))(plVar9,param_2,lVar11,iVar13);
                (**(code **)(lVar1 + 0x218))(plVar6,param_1,lVar11);
                iVar10 = iStack_f4;
                break;
              case 5:
                lVar1 = *plVar6;
                uVar15 = (**(code **)(*plVar9 + 0x170))(plVar9,param_2,lVar11);
                (**(code **)(lVar1 + 0x228))(plVar6,param_1,lVar11,uVar15);
                iVar10 = iStack_f4;
                break;
              case 6:
                lVar1 = *plVar6;
                uVar15 = (**(code **)(*plVar9 + 0x168))(plVar9,param_2,lVar11);
                (**(code **)(lVar1 + 0x220))(plVar6,param_1,lVar11,uVar15);
                iVar10 = iStack_f4;
                break;
              case 7:
                lVar1 = *plVar6;
                (**(code **)(*plVar9 + 0x178))(plVar9,param_2,lVar11,iVar13);
                (**(code **)(lVar1 + 0x230))(plVar6,param_1,lVar11);
                iVar10 = iStack_f4;
                break;
              case 8:
                lVar1 = *plVar6;
                (**(code **)(*plVar9 + 0x188))(plVar9,param_2,lVar11,iVar13);
                (**(code **)(lVar1 + 0x240))(plVar6,param_1,lVar11);
                iVar10 = iStack_f4;
                break;
              case 9:
                iStack_108 = iVar13;
                (**(code **)(*plVar9 + 0x180))(plVar9,auStack_b0,param_2,lVar11);
                (**(code **)(*plVar6 + 0x238))(plVar6,param_1,lVar11);
                iVar10 = iStack_f4;
                if (0xf < uStack_98) {
                  func_0x000180745cac(auStack_b0[0]);
                  iVar10 = iStack_f4;
                }
                break;
              case 10:
                plVar7 = (longlong *)(**(code **)(*plVar6 + 0x250))(plVar6,param_1,lVar11,0);
                lVar1 = *plVar7;
                uVar3 = (**(code **)(*plVar9 + 0x198))(plVar9,param_2,lVar11);
                (**(code **)(lVar1 + 0x88))(plVar7,uVar3);
                param_1 = plStack_e8;
                iVar10 = iStack_f4;
              }
              iVar13 = iVar13 + 1;
              uVar12 = uStack_f0;
            } while (iVar13 < iVar10);
          }
        }
        else {
          switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar11 + 0x3c) * 4)) {
          case 1:
            lVar1 = *plVar6;
            (**(code **)(*plVar9 + 0x80))(plVar9,param_2,lVar11);
            (**(code **)(lVar1 + 0xe0))(plVar6,param_1,lVar11);
            break;
          case 2:
            lVar1 = *plVar6;
            (**(code **)(*plVar9 + 0x88))(plVar9,param_2,lVar11);
            (**(code **)(lVar1 + 0xe8))(plVar6,param_1,lVar11);
            break;
          case 3:
            lVar1 = *plVar6;
            (**(code **)(*plVar9 + 0x90))(plVar9,param_2,lVar11);
            (**(code **)(lVar1 + 0xf0))(plVar6,param_1,lVar11);
            break;
          case 4:
            lVar1 = *plVar6;
            (**(code **)(*plVar9 + 0x98))(plVar9,param_2,lVar11);
            (**(code **)(lVar1 + 0xf8))(plVar6,param_1,lVar11);
            break;
          case 5:
            lVar1 = *plVar6;
            uVar15 = (**(code **)(*plVar9 + 0xa8))(plVar9,param_2,lVar11);
            (**(code **)(lVar1 + 0x108))(plVar6,param_1,lVar11,uVar15);
            break;
          case 6:
            lVar1 = *plVar6;
            uVar15 = (**(code **)(*plVar9 + 0xa0))(plVar9,param_2,lVar11);
            (**(code **)(lVar1 + 0x100))(plVar6,param_1,lVar11,uVar15);
            break;
          case 7:
            lVar1 = *plVar6;
            (**(code **)(*plVar9 + 0xb0))(plVar9,param_2,lVar11);
            (**(code **)(lVar1 + 0x110))(plVar6,param_1,lVar11);
            break;
          case 8:
            lVar1 = *plVar6;
            (**(code **)(*plVar9 + 0xc0))(plVar9,param_2,lVar11);
            (**(code **)(lVar1 + 0x120))(plVar6,param_1,lVar11);
            break;
          case 9:
            (**(code **)(*plVar9 + 0xb8))(plVar9,auStack_b0,param_2,lVar11);
            (**(code **)(*plVar6 + 0x118))(plVar6,param_1,lVar11);
            if (0xf < uStack_98) {
              func_0x000180745cac(auStack_b0[0]);
            }
            break;
          case 10:
            plVar7 = (longlong *)(**(code **)(*plVar6 + 0x130))(plVar6,param_1,lVar11,0);
            lVar1 = *plVar7;
            uVar3 = (**(code **)(*plVar9 + 0xd0))(plVar9,param_2,lVar11);
            (**(code **)(lVar1 + 0x88))(plVar7,uVar3);
          }
        }
        uStack_f0 = uVar12 + 1;
        alStack_c8[0] = alStack_c8[0] + 8;
        param_1 = plStack_e8;
      } while ((ulonglong)(longlong)(int)uStack_f0 < (ulonglong)(lStack_d8 - lStack_e0 >> 3));
    }
    uVar3 = (**(code **)(*plVar9 + 8))(plVar9,param_2);
    uVar5 = (**(code **)(*plVar6 + 0x10))(plVar6,param_1);
    FUN_1806f6d10(uVar5,uVar3);
    if (lStack_e0 != 0) {
      func_0x000180745cac();
    }
    FUN_180745b60((ulonglong)puStack_40 ^ (ulonglong)auStack_128);
    return;
  }
  if (plVar9 == param_1) {
    puStack_60 = &UNK_18070ed95;
    FUN_1806ef600(&UNK_18076dfe0,0x752);
  }
  iVar10 = (int)plVar9[6];
  if (iVar10 != 0) {
    lVar11 = plVar9[7];
    puStack_60 = &UNK_18070edb3;
    uVar3 = FUN_1806f55c0(param_1 + 5,iVar10);
    puStack_60 = &UNK_18070edd3;
    FUN_180578f60(param_1 + 5,uVar3,lVar11 + 8,iVar10);
    iVar10 = (int)param_1[6] + iVar10;
    *(int *)(param_1 + 6) = iVar10;
    if (*(int *)param_1[7] < iVar10) {
      *(int *)param_1[7] = iVar10;
    }
  }
  puStack_60 = &UNK_18070edf3;
  FUN_180578590(param_1 + 8,plVar9 + 8);
  puStack_60 = &UNK_18070ee00;
  FUN_180578590(param_1 + 10,plVar9 + 10);
  iVar10 = (int)plVar9[0xd];
  if (iVar10 != 0) {
    lVar11 = plVar9[0xe];
    puStack_60 = &UNK_18070ee19;
    uVar3 = FUN_1806f55c0(param_1 + 0xc,iVar10);
    puStack_60 = &UNK_18070ee39;
    FUN_1807056e0(param_1 + 0xc,uVar3,lVar11 + 8,iVar10);
    iVar10 = (int)param_1[0xd] + iVar10;
    *(int *)(param_1 + 0xd) = iVar10;
    if (*(int *)param_1[0xe] < iVar10) {
      *(int *)param_1[0xe] = iVar10;
    }
  }
  iVar10 = (int)plVar9[0x10];
  if (iVar10 != 0) {
    lVar11 = plVar9[0x11];
    puStack_60 = &UNK_18070ee6b;
    uVar3 = FUN_1806f55c0(param_1 + 0xf,iVar10);
    puStack_60 = &UNK_18070ee91;
    FUN_180705950(param_1 + 0xf,uVar3,lVar11 + 8,iVar10);
    iVar10 = (int)param_1[0x10] + iVar10;
    *(int *)(param_1 + 0x10) = iVar10;
    if (*(int *)param_1[0x11] < iVar10) {
      *(int *)param_1[0x11] = iVar10;
    }
  }
  iVar10 = (int)plVar9[0x13];
  if (iVar10 != 0) {
    lVar11 = plVar9[0x14];
    puStack_60 = &UNK_18070eed2;
    uVar3 = FUN_1806f55c0(param_1 + 0x12,iVar10);
    puStack_60 = &UNK_18070eef1;
    FUN_180705f00(param_1 + 0x12,uVar3,lVar11 + 8,iVar10);
    iVar10 = (int)param_1[0x13] + iVar10;
    *(int *)(param_1 + 0x13) = iVar10;
    if (*(int *)param_1[0x14] < iVar10) {
      *(int *)param_1[0x14] = iVar10;
    }
  }
  iVar10 = (int)plVar9[0x16];
  if (iVar10 != 0) {
    lVar11 = plVar9[0x17];
    puStack_60 = &UNK_18070ef29;
    uVar3 = FUN_1806f55c0(param_1 + 0x15,iVar10);
    puStack_60 = &UNK_18070ef48;
    FUN_180705af0(param_1 + 0x15,uVar3,lVar11 + 8,iVar10);
    iVar10 = (int)param_1[0x16] + iVar10;
    *(int *)(param_1 + 0x16) = iVar10;
    if (*(int *)param_1[0x17] < iVar10) {
      *(int *)param_1[0x17] = iVar10;
    }
  }
  if ((char)plVar9[2] != '\0') {
    if ((*(byte *)(plVar9 + 2) & 1) != 0) {
      *(uint *)(param_1 + 2) = *(uint *)(param_1 + 2) | 1;
      puStack_60 = &UNK_18070ef89;
      FUN_1806e6190(param_1 + 3,uRam000000018085ce30,plVar9[3]);
    }
    if ((*(uint *)(plVar9 + 2) >> 1 & 1) != 0) {
      *(uint *)(param_1 + 2) = *(uint *)(param_1 + 2) | 2;
      puStack_60 = &UNK_18070efaa;
      FUN_1806e6190(param_1 + 4,uRam000000018085ce30,plVar9[4]);
    }
  }
  if ((*(uint *)(plVar9 + 2) & 0x1fe00) != 0) {
    if ((*(uint *)(plVar9 + 2) >> 9 & 1) != 0) {
      lVar11 = plVar9[0x18];
      if (lVar11 == 0) {
        lVar11 = *(longlong *)(lRam000000018085cf50 + 0xc0);
      }
      puStack_60 = &UNK_18070efe1;
      uVar3 = FUN_1806e3df0(param_1);
      puStack_60 = &UNK_18070efec;
      FUN_18070f260(uVar3,lVar11);
    }
    if ((*(uint *)(plVar9 + 2) >> 10 & 1) != 0) {
      lVar11 = plVar9[0x19];
      if (lVar11 == 0) {
        lVar11 = *(longlong *)(lRam000000018085cf50 + 200);
      }
      puStack_60 = &UNK_18070f018;
      uVar3 = FUN_1806e3f40(param_1);
      puStack_60 = &UNK_18070f023;
      FUN_180710280(uVar3,lVar11);
    }
    if ((*(uint *)(plVar9 + 2) >> 0xb & 1) != 0) {
      *(uint *)(param_1 + 2) = *(uint *)(param_1 + 2) | 0x800;
      puStack_60 = &UNK_18070f04e;
      FUN_1806e6190(param_1 + 0x1a,uRam000000018085ce30,plVar9[0x1a]);
    }
  }
  if ((*(byte *)(plVar9 + 1) & 1) != 0) {
    uVar2 = plVar9[1];
    if ((param_1[1] & 1U) == 0) {
      puStack_60 = &UNK_18070f073;
      uVar8 = FUN_180571530();
    }
    else {
      uVar8 = param_1[1] & 0xfffffffffffffffe;
    }
    puStack_60 = &UNK_18070f07e;
    FUN_1806f6d10(uVar8,uVar2 & 0xfffffffffffffffe);
  }
  return;
}

