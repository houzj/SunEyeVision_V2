
longlong * FUN_1800c7310(longlong *param_1,longlong *param_2,ushort *param_3,undefined8 *param_4)

{
  ulonglong uVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  uint uVar4;
  int iVar5;
  longlong lVar6;
  ushort *puVar7;
  ushort *puVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  ulonglong uVar11;
  
  lVar6 = FUN_1800c6110(param_1,param_3);
  puVar10 = (undefined8 *)*param_1;
  lVar6 = lVar6 * 0x10;
  puVar9 = *(undefined8 **)(lVar6 + param_1[2]);
  if (puVar9 != puVar10) {
    puVar10 = (undefined8 *)**(undefined8 **)(lVar6 + 8 + param_1[2]);
  }
  if (puVar10 != puVar9) {
    uVar1 = *(ulonglong *)(param_3 + 8);
    do {
      puVar10 = (undefined8 *)puVar10[1];
      uVar2 = puVar10[4];
      puVar7 = (ushort *)(puVar10 + 2);
      if (7 < (ulonglong)puVar10[5]) {
        puVar7 = *(ushort **)puVar7;
      }
      puVar8 = param_3;
      if (7 < *(ulonglong *)(param_3 + 0xc)) {
        puVar8 = *(ushort **)param_3;
      }
      uVar11 = uVar2;
      if (uVar1 < uVar2) {
        uVar11 = uVar1;
      }
      for (; uVar11 != 0; uVar11 = uVar11 - 1) {
        if (*puVar8 != *puVar7) {
          uVar4 = 1;
          if (*puVar8 < *puVar7) {
            uVar4 = 0xffffffff;
          }
          goto LAB_1800c73b6;
        }
        puVar8 = puVar8 + 1;
        puVar7 = puVar7 + 1;
      }
      uVar4 = 0;
LAB_1800c73b6:
      if (uVar4 == 0) {
        if (uVar2 <= uVar1) {
          uVar4 = (uint)(uVar1 != uVar2);
          goto LAB_1800c73cb;
        }
      }
      else {
LAB_1800c73cb:
        if (uVar4 == 0) {
          iVar5 = FUN_1800ab630(puVar10 + 2,param_3);
          if (iVar5 == 0) {
            FUN_1800c7ed0(param_1,param_4);
            *param_2 = (longlong)puVar10;
            *(undefined1 *)(param_2 + 1) = 0;
            return param_2;
          }
          puVar10 = (undefined8 *)*puVar10;
          break;
        }
      }
    } while (puVar10 != puVar9);
  }
  puVar9 = (undefined8 *)*param_4;
  if (puVar10 != puVar9) {
    *(undefined8 **)param_4[1] = puVar9;
    *(undefined8 **)puVar9[1] = puVar10;
    *(undefined8 **)puVar10[1] = param_4;
    uVar3 = puVar10[1];
    puVar10[1] = puVar9[1];
    puVar9[1] = param_4[1];
    param_4[1] = uVar3;
  }
  puVar9 = (undefined8 *)(param_1[2] + lVar6);
  if ((undefined8 *)*puVar9 == (undefined8 *)*param_1) {
    *puVar9 = param_4;
    *(undefined8 **)(lVar6 + 8 + param_1[2]) = param_4;
  }
  else if ((undefined8 *)*puVar9 == puVar10) {
    *puVar9 = param_4;
  }
  else {
    puVar10 = *(undefined8 **)puVar9[1];
    puVar9[1] = puVar10;
    if (puVar10 != param_4) {
      *(undefined8 *)(param_1[2] + 8 + lVar6) =
           *(undefined8 *)(*(longlong *)(param_1[2] + 8 + lVar6) + 8);
    }
  }
  FUN_1800c7f50(param_1);
  *param_2 = (longlong)param_4;
  *(undefined1 *)(param_2 + 1) = 1;
  return param_2;
}

