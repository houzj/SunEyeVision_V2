
void FUN_180587150(ulonglong *param_1,ulonglong *param_2)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  uint uVar5;
  undefined8 uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  undefined8 *puVar10;
  ulonglong uVar11;
  int iVar12;
  
  if (*param_1 == 0) {
    if ((*param_2 & 0x8000000000000000) == 0) {
      uVar5 = 0xf;
    }
    else {
      uVar5 = (uint)*param_2;
    }
    uVar6 = SUB168(ZEXT816(0x28) * ZEXT416(uVar5),0);
    if (SUB168(ZEXT816(0x28) * ZEXT416(uVar5),8) != 0) {
      uVar6 = 0xffffffffffffffff;
    }
    uVar7 = func_0x000180745af4(uVar6);
    uVar11 = 0;
    uVar8 = uVar11;
    if ((uVar7 != 0) && (iVar12 = uVar5 - 1, uVar8 = uVar7, -1 < iVar12)) {
      puVar10 = (undefined8 *)(uVar7 + 8);
      do {
        iVar12 = iVar12 + -1;
        puVar10[-1] = 0;
        *puVar10 = 0;
        *(undefined4 *)(puVar10 + 1) = 0;
        *(undefined4 *)(puVar10 + 3) = 0;
        puVar10 = puVar10 + 5;
      } while (-1 < iVar12);
    }
    *param_1 = uVar8;
    uVar8 = uVar11;
    if ((*param_2 & 0x8000000000000000) == 0) {
      while( true ) {
        iVar12 = (int)((0xfL << ((byte)uVar8 & 0x3f) & *param_2) >> ((byte)uVar8 & 0x3f));
        if (iVar12 == 0) break;
        if (iVar12 == 1) {
          puVar1 = *(undefined8 **)(param_2[1] + uVar11 * 0x10);
          uVar2 = puVar1[1];
          uVar3 = puVar1[2];
          uVar4 = puVar1[3];
          uVar6 = puVar1[4];
          uVar9 = (ulonglong)(uint)param_1[1];
          uVar7 = *param_1;
          puVar10 = (undefined8 *)(uVar7 + uVar9 * 0x28);
          *puVar10 = *puVar1;
          puVar10[1] = uVar2;
          puVar10 = (undefined8 *)(uVar7 + 0x10 + uVar9 * 0x28);
          *puVar10 = uVar3;
          puVar10[1] = uVar4;
          *(undefined8 *)(uVar7 + 0x20 + uVar9 * 0x28) = uVar6;
          *(int *)(param_1 + 1) = (int)param_1[1] + 1;
        }
        uVar11 = (ulonglong)((int)uVar11 + 1);
        uVar8 = (ulonglong)((int)uVar8 + 4);
      }
    }
    else {
      while( true ) {
        iVar12 = *(int *)(param_2[1] + 0x10 + uVar11 * 0x18);
        if (iVar12 == 0) break;
        if (iVar12 == 1) {
          puVar1 = *(undefined8 **)(param_2[1] + uVar11 * 0x18);
          uVar2 = puVar1[1];
          uVar3 = puVar1[2];
          uVar4 = puVar1[3];
          uVar6 = puVar1[4];
          uVar7 = (ulonglong)(uint)param_1[1];
          uVar8 = *param_1;
          puVar10 = (undefined8 *)(uVar8 + uVar7 * 0x28);
          *puVar10 = *puVar1;
          puVar10[1] = uVar2;
          puVar10 = (undefined8 *)(uVar8 + 0x10 + uVar7 * 0x28);
          *puVar10 = uVar3;
          puVar10[1] = uVar4;
          *(undefined8 *)(uVar8 + 0x20 + uVar7 * 0x28) = uVar6;
          *(int *)(param_1 + 1) = (int)param_1[1] + 1;
        }
        uVar11 = (ulonglong)((int)uVar11 + 1);
      }
    }
  }
  return;
}

