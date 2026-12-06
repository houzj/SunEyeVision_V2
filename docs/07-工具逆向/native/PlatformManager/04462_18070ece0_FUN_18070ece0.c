
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18070ece0(longlong *param_1,longlong *param_2)

{
  undefined1 uVar1;
  longlong lVar2;
  longlong lVar3;
  ulonglong uVar4;
  int iVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  undefined8 uVar8;
  longlong *plVar9;
  longlong *plVar10;
  ulonglong uVar11;
  longlong *plVar12;
  uint uVar13;
  int iVar14;
  bool bVar15;
  undefined4 uVar16;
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
    puStack_40 = &UNK_18070ed06;
    FUN_1806ef600(&UNK_18076dfe0,0x291e);
  }
  puStack_40 = &UNK_18070ed26;
  plVar12 = (longlong *)func_0x00018074661c(param_2,0,0x18085abb0,0x180859f88);
  if (plVar12 == (longlong *)0x0) {
    uStack_b8 = 0xfffffffffffffffe;
    puStack_40 = (undefined *)(_DAT_1808559e0 ^ (ulonglong)auStack_128);
    uStack_f0 = 0;
    bVar15 = param_2 == param_1;
    plStack_e8 = param_1;
    if (bVar15) {
      auStack_f8[0] = 0;
      uVar6 = func_0x0001806e5510(auStack_b0,3,&UNK_1807698f0,0x37);
      uStack_f0 = 1;
      uVar6 = FUN_1806e5700(uVar6,&UNK_180769938);
      func_0x0001806e5630(auStack_f8,uVar6);
    }
    uVar13 = (uint)bVar15;
    if (bVar15) {
      uVar13 = 0;
      FUN_1806e55d0(auStack_b0);
    }
    plVar12 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,alStack_c8);
    lVar2 = *plVar12;
    plVar12 = (longlong *)(**(code **)(*param_1 + 0xb0))(param_1,auStack_b0);
    if (*plVar12 != lVar2) {
      auStack_f8[0] = 0;
      uVar7 = func_0x0001806e5510(auStack_78,3,&UNK_1807698f0,0x3a);
      uVar13 = uVar13 | 2;
      uStack_f0 = uVar13;
      plVar12 = (longlong *)(**(code **)(*plStack_e8 + 0xb0))(plStack_e8,auStack_b0);
      uVar6 = *(undefined8 *)(*plVar12 + 8);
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
    if ((uVar13 & 2) != 0) {
      FUN_1806e55d0(auStack_78);
    }
    plVar12 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
    plVar9 = (longlong *)(**(code **)(*param_1 + 0xa8))(param_1);
    lStack_e0 = 0;
    lStack_d8 = 0;
    uStack_d0 = 0;
    (**(code **)(*plVar12 + 0x78))(plVar12,param_2,&lStack_e0);
    uStack_f0 = 0;
    if (lStack_d8 - lStack_e0 >> 3 != 0) {
      alStack_c8[0] = 0;
      do {
        uVar13 = uStack_f0;
        lVar2 = *(longlong *)(alStack_c8[0] + lStack_e0);
        if (*(int *)(lVar2 + 0x40) == 3) {
          iStack_f4 = (**(code **)(*plVar12 + 0x28))(plVar12,param_2,lVar2);
          iVar14 = 0;
          uVar13 = uStack_f0;
          iVar5 = iStack_f4;
          if (0 < iStack_f4) {
            do {
              switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar2 + 0x3c) * 4)) {
              case 1:
                lVar3 = *plVar9;
                (**(code **)(*plVar12 + 0x148))(plVar12,param_2,lVar2,iVar14);
                (**(code **)(lVar3 + 0x200))(plVar9,param_1,lVar2);
                iVar5 = iStack_f4;
                break;
              case 2:
                lVar3 = *plVar9;
                (**(code **)(*plVar12 + 0x150))(plVar12,param_2,lVar2,iVar14);
                (**(code **)(lVar3 + 0x208))(plVar9,param_1,lVar2);
                iVar5 = iStack_f4;
                break;
              case 3:
                lVar3 = *plVar9;
                (**(code **)(*plVar12 + 0x158))(plVar12,param_2,lVar2,iVar14);
                (**(code **)(lVar3 + 0x210))(plVar9,param_1,lVar2);
                iVar5 = iStack_f4;
                break;
              case 4:
                lVar3 = *plVar9;
                (**(code **)(*plVar12 + 0x160))(plVar12,param_2,lVar2,iVar14);
                (**(code **)(lVar3 + 0x218))(plVar9,param_1,lVar2);
                iVar5 = iStack_f4;
                break;
              case 5:
                lVar3 = *plVar9;
                uVar16 = (**(code **)(*plVar12 + 0x170))(plVar12,param_2,lVar2);
                (**(code **)(lVar3 + 0x228))(plVar9,param_1,lVar2,uVar16);
                iVar5 = iStack_f4;
                break;
              case 6:
                lVar3 = *plVar9;
                uVar16 = (**(code **)(*plVar12 + 0x168))(plVar12,param_2,lVar2);
                (**(code **)(lVar3 + 0x220))(plVar9,param_1,lVar2,uVar16);
                iVar5 = iStack_f4;
                break;
              case 7:
                lVar3 = *plVar9;
                (**(code **)(*plVar12 + 0x178))(plVar12,param_2,lVar2,iVar14);
                (**(code **)(lVar3 + 0x230))(plVar9,param_1,lVar2);
                iVar5 = iStack_f4;
                break;
              case 8:
                lVar3 = *plVar9;
                (**(code **)(*plVar12 + 0x188))(plVar12,param_2,lVar2,iVar14);
                (**(code **)(lVar3 + 0x240))(plVar9,param_1,lVar2);
                iVar5 = iStack_f4;
                break;
              case 9:
                iStack_108 = iVar14;
                (**(code **)(*plVar12 + 0x180))(plVar12,auStack_b0,param_2,lVar2);
                (**(code **)(*plVar9 + 0x238))(plVar9,param_1,lVar2);
                iVar5 = iStack_f4;
                if (0xf < uStack_98) {
                  func_0x000180745cac(auStack_b0[0]);
                  iVar5 = iStack_f4;
                }
                break;
              case 10:
                plVar10 = (longlong *)(**(code **)(*plVar9 + 0x250))(plVar9,param_1,lVar2,0);
                lVar3 = *plVar10;
                uVar6 = (**(code **)(*plVar12 + 0x198))(plVar12,param_2,lVar2);
                (**(code **)(lVar3 + 0x88))(plVar10,uVar6);
                param_1 = plStack_e8;
                iVar5 = iStack_f4;
              }
              iVar14 = iVar14 + 1;
              uVar13 = uStack_f0;
            } while (iVar14 < iVar5);
          }
        }
        else {
          switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar2 + 0x3c) * 4)) {
          case 1:
            lVar3 = *plVar9;
            (**(code **)(*plVar12 + 0x80))(plVar12,param_2,lVar2);
            (**(code **)(lVar3 + 0xe0))(plVar9,param_1,lVar2);
            break;
          case 2:
            lVar3 = *plVar9;
            (**(code **)(*plVar12 + 0x88))(plVar12,param_2,lVar2);
            (**(code **)(lVar3 + 0xe8))(plVar9,param_1,lVar2);
            break;
          case 3:
            lVar3 = *plVar9;
            (**(code **)(*plVar12 + 0x90))(plVar12,param_2,lVar2);
            (**(code **)(lVar3 + 0xf0))(plVar9,param_1,lVar2);
            break;
          case 4:
            lVar3 = *plVar9;
            (**(code **)(*plVar12 + 0x98))(plVar12,param_2,lVar2);
            (**(code **)(lVar3 + 0xf8))(plVar9,param_1,lVar2);
            break;
          case 5:
            lVar3 = *plVar9;
            uVar16 = (**(code **)(*plVar12 + 0xa8))(plVar12,param_2,lVar2);
            (**(code **)(lVar3 + 0x108))(plVar9,param_1,lVar2,uVar16);
            break;
          case 6:
            lVar3 = *plVar9;
            uVar16 = (**(code **)(*plVar12 + 0xa0))(plVar12,param_2,lVar2);
            (**(code **)(lVar3 + 0x100))(plVar9,param_1,lVar2,uVar16);
            break;
          case 7:
            lVar3 = *plVar9;
            (**(code **)(*plVar12 + 0xb0))(plVar12,param_2,lVar2);
            (**(code **)(lVar3 + 0x110))(plVar9,param_1,lVar2);
            break;
          case 8:
            lVar3 = *plVar9;
            (**(code **)(*plVar12 + 0xc0))(plVar12,param_2,lVar2);
            (**(code **)(lVar3 + 0x120))(plVar9,param_1,lVar2);
            break;
          case 9:
            (**(code **)(*plVar12 + 0xb8))(plVar12,auStack_b0,param_2,lVar2);
            (**(code **)(*plVar9 + 0x118))(plVar9,param_1,lVar2);
            if (0xf < uStack_98) {
              func_0x000180745cac(auStack_b0[0]);
            }
            break;
          case 10:
            plVar10 = (longlong *)(**(code **)(*plVar9 + 0x130))(plVar9,param_1,lVar2,0);
            lVar3 = *plVar10;
            uVar6 = (**(code **)(*plVar12 + 0xd0))(plVar12,param_2,lVar2);
            (**(code **)(lVar3 + 0x88))(plVar10,uVar6);
          }
        }
        uStack_f0 = uVar13 + 1;
        alStack_c8[0] = alStack_c8[0] + 8;
        param_1 = plStack_e8;
      } while ((ulonglong)(longlong)(int)uStack_f0 < (ulonglong)(lStack_d8 - lStack_e0 >> 3));
    }
    uVar6 = (**(code **)(*plVar12 + 8))(plVar12,param_2);
    uVar8 = (**(code **)(*plVar9 + 0x10))(plVar9,param_1);
    FUN_1806f6d10(uVar8,uVar6);
    if (lStack_e0 != 0) {
      func_0x000180745cac();
    }
    FUN_180745b60((ulonglong)puStack_40 ^ (ulonglong)auStack_128);
    return;
  }
  if (plVar12 == param_1) {
    puStack_60 = &UNK_18070ebc5;
    FUN_1806ef600(&UNK_18076dfe0,0x292f);
  }
  iVar5 = (int)plVar12[8];
  if (iVar5 != 0) {
    lVar2 = plVar12[9];
    puStack_60 = &UNK_18070ebe0;
    uVar6 = FUN_1806f55c0(param_1 + 7,iVar5);
    puStack_60 = &UNK_18070ec00;
    FUN_1807060a0(param_1 + 7,uVar6,lVar2 + 8,iVar5);
    *(int *)(param_1 + 8) = (int)param_1[8] + iVar5;
    if (*(int *)param_1[9] < (int)param_1[8]) {
      *(int *)param_1[9] = (int)param_1[8];
    }
  }
  if ((char)plVar12[5] != '\0') {
    if ((*(byte *)(plVar12 + 5) & 1) != 0) {
      lVar2 = plVar12[6];
      *(uint *)(param_1 + 5) = *(uint *)(param_1 + 5) | 1;
      *(int *)(param_1 + 6) = (int)lVar2;
    }
    if ((*(uint *)(plVar12 + 5) >> 1 & 1) != 0) {
      lVar2 = plVar12[10];
      *(uint *)(param_1 + 5) = *(uint *)(param_1 + 5) | 2;
      *(char *)(param_1 + 10) = (char)lVar2;
    }
    if ((*(uint *)(plVar12 + 5) >> 2 & 1) != 0) {
      uVar16 = *(undefined4 *)((longlong)plVar12 + 0x34);
      *(uint *)(param_1 + 5) = *(uint *)(param_1 + 5) | 4;
      *(undefined4 *)((longlong)param_1 + 0x34) = uVar16;
    }
    if ((*(uint *)(plVar12 + 5) >> 3 & 1) != 0) {
      uVar1 = *(undefined1 *)((longlong)plVar12 + 0x51);
      *(uint *)(param_1 + 5) = *(uint *)(param_1 + 5) | 8;
      *(undefined1 *)((longlong)param_1 + 0x51) = uVar1;
    }
    if ((*(uint *)(plVar12 + 5) >> 4 & 1) != 0) {
      uVar1 = *(undefined1 *)((longlong)plVar12 + 0x52);
      *(uint *)(param_1 + 5) = *(uint *)(param_1 + 5) | 0x10;
      *(undefined1 *)((longlong)param_1 + 0x52) = uVar1;
    }
    if ((*(uint *)(plVar12 + 5) >> 5 & 1) != 0) {
      uVar1 = *(undefined1 *)((longlong)plVar12 + 0x53);
      *(uint *)(param_1 + 5) = *(uint *)(param_1 + 5) | 0x20;
      *(undefined1 *)((longlong)param_1 + 0x53) = uVar1;
    }
  }
  puStack_60 = &UNK_18070eca4;
  FUN_1807319d0(param_1 + 1,plVar12 + 1);
  if ((*(byte *)(plVar12 + 4) & 1) != 0) {
    uVar4 = plVar12[4];
    if ((param_1[4] & 1U) == 0) {
      puStack_60 = &UNK_18070ecc9;
      uVar11 = FUN_180571530();
    }
    else {
      uVar11 = param_1[4] & 0xfffffffffffffffe;
    }
    puStack_60 = &UNK_18070ecd4;
    FUN_1806f6d10(uVar11,uVar4 & 0xfffffffffffffffe);
  }
  return;
}

