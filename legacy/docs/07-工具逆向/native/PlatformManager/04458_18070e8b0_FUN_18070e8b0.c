
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18070e8b0(longlong *param_1,longlong *param_2)

{
  longlong lVar1;
  longlong lVar2;
  ulonglong uVar3;
  int iVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  longlong *plVar8;
  longlong *plVar9;
  ulonglong uVar10;
  longlong *plVar11;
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
    puStack_40 = &UNK_18070e8d6;
    FUN_1806ef600(&UNK_18076dfe0,0x2dfa);
  }
  puStack_40 = &UNK_18070e8f6;
  plVar11 = (longlong *)func_0x00018074661c(param_2,0,0x18085abb0,0x18085a030);
  if (plVar11 == (longlong *)0x0) {
    uStack_b8 = 0xfffffffffffffffe;
    puStack_40 = (undefined *)(_DAT_1808559e0 ^ (ulonglong)auStack_128);
    uStack_f0 = 0;
    bVar14 = param_2 == param_1;
    plStack_e8 = param_1;
    if (bVar14) {
      auStack_f8[0] = 0;
      uVar5 = func_0x0001806e5510(auStack_b0,3,&UNK_1807698f0,0x37);
      uStack_f0 = 1;
      uVar5 = FUN_1806e5700(uVar5,&UNK_180769938);
      func_0x0001806e5630(auStack_f8,uVar5);
    }
    uVar12 = (uint)bVar14;
    if (bVar14) {
      uVar12 = 0;
      FUN_1806e55d0(auStack_b0);
    }
    plVar11 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,alStack_c8);
    lVar1 = *plVar11;
    plVar11 = (longlong *)(**(code **)(*param_1 + 0xb0))(param_1,auStack_b0);
    if (*plVar11 != lVar1) {
      auStack_f8[0] = 0;
      uVar6 = func_0x0001806e5510(auStack_78,3,&UNK_1807698f0,0x3a);
      uVar12 = uVar12 | 2;
      uStack_f0 = uVar12;
      plVar11 = (longlong *)(**(code **)(*plStack_e8 + 0xb0))(plStack_e8,auStack_b0);
      uVar5 = *(undefined8 *)(*plVar11 + 8);
      uVar7 = *(undefined8 *)(lVar1 + 8);
      uVar6 = FUN_1806e5700(uVar6,&UNK_180769958);
      uVar6 = FUN_1806e5700(uVar6,&UNK_180769990);
      uVar6 = FUN_1806e5700(uVar6,&UNK_1807699c0);
      uVar7 = FUN_1806e5640(uVar6,uVar7);
      uVar7 = FUN_1806e5700(uVar7,&UNK_1807e4364);
      uVar5 = FUN_1806e5640(uVar7,uVar5);
      uVar5 = FUN_1806e5700(uVar5,&UNK_180765800);
      func_0x0001806e5630(auStack_f8,uVar5);
      param_1 = plStack_e8;
    }
    if ((uVar12 & 2) != 0) {
      FUN_1806e55d0(auStack_78);
    }
    plVar11 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
    plVar8 = (longlong *)(**(code **)(*param_1 + 0xa8))(param_1);
    lStack_e0 = 0;
    lStack_d8 = 0;
    uStack_d0 = 0;
    (**(code **)(*plVar11 + 0x78))(plVar11,param_2,&lStack_e0);
    uStack_f0 = 0;
    if (lStack_d8 - lStack_e0 >> 3 != 0) {
      alStack_c8[0] = 0;
      do {
        uVar12 = uStack_f0;
        lVar1 = *(longlong *)(alStack_c8[0] + lStack_e0);
        if (*(int *)(lVar1 + 0x40) == 3) {
          iStack_f4 = (**(code **)(*plVar11 + 0x28))(plVar11,param_2,lVar1);
          iVar13 = 0;
          uVar12 = uStack_f0;
          iVar4 = iStack_f4;
          if (0 < iStack_f4) {
            do {
              switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar1 + 0x3c) * 4)) {
              case 1:
                lVar2 = *plVar8;
                (**(code **)(*plVar11 + 0x148))(plVar11,param_2,lVar1,iVar13);
                (**(code **)(lVar2 + 0x200))(plVar8,param_1,lVar1);
                iVar4 = iStack_f4;
                break;
              case 2:
                lVar2 = *plVar8;
                (**(code **)(*plVar11 + 0x150))(plVar11,param_2,lVar1,iVar13);
                (**(code **)(lVar2 + 0x208))(plVar8,param_1,lVar1);
                iVar4 = iStack_f4;
                break;
              case 3:
                lVar2 = *plVar8;
                (**(code **)(*plVar11 + 0x158))(plVar11,param_2,lVar1,iVar13);
                (**(code **)(lVar2 + 0x210))(plVar8,param_1,lVar1);
                iVar4 = iStack_f4;
                break;
              case 4:
                lVar2 = *plVar8;
                (**(code **)(*plVar11 + 0x160))(plVar11,param_2,lVar1,iVar13);
                (**(code **)(lVar2 + 0x218))(plVar8,param_1,lVar1);
                iVar4 = iStack_f4;
                break;
              case 5:
                lVar2 = *plVar8;
                uVar15 = (**(code **)(*plVar11 + 0x170))(plVar11,param_2,lVar1);
                (**(code **)(lVar2 + 0x228))(plVar8,param_1,lVar1,uVar15);
                iVar4 = iStack_f4;
                break;
              case 6:
                lVar2 = *plVar8;
                uVar15 = (**(code **)(*plVar11 + 0x168))(plVar11,param_2,lVar1);
                (**(code **)(lVar2 + 0x220))(plVar8,param_1,lVar1,uVar15);
                iVar4 = iStack_f4;
                break;
              case 7:
                lVar2 = *plVar8;
                (**(code **)(*plVar11 + 0x178))(plVar11,param_2,lVar1,iVar13);
                (**(code **)(lVar2 + 0x230))(plVar8,param_1,lVar1);
                iVar4 = iStack_f4;
                break;
              case 8:
                lVar2 = *plVar8;
                (**(code **)(*plVar11 + 0x188))(plVar11,param_2,lVar1,iVar13);
                (**(code **)(lVar2 + 0x240))(plVar8,param_1,lVar1);
                iVar4 = iStack_f4;
                break;
              case 9:
                iStack_108 = iVar13;
                (**(code **)(*plVar11 + 0x180))(plVar11,auStack_b0,param_2,lVar1);
                (**(code **)(*plVar8 + 0x238))(plVar8,param_1,lVar1);
                iVar4 = iStack_f4;
                if (0xf < uStack_98) {
                  func_0x000180745cac(auStack_b0[0]);
                  iVar4 = iStack_f4;
                }
                break;
              case 10:
                plVar9 = (longlong *)(**(code **)(*plVar8 + 0x250))(plVar8,param_1,lVar1,0);
                lVar2 = *plVar9;
                uVar5 = (**(code **)(*plVar11 + 0x198))(plVar11,param_2,lVar1);
                (**(code **)(lVar2 + 0x88))(plVar9,uVar5);
                param_1 = plStack_e8;
                iVar4 = iStack_f4;
              }
              iVar13 = iVar13 + 1;
              uVar12 = uStack_f0;
            } while (iVar13 < iVar4);
          }
        }
        else {
          switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar1 + 0x3c) * 4)) {
          case 1:
            lVar2 = *plVar8;
            (**(code **)(*plVar11 + 0x80))(plVar11,param_2,lVar1);
            (**(code **)(lVar2 + 0xe0))(plVar8,param_1,lVar1);
            break;
          case 2:
            lVar2 = *plVar8;
            (**(code **)(*plVar11 + 0x88))(plVar11,param_2,lVar1);
            (**(code **)(lVar2 + 0xe8))(plVar8,param_1,lVar1);
            break;
          case 3:
            lVar2 = *plVar8;
            (**(code **)(*plVar11 + 0x90))(plVar11,param_2,lVar1);
            (**(code **)(lVar2 + 0xf0))(plVar8,param_1,lVar1);
            break;
          case 4:
            lVar2 = *plVar8;
            (**(code **)(*plVar11 + 0x98))(plVar11,param_2,lVar1);
            (**(code **)(lVar2 + 0xf8))(plVar8,param_1,lVar1);
            break;
          case 5:
            lVar2 = *plVar8;
            uVar15 = (**(code **)(*plVar11 + 0xa8))(plVar11,param_2,lVar1);
            (**(code **)(lVar2 + 0x108))(plVar8,param_1,lVar1,uVar15);
            break;
          case 6:
            lVar2 = *plVar8;
            uVar15 = (**(code **)(*plVar11 + 0xa0))(plVar11,param_2,lVar1);
            (**(code **)(lVar2 + 0x100))(plVar8,param_1,lVar1,uVar15);
            break;
          case 7:
            lVar2 = *plVar8;
            (**(code **)(*plVar11 + 0xb0))(plVar11,param_2,lVar1);
            (**(code **)(lVar2 + 0x110))(plVar8,param_1,lVar1);
            break;
          case 8:
            lVar2 = *plVar8;
            (**(code **)(*plVar11 + 0xc0))(plVar11,param_2,lVar1);
            (**(code **)(lVar2 + 0x120))(plVar8,param_1,lVar1);
            break;
          case 9:
            (**(code **)(*plVar11 + 0xb8))(plVar11,auStack_b0,param_2,lVar1);
            (**(code **)(*plVar8 + 0x118))(plVar8,param_1,lVar1);
            if (0xf < uStack_98) {
              func_0x000180745cac(auStack_b0[0]);
            }
            break;
          case 10:
            plVar9 = (longlong *)(**(code **)(*plVar8 + 0x130))(plVar8,param_1,lVar1,0);
            lVar2 = *plVar9;
            uVar5 = (**(code **)(*plVar11 + 0xd0))(plVar11,param_2,lVar1);
            (**(code **)(lVar2 + 0x88))(plVar9,uVar5);
          }
        }
        uStack_f0 = uVar12 + 1;
        alStack_c8[0] = alStack_c8[0] + 8;
        param_1 = plStack_e8;
      } while ((ulonglong)(longlong)(int)uStack_f0 < (ulonglong)(lStack_d8 - lStack_e0 >> 3));
    }
    uVar5 = (**(code **)(*plVar11 + 8))(plVar11,param_2);
    uVar7 = (**(code **)(*plVar8 + 0x10))(plVar8,param_1);
    FUN_1806f6d10(uVar7,uVar5);
    if (lStack_e0 != 0) {
      func_0x000180745cac();
    }
    FUN_180745b60((ulonglong)puStack_40 ^ (ulonglong)auStack_128);
    return;
  }
  if (plVar11 == param_1) {
    puStack_60 = &UNK_18070e7f5;
    FUN_1806ef600(&UNK_18076dfe0,0x2e0b);
  }
  iVar4 = (int)plVar11[7];
  if (iVar4 != 0) {
    lVar1 = plVar11[8];
    puStack_60 = &UNK_18070e810;
    uVar5 = FUN_1806f55c0(param_1 + 6,iVar4);
    puStack_60 = &UNK_18070e830;
    FUN_1807060a0(param_1 + 6,uVar5,lVar1 + 8,iVar4);
    *(int *)(param_1 + 7) = (int)param_1[7] + iVar4;
    if (*(int *)param_1[8] < (int)param_1[7]) {
      *(int *)param_1[8] = (int)param_1[7];
    }
  }
  if (((char)plVar11[5] != '\0') && ((*(byte *)(plVar11 + 5) & 1) != 0)) {
    lVar1 = plVar11[9];
    *(uint *)(param_1 + 5) = *(uint *)(param_1 + 5) | 1;
    *(char *)(param_1 + 9) = (char)lVar1;
  }
  puStack_60 = &UNK_18070e86e;
  FUN_1807319d0(param_1 + 1,plVar11 + 1);
  if ((*(byte *)(plVar11 + 4) & 1) != 0) {
    uVar3 = plVar11[4];
    if ((param_1[4] & 1U) == 0) {
      puStack_60 = &UNK_18070e893;
      uVar10 = FUN_180571530();
    }
    else {
      uVar10 = param_1[4] & 0xfffffffffffffffe;
    }
    puStack_60 = &UNK_18070e89e;
    FUN_1806f6d10(uVar10,uVar3 & 0xfffffffffffffffe);
  }
  return;
}

