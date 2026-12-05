
longlong * FUN_1806c4050(longlong *param_1,longlong *param_2,undefined8 *param_3,undefined8 param_4)

{
  ulonglong uVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  code *pcVar4;
  uint uVar5;
  int iVar6;
  ulonglong uVar7;
  longlong lVar8;
  longlong *plVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  ulonglong uVar13;
  longlong lVar14;
  longlong lVar15;
  
  uVar1 = param_1[5];
  uVar7 = FUN_1806c8470(param_1,param_3,param_3,param_4,0xfffffffffffffffe);
  uVar7 = uVar7 & uVar1;
  if ((ulonglong)param_1[6] <= uVar7) {
    uVar7 = uVar7 + (-1 - (uVar1 >> 1));
  }
  puVar12 = (undefined8 *)*param_1;
  lVar15 = uVar7 * 0x10;
  lVar14 = param_1[2];
  if ((puVar12 != *(undefined8 **)(lVar14 + lVar15)) &&
     (puVar12 = (undefined8 *)**(longlong **)(lVar14 + 8 + lVar15),
     puVar12 != *(undefined8 **)(lVar14 + lVar15))) {
    uVar1 = param_3[2];
    do {
      puVar12 = (undefined8 *)puVar12[1];
      plVar9 = puVar12 + 2;
      uVar2 = puVar12[4];
      if (0xf < (ulonglong)puVar12[5]) {
        plVar9 = (longlong *)*plVar9;
      }
      puVar10 = param_3;
      if (0xf < (ulonglong)param_3[3]) {
        puVar10 = (undefined8 *)*param_3;
      }
      uVar13 = uVar2;
      if (uVar1 < uVar2) {
        uVar13 = uVar1;
      }
      if (uVar13 == 0) {
        uVar5 = 0;
      }
      else {
        uVar5 = func_0x00018074660a(puVar10,plVar9);
        lVar14 = param_1[2];
      }
      if (uVar5 == 0) {
        if (uVar1 < uVar2) {
          uVar5 = 0xffffffff;
        }
        else {
          uVar5 = (uint)(uVar1 != uVar2);
        }
      }
      if (uVar5 == 0) {
        iVar6 = FUN_1805b2b90(puVar12 + 2,param_3);
        if (iVar6 == 0) {
          *param_2 = (longlong)puVar12;
          *(undefined1 *)(param_2 + 1) = 0;
          return param_2;
        }
        puVar12 = (undefined8 *)*puVar12;
        break;
      }
    } while (puVar12 != *(undefined8 **)(lVar14 + uVar7 * 0x10));
  }
  lVar14 = *(longlong *)*param_1;
  lVar8 = FUN_1805a2d50(param_1,lVar14,*(undefined8 *)(lVar14 + 8),param_3);
  if (param_1[1] != 0x555555555555554) {
    param_1[1] = param_1[1] + 1;
    *(longlong *)(lVar14 + 8) = lVar8;
    **(longlong **)(lVar8 + 8) = lVar8;
    puVar10 = *(undefined8 **)*param_1;
    puVar11 = (undefined8 *)*puVar10;
    if (puVar12 != puVar11) {
      *(undefined8 **)puVar10[1] = puVar11;
      *(undefined8 **)puVar11[1] = puVar12;
      *(undefined8 **)puVar12[1] = puVar10;
      uVar3 = puVar12[1];
      puVar12[1] = puVar11[1];
      puVar11[1] = puVar10[1];
      puVar10[1] = uVar3;
    }
    puVar11 = (undefined8 *)(param_1[2] + lVar15);
    if ((undefined8 *)*puVar11 == (undefined8 *)*param_1) {
      *puVar11 = puVar10;
      *(undefined8 **)(param_1[2] + 8 + lVar15) = puVar10;
    }
    else if ((undefined8 *)*puVar11 == puVar12) {
      *puVar11 = puVar10;
    }
    else {
      puVar12 = *(undefined8 **)puVar11[1];
      puVar11[1] = puVar12;
      if (puVar12 != puVar10) {
        *(undefined8 *)(param_1[2] + 8 + lVar15) =
             *(undefined8 *)(*(longlong *)(param_1[2] + 8 + lVar15) + 8);
      }
    }
    FUN_1806df3b0(param_1);
    *param_2 = (longlong)puVar10;
    *(undefined1 *)(param_2 + 1) = 1;
    return param_2;
  }
  __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
  pcVar4 = (code *)swi(3);
  plVar9 = (longlong *)(*pcVar4)();
  return plVar9;
}

