
void FUN_1806f6d10(longlong *param_1,longlong *param_2)

{
  longlong *plVar1;
  ulonglong *puVar2;
  undefined4 *puVar3;
  undefined4 *puVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  undefined4 uVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  int iVar10;
  undefined8 *puVar11;
  undefined4 *puVar12;
  longlong lVar13;
  
  plVar1 = (longlong *)*param_2;
  if ((plVar1 != (longlong *)0x0) && (iVar10 = (int)(plVar1[1] - *plVar1 >> 4), 0 < iVar10)) {
    puVar11 = (undefined8 *)0x0;
    if (*param_1 == 0) {
      puVar8 = (undefined8 *)func_0x000180745d1e(0x18);
      puVar9 = puVar11;
      if (puVar8 != (undefined8 *)0x0) {
        *puVar8 = 0;
        puVar8[1] = 0;
        puVar8[2] = 0;
        puVar9 = puVar8;
      }
      *param_1 = (longlong)puVar9;
    }
    lVar13 = (longlong)iVar10;
    puVar9 = puVar11;
    if (0 < iVar10) {
      do {
        puVar2 = (ulonglong *)*param_1;
        puVar3 = (undefined4 *)puVar2[1];
        puVar12 = (undefined4 *)(*(longlong *)*param_2 + (longlong)puVar9);
        if ((puVar12 < puVar3) && (puVar4 = (undefined4 *)*puVar2, puVar4 <= puVar12)) {
          if (puVar3 == (undefined4 *)puVar2[2]) {
            FUN_1806f7310(puVar2,1);
          }
          puVar12 = (undefined4 *)
                    (((longlong)puVar12 - (longlong)puVar4 & 0xfffffffffffffff0U) + *puVar2);
        }
        else if (puVar3 == (undefined4 *)puVar2[2]) {
          FUN_1806f7310(puVar2,1);
        }
        puVar3 = (undefined4 *)puVar2[1];
        if (puVar3 != (undefined4 *)0x0) {
          uVar5 = puVar12[1];
          uVar6 = puVar12[2];
          uVar7 = puVar12[3];
          *puVar3 = *puVar12;
          puVar3[1] = uVar5;
          puVar3[2] = uVar6;
          puVar3[3] = uVar7;
        }
        puVar2[1] = puVar2[1] + 0x10;
        FUN_1806f6ab0(*(longlong *)(*param_1 + 8) + -0x10,
                      (longlong)(int)puVar11 * 0x10 + *(longlong *)*param_2);
        puVar11 = (undefined8 *)(ulonglong)((int)puVar11 + 1);
        lVar13 = lVar13 + -1;
        puVar9 = puVar9 + 2;
      } while (lVar13 != 0);
    }
  }
  return;
}

