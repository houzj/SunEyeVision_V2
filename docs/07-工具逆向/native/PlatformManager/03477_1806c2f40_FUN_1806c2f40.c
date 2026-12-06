
longlong *
FUN_1806c2f40(longlong *param_1,longlong *param_2,undefined8 *param_3,undefined8 *param_4)

{
  ulonglong uVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  uint uVar4;
  int iVar5;
  ulonglong uVar6;
  longlong *plVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  longlong lVar10;
  ulonglong uVar11;
  longlong lVar12;
  
  uVar1 = param_1[5];
  uVar6 = FUN_1806c8470(param_1,param_3,param_3,param_4,0xfffffffffffffffe);
  uVar6 = uVar6 & uVar1;
  if ((ulonglong)param_1[6] <= uVar6) {
    uVar6 = uVar6 + (-1 - (uVar1 >> 1));
  }
  puVar9 = (undefined8 *)*param_1;
  lVar10 = uVar6 * 0x10;
  lVar12 = param_1[2];
  if ((puVar9 != *(undefined8 **)(lVar12 + lVar10)) &&
     (puVar9 = (undefined8 *)**(longlong **)(lVar12 + 8 + lVar10),
     puVar9 != *(undefined8 **)(lVar12 + lVar10))) {
    uVar1 = param_3[2];
    do {
      puVar9 = (undefined8 *)puVar9[1];
      plVar7 = puVar9 + 2;
      uVar2 = puVar9[4];
      if (0xf < (ulonglong)puVar9[5]) {
        plVar7 = (longlong *)*plVar7;
      }
      puVar8 = param_3;
      if (0xf < (ulonglong)param_3[3]) {
        puVar8 = (undefined8 *)*param_3;
      }
      uVar11 = uVar2;
      if (uVar1 < uVar2) {
        uVar11 = uVar1;
      }
      if (uVar11 == 0) {
        uVar4 = 0;
      }
      else {
        uVar4 = func_0x00018074660a(puVar8,plVar7);
        lVar12 = param_1[2];
      }
      if (uVar4 == 0) {
        if (uVar1 < uVar2) {
          uVar4 = 0xffffffff;
        }
        else {
          uVar4 = (uint)(uVar1 != uVar2);
        }
      }
      if (uVar4 == 0) {
        iVar5 = FUN_1805b2b90(puVar9 + 2,param_3);
        if (iVar5 == 0) {
          FUN_1806df520(param_1,param_4);
          *param_2 = (longlong)puVar9;
          *(undefined1 *)(param_2 + 1) = 0;
          return param_2;
        }
        puVar9 = (undefined8 *)*puVar9;
        break;
      }
    } while (puVar9 != *(undefined8 **)(lVar12 + uVar6 * 0x10));
  }
  puVar8 = (undefined8 *)*param_4;
  if (puVar9 != puVar8) {
    *(undefined8 **)param_4[1] = puVar8;
    *(undefined8 **)puVar8[1] = puVar9;
    *(undefined8 **)puVar9[1] = param_4;
    uVar3 = puVar9[1];
    puVar9[1] = puVar8[1];
    puVar8[1] = param_4[1];
    param_4[1] = uVar3;
  }
  puVar8 = (undefined8 *)(param_1[2] + lVar10);
  if ((undefined8 *)*puVar8 == (undefined8 *)*param_1) {
    *puVar8 = param_4;
    *(undefined8 **)(param_1[2] + 8 + lVar10) = param_4;
  }
  else if ((undefined8 *)*puVar8 == puVar9) {
    *puVar8 = param_4;
  }
  else {
    puVar9 = *(undefined8 **)puVar8[1];
    puVar8[1] = puVar9;
    if (puVar9 != param_4) {
      *(undefined8 *)(param_1[2] + 8 + lVar10) =
           *(undefined8 *)(*(longlong *)(param_1[2] + 8 + lVar10) + 8);
    }
  }
  FUN_1806df2f0(param_1);
  *param_2 = (longlong)param_4;
  *(undefined1 *)(param_2 + 1) = 1;
  return param_2;
}

