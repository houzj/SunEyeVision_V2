
longlong *
FUN_1800d2e50(longlong *param_1,longlong *param_2,undefined8 *param_3,undefined8 *param_4)

{
  ulonglong uVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  uint uVar4;
  int iVar5;
  longlong lVar6;
  undefined8 *_Buf1;
  undefined8 *_Buf2;
  undefined8 *puVar7;
  undefined8 *puVar8;
  ulonglong _Size;
  
  lVar6 = FUN_1800d3140(param_1,param_3);
  puVar8 = (undefined8 *)*param_1;
  lVar6 = lVar6 * 0x10;
  puVar7 = *(undefined8 **)(lVar6 + param_1[2]);
  if (puVar7 != puVar8) {
    puVar8 = (undefined8 *)**(undefined8 **)(lVar6 + 8 + param_1[2]);
  }
  if (puVar8 != puVar7) {
    uVar1 = param_3[2];
    do {
      puVar8 = (undefined8 *)puVar8[1];
      uVar2 = puVar8[4];
      _Buf2 = puVar8 + 2;
      if (0xf < (ulonglong)puVar8[5]) {
        _Buf2 = (undefined8 *)*_Buf2;
      }
      _Buf1 = param_3;
      if (0xf < (ulonglong)param_3[3]) {
        _Buf1 = (undefined8 *)*param_3;
      }
      _Size = uVar2;
      if (uVar1 < uVar2) {
        _Size = uVar1;
      }
      if (_Size == 0) {
        uVar4 = 0;
      }
      else {
        uVar4 = memcmp(_Buf1,_Buf2,_Size);
      }
      if (uVar4 == 0) {
        if (uVar2 <= uVar1) {
          uVar4 = (uint)(uVar1 != uVar2);
          goto LAB_1800d2f01;
        }
      }
      else {
LAB_1800d2f01:
        if (uVar4 == 0) {
          iVar5 = FUN_180020a60(puVar8 + 2,param_3);
          if (iVar5 == 0) {
            FUN_1800d30e0(param_1,param_4);
            *param_2 = (longlong)puVar8;
            *(undefined1 *)(param_2 + 1) = 0;
            return param_2;
          }
          puVar8 = (undefined8 *)*puVar8;
          break;
        }
      }
    } while (puVar8 != puVar7);
  }
  puVar7 = (undefined8 *)*param_4;
  if (puVar8 != puVar7) {
    *(undefined8 **)param_4[1] = puVar7;
    *(undefined8 **)puVar7[1] = puVar8;
    *(undefined8 **)puVar8[1] = param_4;
    uVar3 = puVar8[1];
    puVar8[1] = puVar7[1];
    puVar7[1] = param_4[1];
    param_4[1] = uVar3;
  }
  puVar7 = (undefined8 *)(param_1[2] + lVar6);
  if ((undefined8 *)*puVar7 == (undefined8 *)*param_1) {
    *puVar7 = param_4;
    *(undefined8 **)(lVar6 + 8 + param_1[2]) = param_4;
  }
  else if ((undefined8 *)*puVar7 == puVar8) {
    *puVar7 = param_4;
  }
  else {
    puVar8 = *(undefined8 **)puVar7[1];
    puVar7[1] = puVar8;
    if (puVar8 != param_4) {
      *(undefined8 *)(param_1[2] + 8 + lVar6) =
           *(undefined8 *)(*(longlong *)(param_1[2] + 8 + lVar6) + 8);
    }
  }
  FUN_1800d31b0(param_1);
  *param_2 = (longlong)param_4;
  *(undefined1 *)(param_2 + 1) = 1;
  return param_2;
}

