
void FUN_1806f6e50(longlong *param_1,longlong *param_2)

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
  longlong lVar11;
  undefined8 *puVar12;
  undefined4 *puVar13;
  
  plVar1 = (longlong *)*param_2;
  puVar12 = (undefined8 *)0x0;
  if ((plVar1 != (longlong *)0x0) && (iVar10 = (int)(plVar1[1] - *plVar1 >> 4), 0 < iVar10)) {
    if (*param_1 == 0) {
      puVar8 = (undefined8 *)func_0x000180745d1e(0x18);
      puVar9 = puVar12;
      if (puVar8 != (undefined8 *)0x0) {
        *puVar8 = 0;
        puVar8[1] = 0;
        puVar8[2] = 0;
        puVar9 = puVar8;
      }
      *param_1 = (longlong)puVar9;
    }
    lVar11 = (longlong)iVar10;
    if (0 < iVar10) {
      do {
        puVar2 = (ulonglong *)*param_1;
        puVar3 = (undefined4 *)puVar2[1];
        puVar13 = (undefined4 *)(*(longlong *)*param_2 + (longlong)puVar12);
        if ((puVar13 < puVar3) && (puVar4 = (undefined4 *)*puVar2, puVar4 <= puVar13)) {
          if (puVar3 == (undefined4 *)puVar2[2]) {
            FUN_1806f7310(puVar2,1);
          }
          puVar13 = (undefined4 *)
                    (((longlong)puVar13 - (longlong)puVar4 & 0xfffffffffffffff0U) + *puVar2);
        }
        else if (puVar3 == (undefined4 *)puVar2[2]) {
          FUN_1806f7310(puVar2,1);
        }
        puVar3 = (undefined4 *)puVar2[1];
        if (puVar3 != (undefined4 *)0x0) {
          uVar5 = puVar13[1];
          uVar6 = puVar13[2];
          uVar7 = puVar13[3];
          *puVar3 = *puVar13;
          puVar3[1] = uVar5;
          puVar3[2] = uVar6;
          puVar3[3] = uVar7;
        }
        puVar2[1] = puVar2[1] + 0x10;
        iVar10 = *(int *)(*(longlong *)*param_2 + 4 + (longlong)puVar12);
        if ((iVar10 == 3) || (iVar10 == 4)) {
          *(undefined8 *)(*(longlong *)*param_2 + 8 + (longlong)puVar12) = 0;
        }
        puVar12 = puVar12 + 2;
        lVar11 = lVar11 + -1;
      } while (lVar11 != 0);
    }
  }
  plVar1 = (longlong *)*param_2;
  if (plVar1 != (longlong *)0x0) {
    if (*plVar1 != 0) {
      func_0x000180745cac();
      *plVar1 = 0;
      plVar1[1] = 0;
      plVar1[2] = 0;
    }
    func_0x000180745cac(plVar1);
  }
  *param_2 = 0;
  return;
}

