
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180574bc0(longlong *param_1,longlong *param_2)

{
  ulonglong uVar1;
  longlong lVar2;
  int iVar3;
  longlong *plVar4;
  ulonglong uVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  undefined8 uVar8;
  longlong *plVar9;
  longlong *plVar10;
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
  undefined1 auStack_78 [56];
  undefined *puStack_40;
  
  if (param_2 == param_1) {
    puStack_40 = &UNK_180574be6;
    FUN_1806ef600(&UNK_1807c5460,0x928);
  }
  puStack_40 = &UNK_180574c06;
  plVar4 = (longlong *)func_0x00018074661c(param_2,0,0x18085abb0,0x18085ab48);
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
    lVar11 = *plVar4;
    plVar4 = (longlong *)(**(code **)(*param_1 + 0xb0))(param_1,auStack_b0);
    if (*plVar4 != lVar11) {
      auStack_f8[0] = 0;
      uVar7 = func_0x0001806e5510(auStack_78,3,&UNK_1807698f0,0x3a);
      uVar12 = uVar12 | 2;
      uStack_f0 = uVar12;
      plVar4 = (longlong *)(**(code **)(*plStack_e8 + 0xb0))(plStack_e8,auStack_b0);
      uVar6 = *(undefined8 *)(*plVar4 + 8);
      uVar8 = *(undefined8 *)(lVar11 + 8);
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
        lVar11 = *(longlong *)(alStack_c8[0] + lStack_e0);
        if (*(int *)(lVar11 + 0x40) == 3) {
          iStack_f4 = (**(code **)(*plVar4 + 0x28))(plVar4,param_2,lVar11);
          iVar13 = 0;
          uVar12 = uStack_f0;
          iVar3 = iStack_f4;
          if (0 < iStack_f4) {
            do {
              switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar11 + 0x3c) * 4)) {
              case 1:
                lVar2 = *plVar9;
                (**(code **)(*plVar4 + 0x148))(plVar4,param_2,lVar11,iVar13);
                (**(code **)(lVar2 + 0x200))(plVar9,param_1,lVar11);
                iVar3 = iStack_f4;
                break;
              case 2:
                lVar2 = *plVar9;
                (**(code **)(*plVar4 + 0x150))(plVar4,param_2,lVar11,iVar13);
                (**(code **)(lVar2 + 0x208))(plVar9,param_1,lVar11);
                iVar3 = iStack_f4;
                break;
              case 3:
                lVar2 = *plVar9;
                (**(code **)(*plVar4 + 0x158))(plVar4,param_2,lVar11,iVar13);
                (**(code **)(lVar2 + 0x210))(plVar9,param_1,lVar11);
                iVar3 = iStack_f4;
                break;
              case 4:
                lVar2 = *plVar9;
                (**(code **)(*plVar4 + 0x160))(plVar4,param_2,lVar11,iVar13);
                (**(code **)(lVar2 + 0x218))(plVar9,param_1,lVar11);
                iVar3 = iStack_f4;
                break;
              case 5:
                lVar2 = *plVar9;
                uVar15 = (**(code **)(*plVar4 + 0x170))(plVar4,param_2,lVar11);
                (**(code **)(lVar2 + 0x228))(plVar9,param_1,lVar11,uVar15);
                iVar3 = iStack_f4;
                break;
              case 6:
                lVar2 = *plVar9;
                uVar15 = (**(code **)(*plVar4 + 0x168))(plVar4,param_2,lVar11);
                (**(code **)(lVar2 + 0x220))(plVar9,param_1,lVar11,uVar15);
                iVar3 = iStack_f4;
                break;
              case 7:
                lVar2 = *plVar9;
                (**(code **)(*plVar4 + 0x178))(plVar4,param_2,lVar11,iVar13);
                (**(code **)(lVar2 + 0x230))(plVar9,param_1,lVar11);
                iVar3 = iStack_f4;
                break;
              case 8:
                lVar2 = *plVar9;
                (**(code **)(*plVar4 + 0x188))(plVar4,param_2,lVar11,iVar13);
                (**(code **)(lVar2 + 0x240))(plVar9,param_1,lVar11);
                iVar3 = iStack_f4;
                break;
              case 9:
                iStack_108 = iVar13;
                (**(code **)(*plVar4 + 0x180))(plVar4,auStack_b0,param_2,lVar11);
                (**(code **)(*plVar9 + 0x238))(plVar9,param_1,lVar11);
                iVar3 = iStack_f4;
                if (0xf < uStack_98) {
                  func_0x000180745cac(auStack_b0[0]);
                  iVar3 = iStack_f4;
                }
                break;
              case 10:
                plVar10 = (longlong *)(**(code **)(*plVar9 + 0x250))(plVar9,param_1,lVar11,0);
                lVar2 = *plVar10;
                uVar6 = (**(code **)(*plVar4 + 0x198))(plVar4,param_2,lVar11);
                (**(code **)(lVar2 + 0x88))(plVar10,uVar6);
                param_1 = plStack_e8;
                iVar3 = iStack_f4;
              }
              iVar13 = iVar13 + 1;
              uVar12 = uStack_f0;
            } while (iVar13 < iVar3);
          }
        }
        else {
          switch(*(undefined4 *)(&UNK_180762cf0 + (longlong)*(int *)(lVar11 + 0x3c) * 4)) {
          case 1:
            lVar2 = *plVar9;
            (**(code **)(*plVar4 + 0x80))(plVar4,param_2,lVar11);
            (**(code **)(lVar2 + 0xe0))(plVar9,param_1,lVar11);
            break;
          case 2:
            lVar2 = *plVar9;
            (**(code **)(*plVar4 + 0x88))(plVar4,param_2,lVar11);
            (**(code **)(lVar2 + 0xe8))(plVar9,param_1,lVar11);
            break;
          case 3:
            lVar2 = *plVar9;
            (**(code **)(*plVar4 + 0x90))(plVar4,param_2,lVar11);
            (**(code **)(lVar2 + 0xf0))(plVar9,param_1,lVar11);
            break;
          case 4:
            lVar2 = *plVar9;
            (**(code **)(*plVar4 + 0x98))(plVar4,param_2,lVar11);
            (**(code **)(lVar2 + 0xf8))(plVar9,param_1,lVar11);
            break;
          case 5:
            lVar2 = *plVar9;
            uVar15 = (**(code **)(*plVar4 + 0xa8))(plVar4,param_2,lVar11);
            (**(code **)(lVar2 + 0x108))(plVar9,param_1,lVar11,uVar15);
            break;
          case 6:
            lVar2 = *plVar9;
            uVar15 = (**(code **)(*plVar4 + 0xa0))(plVar4,param_2,lVar11);
            (**(code **)(lVar2 + 0x100))(plVar9,param_1,lVar11,uVar15);
            break;
          case 7:
            lVar2 = *plVar9;
            (**(code **)(*plVar4 + 0xb0))(plVar4,param_2,lVar11);
            (**(code **)(lVar2 + 0x110))(plVar9,param_1,lVar11);
            break;
          case 8:
            lVar2 = *plVar9;
            (**(code **)(*plVar4 + 0xc0))(plVar4,param_2,lVar11);
            (**(code **)(lVar2 + 0x120))(plVar9,param_1,lVar11);
            break;
          case 9:
            (**(code **)(*plVar4 + 0xb8))(plVar4,auStack_b0,param_2,lVar11);
            (**(code **)(*plVar9 + 0x118))(plVar9,param_1,lVar11);
            if (0xf < uStack_98) {
              func_0x000180745cac(auStack_b0[0]);
            }
            break;
          case 10:
            plVar10 = (longlong *)(**(code **)(*plVar9 + 0x130))(plVar9,param_1,lVar11,0);
            lVar2 = *plVar10;
            uVar6 = (**(code **)(*plVar4 + 0xd0))(plVar4,param_2,lVar11);
            (**(code **)(lVar2 + 0x88))(plVar10,uVar6);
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
    FUN_1806ef600(&UNK_1807c5460,0x939);
  }
  if ((char)plVar4[2] != '\0') {
    if ((*(byte *)(plVar4 + 2) & 1) != 0) {
      lVar11 = plVar4[3];
      *(uint *)(param_1 + 2) = *(uint *)(param_1 + 2) | 1;
      *(int *)(param_1 + 3) = (int)lVar11;
    }
    if ((*(uint *)(plVar4 + 2) >> 1 & 1) != 0) {
      uVar15 = *(undefined4 *)((longlong)plVar4 + 0x1c);
      *(uint *)(param_1 + 2) = *(uint *)(param_1 + 2) | 2;
      *(undefined4 *)((longlong)param_1 + 0x1c) = uVar15;
    }
    if ((*(uint *)(plVar4 + 2) >> 2 & 1) != 0) {
      *(uint *)(param_1 + 2) = *(uint *)(param_1 + 2) | 4;
      FUN_1806e6190(param_1 + 4,uRam000000018085ce30,plVar4[4]);
    }
    if ((*(uint *)(plVar4 + 2) >> 3 & 1) != 0) {
      *(uint *)(param_1 + 2) = *(uint *)(param_1 + 2) | 8;
      FUN_1806e6190(param_1 + 5,uRam000000018085ce30,plVar4[5]);
    }
    if ((*(uint *)(plVar4 + 2) >> 4 & 1) != 0) {
      *(uint *)(param_1 + 2) = *(uint *)(param_1 + 2) | 0x10;
      FUN_1806e6190(param_1 + 6,uRam000000018085ce30,plVar4[6]);
    }
    if ((*(uint *)(plVar4 + 2) >> 5 & 1) != 0) {
      lVar11 = plVar4[8];
      *(uint *)(param_1 + 2) = *(uint *)(param_1 + 2) | 0x20;
      *(int *)(param_1 + 8) = (int)lVar11;
    }
    if ((*(uint *)(plVar4 + 2) >> 6 & 1) != 0) {
      lVar11 = plVar4[7];
      if (lVar11 == 0) {
        lVar11 = *(longlong *)(lRam0000000180879180 + 0x38);
      }
      uVar6 = FUN_180571710(param_1);
      FUN_180573210(uVar6,lVar11);
    }
  }
  if ((*(byte *)(plVar4 + 1) & 1) != 0) {
    uVar1 = plVar4[1];
    if ((param_1[1] & 1U) == 0) {
      uVar5 = FUN_180571530();
    }
    else {
      uVar5 = param_1[1] & 0xfffffffffffffffe;
    }
    FUN_1806f6d10(uVar5,uVar1 & 0xfffffffffffffffe);
  }
  return;
}

