
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f2f90(longlong param_1,longlong *param_2,longlong param_3)

{
  int iVar1;
  byte *pbVar2;
  char cVar3;
  undefined1 uVar4;
  int iVar5;
  undefined4 uVar6;
  longlong *plVar7;
  ulonglong uVar8;
  longlong lVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  byte *pbVar12;
  undefined8 *puVar13;
  uint uVar14;
  undefined1 auStack_a8 [32];
  undefined1 *puStack_88;
  int iStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  undefined8 uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  plVar7 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  if ((((*(char *)(param_1 + 0x44) == '\0') ||
       (*(char *)(*(longlong *)(*(longlong *)(param_1 + 0x50) + 0x20) + 0x48) == '\0')) ||
      (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_1 + 0x3c) * 4) != 10)) ||
     (*(int *)(param_1 + 0x40) == 3)) {
    if (*(int *)(param_1 + 0x40) == 3) {
      iVar5 = (**(code **)(*plVar7 + 0x28))();
    }
    else {
      cVar3 = (**(code **)(*plVar7 + 0x20))(plVar7,param_2,param_1);
      iVar5 = 0;
      if (cVar3 != '\0') {
        iVar5 = 1;
      }
    }
    iStack_78 = iVar5;
    cVar3 = func_0x0001806e38b0(param_1);
    if ((cVar3 != '\0') && (0 < iVar5)) {
      uVar14 = *(int *)(param_1 + 0x38) * 8 | 2;
      uVar8 = (ulonglong)uVar14;
      if (*(int *)(param_3 + 0x10) < 5) {
        FUN_1806f8c00(param_3);
      }
      else {
        pbVar2 = *(byte **)(param_3 + 8);
        pbVar12 = pbVar2;
        while (0x7f < uVar14) {
          *pbVar12 = (byte)uVar8 | 0x80;
          uVar8 = uVar8 >> 7;
          pbVar12 = pbVar12 + 1;
          uVar14 = (uint)uVar8;
        }
        *pbVar12 = (byte)uVar8;
        iVar5 = ((int)pbVar12 + 1) - (int)pbVar2;
        *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar5;
        *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar5;
      }
      uVar8 = FUN_1806f13a0(param_1,param_2);
      uVar14 = (uint)uVar8;
      if (*(int *)(param_3 + 0x10) < 5) {
        FUN_1806f8c00(param_3,uVar8 & 0xffffffff);
      }
      else {
        pbVar2 = *(byte **)(param_3 + 8);
        pbVar12 = pbVar2;
        while (0x7f < uVar14) {
          *pbVar12 = (byte)uVar8 | 0x80;
          uVar8 = uVar8 >> 7 & 0x1ffffff;
          pbVar12 = pbVar12 + 1;
          uVar14 = (uint)uVar8;
        }
        *pbVar12 = (byte)uVar8;
        iVar5 = ((int)pbVar12 + 1) - (int)pbVar2;
        *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar5;
        *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar5;
      }
    }
    iVar5 = 0;
    if (0 < iStack_78) {
      do {
        switch(*(undefined4 *)(param_1 + 0x3c)) {
        case 1:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar10 = (**(code **)(*plVar7 + 0x170))();
          }
          else {
            uVar10 = (**(code **)(*plVar7 + 0xa8))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_1806f0090(*(undefined4 *)(param_1 + 0x38),(int)uVar10,param_3);
          }
          else {
            uStack_70 = uVar10;
            FUN_1806f8a60(param_3,uVar10);
          }
          break;
        case 2:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar6 = (**(code **)(*plVar7 + 0x168))();
          }
          else {
            uVar6 = (**(code **)(*plVar7 + 0xa0))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_1806f0280(*(undefined4 *)(param_1 + 0x38),uVar6,param_3);
          }
          else {
            uStack_70 = CONCAT44(uStack_70._4_4_,uVar6);
            FUN_1806f8a10(param_3,uVar6);
          }
          break;
        case 3:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar10 = (**(code **)(*plVar7 + 0x150))();
          }
          else {
            uVar10 = (**(code **)(*plVar7 + 0x88))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_1806f04d0(*(undefined4 *)(param_1 + 0x38),uVar10,param_3);
          }
          else {
            FUN_1806f8c70(param_3);
          }
          break;
        case 4:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar10 = (**(code **)(*plVar7 + 0x160))();
          }
          else {
            uVar10 = (**(code **)(*plVar7 + 0x98))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_1806f04d0(*(undefined4 *)(param_1 + 0x38),uVar10,param_3);
          }
          else {
            FUN_1806f8c70(param_3);
          }
          break;
        case 5:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar6 = (**(code **)(*plVar7 + 0x148))();
          }
          else {
            uVar6 = (**(code **)(*plVar7 + 0x80))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_1806f03f0(*(undefined4 *)(param_1 + 0x38),uVar6,param_3);
          }
          else {
            func_0x0001806f0110(uVar6,param_3);
          }
          break;
        case 6:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar10 = (**(code **)(*plVar7 + 0x160))();
          }
          else {
            uVar10 = (**(code **)(*plVar7 + 0x98))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_1806f0200(*(undefined4 *)(param_1 + 0x38),uVar10,param_3);
          }
          else {
            FUN_1806f8a60(param_3);
          }
          break;
        case 7:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar6 = (**(code **)(*plVar7 + 0x158))();
          }
          else {
            uVar6 = (**(code **)(*plVar7 + 0x90))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_1806f0180(*(undefined4 *)(param_1 + 0x38),uVar6,param_3);
          }
          else {
            FUN_1806f8a10(param_3);
          }
          break;
        case 8:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar4 = (**(code **)(*plVar7 + 0x178))();
          }
          else {
            uVar4 = (**(code **)(*plVar7 + 0xb0))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_1806efc80(*(undefined4 *)(param_1 + 0x38),uVar4,param_3);
          }
          else {
            func_0x0001806efd50(uVar4,param_3);
          }
          break;
        case 9:
          iVar1 = *(int *)(*(longlong *)(param_1 + 0x30) + 0x7c);
          uStack_48 = 0xf;
          uStack_50 = 0;
          uStack_60 = 0;
          if (*(int *)(param_1 + 0x40) == 3) {
            puStack_88 = &uStack_60;
            puVar11 = (undefined8 *)(**(code **)(*plVar7 + 0x1a0))(plVar7);
          }
          else {
            puVar11 = (undefined8 *)(**(code **)(*plVar7 + 0xd8))(plVar7,param_2,param_1);
          }
          if (iVar1 == 3) {
            puVar13 = puVar11;
            if (0xf < (ulonglong)puVar11[3]) {
              puVar13 = (undefined8 *)*puVar11;
            }
            FUN_1806efab0(puVar13,*(undefined4 *)(puVar11 + 2),1);
          }
          FUN_1806f0930(*(undefined4 *)(param_1 + 0x38),puVar11,param_3);
          if (0xf < uStack_48) {
            func_0x000180745cac(CONCAT71(uStack_5f,uStack_60));
          }
          break;
        case 10:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar10 = (**(code **)(*plVar7 + 0x198))();
          }
          else {
            uVar10 = (**(code **)(*plVar7 + 0xd0))(plVar7,param_2,param_1);
          }
          FUN_1806f0300(*(undefined4 *)(param_1 + 0x38),uVar10,param_3);
          break;
        case 0xb:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar10 = (**(code **)(*plVar7 + 0x198))();
          }
          else {
            uVar10 = (**(code **)(*plVar7 + 0xd0))(plVar7,param_2,param_1,0);
          }
          FUN_1806f0550(*(undefined4 *)(param_1 + 0x38),uVar10,param_3);
          break;
        case 0xc:
          uStack_48 = 0xf;
          uStack_50 = 0;
          uStack_60 = 0;
          if (*(int *)(param_1 + 0x40) == 3) {
            puStack_88 = &uStack_60;
            uVar10 = (**(code **)(*plVar7 + 0x1a0))(plVar7,param_2,param_1,iVar5);
          }
          else {
            uVar10 = (**(code **)(*plVar7 + 0xd8))(plVar7,param_2,param_1,&uStack_60);
          }
          FUN_1806efdb0(*(undefined4 *)(param_1 + 0x38),uVar10,param_3);
          if (0xf < uStack_48) {
            func_0x000180745cac(CONCAT71(uStack_5f,uStack_60));
          }
          break;
        case 0xd:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar6 = (**(code **)(*plVar7 + 0x158))(plVar7,param_2,param_1,iVar5);
          }
          else {
            uVar6 = (**(code **)(*plVar7 + 0x90))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_1806f0c70(*(undefined4 *)(param_1 + 0x38),uVar6,param_3);
          }
          else {
            func_0x0001806f0d40(uVar6,param_3);
          }
          break;
        case 0xe:
          if (*(int *)(param_1 + 0x40) == 3) {
            lVar9 = (**(code **)(*plVar7 + 0x188))(plVar7,param_2,param_1,iVar5);
          }
          else {
            lVar9 = (**(code **)(*plVar7 + 0xc0))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_1806f03f0(*(undefined4 *)(param_1 + 0x38),*(undefined4 *)(lVar9 + 0x10),param_3);
          }
          else {
            func_0x0001806f0110(*(undefined4 *)(lVar9 + 0x10),param_3);
          }
          break;
        case 0xf:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar6 = (**(code **)(*plVar7 + 0x148))(plVar7,param_2,param_1,iVar5);
          }
          else {
            uVar6 = (**(code **)(*plVar7 + 0x80))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_1806f0180(*(undefined4 *)(param_1 + 0x38),uVar6,param_3);
          }
          else {
            FUN_1806f8a10(param_3);
          }
          break;
        case 0x10:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar10 = (**(code **)(*plVar7 + 0x150))(plVar7,param_2,param_1,iVar5);
          }
          else {
            uVar10 = (**(code **)(*plVar7 + 0x88))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_1806f0200(*(undefined4 *)(param_1 + 0x38),uVar10,param_3);
          }
          else {
            FUN_1806f8a60(param_3);
          }
          break;
        case 0x11:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar6 = (**(code **)(*plVar7 + 0x148))(plVar7,param_2,param_1,iVar5);
          }
          else {
            uVar6 = (**(code **)(*plVar7 + 0x80))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_1806f0760(*(undefined4 *)(param_1 + 0x38),uVar6,param_3);
          }
          else {
            func_0x0001806f0830(uVar6,param_3);
          }
          break;
        case 0x12:
          if (*(int *)(param_1 + 0x40) == 3) {
            lVar9 = (**(code **)(*plVar7 + 0x150))(plVar7,param_2,param_1,iVar5);
          }
          else {
            lVar9 = (**(code **)(*plVar7 + 0x88))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_1806f08a0(*(undefined4 *)(param_1 + 0x38),lVar9,param_3);
          }
          else {
            FUN_1806f8c70(param_3,lVar9 >> 0x3f ^ lVar9 * 2);
          }
        }
        iVar5 = iVar5 + 1;
      } while (iVar5 < iStack_78);
    }
  }
  else {
    FUN_1806f3770(param_1,param_2,param_3);
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_a8);
  return;
}

