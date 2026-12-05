
void FUN_1801a55a0(longlong *param_1,longlong *param_2)

{
  longlong *plVar1;
  ulonglong *puVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  int iVar7;
  longlong lVar8;
  undefined8 *puVar9;
  
  plVar1 = (longlong *)*param_2;
  puVar9 = (undefined8 *)0x0;
  if ((plVar1 != (longlong *)0x0) && (iVar7 = (int)(plVar1[1] - *plVar1 >> 4), 0 < iVar7)) {
    if (*param_1 == 0) {
      puVar5 = operator_new(0x18);
      puVar6 = puVar9;
      if (puVar5 != (undefined8 *)0x0) {
        *puVar5 = 0;
        puVar5[1] = 0;
        puVar5[2] = 0;
        puVar6 = puVar5;
      }
      *param_1 = (longlong)puVar6;
    }
    lVar8 = (longlong)iVar7;
    if (0 < iVar7) {
      do {
        puVar2 = (ulonglong *)*param_1;
        puVar6 = (undefined8 *)puVar2[1];
        puVar5 = (undefined8 *)(*(longlong *)*param_2 + (longlong)puVar9);
        if ((puVar5 < puVar6) && (puVar3 = (undefined8 *)*puVar2, puVar3 <= puVar5)) {
          if (puVar6 == (undefined8 *)puVar2[2]) {
            FUN_1801a5a60(puVar2,1);
          }
          puVar5 = (undefined8 *)
                   (((longlong)puVar5 - (longlong)puVar3 & 0xfffffffffffffff0U) + *puVar2);
        }
        else if (puVar6 == (undefined8 *)puVar2[2]) {
          FUN_1801a5a60(puVar2,1);
        }
        puVar6 = (undefined8 *)puVar2[1];
        if (puVar6 != (undefined8 *)0x0) {
          uVar4 = puVar5[1];
          *puVar6 = *puVar5;
          puVar6[1] = uVar4;
        }
        puVar2[1] = puVar2[1] + 0x10;
        iVar7 = *(int *)(*(longlong *)*param_2 + 4 + (longlong)puVar9);
        if ((iVar7 == 3) || (iVar7 == 4)) {
          *(undefined8 *)(*(longlong *)*param_2 + 8 + (longlong)puVar9) = 0;
        }
        puVar9 = puVar9 + 2;
        lVar8 = lVar8 + -1;
      } while (lVar8 != 0);
    }
  }
  puVar9 = (undefined8 *)*param_2;
  if (puVar9 != (undefined8 *)0x0) {
    if ((void *)*puVar9 != (void *)0x0) {
      operator_delete((void *)*puVar9);
      *puVar9 = 0;
      puVar9[1] = 0;
      puVar9[2] = 0;
    }
    operator_delete(puVar9);
  }
  *param_2 = 0;
  return;
}

