
longlong *
FUN_180171080(longlong *param_1,longlong *param_2,undefined8 *param_3,undefined8 *param_4)

{
  ulonglong uVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  uint uVar4;
  int iVar5;
  ulonglong uVar6;
  undefined8 *_Buf1;
  undefined8 *puVar7;
  undefined8 *puVar8;
  longlong lVar9;
  ulonglong _Size;
  longlong lVar10;
  
  uVar1 = param_1[5];
  uVar6 = FUN_1801761b0(param_1,param_3,param_3,param_4,0xfffffffffffffffe);
  uVar6 = uVar6 & uVar1;
  if ((ulonglong)param_1[6] <= uVar6) {
    uVar6 = uVar6 + (-1 - (uVar1 >> 1));
  }
  puVar8 = (undefined8 *)*param_1;
  lVar9 = uVar6 * 0x10;
  lVar10 = param_1[2];
  if ((puVar8 != *(undefined8 **)(lVar10 + lVar9)) &&
     (puVar8 = (undefined8 *)**(longlong **)(lVar10 + 8 + lVar9),
     puVar8 != *(undefined8 **)(lVar10 + lVar9))) {
    uVar1 = param_3[2];
    do {
      puVar8 = (undefined8 *)puVar8[1];
      puVar7 = puVar8 + 2;
      uVar2 = puVar8[4];
      if (0xf < (ulonglong)puVar8[5]) {
        puVar7 = (undefined8 *)*puVar7;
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
        uVar4 = memcmp(_Buf1,puVar7,_Size);
        lVar10 = param_1[2];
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
        iVar5 = FUN_180020a60(puVar8 + 2,param_3);
        if (iVar5 == 0) {
          FUN_18018d260(param_1,param_4);
          *param_2 = (longlong)puVar8;
          *(undefined1 *)(param_2 + 1) = 0;
          return param_2;
        }
        puVar8 = (undefined8 *)*puVar8;
        break;
      }
    } while (puVar8 != *(undefined8 **)(lVar10 + uVar6 * 0x10));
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
  puVar7 = (undefined8 *)(param_1[2] + lVar9);
  if ((undefined8 *)*puVar7 == (undefined8 *)*param_1) {
    *puVar7 = param_4;
    *(undefined8 **)(param_1[2] + 8 + lVar9) = param_4;
  }
  else if ((undefined8 *)*puVar7 == puVar8) {
    *puVar7 = param_4;
  }
  else {
    puVar8 = *(undefined8 **)puVar7[1];
    puVar7[1] = puVar8;
    if (puVar8 != param_4) {
      *(undefined8 *)(param_1[2] + 8 + lVar9) =
           *(undefined8 *)(*(longlong *)(param_1[2] + 8 + lVar9) + 8);
    }
  }
  FUN_18018d030(param_1);
  *param_2 = (longlong)param_4;
  *(undefined1 *)(param_2 + 1) = 1;
  return param_2;
}

