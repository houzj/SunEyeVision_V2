
void FUN_1800e0240(longlong param_1,undefined8 *param_2,longlong *param_3)

{
  undefined8 *puVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  uint uVar7;
  longlong lVar8;
  longlong lVar9;
  undefined8 *_Buf1;
  undefined8 *_Buf2;
  ulonglong _Size;
  longlong *plVar10;
  longlong local_res10;
  
  if ((undefined8 *)(param_1 + 0x150) != param_2) {
    FUN_1800e2cd0((undefined8 *)(param_1 + 0x150),*(undefined8 *)*param_2,(undefined8 *)*param_2);
  }
  plVar2 = (longlong *)(param_1 + 0x160);
  if (plVar2 != param_3) {
    FUN_1800e2cd0(plVar2,*(undefined8 *)*param_3,(undefined8 *)*param_3);
  }
  plVar10 = (longlong *)(param_1 + 0x240);
  FUN_1800a87a0(plVar10,*(undefined8 *)(*plVar10 + 8));
  *(longlong *)(*plVar10 + 8) = *plVar10;
  *(longlong *)*plVar10 = *plVar10;
  *(longlong *)(*plVar10 + 0x10) = *plVar10;
  *(undefined8 *)(param_1 + 0x248) = 0;
  puVar3 = (undefined8 *)*plVar2;
  puVar4 = (undefined8 *)*puVar3;
  do {
    if (puVar4 == puVar3) {
      return;
    }
    puVar1 = puVar4 + 3;
    lVar8 = FUN_1800202d0(plVar10,puVar1);
    if (lVar8 == *plVar10) {
LAB_1800e034c:
      lVar9 = FUN_1800a9310(plVar10);
      FUN_1800a9060(plVar10,&local_res10,lVar8,lVar9 + 0x20,lVar9);
      lVar8 = local_res10;
    }
    else {
      uVar5 = *(ulonglong *)(lVar8 + 0x30);
      _Buf2 = (undefined8 *)(lVar8 + 0x20);
      if (0xf < *(ulonglong *)(lVar8 + 0x38)) {
        _Buf2 = (undefined8 *)*_Buf2;
      }
      uVar6 = puVar4[5];
      _Buf1 = puVar1;
      if (0xf < (ulonglong)puVar4[6]) {
        _Buf1 = (undefined8 *)*puVar1;
      }
      _Size = uVar5;
      if (uVar6 < uVar5) {
        _Size = uVar6;
      }
      if (_Size == 0) {
        uVar7 = 0;
      }
      else {
        uVar7 = memcmp(_Buf1,_Buf2,_Size);
      }
      if (uVar7 == 0) {
        if (uVar6 < uVar5) goto LAB_1800e034c;
        uVar7 = (uint)(uVar6 != uVar5);
      }
      if ((int)uVar7 < 0) goto LAB_1800e034c;
    }
    if ((undefined8 *)(lVar8 + 0x40) != puVar1) {
      FUN_180006470((undefined8 *)(lVar8 + 0x40),puVar1,0,0xffffffffffffffff);
    }
    puVar4 = (undefined8 *)*puVar4;
  } while( true );
}

