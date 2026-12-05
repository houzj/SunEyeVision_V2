
longlong * FUN_1800fa140(longlong *param_1,longlong *param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  longlong lVar5;
  undefined8 uVar6;
  code *pcVar7;
  uint uVar8;
  int iVar9;
  longlong lVar10;
  longlong lVar11;
  longlong *plVar12;
  undefined8 *_Buf1;
  undefined8 *puVar13;
  undefined8 *puVar14;
  ulonglong _Size;
  
  lVar10 = FUN_1800d3140(param_1,param_3);
  puVar14 = (undefined8 *)*param_1;
  lVar10 = lVar10 * 0x10;
  puVar1 = *(undefined8 **)(lVar10 + param_1[2]);
  if (puVar1 != puVar14) {
    puVar14 = (undefined8 *)**(undefined8 **)(lVar10 + 8 + param_1[2]);
  }
  if (puVar14 != puVar1) {
    uVar2 = param_3[2];
    uVar3 = param_3[3];
    do {
      puVar14 = (undefined8 *)puVar14[1];
      uVar4 = puVar14[4];
      puVar13 = puVar14 + 2;
      if (0xf < (ulonglong)puVar14[5]) {
        puVar13 = (undefined8 *)*puVar13;
      }
      _Buf1 = param_3;
      if (0xf < uVar3) {
        _Buf1 = (undefined8 *)*param_3;
      }
      _Size = uVar4;
      if (uVar2 < uVar4) {
        _Size = uVar2;
      }
      if (_Size == 0) {
        uVar8 = 0;
      }
      else {
        uVar8 = memcmp(_Buf1,puVar13,_Size);
      }
      if (uVar8 == 0) {
        if (uVar4 <= uVar2) {
          uVar8 = (uint)(uVar2 != uVar4);
          goto LAB_1800fa1ef;
        }
      }
      else {
LAB_1800fa1ef:
        if (uVar8 == 0) {
          iVar9 = FUN_180020a60(puVar14 + 2,param_3);
          if (iVar9 == 0) {
            *param_2 = (longlong)puVar14;
            *(undefined1 *)(param_2 + 1) = 0;
            return param_2;
          }
          puVar14 = (undefined8 *)*puVar14;
          break;
        }
      }
    } while (puVar14 != puVar1);
  }
  lVar5 = *(longlong *)*param_1;
  lVar11 = FUN_1800fafd0(param_1,lVar5,*(undefined8 *)(lVar5 + 8),param_3);
  if (param_1[1] != 0x555555555555554) {
    param_1[1] = param_1[1] + 1;
    *(longlong *)(lVar5 + 8) = lVar11;
    **(longlong **)(lVar11 + 8) = lVar11;
    puVar1 = *(undefined8 **)*param_1;
    puVar13 = (undefined8 *)*puVar1;
    if (puVar14 != puVar13) {
      *(undefined8 **)puVar1[1] = puVar13;
      *(undefined8 **)puVar13[1] = puVar14;
      *(undefined8 **)puVar14[1] = puVar1;
      uVar6 = puVar14[1];
      puVar14[1] = puVar13[1];
      puVar13[1] = puVar1[1];
      puVar1[1] = uVar6;
    }
    puVar13 = (undefined8 *)(param_1[2] + lVar10);
    if ((undefined8 *)*puVar13 == (undefined8 *)*param_1) {
      *puVar13 = puVar1;
      *(undefined8 **)(lVar10 + 8 + param_1[2]) = puVar1;
    }
    else if ((undefined8 *)*puVar13 == puVar14) {
      *puVar13 = puVar1;
    }
    else {
      puVar14 = *(undefined8 **)puVar13[1];
      puVar13[1] = puVar14;
      if (puVar14 != puVar1) {
        *(undefined8 *)(param_1[2] + 8 + lVar10) =
             *(undefined8 *)(*(longlong *)(param_1[2] + 8 + lVar10) + 8);
      }
    }
    FUN_1800d31b0(param_1);
    *param_2 = (longlong)puVar1;
    *(undefined1 *)(param_2 + 1) = 1;
    return param_2;
  }
  std::_Xlength_error("list<T> too long");
  pcVar7 = (code *)swi(3);
  plVar12 = (longlong *)(*pcVar7)();
  return plVar12;
}

