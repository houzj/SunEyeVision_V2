
void FUN_1800178e0(longlong *param_1,ulonglong *param_2)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  longlong lVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  uint uVar7;
  __uint64 _Var8;
  void *pvVar9;
  void *pvVar10;
  ulonglong uVar11;
  undefined8 *puVar12;
  void *pvVar13;
  int iVar14;
  
  if (*param_1 == 0) {
    if ((*param_2 & 0x8000000000000000) == 0) {
      uVar7 = 0xf;
    }
    else {
      uVar7 = (uint)*param_2;
    }
    _Var8 = SUB168(ZEXT816(0x28) * ZEXT416(uVar7),0);
    if (SUB168(ZEXT816(0x28) * ZEXT416(uVar7),8) != 0) {
      _Var8 = 0xffffffffffffffff;
    }
    pvVar9 = operator_new(_Var8);
    pvVar13 = (void *)0x0;
    pvVar10 = pvVar13;
    if ((pvVar9 != (void *)0x0) && (iVar14 = uVar7 - 1, pvVar10 = pvVar9, -1 < iVar14)) {
      puVar12 = (undefined8 *)((longlong)pvVar9 + 8);
      do {
        iVar14 = iVar14 + -1;
        puVar12[-1] = 0;
        *puVar12 = 0;
        *(undefined4 *)(puVar12 + 1) = 0;
        *(undefined4 *)(puVar12 + 3) = 0;
        puVar12 = puVar12 + 5;
      } while (-1 < iVar14);
    }
    *param_1 = (longlong)pvVar10;
    pvVar10 = pvVar13;
    if ((*param_2 & 0x8000000000000000) == 0) {
      while( true ) {
        iVar14 = (int)((0xfL << ((byte)pvVar10 & 0x3f) & *param_2) >> ((byte)pvVar10 & 0x3f));
        if (iVar14 == 0) break;
        if (iVar14 == 1) {
          puVar2 = *(undefined8 **)(param_2[1] + (longlong)pvVar13 * 0x10);
          uVar4 = puVar2[1];
          uVar5 = puVar2[2];
          uVar6 = puVar2[3];
          uVar1 = puVar2[4];
          uVar11 = (ulonglong)*(uint *)(param_1 + 1);
          lVar3 = *param_1;
          puVar12 = (undefined8 *)(lVar3 + uVar11 * 0x28);
          *puVar12 = *puVar2;
          puVar12[1] = uVar4;
          puVar12 = (undefined8 *)(lVar3 + 0x10 + uVar11 * 0x28);
          *puVar12 = uVar5;
          puVar12[1] = uVar6;
          *(undefined8 *)(lVar3 + 0x20 + uVar11 * 0x28) = uVar1;
          *(int *)(param_1 + 1) = (int)param_1[1] + 1;
        }
        pvVar13 = (void *)(ulonglong)((int)pvVar13 + 1);
        pvVar10 = (void *)(ulonglong)((int)pvVar10 + 4);
      }
    }
    else {
      while( true ) {
        iVar14 = *(int *)(param_2[1] + 0x10 + (longlong)pvVar13 * 0x18);
        if (iVar14 == 0) break;
        if (iVar14 == 1) {
          puVar2 = *(undefined8 **)(param_2[1] + (longlong)pvVar13 * 0x18);
          uVar4 = puVar2[1];
          uVar5 = puVar2[2];
          uVar6 = puVar2[3];
          uVar1 = puVar2[4];
          uVar11 = (ulonglong)*(uint *)(param_1 + 1);
          lVar3 = *param_1;
          puVar12 = (undefined8 *)(lVar3 + uVar11 * 0x28);
          *puVar12 = *puVar2;
          puVar12[1] = uVar4;
          puVar12 = (undefined8 *)(lVar3 + 0x10 + uVar11 * 0x28);
          *puVar12 = uVar5;
          puVar12[1] = uVar6;
          *(undefined8 *)(lVar3 + 0x20 + uVar11 * 0x28) = uVar1;
          *(int *)(param_1 + 1) = (int)param_1[1] + 1;
        }
        pvVar13 = (void *)(ulonglong)((int)pvVar13 + 1);
      }
    }
  }
  return;
}

