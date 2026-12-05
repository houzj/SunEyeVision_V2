
longlong * FUN_1800c5cb0(longlong *param_1,longlong *param_2,ushort *param_3)

{
  longlong lVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  uint uVar5;
  int iVar6;
  longlong lVar7;
  undefined8 *puVar8;
  ushort *puVar9;
  ushort *puVar10;
  undefined8 *puVar11;
  ulonglong uVar12;
  
  lVar7 = FUN_1800c6110(param_1,param_3);
  lVar1 = param_1[2];
  puVar2 = (undefined8 *)*param_1;
  puVar11 = *(undefined8 **)(lVar1 + lVar7 * 0x10);
  do {
    puVar8 = puVar2;
    if (*(undefined8 **)(lVar1 + lVar7 * 0x10) != puVar2) {
      puVar8 = (undefined8 *)**(undefined8 **)(lVar1 + lVar7 * 0x10 + 8);
    }
    if (puVar11 == puVar8) {
      *param_2 = (longlong)puVar2;
      return param_2;
    }
    uVar3 = *(ulonglong *)(param_3 + 8);
    puVar9 = (ushort *)(puVar11 + 2);
    puVar10 = param_3;
    if (7 < *(ulonglong *)(param_3 + 0xc)) {
      puVar10 = *(ushort **)param_3;
    }
    uVar4 = puVar11[4];
    if (7 < (ulonglong)puVar11[5]) {
      puVar9 = *(ushort **)puVar9;
    }
    uVar12 = uVar3;
    if (uVar4 < uVar3) {
      uVar12 = uVar4;
    }
    for (; uVar12 != 0; uVar12 = uVar12 - 1) {
      if (*puVar9 != *puVar10) {
        uVar5 = 1;
        if (*puVar9 < *puVar10) {
          uVar5 = 0xffffffff;
        }
        goto LAB_1800c5d48;
      }
      puVar9 = puVar9 + 1;
      puVar10 = puVar10 + 1;
    }
    uVar5 = 0;
LAB_1800c5d48:
    if (uVar5 == 0) {
      if (uVar3 <= uVar4) {
        uVar5 = (uint)(uVar4 != uVar3);
        goto LAB_1800c5d5d;
      }
    }
    else {
LAB_1800c5d5d:
      if (uVar5 == 0) {
        iVar6 = FUN_1800ab630(param_3,puVar11 + 2);
        if (iVar6 == 0) {
          *param_2 = (longlong)puVar11;
        }
        else {
          *param_2 = *param_1;
        }
        return param_2;
      }
    }
    puVar11 = (undefined8 *)*puVar11;
  } while( true );
}

